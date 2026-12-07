# Entropile Concept — Independent Review

Reviewed: `docs/Entropile_Concept.md` (v0.1 incl. Weaving, Waste Heat, reset/persist, Witness)
Date: 2026-12-07

## Verdict

**Strong hook, coherent tone, but the systems don't yet add up.** The fantasy ("steer a
decline, beautifully") is distinctive and the pillars are clear. However, two core systems
contradict each other as specified: the Temperature formula guarantees that every run
crosses every Fever Line, and the fraction-based cost model leaves the moment-to-moment loop
without a gate. Both need redesign before prototyping. Several numbers and cross-references
also disagree.

| Area | Rating | Note |
|---|---|---|
| Hook & fantasy | ●●●●● | Original, marketable, art-driven |
| Pillars & tone | ●●●●○ | Clear; "respect absence" now conflicts with Waste Heat |
| Core economy | ●●○○○ | No waiting/gating; objective function unclear |
| Waste Heat | ●○○○○ | As specified, punishment is unavoidable (see C1) |
| Weaving | ●●●○○ | Good idea; screen representation and effect target undefined |
| Meta / resets | ●●●○○ | Tuning vs. Inscribing is elegant; table has gaps |
| Witness | ●●●●○ | Excellent voice; first-session legibility is a risk |
| Scope / feasibility | ●●○○○ | MVP is large for 8–10 weeks |

---

## Critical issues (block prototyping)

### C1 — Every run crosses every Fever Line, including Scorch → a Scar every run

`h = W / (W + Order + structures)`: Waste Heat never decays, while Order and all
structures do. The denominator shrinks to W itself, so **h → 1 in every universe**.
A quick simulation of the cascade model (no heat feedback, no venting — the optimistic case):

| Player | Haze (0.25) | Fever (0.5) | Scorch (0.7) | Boil (0.85) |
|---|---|---|---|---|
| Well shaped (40/40/40 Forms) | min 14, epoch 107 | min 19, epoch 103 | min 23, epoch 100 | min 26, epoch 96 |
| Typical (23/14/7) | min 2.5 | min 5.5 | min 8.5 | min 12 |
| Idle-ish (8/4/2) | min 0.4 | min 1.2 | min 2.7 | min 5 |

Consequences:
- Even a near-perfect player hits Scorch in the **Stellar Age**, before Life exists — the
  concept's claim that good play reaches high lines only in the Long Dusk does not hold.
- Every universe has ≥ 1 Extinction → ≥ 1 Scar; a "clean universe" is impossible, so
  **Scars never heal and stack forever** (+3 % starting h each) → a meta death spiral.
- Built-in **positive feedback**: heat lowers capture `(1−h)^s` → more waste → more heat.

**Fix options** (pick one, then simulate):
1. Make Temperature a **rate**, not a stock: `h = waste flux / total flux` (smoothed). Then
   h reflects current efficiency and good shaping keeps it low all run.
2. Give W its own **radiation/cooling** constant (expansion cools), so W tracks recent waste.
3. Measure h against **total energy ever released** (`W / (Ω0 − Ω)`) = cumulative waste share.
- Additionally: Fever Lines inactive in The Last Light; Scars only from Extinctions *before*
  a given epoch; cap Scars (e.g. max 3) and add a non-monetized way to heal them.

### C2 — The economy has no gate; "time-to-afford" doesn't exist

Forms cost a **fraction** of the paying stock, so they are always affordable at any moment.
The only limit is the rising fraction. The existing balance sim shows the result: a greedy
player buys almost everything in the first minutes, then has nothing to buy for the rest of
the run. Idle games need a "wait → buy → feel" rhythm; here the waiting is missing, and the
UI's "time-to-afford" has no meaning.

**Fix options:** gate Forms by **epoch** (each epoch unlocks N Form slots); or pay Forms with a
*flow* (captured flux accumulated per tier, e.g. "Light", "Matter", "Biomass") so currency
builds up between purchases; or a fraction cost **plus** a cooldown that scales with count.
The flow-currency option fits the cascade best and restores a classic idle cadence.

### C3 — The player's objective is undefined, so "accelerate" may be counterproductive

Prestige reward depends on Echo = ∫ Life dt. Weaving and Order-paid Forms **shorten** the
run; shorter runs mean less time for Life to exist → possibly **less** Echo. Is the goal
maximum Echo per universe, or per real hour? Without a defined objective, Weaving's "×3
faster decay" can be a trap, and the offline time scale (sold as a comfort IAP) may hurt.
Also, Threads start at Stars, so they don't accelerate **Order**; the claim "epochs pass
faster" only holds if a Thread can start from primordial gas/nebulae.

**Fix:** define the objective explicitly (recommend: Constants per real hour, shown live) and
make Echo accrue from **structure throughput** (energy passed down the cascade), not only from
existence time, so accelerating a well-shaped cascade is genuinely rewarded.

---

## Major issues

- **M1 — Meta progression doesn't make runs faster.** Run length is set by physics (λ), not by
  player power, so the genre's post-prestige "speedrun burst" is missing. Section 6 promises a
  faster second universe, while the header says runs grow from 1–3 h to 1–2 days. Decide
  whether meta makes universes **richer** (more Echo in the same time) or **shorter**
  (Invariants raise λ), and align the pacing tables.
- **M2 — Punishing absence contradicts pillar 5 and the project's own design skill**
  ("never punish absence with unrecoverable loss"). Offline ×2 + Waste Heat + persistent Scars
  means idle-only players are scarred while away and can't react. Suggest: offline simulation
  can approach but not cross Scorch unless the player left Knots running; notify before Fever;
  return screen offers a "cool down" choice.
- **M3 — What is a "structure" on screen?** There are 10^100 stars; Weaving needs a small set of
  touchable nodes. Define aggregation (e.g. 12–30 clusters/systems visible, each representing a
  share of a tier), how nodes move, appear and die, and minimum touch sizes. This is the core
  interaction and currently unspecified.
- **M4 — Prestige reward has little dynamic range.** √(log Echo) compresses huge differences:
  10× better play adds ~1 to log Echo. Skilled shaping may barely change Constants. Simulate
  reward sensitivity to efficiency and pick a formula where a clearly better run yields
  ≥ 30–50 % more Constants.
- **M5 — Witness illegible at first impression.** Fragmentary text in a player's first session
  can read as a bug or noise. Make the first 2–3 lines fully legible, then fade into fragments
  ("the voice is losing you"), and let it return as memory grows. Also, legibility tied to a
  single Invariant (*Conservation of Memory*) gates the narrative behind one meta choice — give
  it other sources too (universes completed, Archives).
- **M6 — Monetization is thin and partly misaligned.** A melancholic ambient game with ads is a
  tone clash, and the cosmetic-only model may not fund a live-ops F2P. Selling a larger
  offline time scale interacts badly with heat (may be a trap purchase). Consider a
  **premium / "free to start, one-time unlock"** model for mobile + a Steam premium version.
- **M7 — Offline closed forms no longer apply.** Heat feedback, Fever events, Threads and Knots
  make the system non-linear and event-driven; Bateman solutions only cover the bare cascade.
  Plan for a step simulation with event detection and a CPU budget (multi-day offline).

## Inconsistencies to fix

| # | Where | Issue |
|---|---|---|
| I1 | 5.2 vs 5.5 vs 6 | Life unlocks at epoch ~95 (5.2), but Life is introduced in Age of Worlds 90–70 (5.5). With 120 epochs in 60–90 min (~0.6 min/epoch), epoch 110 ≈ min 6–7 and epoch 95 ≈ min 15 — not the "Planets ~3 min / Life 8–12 min" targets |
| I2 | 5.8 vs 5.10 | *Thermal Inertia*: "Fever Lines start higher" (5.8) vs "heals Scars" (5.10) |
| I3 | 5.11 | "Never resets" column only marks 3 rows; Invariants/Patterns persist in both columns but aren't marked — is there a layer 3? |
| I4 | 5.11 | Multiverse reset **clears Scars** → an escape hatch that undermines the cross-reset punishment; intended? |
| I5 | 5.7 vs 12 | Big Rip unlocks in Age of Minds, but the MVP has no Minds → no early prestige in MVP |
| I6 | 12 | MVP has 3 eras, but a full run spans 6; epochs ~70→0 (over half the run) have no new content in the MVP |
| I7 | 5.1 | "Flux is the only income" — but Forms are paid from stocks, not flux |
| I8 | 5.8 | Tuning sliders are "trade-offs, not buffs", yet they consume a budget; clarify that the budget limits *how far from neutral* you can push |
| I9 | 5.5 | "Witness speaks clearly when Minds exist" contradicts the legibility rules in 5.12 (memory-driven) |
| I10 | skill `idle-economy-math` | `balance_sim.py` has no Waste Heat, Weaving or Fever Lines, yet the concept defers threshold tuning to it |

## Strengths to protect

- Exponent-as-progress-bar ("10^87") is readable and dramatic; Epochs are a natural rhythm.
- Paying with the universe itself is thematically perfect — keep it, but add a gate (C2).
- Tuning (reset, refunded) vs. Inscribing (permanent, consumes budget) is an elegant, original
  meta decision.
- Heat Scars as cross-reset *memory of failure* plus the Observatory gives runs narrative
  weight — rare in the genre (once made avoidable, see C1).
- The Witness voice samples are excellent; the "it was your own past" reveal fits the theme.
- Ethical-monetization stance ("never sell stopping decay / scar healing") is a good brand.

## Recommended next steps (in order)

1. **Redefine Temperature** (C1) and **add a purchase gate** (C2); define the **objective
   function** (C3). Update the concept.
2. **Extend `balance_sim.py`** with Waste Heat, Fever Lines, a simple Weaving model and the
   new currency; verify: a well-shaped run stays below Scorch until the Long Dusk, an
   idle-only run reaches Fever but not Scorch, and Constants reward differs ≥ 30 % between them.
3. **Paper-prototype Weaving** on a phone-sized mock with 12–30 nodes (M3) before Unity work.
4. Fix inconsistencies I1–I10 and align pacing tables (M1).
5. **Cut MVP scope**: drop Knots, Big Rip, Observatory beyond 1 entry, and Invariants beyond 4;
   keep Order → Stars → Planets → Life, Weaving, Haze/Fever/Scorch, Witness.
6. Decide the business model (M6) before soft-launch planning.

**Prototype question to answer first:** *Is shaping a decline fun minute-to-minute when there
is no currency to wait for?* If the answer needs a flow currency (C2), introduce it now.
