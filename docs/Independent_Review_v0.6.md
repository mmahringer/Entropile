# Entropile Concept v0.6 — Independent Review

Reviewed: `docs/Entropile_Concept.md` v0.6, `docs/Playtime_x4_Brainstorm.md` with both proposals in
`docs/playtime_x4/`, `docs/Independent_Review_v0.5.md`, `docs/Final_Goal_and_Stages.md`, the
`idle-game-design` skill, and `balance_sim.py` (`--checks`, `--journey`, plus read-only probes that
import the simulator unchanged: late-universe check-in lengths, Afterlight and "Glass" setups, a ±20 %
parameter sweep of `--checks`, and attended hours in the journey). Date: 2026-12-07.

## 1. Verdict

v0.6 is an honest and careful answer to the v0.5 review. Every quoted number reproduces. The
universe-1 economy now pays for quality (Meaning^1.5, acceleration heat, Time Flow), and heat is part
of the ordinary arc. Universe 1 is the strongest part of the design.

The weaknesses have moved up another layer, and the 4× brainstorm shows them clearly.
(1) **After the Archives (day ~39) the meta has no decisions and no Constants sink.** The economy is
flat to the decimal, and tuning saturates on day 1. (2) **Presence is still a flag, now one gesture
deep.** A single hand Thread makes a universe "shaped", and that flag carries a ×4 Cosmos weight.
Attunement saturates after the first weave, and a check-in shorter than ~5 min cannot shape at all.
(3) **Afterlight is broken** (capture ×0.85), and the two Cosmoses chosen to replace it (*Ember*,
*Glass*) bring new presence problems. So v0.6 cannot carry 4× active hours as written. With the fixes
below, about 3× per retained player is realistic. Reaching 4× would need padding or longer sessions.

**Readiness**

| Stage | Rating | Condition |
|---|---|---|
| Paper prototype (Weaving) | **Go** | Add Flare windows to the paper test; they answer the open "one Thread per 1.5–3 min" question |
| Grey-box (universe 1) | **Go** | The U1 economy is sound; port `--checks` with the robustness sweep (S5) |
| Vertical slice (MVP §12) | **Conditional go** | The MVP's heat targets rest on edge results (S4); make them robust first |
| Meta / journey / Afterlight | **Not ready** | S1–S3 need design work, not tuning |

## 2. What works

- **The yardstick is fixed.** With Time Flow, careful play earns 123 C/h, against 110 (tier-skip),
  104 (no Weaving), 88 (naive) and 74 (sloppy). Weaving's gain is all quality. High Λ loses (58 vs. 63 /h).
- **Heat is in the ordinary arc.** Dusk heat, acceleration heat, the skip leak; a lit fuse cannot be
  dodged (`dodger` still scorches). Careful play peaks at h 0.18; players who never cool reach Fever.
- **The stage-gated free tier** (offer at day 1.4–4.8, never on the return screen, Constants keep
  banking) is clean.
- **The simulator is more honest** (install start, attendance noise, every profile checked), and the
  **brainstorm is high quality**: both designers rejected chores and padding by name and measured real
  defects (Afterlight, the Anomaly/Cosmos mismatch, the flat late economy, saturating check-ins).
- **The emotional spine** is very strong: Ashfall with the witnessed best epitaph, the Letting Go,
  "a universe can mean more than it held". The proposed Reliquary strengthens it.

## 3. Findings

### Critical

**S1 — After the Archives, the meta has no decisions and the currency has no sink.**
Constants per day (journey probe), week 6 vs. week 15: steady 17.8k / 17.7k, casual 17.3k / 17.6k,
engaged 18.4k / 18.3k. Meaning is flat at 147 % (brainstorm §2.1). `JOURNEY_INVARIANTS` ends at
*Archives* (day 37.5–41.8). After that, the budget grows by ~18k a day with nothing to buy, for
18–60 days of the journey and forever in Afterlight. Tuning, which §5.11 calls "the heart of the meta
game", is one capture scalar, `tune = min(3.0, sqrt(budget/200))` (sim l. 619). It saturates at 1,800
Constants, which the player has on day ~1; G, α and τ are never traded off. In the §6 content map,
weeks 6–16 are "not yet simulated" or "story". So any hour added in weeks 6–11 is padding unless it
brings a new decision.
*Fix:* model tuning as real sliders with opposing effects and a budget that does not saturate (for
example, a rising cost per step away from neutral). Make *Dimensions* and *Arrow of Time* modelled
Invariants costing ~200–250k (Designer A's numbers), so they act as the Constants sink. Add a journey
check: "a new decision or a ≥ 5 % Meaning change every 14 days, from day 39 to the finale".

**S2 — Presence is still a counter, now one gesture deep (R2 only partly resolved).**
- Any single hand Thread sets `shaped` (sim l. 296–316), which sets the Cosmos weight to 1 instead
  of 0.25, i.e. ×4 (l. 583, 667). Economically, presence barely matters late: engaged players
  (80 min/day) earn only 6 % more Constants a day than casual players (12 min/day). Late shaped
  universes reach 164 % vs. 144 %, but only 7 / 15 / 31 % of late universes are shaped. The finale
  date (day 59 vs. 102) follows the *count* of shaped universes, as §5.14 admits.
- Attunement is a step function. Late universe, check-in at minute 30 (probe; unattended 132.9 %):
  1 min → 138.8 %, 4 min → 140.0 %, **5 min → 156.1 %**, 8 min → 156.9 %, 20 min → 166.7 %. The
  cause: unattended Self-Weaving spends the Tension (l. 350), so the returning player cannot draw for
  ~4.5 min. A 2–4-min check-in (§4's session loop is 2–7 min) cannot shape at all, and it feels bad
  to open the app and be unable to weave. After one weave, automation plays `best_thread()` at full
  strength (l. 342), whatever the player drew: "weaves the way the player did" means "weaves optimally".
*Fix:* make both rewards continuous. Set `w = 0.25 + 0.75 · min(1, ΔMeaning_by_acts / ref)`. Base
Attunement strength on the quality of the player's chains (Resonance depth, Knots kept cool), not on a
flag, without weakening short check-ins. Restore full Tension on return, or stop automation from
spending the last 2 points. Add checks: a 3-min check-in can shape; Meaning rises with check-in
length with no step above 5 points.

### Major

**S3 — Afterlight is broken, and its chosen replacements (*Ember*, *Glass*) bring new problems.**
Probe, size 1 with all Invariants, capture ×0.85: unattended 58 %, one check-in 83 %, full presence
98 %, against 133 / 157 / 184 % in Cosmos I (×0.95: 85 / 137 / 152 %).
- *Glass* ("no automation"): a late universe without automation reaches **4 %** unattended, 8 % with
  plain Self-Organization (probe). Nights become worthless, which breaks pillar 5 and makes Cosmos III
  a check-in chore that casual players cannot finish. Patterns, meant as the only automation, are not
  modelled.
- *Ember* ("heat feeds Light"): absence clamps heat at 0.69 with no fuse (l. 376). An away universe
  would sit at the most profitable heat for free, while a present player risks Scorch. That rewards
  absence.
*Fix:* change §5.12 now to capture ×0.95 with Afterlight's own Clarity rate (day 35–50). *Glass*:
keep Directed buying and remove only Self-Weaving, or model Patterns and require unattended Meaning
≥ 85 % of Cosmos I. *Ember*: make Light from heat peak near Haze (~0.35) and fall above Fever, so the
clamp is not the optimum. Simulate both before committing.

**S4 — Waste Heat is met, but rarely felt, and the headline results are edge results.**
The three 112-day journeys have **0 Extinctions**. Fever while present in week 1: casual 3, steady
**1**, engaged 4 universes (of 153–205); §5.9 says "2–8", §16 "1–2"; the check passes at ≥ 1.
- *Stop at minute 20* scorches at **Epoch 10.5**, half an Epoch before the Last Light disarms Scorch
  (l. 402), and not at all with Dusk heat ×0.8. The reckless and dodger Extinctions vanish with Knot
  heat ×0.8. The "rare checks reach Fever, h 0.69" value is just the away clamp (scorch − 0.01).
- Scars heal after one shaped universe (l. 637), so three Scars are gone within one evening.
  Annealing, the *Burned* Trial and the Scars-as-hot-nodes finale rest on wounds the simulator says
  almost nobody receives.
*Fix:* decide whether Scars are meant to be rare. If yes, cut Annealing and treat Scars as flavour.
If no, heal one per real day with a shaped universe, and make Dusk heat robust (stop20 scorches by
Epoch ≥ 20, holding within ±20 %). Count week-1 Fever as a share of present universes per profile.

**S5 — Several checks depend on one or two hand-picked parameters.** ±20 % sweep of `--checks` (probe):

| Change | Checks failing |
|---|---|
| `constants_exp` ×0.8 (1.2) | R1 ordering (shortcut 126 vs. active 134); High Λ (70 vs. 68 /h) |
| `dilution` ×0.8 | R1 (shortcut 114 vs. 124); High Λ (64 vs. 64) |
| `dusk_heat` ×0.8 | Check-in ±20 % (77 vs. 63 /h); stop20 has no Extinction |
| `aging` ×0.8 | Stop-at-20 (75 %); check-in (81 vs. 64) |
| `knot_heat` ×0.8 | Reckless and dodger Extinctions vanish |

Even unperturbed, check-in out-earns active play in universe 1 (67 vs. 63 /h). "No cliff" passes at
22 % against a 25 % limit, and Archives at +11 % against 10 %.
*Fix:* add the sweep to `--checks` (each check must hold within ±20 % of 10 named parameters), list
which parameters each pillar depends on, and tighten "check-in ±20 %" to "check-in ≤ active" in U1.

**S6 — The 4× hour accounting is inflated, and most added hours come after the finale.** The
baseline counts nominal schedules (20 / 41 / 79 h). With the simulator's own attendance noise (15 %
of check-ins missed, one day a week), attended hours to the finale are **13.5 / 30.0 / 56.7 h**
(probe). 85 of the 121 hours added for steady players (Afterlight 50, post-finale 25, seasons 10) come
after day 77, which few installers reach on Designer B's own curve (D90 2.5 %). The per-installer gain
(4.4 → 17 h) rests on an unevidenced D180 rise from 1 % to 4 %.
*Fix:* one ledger with attendance noise on both sides; report hours per installer by day bucket
(0–7, 7–30, 30–90, 90+); fund the hours in weeks 1–6 first.

**S7 — Session length is left undecided, and the Brief Universe bank is a soft chore.** The budget
implies 58 min/day for steady players (~14.5-min check-ins) plus 15-min Brief Universes. §4 says
sessions are 2–7 min (the header 2–10), the design skill 3–7 min, and Designer A rules out check-ins
over ~10 min. The moderator does not settle this. A bank of 7 that fills every 8 h is full after ~2.3
days for a player who plays one a day; a full bank stops accruing, so unplayed value is lost: an
expiry in disguise. And with no Constants sink (S1), a Constants reward means nothing after day 39.
*Fix:* keep check-ins at ≤ 10 min and count extra time only as optional separate sessions. Make Brief
Universes on demand (no bank, no accrual), with non-Constants rewards (Atlas, palette, Witness memory)
and Cosmos weight 0.

**S8 — The €6.99 one-time unlock is a poor fit for 4× content.** §9 already puts the Letting Go and
Afterlight inside *The Long Dark*. The brainstorm adds two authored Cosmoses, 21 Trials, the Atlas and
Reliquary, Seeds, Seasons and Re-shaping, all post-launch and none of it paid: ~€0.04 per active hour
for a steady player, with live ops funded only by €2.99 cosmetics.
*Fix:* sell The Long Dark as "through the Letting Go". Make each authored Cosmos a €3.99 content
expansion (content, never Clarity or power); Steam premium includes everything. Decide before launch,
because what §9 promises now cannot be taken back. Build Cosmos II only if soft-launch data shows
≥ 25 % of buyers reach the Braid.

**S9 — The Cosmos has no single budget, so every side system shifts the finale.** §5.11 says the
Anomaly "moves the Cosmos like a normal universe", but the simulator never adds it to `records`
(l. 649 vs. 658); counting it fully gives day 71 instead of 77 (brainstorm). The Anomaly is also
simulated in the same presence windows as the main chain, so the player is credited with shaping two
universes in the same 8 minutes; with 15-min Brief Universes that error grows. Flares (+3–6 %
Meaning), the Vigil (≤ +20 % Constants), Dimensions and Arrow all add present-only Meaning and pull the
finale earlier, so `COSMOS_C` would need recalibrating (≈ 0.037) with every feature.
*Fix:* side slots (Anomaly / Brief, Trials) get Cosmos weight 0; calibrate `COSMOS_C` once with all
main-chain beats modelled; model attention as a budget split between slots.

### Minor

- **S10 — Text inconsistencies.** Early universe length: header "~35–65 min", §4 "~45–75", §5.6
  "~65" (simulated 64.6 active, 39 check-in). Session length: §4 2–7 min, header 2–10. Fever exposure:
  §5.9 "2–8 universes" vs. §16 "1–2" (S4).
- **S11 — Model shortcuts missing from §16.** Tuning is one saturating scalar (S1). Attunement copies
  the optimal chain, not the player's (S2). Naive and tier-skip weaving set `shaped` but not `attuned`
  (l. 296/303), which the concept never states. Patterns, Big Rip, Supernovae, comet, Vents and Black
  Holes are timeline-only. List them so nobody quotes the simulator for them.
- **S12 — Trials unlock at the Braid (day 18–22)**, after most of the retention drop; open the first
  constellation with *Knotwork* (day 3–6).
- **S13 — Scope.** The brainstorm adds ~10 systems to a concept whose §13 fence already defers Braid,
  Archives, Challenges, Anomaly, the Letting Go and Afterlight. Merge Seals into the Atlas and
  Re-shaping into Trials; ship one Cosmos.
- **S14 — Witness budget.** Brief Universes, 21 Trials and two new voices (~60 lines each) roughly
  double the epitaph volume; budget it in §5.13 or give side slots one-line epitaphs.

## 4. Playtime ×4 assessment

**Can the v0.6 structure carry it? Not as written.** Three limits cap the hours worth playing:
minutes inside a check-in do not pay (S2), weeks 6–11 have nothing to decide (S1), and the second act
is a slog (S3). The moderator answers the first with new content (Flares, Vigil), the third with new
Cosmoses, and the second only with two unmodelled beats.

**Endorsed**
- **Definition** (active hours, 60-s presence rule; count with attendance noise, S6) and **keeping
  the finale in weeks 10–12**: a ×1.4 stretch to a casual week 22 is padding on a flat economy.
- **Flares:** the best single idea. They answer the paper-prototype question and give minutes 3–10 a
  decision. They must stay present-only and must not strengthen the flag (S2).
- **Dusk Vigil:** the one place where length already pays (163 → 170 %, peak heat 0.51 → 0.34). The
  ≤ +20 % cap is correct.
- **Trials** in a side slot without Clarity, rules curated by simulation (start earlier, S12); the
  **Reliquary**; **Afterlight as authored Cosmoses with an end**; Great Universes deferred; the
  "not to do" list in full.

**Rejected or changed**
- **58 min/day with 15-min Brief Universes, and the bank of 7:** session bloat and a disguised
  expiry (S7). Check-ins ≤ 10 min; Brief Universes on demand, Cosmos weight 0.
- ***Glass*** as "no automation" breaks respect-absence (S3). Simulate ***Ember*** with the away clamp first.
- **Two Cosmoses before launch data** (ship II, build III on data, S8) and **Atlas, Seals, Seeds,
  Seasons and Re-shaping all at once** (consolidate, S13).
- **Missing from the decision:** a late Constants sink and continuous Attunement. Without them,
  Flares and the Vigil only decorate a flag.

**Realistic estimate.** Assumes the endorsed set, attendance noise (×0.73), check-ins of ≤ 10 min
plus optional sessions, and one or two Cosmoses.

| Profile | Baseline, attended (probe) | Journey | Afterlight | Post-finale and seasons | Total | × attended / × nominal |
|---|---|---|---|---|---|---|
| Casual (2 × 6) | 13.5 h | ~22 h | ~10 h (one Cosmos) | ~5 h | **~35–40 h** | 2.8× / 1.9× |
| Steady (4 × 8) | 30 h | ~42 h | ~30–36 h | ~15 h | **~90–100 h** | 3.2× / 2.3× |
| Engaged (8 × 10) | 57 h | ~70 h | ~60 h | ~30 h | **~160–190 h** | 3.1× / 2.2× |

About 3× per retained player is achievable and honest. The brainstorm's 4× works only against
nominal schedules, and only if more than half of the steady hours come after day 77. Per installer,
expect ×2–2.5 (≈ 4.4 → 9–11 h) unless the retention gains are proven.

## 5. Numbers check (concept vs. simulator, this run)

| Claim (section) | Concept | Simulator | |
|---|---|---|---|
| U1 length, active Meaning (§5.6, §5.5) | ~65 min; 78 % | 64.6 min; 78 % | ✔ |
| Meaning by profile (§5.5); C/h with Time Flow (§4.1) | 57/57/53/40/29 %; 123/110/104/88/74 | identical | ✔ |
| U1 C/h check-in / active / rare (§5.7) | 67 / 63 / 25 | identical | ✔ (check-in > active, S5) |
| Weaving +13 % Meaning, +18 % C/h (§5.8) | as stated | +13 %, ×1.18 (quality ×1.20) | ✔ |
| Knots 142 vs. 133 %, +11 % C/h, h 0.44 | as stated | 142 / 133, 157 vs. 142 /h, 0.44 | ✔ |
| Shortcut 15 min faster, 59 %, h 0.60; automation 29 → 67 %; 3 Scars −12 % | as stated | identical | ✔ |
| Late 133 / 157 / 184 %; +27 % Constants | as stated | identical; 1.18^1.5 = 1.28 | ✔ |
| Stop20: Extinction "at Epoch 10" (§5.3) | Epoch 10 | Epoch 10.5; gone at Dusk heat ×0.8 | ✔ edge (S4) |
| Anomaly ~520 vs. ~575, 3–4 % of Constants; moves the Cosmos (§5.11) | as stated; yes | 518 vs. 575, 3–4 %; not counted | ✔ / ✘ (S9) |
| Journey table (§5.14), Invariant days (§5.11) | as stated | identical | ✔ |
| Fever in week 1, per profile (§5.9) | 2–8 universes | 3 / 1 / 4 | ✘ (§16 says 1–2) |
| Steady Meaning wk 2–4 → 11–16; shaped vs. unshaped; universes/day | 133 → 147; 164 vs. 144; 18 | identical; 17.7 | ✔ |
| Brainstorm baseline hours | 20 / 41 / 79 | 13.5 / 30 / 57 attended | ✘ (S6) |
| Afterlight ×0.85 (brainstorm §2.5) | ~77–80 % journey | 58 / 83 / 98 % per universe | ✔ direction |
| Status line | 27/27, 11/11 | 27/27, 11/11 (2.2 s; 2 min 48 s) | ✔ |

## 6. Status of the v0.5 findings

| ID | Status | Evidence |
|---|---|---|
| R1 yardstick | **Resolved, fragile** | 123 vs. 110 / 104 / 88 / 74 C/h; fails at exponent 1.2 or dilution 0.20 (S5) |
| R2 presence | **Partly** | Constants flag gone; a ×4 Cosmos weight now sits on a one-Thread flag; Attunement saturates (S2) |
| R3 heat | **Partly** | Ordinary-arc heat and an undodgeable fuse ✔; 0 journey Extinctions; edge results (S4) |
| R4 free tier, names | **Resolved** | Stage gate, *The Long Dark*, *Braid*, real-purchase test; 4× pricing open (S8) |
| R5 late content | **Partly** | Archives tier +11 %, reveal points ✔; days 39+ flat, content map unmodelled (S1) |
| R6 simulator honesty | **Mostly** | Install start, noise, margins ✔; edge checks and parameter sensitivity remain (S5) |
| R7 Anomaly | **Resolved economically** | Scaled reward ✔; Cosmos mismatch, double-counted attention (S9) |
| R8 Weaving depth | **Partly** | Resonance, quality-only gain ✔; automation runs `best_thread()` after one weave (S2) |
| R9 stale numbers | **Resolved** | Everything reproduces except week-1 Fever (S10) |
| R10 contradictions | **Resolved** | Archives consistent; fake door placed; Final_Goal formula updated |
| R11 reset matrix | **Resolved** | Complete; Afterlight's "harder constants" are defined but broken (S3) |
| R12 Witness | **Resolved** | Clarity-driven legibility, 150+ fragments; 4× content needs more (S14) |
| R13 mobile | **Resolved on paper** | Ashfall cache; no guilt notifications |
| R14 scope | **Holding, threatened** | The §13 fence stands; the brainstorm adds about ten systems (S13) |

## 7. Top 5 actions

1. **Make presence continuous (S2):** Cosmos weight and Attunement from the Meaning the player's acts
   added; Tension restored on return; checks for smooth pay-off by check-in length. Before any
   session-lengthening feature.
2. **Give weeks 6–11 a real meta (S1):** non-saturating G/α/τ tuning; *Dimensions* and *Arrow of Time*
   as modelled Invariants and Constants sink; a journey check for a new decision every 14 days.
3. **Fix Afterlight now, settle the business before content (S3, S8):** capture ×0.95 with its own
   Clarity rate; simulate *Ember* and *Glass* against the away clamp; Cosmoses as paid expansions.
4. **Make the numbers honest and robust (S4–S6, S9):** attended hours per installer; ±20 % sweep in
   `--checks`; side slots at Cosmos weight 0, one recalibration; robust Extinctions or no Scar content.
5. **Put the endorsed items into weeks 1–4, within ≤ 10-min check-ins (S7, S12):** Flares (also in
   the paper test), Dusk Vigil, Trials from *Knotwork*, on-demand Brief Universes.
