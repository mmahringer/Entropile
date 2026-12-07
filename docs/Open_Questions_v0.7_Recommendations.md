# Entropile v0.7 — Recommended answers to the open questions

> **Status:** applied in concept v0.8 *as changed by* `docs/Independent_Review_Open_Questions.md`
> (Brief Universes open after the first Heat Death, not with *Knotwork*; unlock-offer floor; Directed
> cools only while away; α/G fix; Clarity-based presence checks; multi-seed journey). Numbers below
> are the v0.7-default probes; the concept carries the v0.8 results.

Input: concept v0.7 §16 (seven open topics). Every recommendation that can be simulated was
simulated with `balance_sim.py`. The probe hooks are in the simulator and off by default:
`C["auto_seed"]`, `C["auto_cool_basic"]`, `BRIEF_UNLOCK`, `INSTALL_MIN`.
Probes: `.claude/skills/idle-economy-math/scripts/probes/oq_*.py` (they write pickles to a scratch
directory; the numbers below come from them, ~7 min per probe). The independent review of these answers is `docs/Independent_Review_Open_Questions.md`.

## 0. Summary

| # | Open topic | Recommended answer | Evidence |
|---|---|---|---|
| Q5 | Casual first week (paid gate day 8.5) | **Basic Self-Organization seeds every unlocked tier to 8 Forms before buying the cheapest.** Brief Universes open with *Knotwork*. Keep *Directed Self-Organization* at 700 | Casual week-1 Meaning 7 % → 76 %; first paid Invariant on day 1.3–2.1 for all three profiles; 33/33 and 13/13 checks pass |
| Q4 | Day-0 flood | Keep Auto Big Bang. With Q5 the night's universes are worth something (16–25 % Meaning instead of 4–16 %). The return screen shows one line, plus the epitaph of the best universe | 32–36 universes on day 0. Slowing the chain would cut the one income a casual player has |
| Q3 | Heat exposure | Measure "≥ 60 % of D7 players saw Fever while present". Levers in order: Dusk heat 0.8 → 0.9, then a ramp of 15 Epochs, then the first Dusk is *taught* in universe 1. Scars: a Big Bang-screen card and a Witness line | Q5 lowers the share of week-1 present universes in Fever from 33 / 21 / 15 % to 10 / 14 / 19 % (check: ≥ 5 %) |
| Q2 | Weaving feel | Paper prototype with fixed pass/fail criteria (§2). Flares become node events in the grey box | Not simulable |
| Q1 | Model shortcuts | Cut τ as a slider (it becomes *Wider Weave*). The Dimension choice is the player's. Model the Letting Go and Trials before their content work | §1 |
| Q6 | Monetization | A decision table with numeric gates, decided in this order: fake door → soft-launch purchase rate → Cosmos II build. Pricing tests only inside soft launch | §6 |
| Q7 | Casual finale in week 14 | Keep it. Soft-launch alarm: median day to the Braid for 2-check-in players > 30. Lever: the unshaped weight of 0.25, not a stretched calendar | With Q5, casual finale on day 96.8 and Braid on day 21.4 |

## 1. Q1 — Model shortcuts: which to close, which to accept

| Shortcut (§16) | Recommendation | Why |
|---|---|---|
| τ (Thread Tension) is not a modelled slider | **Remove τ from tuning.** More Tension remains an Invariant (*Wider Weave*). Tuning stays one α ↔ G slider | A second slider must be a trade-off. τ ("more Tension, faster fraying") is the same choice Pinch-to-tighten already gives per Thread |
| The journey uses a balanced α/G split | Accept. Add a check that the best split moves by ≥ 1 step between a Scarred/4D setup and a clean/2D setup, so the slider is not "always balanced" | A slider whose answer never changes is a stat, not a decision |
| Dimension fixed per profile (casual 2D, steady 3D, engaged 4D) | Accept for the journey. It is the player's choice; the ±10 % Constants/h check already shows no dominant answer | — |
| Flares are a fixed 60-of-150-s cycle | Model as node events in the grey box (supernova, comet, Mind waking), with the same mean duty cycle (40 %) | The fixed cycle is enough for balance; feel needs the real events |
| Patterns, Big Rip, Supernovae, comet, Vents, Black Holes are timeline-only | Accept until the grey box. **Big Rip** needs a check before soft launch: an early Rip must not beat a natural Heat Death per hour | It is the only one of these that could change the yardstick |
| Trials, the Letting Go, *Glass* as a journey are not simulated | Model the Letting Go before its content work (its score is "Meaning of the final universe" and must not be trivial). Trials get one check: Cosmos weight 0, and ≤ 5 % of Constants together with Brief Universes. *Glass* only if Cosmos II is built (Q6) | The roadmap rule says "simulator check before content work"; these are the next three |
| Naive and tier-skip weaving attune at the same level as careful weaving | Accept. Attuned automation copies the player's own chain, so a naive chain is copied naively; the penalty is already in the result | — |

## 2. Q2 — Weaving feel: the paper-prototype protocol

- **Setup.** Phone-sized cards with 12–30 nodes and a fake Flare marker. One facilitator plays
  "the universe": it reveals Flares every ~2.5 min and moves the cascade numbers. 8–10 players, two
  20-min sessions each, one with Flares and one without.
- **Measures.**
  1. Threads per minute.
  2. Share of Threads drawn through a flaring node.
  3. Idle gaps > 60 s.
  4. One question afterwards: "Did the waiting feel like play or like waiting?" (1–5).
- **Pass.**
  1. Median ≥ 0.4 Threads/min with Flares.
  2. ≥ 50 % of Flares used.
  3. Median score ≥ 3.5 with Flares and at least 0.5 higher than without.
- **If it fails, fix in this order.**
  1. Flare cadence 150 → 90 s.
  2. Tension regen 90 → 60 s.
  3. A second Flare type that rewards a *cut* (a Vent event).

  Do not add tapping.

## 3. Q3 — Heat exposure

- **Metric.** `fever_seen_present` = the player was present while the Temperature was ≥ the Fever
  Line, logged once per universe. Target: ≥ 60 % of D7 players have ≥ 1 such event.
- **Simulated exposure falls with Q5.**
  - Fever share of week-1 present universes: 33 / 21 / 15 % before, 10 / 14 / 19 % after
    (casual / steady / engaged).
  - The reason: seeded automation reaches Life, which lowers the waste share.
  - With 13–40 present universes in week 1, every profile still sees Fever several times, so the
    player-level target is plausible. It must be measured, not assumed.
- **Levers if the closed test misses.** Each is followed by a rerun of `--checks`, where "careful
  play stays out of Fever" must hold.
  1. Dusk heat 0.8 → 0.9.
  2. Dusk ramp 20 → 15 Epochs.
  3. A taught first Dusk in universe 1. The Witness notices the warmth at Haze, and the radiator
     unlock is shown at that moment.

  Never lower the Fever Line: that punishes careful players too.
- **Scars stay rare.** When one happens, it must be noticed:
  - a card on the next Big Bang screen ("this universe carries a Scar: −4 % Life capture"), shown
    once per Scar;
  - the existing Witness line;
  - the Scar as a visible crack on the Temperature ring until it heals.

  Analytics: `scar_gained` and `scar_healed`. Expect < 10 % of players to ever get one.

## 4. Q4 — The day-0 flood

- **Simulated.** 32–36 universes on day 0 for all profiles (2–10 of them shaped). With Q5 they
  average 16–25 % Meaning; before Q5 it was 4–16 %, i.e. almost nothing.
- **Recommendation: keep the chain running.** Slowing Auto Big Bang before the first Invariant
  would remove most of a casual player's day-0 Constants. Pillar 5 ("respect absence") forbids
  that.
- **Return screen after the flood**, three rows:
  1. "36 universes passed while you were away".
  2. The best one's epitaph (it counts fully for the Cosmos).
  3. One Witness line.

  The time-lapse shows ≤ 6 universes, chosen as the best, the hottest and the most recent.
- **Prototype test.** Return screens with 1, 6, 20 and 40 universes, five players each. Pass: they
  can say what happened and do not feel they "missed" anything (no guilt).

## 5. Q5 — The casual first week (the main finding)

**Root cause (new).** Before *Directed Self-Organization*, basic Self-Organization buys the
cheapest Form. The cheapest Forms are always Stars and Planets, so an unattended universe gets
0.4 Life Forms and reaches **3.5–4.6 % Meaning** (probe). Under Constants ∝ Meaning^1.5 that pays
0.7–1 Constant per universe. A casual player (2 × 6 min) therefore earns ~35–150 Constants a day
until *Directed Self-Organization*. The free tier ends there, on day 8. Cheaper *Directed* only
moves the cliff.

**A simulator bug made it worse.** Brief Universes took the first check-in on install day, so
the casual player's first session was spent in a side slot. Recommended rule: **the side slot
opens with *Knotwork*** (together with the first Trials, concept §5.11).

**Probes** (cosmos 1, 112 days; DSO = *Directed Self-Organization*; finale at the recalibrated
`COSMOS_C`):

| Variant | Casual DSO day | Casual wk-1 Meaning | Steady DSO day | Engaged DSO day | Finale c / s / e | Fever wk-1 c / s / e |
|---|---|---|---|---|---|---|
| v0.7 as committed | 8.5 | 7 % | 5.0 | 2.3 | 98 / 77 / 63 | 33 / 21 / 15 % |
| B: side slot opens with *Knotwork* | 8.0 | 7 % | 3.2 | 2.0 | 100 / 77 / 64 | — |
| C: B + DSO 500 | 6.9 | 8 % | 2.6 | 1.4 | 100 / 77 / 64 | — |
| **D: B + basic automation seeds every tier to 8 Forms** | **2.1** | **76 %** | **1.9** | **1.3** | **97 / 77 / 64** | **10 / 14 / 19 %** |
| E: D + DSO 300 | 1.4 | 86 % | 1.2 | 0.8 | 97 / 77 / 65 | 10 / 4 / 19 % |
| F: E + 20-min install session | 1.4 | 88 % | 1.2 | 0.6 | 97 / 77 / 64 | 9 / 12 / 4 % |
| Basic automation also buys radiators | — | — | — | — | — | breaks R3 (rare checkers stay below Fever, h 0.48) → rejected |

**Recommendation: D.**
- **The rule.** "Self-Organization never leaves a tier starving: it first fills any unlocked tier
  below 8 Forms, then buys the cheapest."
- **It is still dumb.** It does not target the bottleneck, buy Red Dwarfs, cool or buy 3 per tick.
  *Directed Self-Organization* keeps a clear value: 80 % vs. 16 % unattended Meaning (probe).
- **Validated with D** (`oq_validate.py`): `--checks` 33/33 with the ±20 % sweep. U1 rare checks:
  idle Meaning 29 %, max h 0.69. `--journey` 13/13.
  - `COSMOS_C` recalibrates 0.054 → 0.0507; Cosmos II rate stays in band (steady day 39.7).
  - The free tier ends on day 1.3 (engaged) to 2.1 (casual): inside the original 1–5-day target.
  - Braid: day 20.0 / 20.9 / 21.4. Archives: day 41.9 / 43.1 / 43.8. Finale: day 64 / 77 / 97.
- **Rejected options.**
  - E drops the paid gate to day 0.8 for engaged players, before they have seen a full Mind
    universe.
  - F only changes the model of the player, not the game.

**Side effect to watch.** The engaged player now reaches the Braid only 6.5 % sooner than the
casual player (check: 5–35 %; v0.7 had 25 %). The early game no longer separates the profiles,
and the late game still does (finale 64 vs. 97 days). Recommend changing that check to measure
the gap at the Archives or the finale, where presence matters by design.

## 6. Q6 — Monetization decision table

| Gate | Signal | Decision |
|---|---|---|
| Closed test, fake door on the Big Bang screen | ≥ 8 % of players who see it tap | Build the €6.99 unlock |
| | 4–8 % | Build the unlock and test €4.99 vs. €6.99 in soft launch |
| | < 4 % | Cosmetic-only free model, no ads; *The Long Dark* content becomes free |
| Soft launch, real purchase | ≥ 2.5 % of D7 players buy | Keep the model. Global launch |
| | 1.5–2.5 % | Move the offer earlier: the first Mind universe instead of *Directed*. Retest |
| | < 1.5 % | Switch to cosmetic-only |
| Cosmos II (*Ember*) build | ≥ 25 % of buyers reach the Braid **and** D30 of buyers ≥ 15 % | Build it as a €3.99 expansion |
| | Otherwise | Put the effort into Trials and seasons (free, Cosmos weight 0) |

- With Q5, the gate arrives on day ~2 for every profile, when most retained players are still
  there. Without Q5, the gate arrives on day 8 for casual players, after the free tier has been a
  week of 7 % universes. That alone could sink the purchase rate.

## 7. Q7 — The casual finale in week 14

- **Recommendation: keep.** A two-check-in player ends in week 14 (day 96.8 with Q5), inside the
  16-week horizon.
- **Soft-launch alarm.** Median day to the Braid for players with ≤ 2 sessions a day is > 30
  (simulated: 21.4).
- **Lever if the alarm fires.** Raise the unshaped Cosmos weight 0.25 → 0.3; this helps the
  absent nights most. Do not lengthen the calendar for everyone.

## 8. What changes in the concept if accepted

- **§5.4:** the Self-Organization seeding rule, plus the root-cause note.
- **§5.11:** the side slot (Brief Universes, Trials) opens with *Knotwork*; τ leaves the tuning
  table.
- **§5.14 and §6:** numbers from variant D, `COSMOS_C` 0.0507, and the Braid-gap check moved to the
  Archives or the finale.
- **§9:** the decision table (Q6).
- **§12 and §14:** the Q2 prototype protocol, and the Big Rip and Letting Go checks before their
  content work.
- **§16:** close Q1, Q4, Q5 and Q7 as decided; Q2, Q3 and Q6 remain test-gated.
