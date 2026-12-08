# balance.json

The one file of game numbers. Read by the Python design simulator
(`.claude/skills/idle-economy-math/scripts/balance_sim.py`) and by the game's C# core
(`Entropile.Core`, via `BalanceConfig.FromJson`). Version 0.8.0 = concept v0.8.

## How to change a number

1. Edit `balance/balance.json`.
2. `python3 .claude/skills/idle-economy-math/scripts/balance_sim.py --checks` must stay green
   (and `--journey` for pacing changes; nightly in CI).
3. Regenerate the parity traces: `python3 tools/parity/generate.py`.
4. Copy the file into Unity: `cp balance/balance.json unity/Entropile/Assets/_Project/Resources/Definitions/`
   (or Unity menu *Entropile > Sync balance.json from repo*).
5. `dotnet test dotnet/Entropile.sln` must stay green. A rule change (not just a number) is made in
   `balance_sim.py` first and then mirrored in `UniverseSim.cs`. A C#-only balance change is not allowed.

Bump `version` when numbers change; parity fixtures carry the version they were made with.

## Sections

| Section | What | Python name |
|---|---|---|
| `universe` | One universe: decay, capture, Forms, Light, heat, Weaving, Knots, Flares, tuning, late Invariants | `C` |
| `policies` | Scripted players for checks and bot runs (`schedule`, `act_every` s, `weave`, `knots`, `dodge`, `stop_buying_min`, `stir`, `drift`, `law`) | `POLICIES` |
| `presets` | Named universe setups; `LATE` = all journey Invariants, week 8+ | `LATE` |
| `journey` | Invariants and costs, check-in schedules, Cosmos/Clarity constants, Afterlight | `JOURNEY_INVARIANTS`, `SCHEDULES`, `COSMOS_C`, ... |

## Notes on `universe` keys

| Key | Meaning |
|---|---|
| `lamO` | Order decay per universe-second (~33 s per Epoch, ~66 min unshaped) |
| `unlock` | Epoch at which each tier/beat unlocks. **`supernovae`, `vents`, `comet`, `blackholes` are beats only: no mechanics yet** (implementation concept Q3) |
| `k`, `cap`, `scar_cap` | Capture rate per tier; capture ceiling; ceiling lost per Scar on Life and above |
| `dilution` | Capture cap × Λ^-dilution: fast universes form less structure |
| `slope` | Difficulty D = 1 + (120 − Epoch) × slope |
| `aging`, `fever_aging_mult` | Forms lost per Epoch (fraction); ×2 in Fever |
| `cost0`, `cost_r` | Base Form costs (incl. radiators `R`, Red Dwarfs `RD`); geometric growth per Form |
| `light_base`, `light_w`, `light_per_form` | Light per universe-second |
| `start_forms`, `unlock_forms` | Forms at the Big Bang; free Forms when a tier unlocks |
| `lines` | Haze / Fever / Scorch heat lines |
| `heat_penalty`, `tau_h` | Capture penalty above Fever; heat smoothing time (s) |
| `radiator_k`, `scorch_fuse` | Cooling per radiator; fuse length (s), lit only while present |
| `tension_cap`, `tension_regen_s` | Tension cap; seconds per Tension |
| `thread_bonus`, `thread_half_life`, `thread_accel` | Capture per Thread, fraying half-life, decay acceleration of Nebula Threads |
| `accel_heat`, `resonance`, `self_weave_strength` | Heat of Nebula Threads; +35 % per tier beyond 2; unattended Self-Weaving strength |
| `dusk_heat`, `dusk_ramp`, `rd_cool` | Long Dusk heat, ramp (Epochs), share absorbed per Red Dwarf |
| `offline_scale`, `autobuy_interval` | Away time speed; Self-Organization interval (÷ √offline away) |
| `constants_c0`, `constants_exp` | Constants = c0 × Meaning^exp × size |
| `auto_cool_basic`, `directed_cool_present` | Whether basic automation cools; Directed cools only while away (O2) |
| `alpha_scar`, `alpha_knot_heat` | Each Scar cuts alpha's Life gain; alpha adds Knot heat (O1) |
| `auto_seed` | Basic Self-Organization fills every tier to this many Forms first (Q5) |
| `idle_after` | Seconds without action before the player counts as away |
| `knot_*` | Knots: Tension cost, capture burst, heat, half-life, safe / cut heat for bots |
| `skip_leak` | Heat per tier-skipping Thread |
| `anomaly_lam`, `anomaly_reward` | Brief Universe: Λ ×1.5, Constants ×1.4 |
| `attune_first`, `attune_step` | Attunement after the first hand act, and per further act |
| `flare_every`, `flare_len`, `flare_strength` | Flares: present-only windows, Thread strength inside |
| `stir_light`, `stir_cooldown` | **PROVISIONAL tap boost** (Martin, 2026-12-08; bends "no tapping for progress"): a tap on a node gives `stir_light × light_w[tier] × (1 + light_per_form × Forms)` Light, then the tier rests `stir_cooldown` universe seconds. Policy `tapper` stirs every rested tier; check: feel, not power (< +5 % Meaning; measured +0.2 %, ~10–20 % more Forms in the first 10 min) |
| `drift_every`, `drift_life`, `drift_bonus`, `drift_hold` | **PROVISIONAL drifting light** (`docs/UX_Gameplay_Improvements.md`, step 2): from the first Thread on, only while the player is present, a light crosses the Sky every `drift_every` s and fades after `drift_life` s. Dragged into a node, its tier glows: `+drift_bonus` capture, above the cap like a Knot but without heat, for `drift_hold` s. Policy `drifter` guides each into the weakest tier; check: +2…+8 % Meaning and less than Weaving (measured +3.4 %) |
| `crossroads`, `crossroads_window` | **PROVISIONAL era crossroads** (`docs/UX_Gameplay_Improvements.md`, step 3): at each listed Epoch (116 the first stars, 104 the first life, 40 the dusk) the player may take one of two laws for the rest of the universe within `crossroads_window` Epochs; unchosen, no law. An effect multiplies capture `k` per tier, `thread` bonus, `light`, `aging`, `dusk` heat, adds capture above the cap per tier (`bonus`) or adds `heat`. Policies `law_a` / `law_b` always take the first / second side; check: both within −4…+8 % Meaning, gap < 6 points (measured +3.5 % / +3.5 %) |
| `alpha_k`, `alpha_heat`, `grav_k`, `grav_aging` | Tuning sliders |
| `arrow_window` | Arrow of Time reversal window (Epochs) |
| `ember_*` | Cosmos II "Ember": heat feeds Light (bell curve) |
