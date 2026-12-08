using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class BotPlayModeTests
{
    private const float TrialSeconds = 25f;
    private const int SuiteTimeoutMilliseconds = 600000;
    private const float TimeLimitTrialBuffer = 5f;
    private const string Menu = "MainMenu";
    private readonly List<BotResult> results = new List<BotResult>();
    private readonly Dictionary<string, int?> savedInts = new Dictionary<string, int?>();
    private readonly Dictionary<string, float?> savedFloats = new Dictionary<string, float?>();
    private string savedDifficulty;
    private float savedTimeScale;
    private static string Root => Path.GetFullPath(Path.Combine(Application.dataPath, ".."));

    [UnitySetUp]
    public IEnumerator Prepare()
    {
        results.Clear(); savedInts.Clear(); savedFloats.Clear();
        savedTimeScale = Time.timeScale; Time.timeScale = 1f;
        savedDifficulty = BotGame.TypeOf("ShadowCampaignProgress").GetProperty("SelectedDifficulty").GetValue(null).ToString();
        SaveInt("unlocked");
        for (int i = 1; i <= 3; i++)
        {
            foreach (string key in new[] { "failures.", "bonus.", "clue.", "medal." }) SaveInt(key + i);
            foreach (string key in new[] { "besttime.", "bestenergy." }) SaveFloat(key + i);
        }
        foreach (string key in new[] { "FirstLight", "Independent", "EnergySaver", "BeaconKeeper", "EclipseSurvivor", "Explorer", "Archivist" })
            SaveInt("achievement." + key);
        BotReport.Write(Root, results);
        yield return null;
    }
    private const string PrefPrefix = "ShadowCampaign.v1.";
    private void SaveInt(string name)
    {
        string key = PrefPrefix + name;
        savedInts[key] = PlayerPrefs.HasKey(key) ? (int?)PlayerPrefs.GetInt(key) : null;
    }
    private void SaveFloat(string name)
    {
        string key = PrefPrefix + name;
        savedFloats[key] = PlayerPrefs.HasKey(key) ? (float?)PlayerPrefs.GetFloat(key) : null;
    }
    [UnityTearDown]
    public IEnumerator Cleanup()
    {
        BotGame.Static("MobileInputState", "Clear"); Time.timeScale = 1f;
        if (Application.CanStreamedLevelBeLoaded(Menu)) yield return SceneManager.LoadSceneAsync(Menu);
        BotGame.Static("ShadowCampaignProgress", "LeaveCampaign");
        if (savedDifficulty != null) BotGame.SelectDifficulty(savedDifficulty);
        foreach (var p in savedInts) { if (p.Value.HasValue) PlayerPrefs.SetInt(p.Key, p.Value.Value); else PlayerPrefs.DeleteKey(p.Key); }
        foreach (var p in savedFloats) { if (p.Value.HasValue) PlayerPrefs.SetFloat(p.Key, p.Value.Value); else PlayerPrefs.DeleteKey(p.Key); }
        PlayerPrefs.Save(); Time.timeScale = savedTimeScale;
        BotReport.Write(Root, results);
    }

    [UnityTest, Timeout(SuiteTimeoutMilliseconds)]
    public IEnumerator CampaignAndParameterSweep()
    {
        string[] scenes = { "ShadowTutorial", "ShadowStage1", "ShadowStage2", "ShadowStage3" };
        string[] difficulties = { "Apprentice", "Apprentice", "Explorer", "Keeper" };
        for (int i = 0; i < scenes.Length; i++)
        {
            yield return Trial(scenes[i], difficulties[i], false, "Baseline", 0f);
            yield return Trial(scenes[i], difficulties[i], true, "Baseline", 0f);
        }
        // Change exactly one parameter at the start of each trial; no bypasses or injected outcomes.
        yield return Trial("ShadowStage1", "Apprentice", true, "Starting energy", 60f);
        yield return Trial("ShadowStage1", "Apprentice", true, "Starting energy", 80f);
        yield return Trial("ShadowStage1", "Apprentice", true, "Drain", 8f);
        yield return Trial("ShadowStage1", "Apprentice", true, "Drain", 12f);
        yield return Trial("ShadowStage2", "Explorer", true, "Time limit", 20f);
        yield return Trial("ShadowStage2", "Explorer", true, "Time limit", 40f);
        yield return Trial("ShadowStage1", "Apprentice", true, "Angle tolerance", 5f);
        yield return Trial("ShadowStage1", "Apprentice", true, "Angle tolerance", 10f);
        yield return Trial("ShadowStage2", "Explorer", true, "Crystal reward", 10f);
        yield return Trial("ShadowStage2", "Explorer", true, "Crystal reward", 25f);
        Assert.That(results.Count, Is.EqualTo(18), "All planned trials must produce measurements.");
        var failures = results.FindAll(r => r.Parameter == "Baseline" && r.Bot == "Advanced" && r.Status != "Won");
        Assert.That(failures.ConvertAll(r => r.Scene + ": " + r.Status), Is.Empty,
            "Advanced bot did not complete every level within the trial budget. Investigate the report; do not claim a verified playthrough.");
    }

    private IEnumerator Trial(string scene, string difficulty, bool advanced, string parameter, float candidate)
    {
        Assert.That(Application.CanStreamedLevelBeLoaded(scene), Is.True, "Missing build scene: " + scene);
        Time.timeScale = 1f; BotGame.Static("MobileInputState", "Clear"); BotGame.SelectDifficulty(difficulty);
        yield return SceneManager.LoadSceneAsync(scene);
        yield return null;
        var view = new BotView();
        var runtime = BotGame.Find("ShadowCampaignRuntime");
        var level = BotGame.Find("LevelController");
        Assert.That(level != null, Is.True, "Missing LevelController in " + scene);
        var settings = BotGame.Property<object>(level, "Settings");
        Assert.That(settings is ScriptableObject asset && asset != null, Is.True,
            "Missing LevelSettings in " + scene + ". Assign the asset or check the level initialization.");
        // These are existing game configuration fields; never modify scene assets or the physics state.
        switch (parameter)
        {
            case "Starting energy": BotGame.Set(settings, "startingEnergy", candidate); BotGame.Set(view.Lamp, "energy", candidate); break;
            case "Drain": BotGame.Set(settings, "drainPerSecond", candidate); BotGame.Set(view.Lamp, "consumptionPerSecond", candidate); break;
            case "Time limit": BotGame.Set(settings, "timeLimitSeconds", candidate); break;
            case "Angle tolerance": BotGame.Set(view.Lamp, "allowedAngleError", candidate); break;
            case "Crystal reward":
                BotGame.Set(settings, "crystalEnergyReward", candidate);
                foreach (var crystal in BotGame.FindAll("CrystalPickup")) BotGame.Set(crystal, "energyReward", candidate);
                break;
        }
        var r = new BotResult
        {
            Scene = scene, Bot = advanced ? "Advanced" : "Simple", Parameter = parameter, Candidate = candidate,
            StartEnergy = view.Energy, MinEnergy = view.Energy, FinalEnergy = view.Energy,
            Drain = BotGame.Field<float>(view.Lamp, "consumptionPerSecond"),
            Limit = BotGame.Field<float>(settings, "timeLimitSeconds"), Tolerance = view.Tolerance,
            Reward = BotGame.Field<float>(settings, "crystalEnergyReward"), Required = view.Required, Crystals = view.Crystals
        };
        Action<float> crystalEvent = _ => r.Crystals++;
        Action goalEvent = () => r.Goals++;
        Action deathEvent = () => r.Deaths++;
        Action<float> energyEvent = energy => { r.MinEnergy = Mathf.Min(r.MinEnergy, energy); r.FinalEnergy = energy; };
        Action<bool> bridgeEvent = solid => { if (solid) r.BridgeActivations++; };
        var bridgeSignal = view.Lamp.GetType().GetEvent("BridgeConditionsChanged");
        BotGame.Listen("CrystalCollected", crystalEvent, true); BotGame.Listen("GoalReached", goalEvent, true);
        BotGame.Listen("PlayerDied", deathEvent, true); BotGame.Listen("LampEnergyChanged", energyEvent, true);
        bridgeSignal.AddEventHandler(view.Lamp, bridgeEvent);
        try
        {
            // Acknowledge the same intro dialog used by the Enter key and START button.
            if (runtime != null) BotGame.Call(runtime, "CloseIntro");
            var simple = new SimpleBot(); var smart = new AdvancedBot();
            float start = Time.realtimeSinceStartup;
            float budget = parameter == "Time limit" ? Mathf.Max(TrialSeconds, candidate + TimeLimitTrialBuffer) : TrialSeconds;
            while (Time.realtimeSinceStartup - start < budget && !BotGame.Property<bool>(BotGame.Session, "IsTransitioning"))
            {
                if (view.Player == null || view.Lamp == null) break;
                if (advanced) smart.Tick(view); else simple.Tick(view);
                r.Jumps = view.Input.Jumps;
                r.FinalEnergy = view.Energy;
                r.MinEnergy = Mathf.Min(r.MinEnergy, r.FinalEnergy);
                yield return null;
            }
            object session = BotGame.Session;
            bool ended = BotGame.Property<bool>(session, "IsTransitioning");
            bool won = ended && BotGame.Property<bool>(session, "completed");
            r.Status = won ? "Won" : ended ? "Lost" : "Budget exceeded";
            r.Seconds = ended ? BotGame.Property<float>(session, "elapsedSeconds") : Time.realtimeSinceStartup - start;
            if (ended) r.FinalEnergy = BotGame.Property<float>(session, "remainingEnergy");
            if (!won)
            {
                string location = view.Player != null ? view.Player.transform.position.ToString("F2") : "scene unloaded";
                Debug.Log("HW7 diagnostic: " + scene + " | " + r.Bot + " | position=" + location +
                    " | crystals=" + r.Crystals + "/" + r.Required + " | energy=" + r.FinalEnergy.ToString("F2", CultureInfo.InvariantCulture) +
                    " | " + (advanced ? smart.State : "fixed policy"));
            }
            results.Add(r); BotReport.Write(Root, results);
            Debug.Log("HW7 bot: " + r.Scene + " | " + r.Bot + " | " + r.Parameter + " | " + r.Status + " | " + r.Seconds.ToString("F2", CultureInfo.InvariantCulture) + "s");
            if (won) Assert.That(BotGame.Property<int>(session, "crystalsCollected"), Is.GreaterThanOrEqualTo(r.Required));
            Assert.That(r.Crystals, Is.EqualTo(BotGame.Property<int>(session, "crystalsCollected")), "Crystal event counter and session disagree.");
            Assert.That(r.FinalEnergy, Is.InRange(0f, 100f));
        }
        finally
        {
            view.Input.Clear();
            BotGame.Listen("CrystalCollected", crystalEvent, false); BotGame.Listen("GoalReached", goalEvent, false);
            BotGame.Listen("PlayerDied", deathEvent, false); BotGame.Listen("LampEnergyChanged", energyEvent, false);
            if (view.Lamp != null) bridgeSignal.RemoveEventHandler(view.Lamp, bridgeEvent);
        }
    }
}
