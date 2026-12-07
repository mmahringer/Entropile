# Entropile v0.7 Open-Question Answers: Independent Review

Reviewed: `docs/Open_Questions_v0.7_Recommendations.md` (Q1–Q7), concept v0.7 (§4–§6, §9, §16),
`balance_sim.py` with its new hooks (`auto_seed`, `auto_cool_basic`, `BRIEF_UNLOCK`, `INSTALL_MIN`)
and `probes/oq_*.py`. My probes import the simulator unchanged. I ran single-universe probes,
`checks()` with `auto_seed = 8`, and one journey-sized probe: variant D for 112 days, plus v0.7,
seed-4 and "seed 8 without the side-slot gate" for 28 days. All three profiles were run each time.
Date: 2026-12-07.

## 1. Verdict

The main finding is correct, and it is the most useful result in the document. Before *Directed
Self-Organization*, basic automation never buys Life. Unattended universes reach 3.5–6 % Meaning,
and the casual week starves. Seeding every tier to 8 Forms fixes this. It costs nothing in
universe 1 (active, check-in, sloppy and shortcut play are identical to the decimal). It keeps
*Directed* about 5× better unattended. Rare checkers still reach Fever. Every Q5 journey number
reproduces exactly.

Several secondary claims are wrong or untested:
- The Q3 explanation of why Fever exposure falls is wrong. In the simulation, the casual player
  now sees Fever **once in three weeks**.
- The α/G check proposed in Q1 would **fail today**.
- Gating the side slot behind *Knotwork* quietly makes Brief Universes **paid-only**.
- The pay gate now arrives after **30 attended minutes** for a casual player.
- The Q7 alarm measures a beat that presence barely moves.

None of these is a reason to reject Q5. All of them need a change before the concept is updated.

| Q | Decision |
|---|---|
| Q1 Model shortcuts | **Accept with changes.** Cut τ: yes. The α/G check fails now (O1) |
| Q2 Weaving feel | **Accept with changes.** Fix the Flare duty cycle, counterbalance the order, add a digital follow-up (O9) |
| Q3 Heat exposure | **Accept with changes.** The metric is right. The mechanism, the lever order and the sim check are not (O2, O3) |
| Q4 Day-0 flood | **Accept** |
| Q5 Casual first week | **Accept the seeding rule. Change the side-slot gate and the gate timing** (O4, O5, O7) |
| Q6 Monetization | **Accept with changes.** Add windows and sample sizes, and replace one lever (O10) |
| Q7 Casual finale | **Accept "keep". Change the alarm and the lever** (O6) |

## 2. Per-question assessment

**Q1 — Model shortcuts. Accept with changes.**
- Cutting τ as a slider is right. "More Tension, faster fraying" duplicates Pinch-to-tighten. Update
  the τ row in §5.11 and §5.12.
- Accepting a balanced α/G split in the journey is fine. Unattended late play: balanced 141.2 % vs. best 141.8 %.
- The proposed check ("the best split moves by ≥ 1 step between Scarred/4D and clean/2D") is the
  right check, but it **fails today**. See O1. §5.11 says "the best split moves with Invariants,
  Scars and Dimensions". The simulator does not support that.
- Big Rip check: good and measurable. Trials check: good.
- Letting Go check: "must not be trivial" cannot be measured. Give a number (O11).

**Q2 — Weaving feel. Accept with changes.**
- The protocol, the measures and the pass lines are sensible. Median ≥ 0.4 Threads/min fits the
  intended 1 Thread per 1.5–3 min. "Do not add tapping" respects the pillar.
- Fix 1 (cadence 150 → 90 s) with an unchanged 60-s window raises the Flare duty cycle from 40 % to
  67 %. Then Flares stop being special, and this conflicts with Q1's 40 %.
- With-Flares and without-Flares sessions must be counterbalanced (half the players start without
  Flares). Otherwise learning inflates the second score.
- On paper the facilitator sets the pace, so "did waiting feel like play" is only weakly tested.
  Repeat the same pass lines in the first digital grey-box sky.

**Q3 — Heat exposure. Accept with changes.**
- `fever_seen_present` with a ≥ 60 % D7 target is measurable and correct. "Never lower the Fever Line"
  is right, and so is the Scar card.
- The stated cause ("seeded automation reaches Life, which lowers the waste share") is wrong. The
  Fever rate per present universe before *Directed* is unchanged: 12/45 = 27 % (v0.7) vs. 7/27 = 26 % (D).
  After *Directed* it is 12 % in both. The share falls because *Directed* now arrives 6 days
  sooner, and *Directed* buys radiators automatically, **also while the player is present**.
- "Every profile still sees Fever several times" is false for casual players. D casual has 1 of 10
  present week-1 universes in Fever, and 0 of 17 in weeks 2–3. Steady: 4 of 29. Engaged: 9 of 48.
- Lever 3 (a taught first Dusk that shows radiators at Haze) *lowers* Fever exposure. See O3.

**Q4 — Day-0 flood. Accept.**
- Reproduced: 36 / 33 / 32 universes on day 0, 2 / 4 / 10 of them shaped. Average Meaning
  16 / 20 / 25 % (v0.7: 4 / 8 / 14 %).
- Slowing Auto Big Bang would cut the casual player's main income. That would break "respect absence".
- Three rows plus a time-lapse of ≤ 6 universes is right. Keep numbers out of the Witness line (§5.13).
  The "36 universes" row is UI text, not the Witness.

**Q5 — Casual first week. Accept the seeding rule. Change the side-slot gate and the gate timing.**
- Root cause confirmed. With no one present from the Big Bang and basic automation only, Meaning is
  3.5 % (no Invariants), 5.2 % (*Nurseries*) and 6.1 % (+*Emergence*), with 0.4–0.7 Life Forms.
  That is 0.7–2.2 Constants per universe.
- Seeding to 8 lifts these universes to 12.7 / 15.6 / 18.1 %. *Directed* reaches 59 / 64 / 94 %, and
  seeding changes nothing once *Directed* is owned. So *Directed* keeps its value (about 5×).
- 8 is a good value. Seed 4 gives 8–12 %. Seed 12 is no better (10–19 %). In the journey, seed 4
  moves the casual *Directed* day only to 3.6.
- Universe 1 is unchanged for every present policy, with and without Time Flow. Only the rare
  checker moves: 27.6 → 29.2 % Meaning, max h 0.69 (R3 holds). `checks()`: 33/33.
- So seeding does not change active or check-in play in universe 1. It changes only universes that
  start unattended. That is exactly the target, and it keeps "reward acts, not logins".
- Problems: the side-slot gate (O4), the gate at 30 attended minutes (O5), and the Braid-gap check (O7).
- Rejecting E is right for a reason the document does not give: E's steady Fever share is 4 %,
  which fails the S4 check (≥ 5 %).

**Q6 — Monetization. Accept with changes.**
- The order (fake door → soft-launch purchase → Cosmos II) and the numeric gates are good.
- Missing: measurement windows, minimum samples, and a better lever for the 1.5–2.5 % band. See O10.

**Q7 — Casual finale in week 14. Accept "keep". Change the alarm and the lever.**
- Day 96.8 reproduces. The finale stays inside 16 weeks.
- The Braid is bought with Constants, and Constants are absence-driven by design (§5.7). In D, 6.7×
  more presence moves the Braid by only 1.4 days (20.0 vs. 21.4). The alarm would mostly measure the
  calendar. See O6.

## 3. New findings

**O1 — Major. The α/G slider's best answer does not move with Scars or Dimensions.**
Late universe, total 12.6 steps, α = 5…10:
- Unattended: the best α is 8 for clean 2D (141.8 %) and also 8 for 3 Scars + 4D (114.6 %).
- Present: the best α is ≥ 10 for both (179.1 % / 151.1 %).

The answer moves with presence, not with Scars or Dimensions. One cause: *Directed* buys radiators
and Red Dwarfs, so α's cost (Dusk heat +18 % per step) is paid by automation. Present clean 2D peaks
at h 0.09–0.12.
*Fix:* add the Q1 check now and expect it to fail. Then make α's cost reach what automation cannot
cool. Options: α also scales Knot and Thread heat, or Scars cut α's Life gain. Until then, remove
"moves with Scars and Dimensions" from §5.11.

**O2 — Major. After Q5, heat is mostly a day-0–2 experience. Casual players meet it about once.**
*Directed* cools automatically from day 1.3–2.1, even while the player is present. Fever then needs
Knots or neglect. Sim (D): casual Fever 1 time in weeks 1–3, steady 5, engaged 15. The ≥ 60 % target
is at risk exactly for the cohort it is meant to protect.
*Fix:*
1. Add a journey check: "≥ 2 present universes in Fever in week 1, every profile".
2. Test "*Directed* cools only while away; present cooling is the player's job". This keeps heat
   a present decision ("heat punishes fairly"). Rerun `--checks`.
3. Split `fever_seen_present` by sessions per day.

**O3 — Major. Q3 lever 3 works against the target.**
A taught first Dusk that shows radiators at Haze lowers Fever exposure. Careful universe-1 play
already peaks at h 0.18, and check-in play at h 0.43.
*Fix:* keep it as a comprehension aid, not as an exposure lever. Better: let the first Dusk reach
Fever once, then let the Witness notice it (no instruction) and show the radiator unlock after the
fact.

**O4 — Major. "The side slot opens with *Knotwork*" makes Brief Universes paid-only.**
*Knotwork* is the 5th Invariant, inside *The Long Dark* (§9). Non-payers never get Brief Universes,
Atlas entries, palettes or side-slot Witness memories. The document does not say so. Also, the real
bug is narrower: the journey put a Brief Universe in the very first session of install day
(`brief_days` includes day 0). Without the gate, seeding alone gives nearly the same result (casual
*Directed* day 2.2 vs. 2.1, steady 2.0 vs. 1.9).
*Fix:* open Brief Universes after the first natural Heat Death (free). Keep Trials at *Knotwork*.
In the sim, exclude day 0 from `brief_days`. If paid-only is intended, write it in §9 and §5.12.
Also classify the side slot at Afterlight: *Knotwork* becomes an Echo there.

**O5 — Major. The pay gate now arrives after 30 attended minutes for a casual player.**
Attended minutes before *Directed* is affordable (same missed check-ins as the journey):
- casual 30 (v0.7: 78);
- steady 56 (120);
- engaged 120 (180).

The casual player has 5 sessions and 3 shaped Mind universes before the €6.99 ask. That is less
than one active universe 1 (65 min). Day 2.1 is inside the target, but the day is the wrong
yardstick for a 2 × 6-min player.
*Fix:* offer the unlock when *Directed* is affordable **and** the player has ≥ 60 attended minutes
or one present Heat Death. Constants keep banking, so nothing is lost. In the closed test, log
attended minutes at the offer and break conversion down by them.

**O6 — Major. The Q7 alarm and lever point the wrong way.**
- The alarm uses the Braid day, which presence barely moves (O7). Use Clarity instead. Sim D casual:
  23.2 % on day 30, finale 96.8. Alarm if the median Clarity on day 30 for ≤ 2-session players is
  < 17 %, which projects past 16 weeks.
- The lever (unshaped weight 0.25 → 0.3) pays absence. After recalibration to steady day 77 it also
  slows engaged players.
- First lever instead: `SHAPE_REF` 0.25 → 0.20, so a short check-in reaches full weight sooner. That
  pays acts and helps short sessions most. Simulate both before choosing.

**O7 — Minor. Replace the Braid-gap check with a presence measure, not a later beat.**
Moving the check to the finale duplicates the existing "≥ 7 days apart" check. The Archives is
another Constants beat with the same problem.
*Fix:* "Clarity on day 21: engaged ≥ 1.3 × casual". Sim D: 23.3 vs. 14.7 % = 1.59×; v0.7: 2.27×.
This measures what the pillar means: acts, not Constants.

**O8 — Minor. Single-seed journeys are noisier than the margins being quoted.**
The attendance RNG depends on the `days` argument (`make_presence(profile, days + 7)`). The same
v0.7 config run for 28 days gives casual *Directed* day 7.8 (not 8.5) and Fever 36 / 19 / 17 %
(not 33 / 21 / 15). The Braid-gap check passes by 1.5 points (0.936 vs. 0.95). The document shows
"—" for the B and C Fever columns, but B steady is 0 % and E steady is 4 %, and both fail S4.
*Fix:* draw attendance from a fixed horizon. Run the gate, Fever and gap checks over ≥ 5 seeds.
Report the median and the worst seed.

**O9 — Minor. Q2 fix 1 breaks the Flare duty cycle.** Scale the window with the cadence (36 s of
90 s). Counterbalance the session order, and define "Flare used" (a Thread through the node inside
its window).

**O10 — Minor. Q6 needs windows, samples and a better middle lever.**
- Purchase rate: "bought by D14, among D7-retained players".
- Separating 1.5 % from 2.5 % needs about 2,000 D7 players per arm.
- "Move the offer earlier" has about one day of room left after Q5 (*Emergence* on day 0.4–0.8). It
  also sells *Directed* before its value has been seen. Replace it with a better offer screen (show
  the player's own away Meaning, ~16 %, beside what *Directed* gives, ~60–90 %) plus the €4.99 test.
- Cosmos II: "≥ 25 % of buyers reach the Braid within 35 days of purchase" (sim: day 20–21).
  Set the buyer D30 bar relative to non-buyers (e.g. ≥ 2×), not at a flat 15 %.

**O11 — Minor. Classification and measurability gaps.**
- §5.12 still lists τ.
- The side slot needs a row once it is tied to an Invariant (O4).
- Letting Go check: "the final universe's Meaning differs by ≥ 15 % between the best-24 and a
  random-24 choice of past universes". Otherwise the score is decoration.

## 4. Numbers check

| Claim (document) | Reproduction | OK? |
|---|---|---|
| Unattended pre-*Directed* 3.5–4.6 %, 0.4 Life Forms | 3.5 / 5.2 / 6.1 % (none / *Nurseries* / +*Emergence*), L 0.4–0.7 | ✔ (range slightly wider) |
| 0.7–1 Constant per universe | 0.7–2.2 | ≈ |
| *Directed* 80 % vs. seeded 16 % unattended | 59–94 % vs. 12.7–18.1 % | ✔ |
| U1 rare checks: idle Meaning 29 %, max h 0.69 | 29.2 %, 0.69 | ✔ |
| Seeding leaves present U1 play unchanged (implied) | active / check-in / sloppy / naive / shortcut identical, also with Time Flow | ✔ |
| `--checks` 33/33 with D | 33/33 | ✔ |
| D: *Directed* day 2.1 / 1.9 / 1.3 | 2.06 / 1.90 / 1.28 | ✔ |
| D: casual week-1 Meaning 76 % | 76 % | ✔ |
| D: Braid 21.4 / 20.9 / 20.0; Archives 43.8 / 43.1 / 41.9 | identical | ✔ |
| D: finale 97 / 77 / 64 at `COSMOS_C` 0.0507 | 96.8 / 77.0 / 64.4 | ✔ |
| Fever week 1: 33/21/15 → 10/14/19 % | 10 / 14 / 19 % (D); v0.7 36/19/17 % on another RNG stream | ✔ (± 4 pts noise) |
| Fever falls because seeding reaches Life | pre-*Directed* rate 27 % → 26 %; post 12 % → 12 % | ✘ (O2) |
| "Every profile still sees Fever several times" | casual 1 (week 1), 0 (weeks 2–3) | ✘ |
| Day 0: 32–36 universes, 16–25 % Meaning | 32–36, 16.4 / 19.6 / 24.6 % | ✔ |
| Braid gap engaged vs. casual 6.5 % | 6.4 % | ✔ (1.5 pt above the limit) |
| Balanced α/G is adequate | balanced −0.6 pt vs. best (unattended) | ✔ |
| Best α/G split moves with Scars or Dimensions (§5.11; proposed check) | α 8 for both (unattended), ≥ 10 for both (present) | ✘ (O1) |
| Free tier ends days 1.3–2.1 | yes; that is 30 / 56 / 120 attended minutes | ✔, but see O5 |

## 5. Top actions

1. **Adopt the seeding rule (Q5 D)** in §5.4, with the root-cause note. It is sound and costs
   nothing in universe 1.
2. **Do not gate Brief Universes behind *Knotwork*.** Open them after the first natural Heat Death.
   Fix the day-0 Brief bug in the sim, and rerun the journey (O4).
3. **Add an attended-minutes floor to the unlock offer** (≥ 60 min or one present Heat Death), and
   log it in the closed test (O5).
4. **Re-examine heat after day 2:** add the "≥ 2 Fever universes in week 1" check, test "*Directed*
   cools only while away", and drop lever 3 as an exposure lever (O2, O3).
5. **Run the α/G check now.** Give α a cost that automation cannot cool, or remove the claim (O1).
6. **Replace the Braid-gap check with Clarity on day 21, and the Q7 alarm with Clarity on day 30.**
   Try `SHAPE_REF` before raising the unshaped weight (O6, O7).
7. **Make journey checks multi-seed** with a fixed attendance horizon before quoting margins under
   5 points (O8).
