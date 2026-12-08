using UnityEngine;

// Uses visible geometry and current state: align before lighting, time the hazard,
// climb the authored platforms, and only approach the exit after collecting crystals.
internal sealed class AdvancedBot
{
    private const float PositionTolerance = .13f;
    private const float AimDeadZone = 1.5f;
    private const float BridgeApproachOffset = .28f;
    // Hard: predict the moving sentinel over the complete crossing, not just its current distance.
    private const float HazardHorizontalMargin = .12f;
    private const float HazardVerticalMargin = .08f;
    private const float InputDelayAllowance = .08f;
    private const float PatrolPhaseAllowance = .08f;
    private const float PredictionStep = .02f;
    private const float MinimumGravity = .01f;
    private const float BridgeLandingInset = .10f;
    private const float PreviousLedgeEdgeMargin = .12f;
    private const float LedgeClearance = .04f;
    private const float LandingTolerance = .12f;
    private const float JumpCooldown = .18f;
    private const float ObstacleProbeHeight = .15f;
    private const float ObstacleProbeReach = .25f;
    private int ledgeIndex;
    private float nextJump;
    private bool crossing;
    private bool climbing;
    private bool clearedBridge;
    private bool aboveLedge;
    private bool hazardJumpStarted;
    private int hazardWaitFrames;
    internal string State => "crossing=" + crossing + " | bridge cleared=" + clearedBridge +
        " | ledge=" + ledgeIndex + " | climbing=" + climbing + " | above ledge=" + aboveLedge +
        " | hazard jump=" + hazardJumpStarted + " | hazard wait frames=" + hazardWaitFrames;

    private void MoveTo(BotView v, float x)
    {
        float dx = x - v.X;
        float direction = Mathf.Abs(dx) <= PositionTolerance ? 0f : Mathf.Sign(dx);
        v.Input.Move(direction);
        if (crossing || direction == 0f || !v.Grounded) return;
        Vector2 origin = new Vector2(v.X, v.Body.bounds.min.y + ObstacleProbeHeight);
        foreach (RaycastHit2D hit in Physics2D.RaycastAll(origin, Vector2.right * direction, v.Body.bounds.extents.x + ObstacleProbeReach))
            if (hit.collider != null && hit.collider != v.Body && !hit.collider.isTrigger)
            { Jump(v); break; }
    }
    private void Jump(BotView v)
    {
        if (!v.Grounded || Time.time < nextJump) return;
        v.Input.Jump(); nextJump = Time.time + JumpCooldown;
    }
    // Estimate the normal jump arc using the real player's speed, gravity and collider.
    // Wait on the safe bank for a window in which the sentinel passes underneath the jump
    // and stays behind the player on landing. The bot still uses ordinary move/jump input.
    private bool SafeHazardWindow(BotView v)
    {
        if (!v.Grounded || Time.time < nextJump) return false;
        Bounds player = v.Body.bounds;
        Bounds hazard = v.Hazard.GetComponent<Collider2D>().bounds;
        float center = BotGame.Field<float>(v.Hazard, "centerX");
        float radius = BotGame.Field<float>(v.Hazard, "patrolRadius");
        float frequency = BotGame.Field<float>(v.Hazard, "speed");
        float speed = BotGame.Field<float>(v.Player, "moveSpeed");
        float jumpSpeed = BotGame.Field<float>(v.Player, "jumpSpeed");
        float gravity = Mathf.Max(MinimumGravity, -Physics2D.gravity.y * v.Player.GetComponent<Rigidbody2D>().gravityScale);
        float xMargin = player.extents.x + hazard.extents.x + HazardHorizontalMargin;
        float endX = center + Mathf.Abs(radius) + xMargin;
        float duration = Mathf.Max(0f, (endX - player.center.x) / speed) + InputDelayAllowance;
        for (float t = 0f; t <= duration + PredictionStep; t += PredictionStep)
        {
            // The queued jump can be consumed a frame later than horizontal input.
            float jt = Mathf.Max(0f, t - InputDelayAllowance);
            float lift = Mathf.Max(0f, jumpSpeed * jt - .5f * gravity * jt * (jt + Time.fixedDeltaTime));
            float earlyLift = Mathf.Max(0f, jumpSpeed * t - .5f * gravity * t * (t + Time.fixedDeltaTime));
            if (player.min.y + Mathf.Min(lift, earlyLift) > hazard.max.y + HazardVerticalMargin) continue;
            // Account for a short delay in the first physics step and patrol update.
            float left = player.center.x + speed * Mathf.Max(0f, t - InputDelayAllowance);
            float right = player.center.x + speed * t;
            for (int phase = -1; phase <= 1; phase++)
            {
                float hx = center + Mathf.Sin((Time.time + t + phase * PatrolPhaseAllowance) * frequency) * radius;
                if (hx >= left - xMargin && hx <= right + xMargin) return false;
            }
        }
        return true;
    }
    internal void Tick(BotView v)
    {
        v.Input.Move(0f); v.Input.Aim(0f);
        if (v.TutorialStep == 0) return;
        if (v.TutorialStep == 1) { v.Input.Move(1f); return; }
        if (v.TutorialStep == 2) { Jump(v); return; }
        if (!crossing)
        {
            // Locate the required crystal on the starting bank before spending light.
            if (v.TutorialStep >= 5)
            {
                foreach (var item in BotGame.FindAll("CrystalPickup"))
                {
                    var crystal = (Component)item;
                    if (crystal.transform.position.x >= v.Bridge.transform.position.x - v.BridgeHalfWidth) continue;
                    if (Mathf.Abs(v.X - crystal.transform.position.x) > PositionTolerance)
                    { MoveTo(v, crystal.transform.position.x); return; }
                }
            }
            // Reach the edge of the left bank before lighting.
            float launchX = v.Bridge.transform.position.x - v.BridgeHalfWidth - BridgeApproachOffset;
            if (v.X < launchX - PositionTolerance && v.TutorialStep >= 5)
            { MoveTo(v, launchX); return; }
            if (!v.Near) { MoveTo(v, v.Lamp.transform.position.x); return; }
            float error = Mathf.DeltaAngle(v.Angle, v.TargetAngle);
            if (Mathf.Abs(error) > Mathf.Min(AimDeadZone, v.Tolerance * .5f) && !v.Aligned)
            { v.Input.Aim(Mathf.Sign(error)); return; }
            if (v.Hazard != null && !SafeHazardWindow(v))
            {
                // Do not spend lamp energy while waiting for the next safe crossing.
                hazardWaitFrames++;
                if (v.Lit) v.Input.ToggleLamp();
                return;
            }
            if (!v.Lit) { if (v.Energy > 0f) v.Input.ToggleLamp(); return; }
            if (!v.Aligned) { v.Input.Aim(Mathf.Sign(error)); return; }
            crossing = true;
            if (v.Hazard != null)
            {
                Jump(v);
                hazardJumpStarted = true;
            }
        }

        // Stop crossing before the first ledge can block horizontal movement.
        // Its left face is close to the end of the bridge in Medium and Hard.
        float bridgeEnd = v.Bridge.transform.position.x + v.BridgeHalfWidth - BridgeLandingInset;
        if (v.Ledges.Length > 0)
            bridgeEnd = Mathf.Min(bridgeEnd, v.Ledges[0].bounds.min.x - v.Body.bounds.extents.x - LedgeClearance);
        if (!clearedBridge && v.X < bridgeEnd)
        {
            v.Input.Move(1f);
            return;
        }
        clearedBridge = true;
        if (v.Crystals < v.Required && ledgeIndex < v.Ledges.Length)
        {
            Collider2D ledge = v.Ledges[ledgeIndex];
            Bounds b = ledge.bounds;
            float foot = v.Body.bounds.min.y;
            if (Mathf.Abs(v.X - b.center.x) <= b.extents.x && foot >= b.max.y - LandingTolerance && v.Grounded)
            { ledgeIndex++; climbing = false; aboveLedge = false; return; }
            float approach = b.min.x - v.Body.bounds.extents.x - LedgeClearance;
            if (ledgeIndex > 0)
            {
                // Start the next jump while still supported by the previous ledge.
                Bounds previous = v.Ledges[ledgeIndex - 1].bounds;
                approach = Mathf.Min(approach, previous.max.x - PreviousLedgeEdgeMargin);
            }
            if (!climbing)
            {
                if (Mathf.Abs(v.X - approach) > PositionTolerance) { MoveTo(v, approach); return; }
                if (v.Grounded && Time.time >= nextJump) { Jump(v); climbing = true; aboveLedge = false; }
            }
            else
            {
                if (foot > b.max.y + LedgeClearance) aboveLedge = true;
                if (aboveLedge) MoveTo(v, b.center.x);
                if (v.Grounded && Time.time >= nextJump && foot < b.max.y - LandingTolerance)
                { climbing = false; aboveLedge = false; }
            }
            return;
        }
        MoveTo(v, v.Goal.transform.position.x);
    }
}
