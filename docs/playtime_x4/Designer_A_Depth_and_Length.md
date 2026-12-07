# Entropile — 4× playtime, Designer A: depth and length of the journey

Basis: concept v0.6, `Final_Goal_and_Stages.md`, `balance_sim.py` imported read-only. Scripts and
raw results: `long_journey.py` (3 profiles × 336 days, base and with 5 extra late Invariants),
`afterlight.py` (Afterlight journeys, 84 days), `challenges.py` (Trial rule sets). All in this
scratchpad folder.

## 1. What "playtime" means here

- **Primary: active hours** = minutes the player is present and deciding (check-ins × length), summed
  over all *authored* content: the finale **plus** the post-finale arcs. This is the number we 4×.
- **Secondary: calendar length**, tracked separately and *not* 4×. The main arc may stretch
  **≤ 1.5×** (finale week 11 → week 16 for steady); the rest comes from new layers after
  and beside it. A 4× calendar on one arc (steady finale week 38) would be a retention cliff:
  at genre D30 of 5–8 %, almost nobody would see the ending.
- **Not counted:** time away, Ashfall, app open with nothing to decide. An hour only counts if it
  holds a decision (where to weave, what to tune or inscribe, which Trial, which law).

## 2. Targets (active hours)

| Profile | Cadence | Baseline: finale / active h | 4× target: active h | Finale (new) | Afterlight II / III done | Authored calendar |
|---|---|---|---|---|---|---|
| Casual | 2 × 6 min | week 15 / **20 h** | **~80 h** (realistic 3–4×) | week 22 | week 31 / week 39 | ~9 months |
| Steady | 4 × 8 min | week 11 / **41 h** | **~165 h** | week 16 | week 22 / week 28 | ~6.5 months |
| Engaged | 8 × 10 min | week 9 / **79 h** | **~300 h** | week 13 | week 17 / week 22 | ~5 months |

Steady budget (hours added per system, vs. 41 h):

| Source | + h | How |
|---|---|---|
| Longer main arc (idea 1) | +19 | 35 more days × 32 min — only valid because ideas 2–3 fill them |
| Dimensions + Arrow of Time decisions (2, 3) | +8 | ~2 min more per check-in from week 7, through Afterlight |
| Trials constellation (4) | +18 | 21 Trials × ~50 min active incl. retries, in the side slot |
| Afterlight Cosmos II and III (5) | +50 | 2 × 42 days × ~36 min |
| Atlas of Physics (6) | +8 | deliberate off-meta tuning, mostly inside existing check-ins |
| Great Universes (7) | +12 | ~1 per week from week 7, 3–4 deciding check-ins each, deep-future eras |
| Mastery Seals + weekly seed (8) | +10 | replays for records, long tail |
| **Total** | **+125 → ~166 h (4.0×)** | |

Engaged gets the same systems at 80 min/day (≈ 3.6× without Cosmos IV; 4×+ with it). Casual
reaches 4× only if retained ~9 months; plan for 3× and treat the rest as a bonus.

## 3. Key simulator findings that shape the proposal

- **The late economy is flat.** After *Archives* (day ~39) nothing changes: steady Meaning is 147 %
  in days 56–84 *and* in days 280–308, Constants ~17.8k/day, 17.6 universes/day, constant. So any
  length added after week 6 by recalibration alone is pure padding. Every added week needs a beat.
- **Pure recalibration to 4×** (Cosmos rate ÷4): steady finale day 266 (week 38), engaged day 198,
  casual not within 48 weeks. Rejected (see §6).
- **Size-only Invariants are Clarity-neutral.** Adding 5 late Invariants (sizes up to ×5.0) moved
  the steady finale 75.0 → 75.3 days; universes/day fall 17.6 → 13.6 (still within 8–25). So late
  Invariants can be added as content beats without re-tuning the Clarity track — but they must
  change *play*, or they are just slower universes.
- **Afterlight as written is a slog.** Capture ×0.85 compounds over 5 tiers (0.85^5 ≈ 0.44): a late
  size-1 universe drops from 181 % to 98 % Meaning; the whole Afterlight journey sits at ~77 %
  Meaning (vs. 133–147 % in Cosmos I), Archives is re-inscribed only on day 43–49 even at half
  cost, and no profile finishes within 84 days. With **capture ×0.95** Meaning is ~122 %, the Echoes
  return by day 13 (steady) and the track is calibratable (below).

## 4. Ideas

**1. The Long Arc — recalibrated Clarity plus four late Invariant beats.**
What: Cosmos rate ×0.61 (0.0395 → 0.0241): finale casual day 154 · steady 112 · engaged 89
(simulated, ext variant); 40 % reveal at days 73 / 53 / 42. Weeks 6–16 get one new Invariant every
~2 weeks: *Dimensions* (~day 50), *Arrow of Time* (~64), *Conservation of Memory* (~78),
*Annealing* (~92). Because income is flat (~17.8k/day), costs are flat too: ~200k / 250k / 250k /
250k (my 300k–2M test landed them on days 55, 82, 125, 189, 296 — too sparse). Stage 7 (*The
Dimming*) moves to weeks 14–16.
Serves: decay is progress (the Cosmos still only falls through Heat Deaths); explicit reset/persist
(all four are Invariants: persist, become Echoes at Afterlight).
Hours: +19 (steady). Sim: done for pacing; each Invariant needs a modelled effect next.
Risk: padding — mitigated only if each beat changes a decision (ideas 2, 3; Memory = Echo carry-over;
Annealing = 4th Scar slot healed, which makes Knots riskier-but-recoverable). Casual week 22 is the
real cost; mitigate by giving the late Invariants real Meaning lift (+3–5 % each), which helps the
profile that shapes least, then re-run `--journey`.

**2. Dimensions — a per-universe topology choice (tuning, resets at Heat Death).**
What: 2D / 3D / 4D on the Big Bang screen. 2D: Threads cannot cross (no Knots), Resonance +50 %
per tier, cooler (Dusk heat ×0.7) — the clean, contemplative build. 4D: Threads pass through each
other, Knots cost 2 Tension but fray twice as fast, and an exotic Form *Tesseract* links
non-adjacent tiers *without* the skip leak — the hot, expert build. 3D is today's game.
Serves: every universe is different; Weaving not tapping (the topology *is* the gesture rule);
Waste Heat (4D is where expert heat lives). Hours: +5 of the +8 (bigger tuning decision, a reason
to re-weave Patterns per dimension). Sim: new setup keys `dim` → `knots`, `resonance`, `dusk_heat`,
`skip_leak`; check that 2D-careful and 4D-knotter land within ±10 % C/h of each other (a real
choice), and 4D-reckless below both.
Risk: scope (three Pattern sets, a new Form) — ship 2D and 4D only, 4D after 2D proves out.

**3. Arrow of Time — Reversal windows (the deferred "event windows", 5.8).**
What: once per universe in the Long Dusk, a node briefly runs backwards: the last 2 Epochs of that
node's share replay. A Thread through it in the window re-shapes those Epochs (Meaning takes the
better pass). Net Order keeps falling; it is a tactical local rewind, not a stop. While away the
attuned automation takes it at half strength. The Witness: *"for a moment, it remembered how."*
Serves: shape don't stop (temporary, local); respect absence (half value, never lost); gives
check-ins a target. Hours: +3. Sim: add a window at Epoch ~30 that re-credits 2 Epochs' Echo at the
better of two captures; target +2–4 % Meaning attended, +1–2 % away, never more.
Risk: a "you missed it" feeling — no notification, never shown on the return screen as a loss.

**4. Trials — a constellation of Challenge universes (side slot, never pauses the chain).**
What: 21 Trials in 7 constellations of 3, unlocked from the Braid, played in the Anomaly-style
side slot at size 1. Rules come from the simulator, not from a list; only rules that bite:
*Burned* (start with 3 Scars: late knotter 181 → 144 %), *Hasty* (Λ ×2: 73 %, 11 min),
*No Hands* (no automation: the away run climbs to h 0.74, so you must stay and cool),
*Thin Cosmos* (capture ×0.85: 98 %), *Flat* (2D only), *No Planets*. Rejected by sim as filler:
*Thin Weave* (−2 Tension: 159–164 %, almost no change), *Hot lines* (−0.10: 180 %, no change).
Each Trial has a Meaning target; a completed constellation inscribes a small sideways **Trial
Law** (e.g. one Pattern slot, an Atlas page, a Witness memory, a palette) — never Clarity,
never required for the finale. Persists forever (also through Afterlight).
Serves: Waste Heat (Burned, No Hands are heat puzzles); Λ stays out of tuning. Hours: +18.
Risk: grind / chore list — no timers, no daily limit, no FOMO; Trials stay open in every Cosmos.

**5. Afterlight as authored Cosmoi — a third prestige layer with an end.**
What: Afterlight becomes **Cosmos II** and **Cosmos III**, each with one cosmic law and a shorter
Clarity track, then the endless New Cosmos+ as today. Cosmos II *The Cold* (capture ×0.95, Fever
Lines −0.05 — not ×0.85), Cosmos III *The Folded* (Dimensions fixed per night, or Arrow events
doubled). Echoes re-inscribe at half cost. Simulated Cosmos II at Cosmos rate ×2.06: finale
casual day 60 · steady 42 · engaged 32; Meaning ~122 %, all Echoes back by day 13 (steady). Each
Cosmos ends with a short Letting Go spoken by the *new* voice (your 12 words), which grows a
line per Cosmos. Reset/persist: per §5.12 Afterlight column; Trial Laws, Atlas, Patterns persist.
Serves: prestige = heat death + Big Bang at the largest scale; skill doc rule "a new layer after
5–15 resets of the one below" — here after one full Cosmos. Hours: +50 (biggest item, cheapest
content: systems are reused, new are the law, the voice and the finale).
Risk: "same game again" — each Cosmos must change a decision (the law) and end; cap at 2 authored.

**6. The Atlas of Physics — a collection of the universes you made.**
What: each Heat Death is placed in an Atlas by tuning region (G, α, τ), Dimensions, era of death and
Meaning band: ~60 regions in 8 constellations. Filled regions light up the Invariants sky; a full
constellation lets the Witness say one memory it could not before. Ashfall fills it too.
Serves: every universe is different (rewards *varied* builds, the opposite of one optimal tuning);
the Witness never instructs (empty regions are silhouettes, no hints, no checklist text).
Hours: +8. Sim: count distinct regions a steady player fills with optimal-only tuning (expect few)
vs. a varied policy; the C/h loss of off-meta tuning must stay ≤ 15 %. Risk: completionist grind —
no power, no Clarity, never a notification.

**7. Great Universes — the deep future, once a week.**
What: from *Dimensions* on, the player may let the next main-chain universe be **Great** (×10 size):
it lasts ~1–2 days and runs past the Last Light into three new eras from real cosmology — the
*Degenerate Era* (proton decay, white-dwarf Forms), the *Black Hole Era* (Hawking flux is the only
flux), the *Dark Era* (a last photon to weave). Size-scaled Constants and Cosmos movement, so it is
Clarity-neutral per hour (finding §3); it adds a multi-day "run" loop between universe and meta.
Serves: beauty in the fall, idle accelerates decay (it is meant to run overnight); shaped vs. Ashfall
rules unchanged. Hours: +12. Sim: universe with order0 ×10 plus era modifiers; check C/h within
±10 % of normal. Risk: scope (three eras of art/audio) — ship one era per update.

**8. Mastery Seals and the weekly seed.**
What: per-universe marks kept in the Observatory (*clean Dusk*, *5-tier Resonance*, *180 %*,
*Knotted without Fever*, *a Scar healed*), plus the planned weekly-seed leaderboard of Meaning.
Serves: Waste Heat (cool play is visibly mastered); reward acts, not logins. Hours: +10 (engaged
long tail). Risk: pressure on casuals — seals are personal, never shown on the return screen.

## 5. Ranking

1. **Afterlight Cosmoi II–III (5)** — the most hours (+50) for the least new content, a real third
   layer with an end, and it fixes a measured problem (×0.85 Afterlight is a 77 % slog).
2. **Trials constellation (4)** — +18 h of new decisions beside the chain, sim-curated rules, heat
   puzzles for engaged players, Λ kept out of tuning; costs no calendar time.
3. **The Long Arc with Dimensions and Arrow of Time (1 + 2 + 3)** — ×0.61 Cosmos rate (steady
   week 16) only together with four real beats; fills the flat weeks 6–16 the sim exposes.

## 6. What I would NOT do

- **Quarter the Cosmos rate alone** (steady week 38, casual past week 48): 200+ days at a constant
  147 % Meaning — the definition of padding, and a retention cliff before the ending.
- **Raise Invariant costs or make universes longer** to stretch time: fewer Heat Deaths means less
  of the best moment, and check-ins with nothing to decide.
- **Size-only Invariants as "content"**: Clarity-neutral and invisible; each must change a decision.
- **Afterlight at capture ×0.85** as v0.6 says: it halves Meaning for a whole Cosmos.
- **Streaks, energy, timed Trials, "you missed" events, Clarity from collections or Trials**,
  paying to skip a Cosmos, ads — all break respect-absence or no-pay-to-skip.
- **A new currency per layer**: Light stays the only wallet; Trial Laws and Atlas pages are not spendable.
- **More than ~10 min per check-in**: depth, not session bloat; extra minutes must be decisions.
