# Playtime ×4 — Designer B: session engagement and retention

More meaningful minutes per check-in, more retained days, a reason to stay after the finale; no dailies, streaks
or guilt. Numbers: scratchpad scripts importing `balance_sim.py` read-only.

## 1. What "playtime" means here

Three measures. The ×4 target applies to the first; the other two are what it rests on.

| Measure | Definition | Why |
|---|---|---|
| **P1 Active hours per player** (×4 target) | Time on screen with ≥ 1 act (Thread, Knot, Form, tuning, curation) per 60 s, from install to day 365 | Matches the concept's own "present" rule (60 s idle = away); counts play, not open apps |
| P2 Calendar engagement | Days from install to last session with an act | Retention, not padding |
| P3 Hours per installer | Σ_d retention(d) × minutes(d) | What the business sees; combines P1 and P2 |

**Not** ×4 minutes per day (chores) nor a story stretched to week 44 (padding). ×4 = **≈ 1.8× minutes/day in the
journey** + **a real second act after the finale** (today Afterlight is one line).

Key simulator facts behind this:
- **Longer check-ins do not shorten the story.** Steady 4×8 min → finale day 76.9; 4×16 min → 72.4 (−6 %); 3×20
  → 80.2; 2×30 → 90.8. The calendar depends on *how many* check-ins there are, not how long they are. So minutes
  per day can double while the finale stays at weeks 10–12 (recalibrate `COSMOS_C` 0.0395 → ≈ 0.037 if sessions
  really double).
- **Today the 9th to 20th minutes of a check-in are worth nothing.** One late-universe check-in: 8 min 152.4 %
  Meaning · 12 min 152.8 · 16 min 153.8 · 20 min 153.3 (unattended 132.9, fully present 184.1). Attunement pays
  for the first weave and then saturates. Longer sessions need *new decisions*, not more of the same.
- **Long sessions already pay in one place: the Long Dusk.** A 20-min session at minutes 0/20/40/60 of an 82-min
  late universe gives 152 / 159 / **170** / 160 %. Inside the Dusk, length starts to pay: 8 min 163 % → 12 min
  166 → 20 min 170 → 30 min 176, and peak heat falls from 0.51 to 0.34 (the present player keeps the universe
  out of Fever). An early 8-min check-in plus a 20-min Dusk session: 174.9 % (+15 % Constants vs. one 8-min
  check-in).

## 2. Target table (P1, active hours to day 365)

| Profile | Baseline (concept v0.6) | Journey phase, target | After the finale, target | Total | × |
|---|---|---|---|---|---|
| Casual | 2×6 min × 102 d ≈ **20 h**, then nothing | 22 min/d × 105 d ≈ 38 h | 20 min/d × 130 d ≈ 43 h | **81 h** | 4.0 |
| Steady | 4×8 min × 77 d ≈ **41 h** | 58 min/d × 80 d ≈ 77 h | 45 min/d × 115 d ≈ 86 h | **163 h** | 4.0 |
| Engaged | 8×10 min × 59 d ≈ **79 h** | 110 min/d × 64 d ≈ 117 h | 90 min/d × 135 d ≈ 200 h | **317 h** | 4.0 |

Calendar (P2), steady: finale stays at **weeks 10–12**; engagement ends around **month 6–7** instead of month
2.5. Retention targets (P3): D1 40 → 45 %, D7 15 → 20 %, **D30 7 → 12 %, D90 2.5 → 6.5 %, D180 1 → 4 %**. With
those curves and the minutes above, hours per installer go from ≈ 4.4 h to ≈ 17.2 h (×3.9, `ret.py`; the curves
are assumptions, to be replaced by closed-test data).

**Budget, steady player, journey phase (minutes per day)**

| Source | +min/day | Idea |
|---|---|---|
| Baseline check-ins (4 × 8) | 32 | — |
| Brief Universes (banked, ≈ 1 played per day) | +10 | 1 |
| Dusk Vigil (one check-in in 2–3 runs into a Dusk, 8 → 20 min) | +5 | 2 |
| Flares: event windows inside check-ins | +3 | 3 |
| Trials (Challenge universes; ~45 min per week) | +6 | 4 |
| Reliquary and Atlas curation (Observatory) | +2 | 5 |
| **Total** | **≈ 58** | |

After the finale (45 min/day): Afterlight cosmoses ~25, Trials and Re-shaping old universes ~10, Weekly Seed ~5,
seasonal Cosmic Events ~5 (ideas 4, 6, 7, 8).

## 3. Ideas

**1. Brief Universes — a universe that fits in one sitting (extends the Daily Anomaly).** *What*: the Anomaly
slot becomes a **bank** of Brief Universes (10^120, Λ ×1.5, ~15 min real time with Time Flow): one is added
every 8 h, up to **7** (a week away loses nothing; there is no daily reset and no "use it or lose it" message).
Each one has a seeded twist (strong gravity, hot start, a comet at Epoch 60) and gives a palette fragment plus
Constants ×0.6 scaled to universe size. *Invariants*: decay is progress; idle still accelerates it (a Brief
Universe left alone runs on at the away speed with attuned automation); respects absence because the bank is
generous. *Adds*: +10 min/day (steady). *Sim* (`brief.py`, steady 4×16 min, up to 3 per day): 2.2 played per
day, 112 % Meaning when present (99 % in the 8-min baseline), 16 min long, **5 % of Constants** (target band
2–15 %). **Finale moves to day 64.9 if they count fully for the Cosmos**, day 72.2 if they don't. → Brief
Universes move the Cosmos at Ashfall weight (0.25) or not at all; their reward is the Atlas (idea 5). *Side
finding*: the concept says the Anomaly "moves the Cosmos like a normal universe", but the simulator doesn't
count it; counting it pulls the steady finale from 76 to 71 days. *Risk*: a visible bank is a to-do list → no
badge, no notification; faint embers on the Big Bang screen.

**2. Dusk Vigil — the long session where length pays.** *What*: make the existing Dusk heat the natural home of
a 15–20-min session. When a universe enters the Long Dusk while the player is present, the sky changes (Red
Dwarf glow, slower music) and Vigil tools appear: *Banking* (pinch a Red Dwarf cluster to hold heat back for a
while, then release it as a Hawking burst), Black Hole placement, and cutting a fraying Knot to catch its last
capture. The Witness speaks its rare lines here. Notifications already allow predicted events ("the Dusk begins
in ~10 min", within the 1–2 per day budget). *Invariants*: Waste Heat punishes fairly (Dusk heat becomes the
arena where it meets everyone); shape, don't stop (the tools redirect heat, they never stop decay); absence is
never worse (an unattended Dusk stays clamped below Scorch). *Adds*: +5 min/day. *Sim* (`phase.py`): 8 → 20 min
inside the Dusk = 163 → 170 % Meaning; early check-in plus Vigil 175 % vs. 152 % (+15 % Constants); peak heat
0.51 → 0.34. Vigil tools are not modelled yet: add a `banking` action to `simulate()` and check that a Vigil
adds ≤ +20 % Constants over one 8-min check-in (more than that and absence starts to feel like a loss). *Risk*:
alarms for the Dusk → the gap is capped; the best Ashfall is still witnessed on return.

**3. Flares — event windows for Weaving (the open item from concept 5.8).** *What*: supernova bursts, comets and
Conjunctions (two nodes aligning) open 60–90-s windows. A resonant Thread through the flaring node in that
window gets ×2 Resonance or seeds a System. 2–4 per check-in, visible 10 s ahead. They only happen while the
player is present: away, automation treats them as ordinary flux, so nothing is ever "missed". *Invariants*:
Weaving, not tapping (a decision about *where*, with a timing window, never spam); respects absence. *Adds*: +3
min/day, mostly by making minutes 3–10 denser (the paper prototype question "one Thread per 1.5–3 min feels like
waiting"). *How to simulate*: random window every ~3 universe-min; the `smart` policy aims its next Thread at it
if Tension allows; target +3–6 % Meaning for a fully present player, ≤ +2 % for a single 8-min check-in. *Risk*:
twitchiness → long windows, no failure, sequential-select accessibility.

**4. Trials — Challenge universes with authored constraints (stage 4 content, not simulated yet).** *What*: ~40
hand-made universes in 8 constellations (No Planets; Λ max; Born Scarred: start with 3 Scars; Cold Start: no
Self-Organization; 2 Dimensions; Knot-only; One Thread; Witness-silent). Each one is 15–25 min long, started on
purpose, with a Meaning goal in three tiers. Rewards: a **Laurel** (persists, also through Afterlight), a
hand-written epitaph and a Pattern slot, and one *variant* Invariant per constellation (e.g. *Red Giant Dusk*:
Dusk heat lower, Red Dwarfs cost more), so the reward is a sideways choice, not more power. They don't move the
Cosmos. *Invariants*: every universe is different; a reward is a new rule, never a speed-up; classify as
persists/permanent. *Adds*: +6 min/day during the journey, ~40 × 2.5 tries × 20 min ≈ 33 h over the game's life.
*Sim*: each Trial is a `setup` dict; require "beatable at ≥ 90 % of the goal by the `active` policy, not by
`checkin`" so they reward presence and skill. *Risk*: walls → three tiers, retries, no timer.

**5. Reliquary and Atlas — collections in the Observatory that matter for the ending.** *What*: the Letting Go
uses "your best ≤ 24 universes". Let the player **choose** them along the way: every 5 % of Clarity opens one
Reliquary slot, and the player places a past universe there (and may swap it later). The **Atlas** is a sky map
with one star per universe (shaped stars bright, Ashfall faint, Brief Universes and Trials as colored
constellations); completing a set (e.g. all eight era-of-death types) unlocks a palette or a Witness memory.
*Invariants*: explicit persistence (permanent); the Witness remembers (curated universes become the material of
its lines). *Adds*: +2 min/day, and the finale becomes *authored*. *Sim*: none needed (no economy effect);
measure Reliquary swaps per week in the closed test. *Risk*: checklist feel → no "x/y" totals on the main
screen.

**6. Re-shaping — replay any past universe from its seed.** *What*: from the Observatory, re-open any past
universe (same seed and constants, current Invariants switched off) as a Brief Universe. If it beats its old
Meaning, the epitaph is rewritten and the Witness remarks on it (*"you came back for this one."*). It never
moves the Cosmos. *Invariants*: memory is the story; the Witness remembers. *Adds*: open-ended post-finale
content (~10 min/day across Re-shaping and Trials). *Risk*: grinding → no Constants reward, only memory.

**7. Weekly Seed and shared seeds (async social, no ranks).** *What*: one global seed each week; the player
shapes it in one or more Brief Universe sessions and sees where they fall in a percentile band, plus three
anonymous epitaphs from players near their Meaning. Friends can trade seeds and Patterns (a Pattern arrives as a
gift woven into your sky). *Invariants*: no FOMO (the seed stays playable after the week, without the
comparison); no pay to win. *Adds*: ~5 min/day on average, but its main job is D30–D90 (a weekly ritual, not a
daily one). *Risk*: toxicity/cheating → no names or ranks; server-side seed check.

**8. Afterlight as a real second act — three authored New Cosmoses, then endless.** *What*: after the Letting
Go, the player chooses from three **Cosmoses** with a changed core rule: *Ember* (heat flows backwards: Waste
Heat feeds Light and cooling is the scarce resource), *Chorus* (Minds from universe 1, an Archives-first
cascade) and *Glass* (no automation; Patterns are the only automation). Each one: a new voice seeded by the 12
words, ~5–7 weeks to its own Letting Go, Invariants coming back as Echoes. Then endless New Cosmos+.
*Invariants*: prestige = heat death + Big Bang at the largest scale; every universe is different. *Adds*: ~25
min/day over ~110 days ≈ 45 h (steady). *Sim* (`after.py`): Afterlight **as the concept describes it today**
(capture cap ×0.85, Fever Lines −0.05) drops late Meaning from 147 % to ~80 %, and the steady player does **not
reach 100 % Clarity within 16 weeks**, even with Echoes at half cost. That second cosmos would be longer than
the first and feel like a punishment. → Give each Cosmos its own Clarity rate and aim for day 35–50 per Cosmos,
and replace the flat cap ×0.85 with the Cosmos's rule change. *Risk*: content cost (one new rule, a new voice
and ~60 Witness lines per Cosmos) → ship one, then one per season.

**9. Seasonal Cosmic Events that bring lapsed players back without FOMO.** *What*: 6-week seasons (*The Year of
Supernovae*: every Flare is a supernova; *The Long Winter*: Dusk starts at Epoch 50) that change one rule in
Brief Universes and Trials only, never in the main chain. Cosmetic track earned through Meaning in seasonal
universes. After the season, everything moves to an **Archive of Seasons** where it can still be earned at the
normal rate. *Adds*: ~5 min/day while a season runs; D90/D180 returns (the "something changed" message is a
store update or an in-game line, never a push). *Risk*: live-ops cost → reuse Flare and Trial rules.

## 4. Top 3

1. **Afterlight as three authored Cosmoses (8)** — about half of the ×4 hours sit after the finale, and the
   simulator shows the current Afterlight rule (cap ×0.85) would not finish in 16 weeks. It is the biggest lever
   and also fixes an actual problem in the design.
2. **Brief Universes, banked (1)** — the 15-min unit of meaningful play that check-ins lack today (minutes 9–20
   of a main-universe check-in are worth ~1 Meaning point). Simulated: 5 % of Constants, 112 % Meaning, finale
   safe as long as they don't count fully for the Cosmos.
3. **Dusk Vigil + Flares (2+3)** — make the existing heat system the place where long presence pays (+15 %
   Constants simulated, heat 0.51 → 0.34) and make every minute of a check-in a decision.

## 5. What I would NOT do

- Daily login rewards, streaks, expiring daily quests, "come back" or "you missed …" notifications, energy or
  timers that block play — chores, and forbidden by concept §10 and the review (R13).
- A **nerf to short check-ins** to make long ones look better. Tested: if attuned automation's strength grows
  with the number of hand-woven motifs (0.5 + 0.04 each), 20 min gives +3.6 points over 8 min, but the 8-min
  check-in falls from 152 to 141 %. The steady player gets punished for nothing they did wrong.
- Stretching the story: a lower `COSMOS_C`, Clarity soft caps, or more Invariants on the path to the finale. The
  casual player is already at week 15; padding costs the ending.
- Ranked leaderboards, gacha cosmetics, time-limited exclusives, selling Brief Universe slots, Trials skips or
  Vigil boosts (no pay-to-skip, no protection from heat for sale).
- Letting Brief Universes, Trials or Re-shaping count fully for the Cosmos (finale day 77 → 65).

Next sims: Brief Universes at Cosmos weight 0.25 with `COSMOS_C` ≈ 0.037; Vigil `banking` and Flare windows in
`simulate()`; Trials as setups; per-Cosmos Clarity rates.
