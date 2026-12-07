# Entropile Concept v0.5 — Independent Review

Reviewed: `docs/Entropile_Concept.md` v0.5, `docs/Final_Goal_and_Stages.md`, the earlier reviews
(`Concept_Review.md`, `Independent_Review_v0.2.md`) and `balance_sim.py` (`--checks`, default,
`--meta 10`, `--journey`, plus read-only probes that import the simulator unchanged). Date: 2026-12-07.

## Verdict

v0.5 is a much better document than v0.2. The universe-1 cascade now works: late purchases matter,
heat is graded, the unlock curve has no gaps, and every number in the journey table reproduces
exactly. The problems have moved **up a layer**, into what the player is paid for. (1) In universe 1
the live yardstick, Constants per hour, pays *more* for the behaviours the design calls bad: sloppy,
naive and tier-skipping play all beat careful active play. (2) From week 2 the universe plays itself.
A late universe nobody looks at reaches the same Meaning as one the player shapes. So the ×1.75
"witnessing" bonus is a login counter, and the 16-week journey is decided by how many times the app
is opened, not by play. (3) Waste Heat is never felt: 0 Extinctions in ~800 simulated journey
universes. Most checks pass because they measure Meaning, while the player optimizes Constants per hour.

**Readiness: 3 / 5.**
- **Paper prototype (Weaving gesture): go.** It does not depend on the open economy issues.
- **Grey-box of universe 1: go, with conditions.** Fix R1 first, and include one real heat source (R3).
- **Meta / journey: not ready.** R2, R4 and R5 need design work, not tuning.

| Area | v0.2 | v0.5 | Note |
|---|---|---|---|
| Hook, pillars, tone | ●●●●● | ●●●●● | Still the main asset |
| Universe-1 economy | ●●●○○ | ●●●●○ | Shaping matters all run; the yardstick rewards speed (R1) |
| Weaving | ●●○○○ | ●●●○○ | Gesture conflict fixed; the decision is shallow and automatable (R8) |
| Waste Heat | ●●○○○ | ●●○○○ | No cliff any more, but hardly ever met (R3) |
| Meta / journey | ●●●○○ | ●●○○○ | Plays itself from week 2; attention = login count (R2, R5) |
| Witness | ●●●●● | ●●●●○ | Still excellent; volume and legibility rules need tuning (R12) |
| Business / scope | ●●○○○ | ●●○○○ | Free tier is counted in universes, but universes chain automatically (R4) |

## What works

- **Universe 1 is now a real shaping game.** Stopping purchases at 20 min costs 32 % of Meaning, and
  Meaning spans 31–78 % across profiles. The unlock gap is ≤ 7 min, and Self-Organization comes at 16.9 min.
- **The heat model is graded.** No collapse within ±20 % of capture (idle Meaning 23→38 %). The
  absent player is never scorched. The idle screen counts as away, which closes v0.2 N3's loophole.
- **Λ moved out of tuning** and into Anomalies and Challenges. That is the right call.
- **The journey table reproduces to the decimal**, and the reasoning in the §15 decisions log is unusually honest.
- **Ashfall, epitaphs, the best-of-Ashfall epitaph and the Letting Go** form a strong emotional
  spine. "A universe can mean more than it held" (Minds > 100 %) is a great line *and* a great mechanic.
- **The ethical "never sold" list and no ads** fit the tone.

## Findings

### Critical

**R1 — The objective pays more for sloppy, naive and shortcut play than for careful play.** §4.1 makes
Constants/h the cross-universe yardstick and shows it live. Simulated universe 1 (default run):

| Profile | Meaning | C/h | Profile | Meaning | C/h |
|---|---|---|---|---|---|
| active (smart weave) | 78.1 % | **90.6** | naive (Nebula threads only) | 65.2 % | **108.8** |
| check-in | 62.8 % | 112.1 | shortcut (tier-skip) | 76.4 % | 99.6 |
| sloppy (in Fever, h 0.69) | 56.9 % | **109.6** | Λ ×2.0 (probe) | 43.1 % | 109.3 |

The checks hide this: "Smart beats naive" and "Sloppy loses 10–35 %" compare **Meaning** only;
"Check-in ≥ active" *requires* that staying earns less; §5.9's sloppy player "loses ~27 % Meaning" but earns +21 % C/h.

The reason: `Constants = C0·Meaning^0.7` (sim l. 354), and that is divided by run length. Speed from
offline ×2 or from Nebula Threads beats quality. For active play to beat naive and check-in on
Constants/h, the exponent on Meaning would need to be ≈ 1.7 or more.

*Fix:* (a) make Meaning the in-run yardstick and show Constants/h only on the Big Bang screen;
(b) give speed a real cost: Nebula-Thread acceleration adds heat like skip-leak (also helps R3);
(c) raise the Meaning exponent to ~1.5, or pay Constants per Epoch rather than per hour;
(d) add checks that naive, sloppy and shortcut do not beat active on C/h.

**R2 — From week 2 the universe plays itself, so witnessing is a login counter.**
- Probe of a late universe (11 Invariants incl. Directed Self-Organization, Self-Weaving, Deep Time II):
  nobody present **129.8 %**, 338 C/h · 8 min present at the start **129.8 %** · active the whole
  time 146.1 % but only **142 C/h** (206 min vs 80 min).
- Journey: average Meaning from week 2 to week 16 is ~130–136 % for **every** profile (casual 130.1,
  engaged 131.1). The finale dates (day 97 / 77 / 57) therefore differ *only* in how many universes
  get the witnessed flag.
- The flag is set by any single second of presence (`witnessed = witnessed or is_present`, sim l. 234).
  It is worth ×1.75 Constants and ×4 Cosmos movement (w 1 vs 0.25).
- So the §5.7 "witnessing moment … how to shape it" has no shaping effect. The design skill (§6)
  warns against exactly this ("you missed 40 %"): a casual player earns ~62 % of the Constants they
  would get if every universe were witnessed (16 + 2·1.75 out of 18·1.75). The pillar wording
  ("never punished with an Extinction") is kept literally but not in spirit, and the §5.7 line
  "absence still costs nothing" is false.
- The §5.7 phrase "choice of *which running* universe to witness" assumes parallel universes. The
  model chains them one after another.

*Fix:* tie the bonus to an **act** with an effect (a Weave, a Tuning change, shaping the Last Light)
and scale it with the Meaning that act added, not with a flag. Let the return screen witness the best
Ashfall universe, so a long absence is not worth less. Cap automation at ~85–90 % of present-play
Meaning so a check-in still shapes. Recalibrate Clarity afterwards.

### Major

**R3 — Waste Heat is a punishment almost nobody receives.**
- In steady and engaged journeys (3 weeks, 409 + 396 universes; probe) there are **0 Extinctions**,
  and **1** universe reaches Fever in each run. Peak h: active 0.18, managed Knots 0.33, shortcut 0.31.
- Fever appears only in the sloppy profile, which out-earns active play (R1). The §9 target
  "≥ 60 % see Fever in week 1" contradicts the simulator. The fallback (Fever Line 0.45) still misses
  engaged players by 0.12–0.27.
- Knots (the "designed heat source") are not in the MVP (§12), so the closed test cannot validate the
  target at all.
- Scars heal after **one** clean universe (sim l. 551). Late universes last ~80 min, so a "cross-reset
  wound" usually expires while the player is away.
- Scorch can be dodged by not touching the screen for 60 s: away/idle clamps h to 0.69 (sim l. 311–312).
  The "right" answer to the 2-minute warning is to put the phone down.

*Fix:* make heat part of the ordinary arc (acceleration heat, R1b; rising waste in the Long Dusk
unless Red Dwarfs or Black Holes are placed). Heal Scars per clean *witnessed* universe or one per real
day. Once the fuse is lit, idling must not reset it; only cooling or the Last Light should. Put
tier-skip heat and Vents in the grey-box.

**R4 — The free tier is counted in universes, but universes chain automatically; "Multiverse" has four meanings.**
- Universes after the first last ~33 min and chain while the player is away. Journey probe: universes
  end at 0.55 / 1.1 / 1.65 h, and **31 universes happen on day 0**. So "universes 1–3 free … offered
  after the 2nd–3rd Heat Death (day 1–2)" (§9) and "Clay: Universes 2–8, days 1–5" (§5.14 / stage
  table) are both wrong by an order of magnitude.
- The free tier ends ~2 h after install, usually while the player is away. What the Auto Big Bang does
  at the limit is undefined: a paywall waiting on the return screen punishes absence.
- "Multiverse" names four things: the €6.99 product (§9), an Invariant at day ≈ 19 (§5.11), a braid
  layer (§5.11), and a reset with its own §5.12 column that the journey never performs.
- The fake-door threshold (4 % taps) overstates real purchases by roughly 2–4×. With no ads, paid
  acquisition is unlikely to pay back at €6.99.

*Fix:* gate the free tier by **stage** (e.g. through *Emergence* and the first Mind universe) and keep
Auto Big Bang running on free rules. Rename the product (e.g. "The Long Dark") and the Invariant
("Braid"); model the Multiverse reset or delete its column. Validate with a real purchase in soft
launch; plan Steam premium as the revenue anchor.

**R5 — Weeks 2–16 have no change in the universe; the stage gates never bind.**
- Average Meaning is flat at ~130 % from week 2 to week 16 for all profiles. Constants/h does not
  depend on universe size (both Constants and length scale with `size`, sim l. 354), so "deeper" is
  only cosmetic.
- The Clarity soft caps never bind. The Multiverse comes before 40 % Clarity in every profile (steady:
  day 18.9 vs day 34.6), and Archives before 80 % (day 39.9 vs day 62.9). Stages 5 and 6 are therefore
  rewards, not gates.
- Deep-Universe tiers, Archives as a tier, Challenges and the braid are not simulated (§16). These are
  the only things that would fill weeks 3–16.

*Fix:* write a content map for weeks 2–16 with at least one new decision per week that moves Meaning
by ≥ 5 %; simulate one Deep-Universe tier before the vertical slice; drop the soft caps, set them where
they bind, or call them reveal points.

**R6 — The simulator is generous, and several checks are tuned to pass.**
- The journey starts at midnight (`T = 0`, first check-in 08:00): 12 universes and 2 Invariants happen
  before "install"; the first witnessed universe is #13. Attendance is perfect for 112 days, so the casual "week 14" is optimistic.
- Tautological or edge-tuned: `COSMOS_C` is calibrated so steady lands on day 77 (l. 508); ×1.75 was
  chosen to clear the 0.85 ratio (result 0.81); "No cliff" max jump 22 % vs a 25 % limit; engaged
  Archives day 35.4 sits on the week-5 edge (only steady is checked); "No Extinction while away" is true by construction (the clamp).
- "Deep Time ×3: active beats idle" (91 vs 86) uses idle *without* automation, a setup that never exists
  once Deep Time is owned; with automation, away play gets 338 C/h vs 142 C/h active.
- "Managed Knots ≥ 3 %" passes on Meaning (+4.9 %) but adds only +1.3 % C/h. `--meta` still uses
  Λ tuning and the old Invariant list, yet §6 quotes it. Resonance (§5.8) is not modelled.

*Fix:* start the journey at the first session; add attendance noise (15 % missed check-ins, one missed
day a week); keep a ≥ 10 % margin on every threshold and check every profile; test the C/h ordering
(R1) and late-game presence value (R2); retire or update `--meta`.

**R7 — The Daily Anomaly does not scale.**
- It is a size-1 universe. Probe: 97 × 1.4 = **136 Constants**, against ~450 for one late universe and
  Invariant costs of 25k–170k. So it is worthless after week 1.
- "144 vs 91 /h" (§5.11) is true only in universe 1.
- Undefined: whether it runs in parallel to the main chain, gets ×1.75, or moves the Cosmos.

*Fix:* scale the reward with the current size, or pay in non-Constants (cosmetic palettes, a Witness
line, a Pattern slot, a Cosmos nudge). Define parallelism.

**R8 — Weaving's decision is shallow, and the automation copies it exactly.**
- Sustained cadence is one 2-link Thread per ~3 min (Tension cap 3, +1 per 90 s), worth +0.04 capture.
- Self-Weaving calls the **same** `smart_thread()` heuristic as the "skilled" player (sim l. 213–221,
  292–294). The "where to weave" decision is an argmin over pairs of tier products, which a one-line
  Invariant solves.
- About half of Weaving's +29 % C/h is still speed: Meaning gains only +14 % (78.1 vs 68.7).

*Fix:* give Threads node-local state the heuristic can't read: Resonance chains (model them), events
such as comet or supernova windows, and spatial topology. Run Self-Weaving at ~50 % strength. Paper-test
whether one Thread per 3 min feels like play.

### Minor

- **R9 — Stale numbers.** See the table below.
- **R10 — Contradictions:** Archives is a tier in §5.3 but an Invariant/cap lift in §5.11 and the sim.
  "By the Archives ~10^390" is really 10^420–450 (n = 10–11). Final_Goal still says Clarity ∝
  Meaning^0.5, Deep Universes 10^240, and Constants/Scars reset at stage 5. The MVP excludes
  monetization (§12) but the fake door runs in the closed test (§9). "≥ 60 % start a second universe"
  is automatic with Auto Big Bang. "Fever Lines explained when first approached" (§5.6): nobody approaches them.
- **R11 — Reset matrix gaps:** Self-Organization discovery, universe size, the Ashfall/epitaph log and
  Anomaly state are unclassified. Afterlight keeps all Invariants, so it starts at 10^450+ with full
  automation; "harder constants" is undefined.
- **R12 — Witness:** legibility "grows with every universe completed" saturates on day 0 (31
  universes); tie it to Clarity only. A steady player gets ~470 witnessed plus ~110 Ashfall-best
  epitaphs over 16 weeks from 40 fragments and 30 hand-written lines; budget 150+ fragments. The 12
  "own" words are template fragments. "witnessed" vs. "the Witness" collide. *"you like them brief"*
  judges a mode the game asks the player to play daily.
- **R13 — Mobile:** the step simulation costs ~0.27 s per simulated day in CPython; a multi-day absence
  in IL2CPP can exceed the 200 ms budget, so cache automated late universes as closed-form outcomes
  (they are presence-independent, R2). Explicitly forbid a "universe ending unwitnessed" notification;
  it would become the dominant retention lever. The design skill still lists Boil and the Light sacrifice.
- **R14 — Scope:** the full concept now has 5 tiers, 4 special Forms, Threads/Knots/Patterns,
  13 Invariants, 5 constants, Challenges, Anomaly, braid, Deep Universes, Ashfall, Observatory, the
  Letting Go and Afterlight, plus generative art and audio. The MVP is reasonable. Keep the soft-launch
  list (§14.5) from absorbing the rest.

## Numbers check (concept vs. simulator, this run)

| Claim (section) | Concept | Simulator | |
|---|---|---|---|
| U1 active length; Meaning (§5.6, §5.5) | ~55 min; 78 % | 55.7 min; 78.1 % | ✔ |
| Check-in / sloppy / stop20 Meaning (§5.5) | 62 / 57 / 53 % | 62.8 / 56.9 / 52.8 % | ✔ |
| "checks every 2 h" Meaning (§5.5) | **27 %** | 31.3 % (§5.4 says 31) | ✘ |
| C/h check-in / active / no-weave (§5.7) | 111 / 91 / 70 | 112.1 / 90.6 / 70.1 | ✔ |
| C/h every 2 h; with Deep Time ×3 (§5.7) | **63; 80** | 70.3; 86 | ✘ |
| Weaving +29 %, smart vs naive 78/65 %, shortcut 50 vs 56 min | as stated | as stated | ✔ (C/h order omitted, R1) |
| Minds 131 %, Knots 138 %, automation 31→71 %, Scars −12 % | as stated | as stated | ✔ |
| Anomaly 144 vs 91 /h, Meaning 56 % | as stated | as stated | ✔ universe 1 only (R7) |
| Universe 2→10 (§6) | 36→25 min; **122→172 /h** | 35.8→25.6 min; 118→150 /h | ✘ (and `--meta` is stale) |
| Journey table (§5.14), universes/day 18, Multiverse 19 % sooner | as stated | identical; 17.9; 18.7 % | ✔ |
| Invariant days (§5.11), steady | DSO 2, Wider Weave 3, Knotwork 4, Self-Weaving 7, Thermal 10, Deep Time 15, DT II 30 | 1.35, 1.83, 2.89, 4.55, 6.75, 10.38, 27.82 | ✘ |
| Steady Meaning week 1 / week 2+ (§5.11, §6) | ≈ 40 % / 110–125 % | 98 % / 130–136 % | ✘ |
| Late universe size at Archives (§5.11) | ~10^390 | 10^420–450 | ✘ |
| Status line: 19/19 and 7/7 pass | | 19/19, 7/7 | ✔ |

## Status of prior findings

| ID | Status | Evidence |
|---|---|---|
| v0.1 C1–C3 | **Resolved** | Rate-based heat; Light gate; objective defined (but see R1) |
| v0.1 M1 | **Resolved** for universes 2–10 (36→26 min) | Later universes grow by design |
| v0.1 M4 reward range | **Resolved** | Meaning spans 47 points |
| v0.1 M7, I1–I9 | **Resolved** | Step simulation in §11; I10 partly resolved (§16 lists what is not modelled) |
| v0.2 N1 late decisions inert | **Resolved in universe 1, regressed in the meta** | stop20 = 68 % of active; late universes are presence-independent (R2) |
| v0.2 N2 heat cliff | **Resolved** | No cliff; but heat is now too rare (R3) |
| v0.2 N3 presence punished | **Partly** | Idle = away, same Fever rules, Auto Big Bang done. Sloppy 110 > active 91 C/h; late away 338 vs active 142 C/h; Scorch can be dodged by idling |
| v0.2 N4 objective = go faster | **Partly** | Λ out of tuning; the live C/h still rewards speed (R1) |
| v0.2 N5 Weaving | **Partly** | Cut/Knot gesture fixed; Tension and topology-lite modelled; Resonance not; still half speed (R8) |
| v0.2 N6 first-hour pacing | **Resolved** | Max gap 7 min; Constants/h hidden until the first Heat Death |
| v0.2 N7 paywall too late | **Over-corrected / undefined** | Free tier ends within ~2 h, mostly while away (R4) |
| v0.2 minors | **Resolved**, except that the design skill still names Boil and the sacrifice | — |

## Top 5 actions

1. **Fix the yardstick (R1):** Meaning in-run, Constants/h on the Big Bang screen; acceleration costs heat;
   add C/h-ordering checks with a 10 % margin. Do this before the grey-box, because the grey-box asks
   whether shaping is fun.
2. **Make witnessing an act (R2):** act-based, effect-scaled bonus; the return screen witnesses the
   best Ashfall universe; automation ceiling below present play. Re-run the journey.
3. **Make heat felt (R3):** ordinary-arc heat sources, Scars that outlast an absence, a fuse that
   idling cannot dodge. Put one heat source in the grey-box and MVP.
4. **Make the simulator honest (R6, R9):** start the journey at first session, add attendance noise,
   keep margins on thresholds, check every profile, update `--meta`, refresh all stale numbers in §5–6.
5. **Settle the free tier, names and late content (R4, R5, R7):** a stage-gated free tier, renamed
   Multiverse product and Invariant, an Anomaly reward that scales, and a week 2–16 content map with
   one simulated Deep-Universe tier.
