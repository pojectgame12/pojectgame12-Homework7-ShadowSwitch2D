using UnityEngine;

// A fixed, reactive policy: walk right, turn on the lamp, rotate right, jump periodically.
internal sealed class SimpleBot
{
    private const float JumpInterval = 0.85f;
    private float nextJump;
    private bool crossing;
    internal void Tick(BotView v)
    {
        v.Input.Aim(0f);
        v.Input.Move(0f);
        if (v.TutorialStep == 0) return;
        if (v.TutorialStep == 1) { v.Input.Move(1f); return; }
        if (v.TutorialStep == 2) { if (v.Grounded) v.Input.Jump(); return; }
        if (!crossing && v.Near)
        {
            if (!v.Lit && v.Energy > 0f) v.Input.ToggleLamp();
            if (!v.Aligned) { v.Input.Aim(1f); return; }
            crossing = true;
        }
        v.Input.Move(1f);
        if (v.Grounded && Time.time >= nextJump)
        {
            v.Input.Jump(); nextJump = Time.time + JumpInterval;
        }
    }
}
