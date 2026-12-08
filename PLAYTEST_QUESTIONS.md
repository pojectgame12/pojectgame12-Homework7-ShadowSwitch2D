# Homework 7 — Playtest questions (Shadow Switch 2D)

We compare two bot strategies on Tutorial, Easy, Medium and Hard. Then we change one setting at a time while keeping the scene and bot fixed. The goal is to get preliminary balancing feedback before asking human playtesters.

| Question | Scene / bot | Candidate values | Measurements |
|---|---|---|---|
| Q1. How much starting lamp energy should Easy provide so a player can reach the exit without exhausting the light? | Easy / Advanced | 60, 80 energy units | Completion, minimum and final energy |
| Q2. What lamp drain rate gives the player enough time to cross the bridge? | Easy / Advanced | 8, 12 energy units/s | Completion, minimum energy, bridge activation count |
| Q3. Is a 20-second time limit sufficient for Medium, or should it be 40 seconds? | Medium / Advanced | 20, 40 seconds | Completion, elapsed time, spare time |
| Q4. How precise should aiming be to activate the bridge reliably? | Easy / Advanced | 5°, 10° | Completion, bridge activations, elapsed time |
| Q5. How much energy should each crystal restore in Medium? | Medium / Advanced | 10, 25 energy units | Completion, collected crystals, remaining energy |

The simple bot walks, toggles the light, rotates in one direction and jumps periodically. The advanced bot uses the positions of the lamp, obelisk, bridge, moving hazard, ledges and crystals to plan input. Both act through the same mobile controls as players; neither teleports or forces game events.

Run [CampaignAndParameterSweep](Assets/Tests/PlayMode/BotPlayModeTests.cs) using Unity Test Runner, PlayMode. It records 8 baseline trials and 10 candidate trials. [Bot feedback](BOT_FEEDBACK.md) is generated from the actual trial results. One trial per candidate is preliminary evidence only; repeated and human playtests are needed before final balancing.
