using System;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

// The original gameplay lives in Assembly-CSharp. Keep this test assembly independent.
internal static class BotGame
{
    private const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic |
        BindingFlags.Instance | BindingFlags.Static;
    internal static Type TypeOf(string name) => Type.GetType(name + ", Assembly-CSharp", true);
    internal static Component Find(string name) => (Component)Object.FindFirstObjectByType(TypeOf(name));
    internal static Object[] FindAll(string name) => Object.FindObjectsByType(TypeOf(name), FindObjectsSortMode.None);
    internal static T Field<T>(object target, string name)
    {
        if (target == null || (target is Object unityObject && unityObject == null))
            throw new InvalidOperationException("Cannot read field '" + name + "': target is missing.");
        FieldInfo field = target.GetType().GetField(name, Flags);
        if (field == null) throw new MissingFieldException(target.GetType().FullName, name);
        return (T)field.GetValue(target);
    }
    internal static void Set(object target, string name, object value) => target.GetType().GetField(name, Flags).SetValue(target, value);
    internal static T Property<T>(object target, string name) => (T)target.GetType().GetProperty(name, Flags).GetValue(target);
    internal static object Call(object target, string name, params object[] args) => target.GetType().GetMethod(name, Flags).Invoke(target, args);
    internal static object Static(string type, string name, params object[] args) => TypeOf(type).GetMethod(name, Flags).Invoke(null, args);
    internal static object Session => TypeOf("GameSession").GetProperty("Instance", Flags).GetValue(null);
    internal static void SelectDifficulty(string name)
    {
        Type difficulty = TypeOf("ShadowCampaignProgress").GetNestedType("Difficulty");
        Static("ShadowCampaignProgress", "SelectDifficulty", Enum.Parse(difficulty, name));
    }
    internal static void Listen(string name, Delegate listener, bool add)
    {
        EventInfo e = TypeOf("GameEvents").GetEvent(name);
        if (add) e.AddEventHandler(null, listener); else e.RemoveEventHandler(null, listener);
    }
}

// Use exactly the same input flags and requests as the game's mobile buttons.
internal sealed class BotInput
{
    private readonly Type input = BotGame.TypeOf("MobileInputState");
    internal int Jumps { get; private set; }
    internal void Move(float direction)
    {
        input.GetField("left").SetValue(null, direction < 0f);
        input.GetField("right").SetValue(null, direction > 0f);
    }
    internal void Aim(float direction)
    {
        input.GetField("rotateLeft").SetValue(null, direction < 0f);
        input.GetField("rotateRight").SetValue(null, direction > 0f);
    }
    internal void Jump() { input.GetMethod("RequestJump").Invoke(null, null); Jumps++; }
    internal void ToggleLamp() => input.GetMethod("RequestLamp").Invoke(null, null);
    internal void Clear() => input.GetMethod("Clear").Invoke(null, null);
}

internal sealed class BotView
{
    internal readonly Component Player, Lamp, Bridge, Goal, Tutorial, Hazard;
    internal readonly Collider2D Body;
    internal readonly BoxCollider2D BridgeCollider;
    internal readonly Collider2D[] Ledges;
    internal readonly BotInput Input = new BotInput();
    internal BotView()
    {
        Player = BotGame.Find("PlayerController"); Lamp = BotGame.Find("LampController");
        Bridge = BotGame.Find("ShadowBridge"); Goal = BotGame.Find("GoalTrigger");
        Tutorial = BotGame.Find("ShadowTutorial"); Hazard = BotGame.Find("ShadowPatrolHazard");
        if (Player == null || Lamp == null || Bridge == null || Goal == null)
            throw new InvalidOperationException("Required gameplay components missing from the scene.");
        Body = Player.GetComponent<Collider2D>(); BridgeCollider = Bridge.GetComponent<BoxCollider2D>();
        var ledges = new System.Collections.Generic.List<Collider2D>();
        foreach (Collider2D c in Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None))
            if (c.name.StartsWith("Archive ", StringComparison.Ordinal) || c.name.StartsWith("Warden ", StringComparison.Ordinal))
                ledges.Add(c);
        ledges.Sort((a, b) => a.bounds.min.x.CompareTo(b.bounds.min.x));
        Ledges = ledges.ToArray();
    }
    internal float BridgeHalfWidth => BridgeCollider.size.x * Mathf.Abs(Bridge.transform.lossyScale.x) * .5f;
    internal float X => Player.transform.position.x;
    internal float Energy => BotGame.Property<float>(Lamp, "Energy");
    internal float Angle => BotGame.Field<float>(Lamp, "aimDegrees");
    internal float Tolerance => BotGame.Field<float>(Lamp, "allowedAngleError");
    internal bool Lit => BotGame.Field<bool>(Lamp, "isLit");
    internal bool Aligned => BotGame.Property<bool>(Lamp, "BridgeConditionsMet");
    internal bool Near => Vector2.Distance(Player.transform.position, Lamp.transform.position) <= BotGame.Field<float>(Lamp, "interactionRadius");
    internal bool Grounded => (bool)BotGame.Call(Player, "IsGrounded");
    internal int TutorialStep => Tutorial == null ? 5 : BotGame.Field<int>(Tutorial, "step");
    internal float TargetAngle
    {
        get
        {
            Vector2 d = BotGame.Field<Transform>(Lamp, "designatedObelisk").position - Lamp.transform.position;
            return Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
        }
    }
    internal int Crystals => BotGame.Property<int>(BotGame.Session, "crystalsCollected");
    internal int Required => BotGame.Property<int>(BotGame.Session, "RequiredCrystals");
}
