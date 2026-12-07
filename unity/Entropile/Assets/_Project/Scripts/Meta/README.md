# Entropile.Meta

Plain C# (no UnityEngine). What lives between universes, and the game session around them.

| File | What |
|---|---|
| `JourneyConfig.cs` | the `journey` block of balance.json, plus the Q1/Q2 options (`tuning_steps`, `inscribe`) |
| `JourneyState.cs` | budget, Invariants, Scars, Dimension, offer, universes of this Cosmos |
| `JourneyRules.cs` | Big Bang setup (journey_setup), Heat Death booking, Scar healing, Cosmos weight, Clarity, inscribing |
| `AshfallCache.cs` | outcomes of unattended universes by setup: away catch-up and the M0 baseline |
| `GameSession.cs` | running universe + clock: present play, Big Bang, catch-up after an absence, save/load |
| `Save/` | the four save sections and their reset rules, JSON with migrations, atomic store with backup |
| `JourneySim.cs`, `AttendancePlan.cs` | bot journeys (simulate_journey) for pacing checks and Python parity |

The game never inscribes an Invariant on its own: `GameSession.Inscribe` is a player command.
