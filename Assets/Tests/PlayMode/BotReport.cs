using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

internal sealed class BotResult
{
    internal string Scene, Bot, Parameter, Status;
    internal float Candidate, StartEnergy, Drain, Limit, Tolerance, Reward, MinEnergy, FinalEnergy, Seconds;
    internal int Crystals, Required, Goals, Deaths, BridgeActivations, Jumps;
}

internal static class BotReport
{
    private static string F(float n) => n.ToString("0.##", CultureInfo.InvariantCulture);
    internal static void Write(string root, List<BotResult> rows)
    {
        var csv = new StringBuilder("scene,bot,parameter,candidate,status,seconds,starting_energy,drain,time_limit,tolerance,reward,min_energy,final_energy,crystals,required,goal_events,death_events,bridge_activations,jump_requests\n");
        foreach (var r in rows)
            csv.AppendLine(string.Join(",", r.Scene, r.Bot, r.Parameter, F(r.Candidate), r.Status, F(r.Seconds), F(r.StartEnergy), F(r.Drain), F(r.Limit), F(r.Tolerance), F(r.Reward), F(r.MinEnergy), F(r.FinalEnergy), r.Crystals.ToString(), r.Required.ToString(), r.Goals.ToString(), r.Deaths.ToString(), r.BridgeActivations.ToString(), r.Jumps.ToString()));
        File.WriteAllText(Path.Combine(root, "BOT_MEASUREMENTS.csv"), csv.ToString());
        var md = new StringBuilder("# Homework 7 — Bot feedback (2D)\n\n");
        md.AppendLine("Actual PlayMode results: " + rows.Count + "/18 trials recorded. " + (rows.Count == 18 ? "All planned trials recorded." : "Incomplete run — do not treat as final evidence."));
        md.AppendLine("\n[Test source](Assets/Tests/PlayMode/BotPlayModeTests.cs) · [Simple bot](Assets/Tests/PlayMode/SimpleBot.cs) · [Advanced bot](Assets/Tests/PlayMode/AdvancedBot.cs) · [Raw measurements](BOT_MEASUREMENTS.csv) · [Questions](PLAYTEST_QUESTIONS.md)\n");
        md.AppendLine("| Scene | Bot | Parameter | Candidate | Outcome | Seconds | Crystals | Min / final energy | Bridge activations |\n|---|---|---|---:|---|---:|---|---|---:|");
        foreach (var r in rows)
            md.AppendLine($"| {r.Scene} | {r.Bot} | {r.Parameter} | {F(r.Candidate)} | {r.Status} | {F(r.Seconds)} | {r.Crystals}/{r.Required} | {F(r.MinEnergy)} / {F(r.FinalEnergy)} | {r.BridgeActivations} |");
        md.AppendLine("\n## Preliminary answers\n\nOne trial per candidate, using the same bot and scene for each pair. Results are exploratory, not a statistically established optimum. A budget exceedance means the bot did not finish in the allotted test time; it is not necessarily a game defect.\n");
        foreach (string q in new[] { "Starting energy", "Drain", "Time limit", "Angle tolerance", "Crystal reward" })
        {
            var pair = rows.Where(r => r.Parameter == q).ToList();
            md.AppendLine("### " + q + "\n");
            if (pair.Count != 2) { md.AppendLine("Pending: both candidate trials are needed.\n"); continue; }
            foreach (var r in pair) md.AppendLine($"- {F(r.Candidate)}: {r.Status}; {F(r.Seconds)} s; {r.Crystals}/{r.Required} crystals; {F(r.FinalEnergy)} energy left.");
            var wins = pair.Where(r => r.Status == "Won").ToList();
            if (wins.Count == 0) md.AppendLine("\nNo supported parameter recommendation: neither candidate completed the level. Diagnose the bot/level and repeat.\n");
            else
            {
                BotResult chosen;
                if (q == "Time limit") chosen = wins.Where(r => r.Seconds <= r.Limit * .75f).OrderBy(r => r.Candidate).FirstOrDefault() ?? wins.OrderByDescending(r => r.Limit - r.Seconds).First();
                else if (q == "Angle tolerance") chosen = wins.OrderBy(r => r.Seconds).ThenBy(r => r.Candidate).First();
                else chosen = wins.OrderByDescending(r => r.FinalEnergy).ThenBy(r => r.Seconds).First();
                md.AppendLine("\nPreliminary candidate: **" + F(chosen.Candidate) + "** (among successful trials, prefer remaining energy; for time limit prefer the shortest with at least 25% margin; for angle prefer faster completion). Confirm with repeated runs and humans before changing defaults.\n");
            }
        }
        md.AppendLine("## Limitations\nBot control uses normal mobile input, not teleportation. Trial budgets, frame timing, hazards and active Live Ops can influence measurements. The CSV records actual parameters. These tests do not replace manual browser playthroughs.\n");
        File.WriteAllText(Path.Combine(root, "BOT_FEEDBACK.md"), md.ToString());
    }
}
