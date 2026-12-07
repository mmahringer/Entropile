# Entropile — Brainstorm: 4× playtime

Input for the independent review of concept v0.6. Two designers worked independently. Their full
proposals, with all simulator numbers, are in `docs/playtime_x4/`:
- **Designer A — depth and length of the journey** (`Designer_A_Depth_and_Length.md`).
- **Designer B — sessions and retention** (`Designer_B_Sessions_and_Retention.md`).

Both used `balance_sim.py` read-only. This page records where they agreed, where they disagreed,
and the moderator's decisions. **Superseded:** the independent review of v0.6
(`docs/Independent_Review_v0.6.md`) changed several decisions, and concept v0.7 applies the
result (Brief Universes on demand without a bank, Cosmos weight 0 for side slots, *Glass* keeps
Directed buying, one Cosmos ships, ~3× instead of 4×).

## 1. What "4× playtime" means

Both designers rejected the two obvious readings: 4× minutes per day (chores) and a story four
times longer (padding).

**Decision.** The target is **4× active hours per player**, counted from install to day 365.
- An hour counts only while the player is present and acting at least once every 60 s. This is
  the concept's own presence rule.
- Calendar length and hours per installer are tracked, but they are not the target.

| Profile | Baseline (v0.6) | Target | Comes from |
|---|---|---|---|
| Casual (2 × 6 min) | ≈ 20 h, finale week 15 | ≈ 80 h | 22 min/day in the journey, then a second act |
| Steady (4 × 8 min) | ≈ 41 h, finale week 11 | ≈ 165 h | 58 min/day in the journey (≈ 77 h), then ≈ 86 h of second act |
| Engaged (8 × 10 min) | ≈ 79 h, finale week 9 | ≈ 300 h | 110 min/day in the journey, then a second act |

Retention targets (Designer B; assumed curves, to be replaced by closed-test data):

| Day | Now | Target |
|---|---|---|
| D30 | 7 % | 12 % |
| D90 | 2.5 % | 6.5 % |
| D180 | 1 % | 4 % |

With these curves, hours per installer go from ≈ 4.4 h to ≈ 17 h.

## 2. What the simulator showed (both designers agree)

1. **The late economy is flat.** After the Archives (day ~39), steady Meaning stays at 147 % with
   ~17.8k Constants and ~17.6 universes per day, all the way to day 308. Any length added by
   recalibration alone is padding.
2. **Longer check-ins don't shorten the story.** Steady 4 × 8 min reaches the finale on day 76.9;
   4 × 16 min on day 72.4. The calendar depends on how many check-ins there are, not how long they
   are. So minutes per day can roughly double while the finale stays in weeks 10–12.
3. **Minutes 9–20 of a check-in are worth almost nothing today.** In a late universe Meaning is
   152.4 % after 8 min and 153.3 % after 20 min, because Attunement saturates after the first weave.
4. **The Long Dusk is where staying longer already pays.** Twenty minutes in the Dusk gives 170 %
   instead of 152 %. An early check-in plus a Dusk session gives +15 % Constants, and peak heat
   falls from 0.51 to 0.34.
5. **Afterlight as written in v0.6 is broken.** Capture ×0.85 compounds over five tiers
   (0.85^5 ≈ 0.44), so Meaning sits at ~77–80 % for the whole second cosmos and no profile
   finishes within 12–16 weeks. Capture ×0.95 gives ~122 %.
6. **Size-only Invariants don't change the finale date** (75.0 → 75.3 days) and only slow
   universes down. A new Invariant is content only if it changes a decision.
7. **Inconsistency:** the concept says the Daily Anomaly moves the Cosmos, but the simulator
   doesn't count it. Counting it fully moves the steady finale from day 76 to day 71. Any side
   content that counts fully for the Cosmos pulls the finale forward (Brief Universes: to day 65).

## 3. Agreements

- **Afterlight becomes authored Cosmoses, each with an end**: a rule change instead of a flat
  penalty, its own Clarity rate and its own short Letting Go spoken by the new voice. This is the
  biggest lever for both designers, with ~45–50 h for steady.
- **Challenge universes ("Trials")** run in a side slot. They never pause the main chain, never
  give Clarity and are never required for the finale. Their rewards are sideways (a Pattern slot,
  a variant law, a palette, a Witness memory).
- **The Atlas** is a collection of the universes the player made. It rewards varied builds and
  gives no power and no Clarity.
- **The Weekly Seed** is a weekly ritual, not a daily one: no ranks, no names.
- **Not to do (both lists combined):**
  - Daily rewards, streaks, expiring quests or "you missed …" notifications.
  - Energy, or timers that block play.
  - Quartering the Cosmos rate.
  - Size-only Invariants presented as content.
  - Weakening short check-ins.
  - Selling slots, skips or boosts.
  - A new currency.
  - Afterlight at capture ×0.85.

## 4. Disagreements and decisions

| Topic | Designer A | Designer B | Decision |
|---|---|---|---|
| Length of the main arc | Stretch it ×1.4: Cosmos rate ×0.61, steady week 16, casual week 22, filled with four late Invariant beats | Keep the finale at weeks 10–12; add minutes per day and a second act | **Keep weeks 10–12 for now.** The new beats (*Dimensions*, *Arrow of Time*) land *inside* weeks 6–11 to fill the flat stretch. Revisit a ≤ 1.25× stretch only once the beats prove they change play. Casual week 22 is too far |
| Number of Afterlight Cosmoses | Two in sequence: II *The Cold* (capture ×0.95), III *The Folded* (fixed Dimensions or doubled Arrow events) | Three to choose from: *Ember* (heat feeds Light), *Chorus* (Minds-first), *Glass* (no automation) | **Two authored Cosmoses, in sequence, each a rule change** (B's style of rules, A's sequence and calibration): II *Ember*, III *Glass*. Target finale day 35–50 each. Then endless New Cosmos+. *Chorus* is the first seasonal candidate |
| The side slot | Trials (21, in 7 constellations) | Brief Universes banked (up to 7, one every 8 h; 15 min each), plus Trials (~40) | **One side slot with two uses**: banked Brief Universes (they replace the Daily Anomaly) and Trials. Start with 21 Trials, chosen by simulation so their rules bite. Brief Universes count for the Cosmos at most at the Ashfall weight (0.25) |
| Event windows | *Arrow of Time*: one reversal window per universe in the Dusk (late Invariant) | *Flares*: 2–4 windows per check-in (supernova, comet, conjunction), only while present; plus *Dusk Vigil* tools | **Both, layered.** Flares are the base rhythm (they fill minutes 3–10 of a check-in). *Dusk Vigil* makes the Dusk the home of a long session. *Arrow of Time* is the late Invariant that deepens it. All are present-only: nothing can be "missed" |
| Collections | Atlas of Physics (~60 tuning regions) | Atlas (a star per universe) plus a **Reliquary**: the player chooses the ≤ 24 universes for the Letting Go along the way | **Atlas + Reliquary.** The Reliquary makes the finale authored |
| Deep-future universes | *Great Universes* (×10 size, three new eras, weekly) | — | **Deferred**: high art and audio cost, Clarity-neutral. Candidate for the first big update |
| Post-finale replay | Mastery Seals | Re-shaping old universes from their seed; seasonal Cosmic Events | **All three, post-launch.** None of them moves the Cosmos |

## 5. Hour budget for the decision (steady player)

| Source | Active hours |
|---|---|
| Baseline journey (4 × 8 min, 77 days) | 41 |
| Brief Universes in the journey | +13 |
| Dusk Vigil and Flares | +10 |
| Trials during the journey | +8 |
| Atlas, Reliquary and the new beats (*Dimensions*, *Arrow of Time*) | +5 |
| Afterlight II and III (2 × ~42 days × ~36 min) | +50 |
| Trials, Re-shaping, Seeds and Seals after the finale | +25 |
| Seasons (from launch + 6 months) | +10 |
| **Total** | **≈ 162 h (≈ 4.0×)** |

## 6. To simulate before the concept changes

- Brief Universes at Cosmos weight 0.25, with `COSMOS_C` recalibrated (≈ 0.037).
- Flare windows and the Vigil "banking" action in `simulate()`. Targets:
  - A full presence gains +3–6 % Meaning.
  - An 8-min check-in gains ≤ +2 %.
  - A Vigil adds ≤ +20 % Constants.
- Trials as setup dicts. A Trial must be beatable by the `active` policy and not by `checkin`.
- Per-Cosmos Clarity rates for *Ember* and *Glass*, each with a finale on day 35–50.
- *Dimensions*: 2D-careful and 4D-knotter must land within ±10 % Constants/h of each other.
