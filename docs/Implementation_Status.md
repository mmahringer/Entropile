# Entropile: implementation status

What is built from `docs/Implementation_Concept.md`, what was measured along the way, and what is
provisional. Updated with every implementation PR.

## Built and tested

| Area | Where | Tests (`dotnet test dotnet/Entropile.sln`) |
|---|---|---|
| Shared numbers | `balance/balance.json` | Python `--checks` 34/34; fixture freshness in CI |
| Universe simulation (Entropile.Core) | `unity/.../Scripts/Core` | 42 per-Epoch parity cases, **bit-identical** to `balance_sim.py`; bot pillars; ±20 % sweep; properties |
| Journey layer (Entropile.Meta) | `unity/.../Scripts/Meta` | 6 journey cases (Invariants, tuning, Scars, Brief Universes, offer, Cosmos weight, Clarity) **bit-identical** to `simulate_journey` |
| Snapshot / restore of a running universe | `UniverseSim.Snapshot`, `Restore` | continues bit for bit after a JSON round trip |
| Saves | `Meta/Save` | four sections with their reset rules (Heat Death, Afterlight), migration chain, v1 fixture, atomic write with backup, corrupt-file fallback, exact round trip |
| Away catch-up | `GameSession.CatchUp` | Ashfall cache gives the same result as simulating every universe; two absences across a save = one long absence; a clock that went backwards grants nothing; absence never inscribes |
| Services | `unity/.../Scripts/Services` | presence state machine, analytics event set with consent gate, entitlements + never-sold guard, offer rule, notification planner (cap, quiet hours, never an unshaped end), remote-config overlay (named levers only, applied at the Big Bang), number formatting |
| The Witness | `Services/Witness`, `Definitions/witness.json` | voice rules on every line, first three lines legible, cooldown, no lines in menus, deterministic fading by Clarity, epitaph generator with repetition tracking |

Performance on the CI machine: a late unattended universe takes ~10 ms; a two-day absence late in
the journey takes 26 ms (whole tuning steps) to 103 ms (tenths).

## Q1 and Q2: tuning and inscribing while away (measured)

Both proposals of implementation concept section 13 are now switches in `balance.json`
(`journey.tuning_steps`, `journey.inscribe`) and on the command line
(`--tuning-steps whole|tenths`, `--inscribe auto|next_checkin|present_big_bang`). 5-seed journey
runs, 15 checks each:

| Setting | Checks | Casual unlock offer | Casual finale | Steady finale | Engaged finale |
|---|---|---|---|---|---|
| v0.8 (tenths, inscribe while away) | 15/15 | day 3.5 | day 95.7 | day 77.0 | day 66.2 |
| Q2 only (tenths, inscribe at a check-in) | 13/15 | day 8.0 (6.5–8.5) | day 98.8 | day 77.9 | day 64.5 |
| Q1 + Q2 (whole steps, inscribe at a check-in) | 13/15 | day 8.0 (6.5–8.5) | day 99.1 | day 78.2 | day 64.9 |
| Inscribe only at a watched Heat Death (1 seed) | 11/15 | day 8.0 | day 103.1 | day 78.8 | day 67.5 |

Failing checks with Q2: **O5** (casual unlock offer median day 8 instead of 1–5) and **S1** (on some
seed one gap between late Invariants exceeds 16 days).

Findings:
- **Q1 is not needed for speed.** With tenths the cache hits less often, but a two-day absence still
  takes ~0.1 s. Whole steps change pacing by less than a day. Recommendation: keep tenths.
- **Q2 is what costs pacing**, mainly for casual players: when the game no longer inscribes on its
  own, a casual player's next Invariant waits for a check-in, and the unlock offer moves from day 3.5
  to day 8. This needs a decision (asked in the project thread). The game code never inscribes on
  its own either way; `journey.inscribe` only changes the simulation.

`balance.json` keeps the v0.8 values (`tenths`, `auto`) until that decision, so all checks stay green.

## Provisional rules (design gap Q3, flagged for Martin)

The comet, Supernovae, Vent Threads and Black Holes had no rules. Proposed rules, **off by default**
(`universe.beats = false`), implemented in Python first and mirrored in C# (4 parity cases,
bit-identical):

| Beat | Unlock | Provisional rule | Numbers |
|---|---|---|---|
| Supernovae | Epoch 92 | A Form (`SN`) that seeds Planets ignoring difficulty, like Red Dwarfs do for Stars, but burns out 8× faster | cost 30, `sn_aging_mult` 8 |
| Vent Threads | Epoch 68 | A 1-Tension Thread that links no tiers and carries heat away while it frays | `vent_cool` 0.10 per strength |
| The comet | Epoch 55 | Once per universe: +2 Epochs of Order to shape (a late second wind) | `comet_epochs` 2 |
| Black Holes | Epoch 25 | A Form (`BH`) that absorbs heat and returns Hawking flux as Light | cost 150, `bh_k` 0.25, `hawking` 0.25 |

With `--beats`: 33/34 checks. The one failure is a sweep edge: with Dusk heat ×0.8, a player who stops
caring at minute 20 no longer goes extinct (the comet and Black Holes soften the Dusk). Turning the
beats on would need that margin back, for example a slightly hotter Dusk.

## Not built yet

- Unity platform adapters (lifecycle, save path, notifications, IAP fake door, analytics sink)
- Sky renderer and Weaving gestures; UI views from the mockups (UI Toolkit)
- Audio and haptics; cinematics; share images
- Side slot (Brief Universes and Trials as a second sim), Braid, Letting Go, Afterlight content
- Real epitaph fragments (150+) and Witness lines (~30): the starter set is marked `source: starter`

Unity code is written without a Unity install and is compile-checked against stubs only.
