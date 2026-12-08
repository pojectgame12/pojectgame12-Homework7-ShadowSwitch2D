using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>Tests the existing Assembly-CSharp gameplay code without changing its assembly layout.</summary>
public sealed class ShadowSwitch2DTests
{
    private const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private readonly List<Object> created = new List<Object>();

    private static Type GameType(string name) => Type.GetType(name + ", Assembly-CSharp", true);
    private static void Set(object target, string name, object value) => target.GetType().GetField(name, Flags).SetValue(target, value);
    private static object Get(object target, string name) => target.GetType().GetField(name, Flags).GetValue(target);
    private static object Prop(object target, string name) => target.GetType().GetProperty(name, Flags).GetValue(target);
    private static object Call(object target, string name, params object[] args) => target.GetType().GetMethod(name, Flags).Invoke(target, args);
    private static object StaticCall(string type, string name, params object[] args) => GameType(type).GetMethod(name, Flags).Invoke(null, args);

    private GameObject NewObject(string name)
    {
        var go = new GameObject(name);
        created.Add(go);
        go.SetActive(false); // Avoid runtime lifecycle callbacks and scene transitions.
        return go;
    }

    private Component NewComponent(string type) => NewObject(type).AddComponent(GameType(type));

    private Component Lamp(float angle = 0f, float energy = 60f, bool lit = true)
    {
        var lamp = NewComponent("LampController");
        var obelisk = NewObject("Test obelisk");
        obelisk.transform.position = Vector3.right * 5f;
        Set(lamp, "designatedObelisk", obelisk.transform);
        Set(lamp, "aimDegrees", angle);
        Set(lamp, "allowedAngleError", 10f);
        Set(lamp, "energy", energy);
        Set(lamp, "isLit", lit);
        return lamp;
    }

    [TearDown]
    public void Cleanup()
    {
        for (int i = created.Count - 1; i >= 0; i--)
            if (created[i] != null) Object.DestroyImmediate(created[i]);
        created.Clear();
    }

    [TestCase(0f, 60f, true, true)]
    [TestCase(9f, 60f, true, true)]
    [TestCase(11f, 60f, true, false)]
    [TestCase(0f, 0f, true, false)]
    [TestCase(0f, 60f, false, false)]
    public void BridgeRequiresLightEnergyAndAlignment(float angle, float energy, bool lit, bool expected)
    {
        Assert.That(Prop(Lamp(angle, energy, lit), "BridgeConditionsMet"), Is.EqualTo(expected));
    }

    [Test]
    public void MissingObeliskPreventsBridge()
    {
        var lamp = Lamp();
        Set(lamp, "designatedObelisk", null);
        Assert.That(Prop(lamp, "BridgeConditionsMet"), Is.False);
    }

    [Test]
    public void RechargeIsCappedAndIgnoresNegativeReward()
    {
        var lamp = Lamp(0f, 90f);
        Call(lamp, "Recharge", 25f);
        Assert.That(Prop(lamp, "Energy"), Is.EqualTo(100f));
        Call(lamp, "Recharge", -20f);
        Assert.That(Prop(lamp, "Energy"), Is.EqualTo(100f));
    }

    [Test]
    public void BridgeStateControlsCollider()
    {
        var bridge = NewComponent("ShadowBridge");
        Call(bridge, "Awake");
        var collider = bridge.GetComponent<BoxCollider2D>();
        Call(bridge, "ApplyState", false);
        Assert.That(collider.enabled, Is.False);
        Assert.That(Prop(bridge, "IsSolid"), Is.False);
        Call(bridge, "ApplyState", true);
        Assert.That(collider.enabled, Is.True);
        Assert.That(Prop(bridge, "IsSolid"), Is.True);
    }

    [TestCase(-1, "ShadowStage1")]
    [TestCase(2, "ShadowStage2")]
    [TestCase(99, "ShadowStage3")]
    public void CampaignSceneIndexIsClamped(int stage, string expected)
    {
        Assert.That(StaticCall("ShadowCampaignProgress", "StageScene", stage), Is.EqualTo(expected));
    }

    [Test]
    public void SessionUsesConfiguredRulesAndRejectsEarlyGoal()
    {
        var session = NewComponent("GameSession");
        var settings = ScriptableObject.CreateInstance(GameType("LevelSettings"));
        created.Add(settings);
        Set(settings, "requiredCrystals", 2);
        Set(settings, "startingEnergy", 75f);
        Set(settings, "timeLimitSeconds", 120f);
        Call(session, "Configure", settings);
        Call(session, "BeginLevel");
        Assert.That(Prop(session, "RequiredCrystals"), Is.EqualTo(2));
        Assert.That(Prop(session, "TimeLimit"), Is.EqualTo(120f));
        Assert.That(Prop(session, "remainingEnergy"), Is.EqualTo(75f));
        Call(session, "OnCrystalCollected", 25f);
        Call(session, "OnGoalReached");
        Assert.That(Prop(session, "crystalsCollected"), Is.EqualTo(1));
        Assert.That(Prop(session, "completed"), Is.False);
        Assert.That(Prop(session, "IsTransitioning"), Is.False);
        Call(session, "BeginLevel");
        Assert.That(Prop(session, "crystalsCollected"), Is.EqualTo(0));
    }

    [Test]
    public void TutorialAdvancesWithMovementJumpAndAlignedLamp()
    {
        var tutorial = NewComponent("ShadowTutorial");
        var player = NewComponent("PlayerController");
        var lamp = Lamp(0f, 60f, false);
        Set(tutorial, "player", player);
        Set(tutorial, "lamp", lamp);
        Set(tutorial, "step", 1);
        Set(tutorial, "startX", 0f);
        Set(tutorial, "moveDistance", 0.6f);
        Set(tutorial, "jumpHeight", 0.35f);
        Call(tutorial, "Update");
        Assert.That(Get(tutorial, "step"), Is.EqualTo(1));
        player.transform.position = Vector3.right;
        Call(tutorial, "Update");
        Assert.That(Get(tutorial, "step"), Is.EqualTo(2));
        player.transform.position += Vector3.up;
        Call(tutorial, "Update");
        Assert.That(Get(tutorial, "step"), Is.EqualTo(3));
        Set(lamp, "aimDegrees", 30f);
        Set(lamp, "isLit", true);
        Call(tutorial, "Update");
        Assert.That(Get(tutorial, "step"), Is.EqualTo(4));
        Set(lamp, "aimDegrees", 0f);
        Call(tutorial, "Update");
        Assert.That(Get(tutorial, "step"), Is.EqualTo(5));
    }
}
