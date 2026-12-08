# Entropile

*An incremental where the numbers go down.*

You start with a vast, perfect universe and everything decays. Idle time accelerates the
decay. Your upgrades don't slow it — they shape it: dying stars become planets, planets
become life. Prestige is the heat death, followed by a new Big Bang with different physical
constants.

**▶ Play in browser: [mmahringer.github.io/Entropile](https://mmahringer.github.io/Entropile/)**

- Concept: [docs/Entropile_Concept.md](docs/Entropile_Concept.md)
- Implementation concept (tech stack, architecture, roadmap): [docs/Implementation_Concept.md](docs/Implementation_Concept.md)
- Implementation status (what is built, measured, provisional): [docs/Implementation_Status.md](docs/Implementation_Status.md)
- Claude Code skills for Unity idle game development: [.claude/skills](.claude/skills)

## Building and testing

| What | Where | Command |
|---|---|---|
| Game numbers (shared by Python and C#) | [balance/balance.json](balance/README.md) | — |
| Design simulator and checks | `.claude/skills/idle-economy-math/scripts/balance_sim.py` | `python3 … --checks` (~1 min), `--journey` (~25 min) |
| C# game core (universe simulation, bot players) | `unity/Entropile/Assets/_Project/Scripts/Core`, built by `dotnet/Entropile.Core` | `dotnet test dotnet/Entropile.sln` |
| Python → C# parity traces | `tools/parity/` (cases, fixtures, generator) | `python3 tools/parity/generate.py` |
| Unity project (6.3 LTS) | [unity/Entropile](unity/Entropile/README.md) | open with Unity Hub |

Requirements: Python ≥ 3.12 (3.13 in CI), .NET 8 SDK. CI (`.github/workflows/core.yml`) runs the
design checks, regenerates the Python traces and requires the C# core to reproduce them.
