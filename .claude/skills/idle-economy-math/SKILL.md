---
name: idle-economy-math
description: Math and balancing for incremental/idle game economies — exponential cost curves, bulk-buy formulas, production and multiplier stacking, prestige reward formulas, offline progress closed forms, exponential decay/half-life systems, big-number representation, and a Python balance simulator. Use when tuning numbers, writing cost/production formulas, computing offline gains, choosing number types, or simulating pacing (e.g. time to first prestige).
---

# Idle Economy Math

## 1. Cost curves

Standard geometric cost for the n-th unit (0-based owned count `n`):

```
cost(n) = base * r^n            r typically 1.07 – 1.15
```

Bulk buying `k` units starting at `n` owned (geometric series):

```
cost(n, k) = base * r^n * (r^k - 1) / (r - 1)
```

Max affordable with currency `C`:

```
k_max = floor( log( C*(r-1) / (base*r^n) + 1 ) / log(r) )
```

Guidelines:
- `r ≈ 1.07` for cheap, many-unit generators; `1.12–1.15` for upgrades you buy rarely.
- Tier `i` base cost ~ `base_0 * 10^(1.5..2.5 * i)`; tier `i` production ~ `prod_0 * 10^(1..1.5 * i)`.
  Higher tiers are less cost-efficient per unit but unlock milestones and multipliers.
- Polynomial costs (`base * n^p`) give gentler walls; use for prestige-currency shops.

## 2. Production and multipliers

```
production_i = units_i * baseProd_i * Π(multipliers affecting i)
```

- **Additive within a category, multiplicative across categories.** E.g. all "+X % star
  output" upgrades add together, then multiply with prestige bonus and milestone bonus.
  This keeps growth controllable.
- Milestone multipliers: x2 (or x3) at owned = 25, 50, 100, 200, 300 … Doubling every
  milestone at linear spacing gives exponential production growth that roughly races
  exponential costs — tune the spacing to set the wall.
- Track **time-to-afford** `t = max(0, cost - stock) / rate` for UI and AI-balancing.

## 3. Prestige rewards

Typical forms (P = prestige currency gained, X = run-progress metric):

```
P = floor( (X / X0) ^ a )          a in 0.3 – 0.6   (sqrt is the classic)
P = floor( log10(X / X0) * c )     very flat, for late layers
```

Optimal reset heuristic the player discovers: reset when `dP/dt` (marginal gain per hour)
falls below `P_total_this_run / run_time` (average rate). Show both in the UI.

Prestige bonus is usually `1 + k * P_total` (linear) or `(1 + P_total)^b` — linear keeps
early resets meaningful; power gives late-game acceleration.

## 4. Exponential decay systems (Entropile core)

Stock `S` with decay constant `λ` (half-life `T½ = ln2 / λ`):

```
S(t)        = S0 * e^(-λ t)
flux(t)     = λ * S(t)                     (amount decaying per second)
decayed(t)  = S0 * (1 - e^(-λ t))          (total released over t)
time to go from S0 to S1:  t = ln(S0/S1) / λ
```

Because `S` falls by orders of magnitude, store and display it in **log space**:
`log10 S` decreases linearly at rate `λ / ln10` per second. "Epochs" = integer steps of
`log10 S` are a natural progress bar.

Cascade (flux from tier A feeds stock B, which itself decays with λB):

```
dB/dt = η * λA * A - λB * B           η = capture efficiency (0..1)
B(t) = η λA A0 / (λB - λA) * (e^(-λA t) - e^(-λB t)) + B0 e^(-λB t)     (λA ≠ λB)
```

This is the Bateman equation (radioactive decay chains) — use it for **exact offline
progress** on linear chains. Non-linear couplings (efficiency depending on stocks) → fall
back to step simulation with adaptive step size (see §6).

Accumulators of "what existed" (e.g. Entropile's Echo = ∫ Life dt) for an exponentially
decaying stock: `∫0^t S0 e^(-λτ) dτ = S0 (1 - e^(-λt)) / λ`.

## 5. Big numbers

| Range needed | Type | Notes |
|---|---|---|
| < 1e15 exact | `long` / `decimal` | Rarely enough for idle |
| < 1e308 | `double` | Fine for most single-layer games; watch precision when adding tiny to huge |
| Beyond | `BigDouble` (mantissa double + exponent long) | Port of break_infinity.js; or store `log10` as double |

- In decay games, **storing `log10(value)` as a double** is often simplest: multiplication
  becomes addition, display is trivial, and range is effectively unlimited.
- Never compare large doubles for equality; use relative epsilon.
- Serialize as mantissa + exponent (or log) strings, not raw doubles in locale-dependent text.

## 6. Simulation for pacing

Use `scripts/balance_sim.py` (in this skill folder) to simulate a run and print milestones:

```bash
python3 .claude/skills/idle-economy-math/scripts/balance_sim.py            # all play profiles
python3 .claude/skills/idle-economy-math/scripts/balance_sim.py --checks   # 34 design targets + ±20 % sweep of 10 parameters, PASS/FAIL (~1 min)
python3 .claude/skills/idle-economy-math/scripts/balance_sim.py --journey  # 16 weeks x 3 profiles x 5 seeds + Cosmos II, 15 targets (~25 min; --seeds 1: ~7 min)
```

All numbers live in `balance/balance.json` at the repo root, shared with the game's C# core
(`Entropile.Core`); edit them there. After a change, regenerate the C# parity traces with
`python3 tools/parity/generate.py` (see `balance/README.md`). `simulate(..., trace={})` returns
per-Epoch rows and events.

It models Entropile's concept v0.8: a flow cascade (Order → Stars → Planets → Life → Minds →
Archives) whose tiers live on Epoch timescales, Forms that age, rising difficulty, Light earned per
universe-second, Constants ∝ Meaning^1.5 × size, Temperature with a graded Fever penalty, Dusk /
acceleration / skip / Knot heat and a fuse that idling cannot dodge, Heat Scars, Tension-limited
Weaving with Resonance chains, Self-Organization and automation Invariants (Self-Weaving at half
strength unless the universe is attuned; basic automation seeds every tier to 8 Forms, Directed
automation cools only while away; Attunement is a level that copies the player's own chain),
Flares, Time Flow, α/G tuning on a non-saturating budget, the late Invariants (Dimensions, Arrow of
Time, Conservation of Memory), Afterlight Cosmos II *Ember*, offline ×2 with idle screens counting as away.
Profiles: `active`, `checkin`, `idle`, `sloppy`, `noweave`, `naive`, `stop20`, `knotter`,
`reckless`, `dodger`, `shortcut`; `LATE` is a week-8+ setup for the presence checks.
`--journey` plays three daily check-in schedules for 16 weeks from install (15 % missed check-ins,
one missed day a week) with Invariant purchases, auto Big Bangs, Brief Universes (Cosmos weight 0),
a continuous Cosmos weight against a cached unattended baseline, the Cosmos/Clarity track and an
attended-hours ledger. `checks()` reruns the core pillars at ×0.8 / ×1.2 of each `SWEEP_PARAMS` entry.
**Run `--checks` before and after every balance change**; add a check when you add a target.

Lessons from tuning it (keep in mind for decay economies):
- **Measure in shares of current flux, not absolute amounts.** With exponential decay ~90 % of
  all energy is released in the first Epoch; absolute scores make the rest of the run irrelevant.
- **Downstream tiers must not outlive the source.** If they decay slower than Order, the cascade
  coasts on old stock and late decisions stop mattering. Flow model + aging Forms keeps them relevant.
- **Fraction-of-stock prices alone never gate.** Use a flow currency for the "wait → buy" rhythm.
- **Earn currency per simulated (universe) second** so speed-ups cost shaping capacity.
- **Heat → less capture → more heat is a cliff.** Keep penalties linear and capped, start them at
  Fever, and sweep every parameter ±20 % to confirm results move smoothly.
- **Offline time scale > 1 makes absence beat presence per hour** unless present players may run
  at the same speed (Time Flow) and quality is paid super-linearly (Meaning^1.5). Compare play
  styles on the yardstick the player optimizes (Constants/h), not only on Meaning.
- **A flag bonus for presence becomes a login counter.** Reward the effect of an act instead.
- **Keep margins and check every profile.** A threshold just under the result, or a calibrated
  constant that makes its own check pass, tests nothing.
- **Simulate the long run with real schedules.** The journey mode exposed what single-universe
  runs cannot: auto-started universes without early automation, trap Invariants (Deep Time),
  a trap tuning slider (Λ) and that attention barely moved the economy.
- Use a small random search over parameters scored by the check list (see git history of this
  skill) rather than hand-tuning one knob at a time.

Balancing workflow:
1. Fix target timings (see `idle-game-design` §2).
2. Simulate a greedy player and a "checks in every 2 h" idle player.
3. Adjust `r`, base costs and decay constants until both hit the targets within ±20 %.
4. Re-run for prestige 2–5 with expected prestige bonuses applied.
