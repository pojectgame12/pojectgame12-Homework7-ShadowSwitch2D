# Homework 7 — Bot feedback (2D)

Actual PlayMode results: 18/18 trials recorded. All planned trials recorded.

[Test source](Assets/Tests/PlayMode/BotPlayModeTests.cs) · [Simple bot](Assets/Tests/PlayMode/SimpleBot.cs) · [Advanced bot](Assets/Tests/PlayMode/AdvancedBot.cs) · [Raw measurements](BOT_MEASUREMENTS.csv) · [Questions](PLAYTEST_QUESTIONS.md)

| Scene | Bot | Parameter | Candidate | Outcome | Seconds | Crystals | Min / final energy | Bridge activations |
|---|---|---|---:|---|---:|---|---|---:|
| ShadowTutorial | Simple | Baseline | 0 | Won | 7.14 | 1/1 | 96.92 / 96.92 | 1 |
| ShadowTutorial | Advanced | Baseline | 0 | Won | 7.34 | 1/1 | 97.09 / 97.09 | 1 |
| ShadowStage1 | Simple | Baseline | 0 | Won | 3.21 | 1/1 | 58.78 / 74.27 | 1 |
| ShadowStage1 | Advanced | Baseline | 0 | Won | 3.75 | 2/1 | 80 / 95.67 | 1 |
| ShadowStage2 | Simple | Baseline | 0 | Budget exceeded | 25 | 1/2 | 0 / 0 | 1 |
| ShadowStage2 | Advanced | Baseline | 0 | Won | 3.93 | 2/2 | 57.55 / 77.98 | 1 |
| ShadowStage3 | Simple | Baseline | 0 | Lost | 1.71 | 0/2 | 17.56 / 17.56 | 1 |
| ShadowStage3 | Advanced | Baseline | 0 | Won | 6.65 | 2/2 | 23.66 / 43.53 | 1 |
| ShadowStage1 | Advanced | Starting energy | 60 | Won | 3.75 | 2/1 | 60 / 88.29 | 1 |
| ShadowStage1 | Advanced | Starting energy | 80 | Won | 3.75 | 2/1 | 80 / 95.67 | 1 |
| ShadowStage1 | Advanced | Drain | 8 | Won | 3.75 | 2/1 | 80 / 95.66 | 1 |
| ShadowStage1 | Advanced | Drain | 12 | Won | 3.81 | 2/1 | 80 / 93.26 | 1 |
| ShadowStage2 | Advanced | Time limit | 20 | Won | 3.99 | 2/2 | 56.87 / 77.29 | 1 |
| ShadowStage2 | Advanced | Time limit | 40 | Won | 3.93 | 2/2 | 57.56 / 78 | 1 |
| ShadowStage1 | Advanced | Angle tolerance | 5 | Won | 3.81 | 2/1 | 80 / 95.5 | 1 |
| ShadowStage1 | Advanced | Angle tolerance | 10 | Won | 3.75 | 2/1 | 80 / 95.67 | 1 |
| ShadowStage2 | Advanced | Crystal reward | 10 | Won | 3.97 | 2/2 | 42.09 / 47.52 | 1 |
| ShadowStage2 | Advanced | Crystal reward | 25 | Won | 3.83 | 2/2 | 59.26 / 79.17 | 1 |

## Preliminary answers

One trial per candidate, using the same bot and scene for each pair. Results are exploratory, not a statistically established optimum. A budget exceedance means the bot did not finish in the allotted test time; it is not necessarily a game defect.

### Starting energy

- 60: Won; 3.75 s; 2/1 crystals; 88.29 energy left.
- 80: Won; 3.75 s; 2/1 crystals; 95.67 energy left.

Preliminary candidate: **80** (among successful trials, prefer remaining energy; for time limit prefer the shortest with at least 25% margin; for angle prefer faster completion). Confirm with repeated runs and humans before changing defaults.

### Drain

- 8: Won; 3.75 s; 2/1 crystals; 95.66 energy left.
- 12: Won; 3.81 s; 2/1 crystals; 93.26 energy left.

Preliminary candidate: **8** (among successful trials, prefer remaining energy; for time limit prefer the shortest with at least 25% margin; for angle prefer faster completion). Confirm with repeated runs and humans before changing defaults.

### Time limit

- 20: Won; 3.99 s; 2/2 crystals; 77.29 energy left.
- 40: Won; 3.93 s; 2/2 crystals; 78 energy left.

Preliminary candidate: **20** (among successful trials, prefer remaining energy; for time limit prefer the shortest with at least 25% margin; for angle prefer faster completion). Confirm with repeated runs and humans before changing defaults.

### Angle tolerance

- 5: Won; 3.81 s; 2/1 crystals; 95.5 energy left.
- 10: Won; 3.75 s; 2/1 crystals; 95.67 energy left.

Preliminary candidate: **10** (among successful trials, prefer remaining energy; for time limit prefer the shortest with at least 25% margin; for angle prefer faster completion). Confirm with repeated runs and humans before changing defaults.

### Crystal reward

- 10: Won; 3.97 s; 2/2 crystals; 47.52 energy left.
- 25: Won; 3.83 s; 2/2 crystals; 79.17 energy left.

Preliminary candidate: **25** (among successful trials, prefer remaining energy; for time limit prefer the shortest with at least 25% margin; for angle prefer faster completion). Confirm with repeated runs and humans before changing defaults.

## Limitations
Bot control uses normal mobile input, not teleportation. Trial budgets, frame timing, hazards and active Live Ops can influence measurements. The CSV records actual parameters. These tests do not replace manual browser playthroughs.

