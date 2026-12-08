# Entropile: UI, UX and gameplay improvements

Brainstorm and plan after Martin's iPhone playtest of the WebGL build (2026-12-08): *"it feels a
little bit boring. Clicking anything doesn't give real value, nothing happens on the screen after
buying something. Let the player feel their impact more. They should be proud of what they did."*

Two threads work on this. The thread *Make player actions feel impactful* owns feedback and juice
(what the Sky does after a tap, a purchase or a Thread; the tap boost; a sheet to admire what you
built). This document covers the rest: **knowing what to do next, reading the screen on a phone,
short-term goals, pacing, decisions with stakes, seeing progress, and reasons to come back.**

Everything marked **PROVISIONAL** is a rule the concept does not have yet. It is for Martin to keep,
change or drop.

## 1. What the build does today (read from the code)

| Moment | What the player sees | Problem |
|---|---|---|
| First minute | A huge exponent, era name, Light, Meaning %, Tension pips, a heat bar, a hint card | Nothing says what to aim for or what is coming |
| Buying | Cascade row: tier name, share bar, share %, a button "+1 · 12" | No effect preview: the player can't tell which buy matters (the bottleneck) or what it did |
| Waiting for Light | A disabled button | No "ready in 8 s", so waiting feels like nothing |
| Minutes 5–60 of universe 1 | The exponent ticks down; unlocks arrive as Witness lines and first-time moments | No visible next beat, no midway goals, Meaning is the only score and is hard to read |
| Heat Death | Epitaph, `meaning 62 % · constants 1.2k`, Invariants | No comparison, no record, nothing to be proud of |
| Small text | 10–12 px, grey `#5d5b66` on near-black | Contrast ≈ 3:1, under the 4.5:1 a phone in daylight needs |

The concept already asks for some of this: the Cascade panel should show "Forms to buy with Light
cost and **time-to-afford**, live Meaning and **projected Constants**" (concept §7). The build
leaves these out.

## 2. Brainstorm

Ideas collected, grouped by the goal they serve. ★ = picked for the first step.

**Knowing what to do next (onboarding clarity, short-term goals)**
- ★ A **goal strip** under the HUD: the next beat of the universe and how far it is
  ("Life · 6 Epochs"), with a thin progress bar. The concept's beat table (§5.6) is the content.
- ★ **Aims**: three small goals per universe, picked from a pool that fits what is unlocked
  (weave a chain through three tiers, keep the Long Dusk out of Fever, beat your best Meaning,
  catch a Flare, ...). Met aims light up and are listed at Heat Death. **PROVISIONAL.**
- Contextual "why" on the first disabled button ("Light comes from captured flux").
- A shorter first-run guide: one line per card instead of two.

**Feeling the effect of a choice (decisions with stakes)**
- ★ **Weakest link** marker on the Cascade row that limits Meaning (the bottleneck, concept §5.3:
  "the weakest tier is where shaping matters").
- ★ **Gain preview** on each buy button: how many Meaning points one more Form adds now
  (`UniverseSim.ProductGain`).
- ★ **Time-to-afford** on a button the player can't pay yet (concept §7).
- Flare countdown next to the Tension pips ("flare in 0:20"), so saving Tension is a visible bet.
- A Dusk forecast from Epoch 46: "the Long Dusk begins at Epoch 40, heat will rise". It is a UI
  note, not the Witness (the Witness never instructs), and it never names the radiator (§5.9: the
  first Dusk is allowed to reach Fever once).

**Seeing progress and being proud of it**
- ★ **Live projection** in the Cascade header: Meaning now and the Constants it would leave
  (concept §7).
- ★ **Records at Heat Death**: "a new best" or the change against the last universe, and the
  aims that were met.
- A pace line during the universe: "ahead of your best" / "behind your best" (needs a per-Epoch
  record of the best universe; step 2).
- Observatory marks for universes that set a record or met all three aims.

**Reading the screen on a phone (readability)**
- ★ Lift the dim grey to a contrast ≥ 4.5:1 and bring every label to at least 12 px; the buy
  buttons to 13 px.
- Larger touch targets for the dock (≥ 44 pt, concept §5.2).
- Number formatting: show Light with one decimal under 10 so early buys read as progress.

**Pacing and session hooks**
- A **"before you leave"** line in the menu: what the shape will do while away (Epochs per hour
  away, whether a Heat Death and Auto Big Bang will happen).
- Return screen: lead with the record or the best Ashfall universe, then the numbers.
- Notifications already exist (Witness voice); add "a universe set a record while you were away".
- Universe 1 is ~65 min at ×1. A first session of 10 minutes sees Planets, the first Thread and
  Life, then nothing new for ~7 minutes. Two options, both a balance change for Martin to decide:
  (a) Time Flow (present speed control) from universe 1, capped at ×2; (b) a shorter universe 1
  (lamO ×1.3, ~50 min). Not in step 1.

**Not doing** (the concept's own list, §Playtime brainstorm): daily rewards, streaks, expiring
quests, energy, a new currency, "you missed ..." notifications. Aims are per universe and never
expire on a clock; they pay nothing in step 1.

## 3. Priorities

| # | Item | Goal | Effort | Step |
|---|---|---|---|---|
| 1 | Goal strip: next beat with progress | what next, progress | S | 1 |
| 2 | Cascade: weakest link, gain preview, time-to-afford, projected Constants | stakes, clarity | M | 1 |
| 3 | Aims per universe (PROVISIONAL, pride only) | short-term goals, pride | M | 1 |
| 4 | Records and aims on the Heat Death screen | pride | S | 1 |
| 5 | Legibility pass (contrast, sizes) | readability | S | 1 |
| 6 | Flare countdown and Dusk forecast | stakes | S | 2 |
| 7 | Pace against your best | progress | M | 2 |
| 8 | Before you leave / return leads with a record | session hooks | M | 2 |
| 9 | First-universe pacing (Time Flow ×2 or shorter universe) | pacing | M + balance | decision |
| 10 | Aims pay Constants (+x % per aim) | motivation | M + balance + journey parity | decision |

## 4. Step 1 as built

### Goal strip (`PresentationLogic/Goals.cs`, `Ui/GoalsView.cs`)
Under the heat bar: the next beat of this universe from the `unlock` table in `balance.json`
(Planets, first Thread, Life, Supernovae, Self-Organization, radiators, Minds, Archives, the Long
Dusk, the Last Light, Heat Death), skipping beats this universe doesn't have, with "N Epochs" and
a progress bar from the previous beat. Beats are named in the player's words ("life awakens",
"the long dusk").

### Aims (`PresentationLogic/Aims.cs`) — PROVISIONAL
Three per universe, picked by the universe's number from a pool, only from aims whose features are
unlocked in this universe and the journey. Each aim is checked from the running `UniverseSim`
only (no new state in the core, so parity is untouched):

| Aim | Met when |
|---|---|
| nine tenths to life | 90 % of the flux reaches Life (active play gets there around Epoch 95) |
| a resonant chain | a Thread through 3 or more tiers in cascade order |
| caught a flare | a Thread is woven while a Flare is open, with the player present |
| no tier starving | every live tier holds at least 25 Forms at once |
| a cool dusk | the universe ends with no Fever at or below Epoch 40 |
| life early | half the flux reaches Life while the Epoch is still ≥ 96 |
| beyond your best | Meaning passes the best Meaning of earlier universes (from universe 2) |
| a thinking sky | Minds hold 5 % of the flux (with Minds) |
| more than it held | Meaning passes 100 % (with Minds) |
| a cool knot | a Knot tied while the Temperature is under the Haze line (with Knots) |

An aim for a feature the universe just gained (Minds, Knots) is picked first, so a new tier comes
with a goal. The thresholds are constants in `Aims.cs` (presentation only, not balance).

Met aims show in gold in the goal strip for a few seconds and fill their dot; a tap on the strip lists the aims with their hints; the Heat Death screen lists
them. They pay nothing (decision 10).

### Cascade sheet
- A header: `meaning 62 % · ≈ 1.2K constants so far` (the Heat Death formula on Meaning so far,
  times the Braid multiplier). Visible also when the sheet is collapsed.
- The row that limits Meaning gets "weakest link" and a warm outline.
- Each buy button: `+1 · 12` and below it `+2.1 %` (how much more of the flux one more Form carries
  to the end of the cascade now; `full` when it no longer helps), or `in 8 s` when the Light isn't
  there yet, from a smoothed Light income (`PresentationLogic/LightIncome.cs`). Logic in
  `PresentationLogic/CascadeAdvice.cs`.

### Heat Death
Under the Meaning line: `a new best` (gold) or `+6 pts against the last universe`, and the aims
met (`2 of 3 aims: a resonant chain, a cool dusk`).

### Legibility
Every text in the dim grey (`.lab`, `.soft`, `.link`, `.cstar-name`, `.atlas-frag`, `.pattern-meta`,
`.moment-card-aside`, ...) moves from `#5d5b66` (3.0:1 on the background `#06070c`) to `#8a8796`
(5.7:1). Labels at 11 px go to 12 px (the Sky's memory labels stay small, they are art); the buy
buttons go to 13 px. The first-time toast moves down 16 px to make room for the goal strip.

## 5. Step 2: interaction, not information

Martin after step 1 (2026-12-08): *"It is not the speed, it is the interaction with the game."* So
universe 1 stays at ~65 min (decided), and the information items planned for step 2 (Flare
countdown, Dusk forecast, pace against your best) are parked. Step 2 adds things to *do* on the Sky.
The tap boost and the feedback on every act are in the other thread's PR.

**Drifting light** (PROVISIONAL, built). While the player is present, from the first Thread on, a
light crosses the Sky about every 90 s and fades after 40 s. Drag it into a node and that tier
glows for 90 s: +6 % capture, above the cap like a Knot but with no heat. The choice is *where*
(the weakest link, or the tier a Flare is about to favour) and *when* (it only lasts 40 s). A first
hint under the light says "drag the light into a star" until three have been guided. It never
appears while away, so absence is not punished and the journey numbers are unchanged.

| Policy (universe 1, simulated) | Meaning |
|---|---|
| active (weaves, never guides) | 77.5 % |
| drifter (guides every light into the weakest tier) | 80.2 % (+3.4 %) |
| noweave | 68.7 % |

Numbers in `balance.json` (`drift_*`), rule in `UniverseSim` and `balance_sim.py`, parity case
`drifter`, check "+2…+8 % Meaning, weaving stays bigger".

Other interaction ideas, for the next steps (Martin picks):
- **Era crossroads**: at each new era, pick one of two laws for the rest of the universe.
- **Tend a node**: hold a node to charge it with Tension; it grows and captures more, then cools.
- **Catch a Flare's burst**: a Flare node bursts when woven through, scattering light to drag.

## 6. Step 3: "make it more fun" and "make the number bigger, ridiculous"

Martin, 2026-12-08: *"Make it more fun!!!"* and *"make the number bigger, more bigger … ridiculous."*

**Era crossroads** (PROVISIONAL, built). Three times per universe a card asks for a law for the rest
of the universe. Unchosen within 4 Epochs, it passes and the physics stay plain. Each side is worth
about the same (+3.5 % Meaning for always taking the first, also for the second), so the choice is
about style and risk, not a right answer:

| Crossroads | Side A | Side B |
|---|---|---|
| the first stars (Epoch 116) | **blaze**: Light ×1.5, a warmer sky (+0.05 heat) | **patience**: Forms fade 40 % slower |
| the first life (104) | **fertile worlds**: Life +4 % above its cap, +0.06 heat | **the weave**: Threads ×1.5, +1 % on Stars, Planets, Life |
| the dusk (40) | **burn bright**: Light ×1.5, Life +3 %, Dusk heat ×1.4 | **go gentle**: Dusk heat ×0.5, Light ×0.8 |

**Ridiculous numbers** (built). The falling Order exponent is bigger (100 pt, bold). Under it, in
gold, a number that only goes up: **lives lived**, 10^(Meaning so far × universe size). It counts
from 1 to ~10^93 ("4.27 trigintillion") over universe 1, and past the centillion (10^303) in the large
universes that Invariants make. It is the Meaning % as a count, so nothing in the balance changes,
and it pops each time it reaches a new word.

## 7. Open decisions for Martin
1. Should aims pay something (e.g. +5 % Constants per aim met)? Needs the journey simulator to
   model aims; until then pride only.
2. ~~Universe 1 pacing~~: decided 2026-12-08, keep ~65 min for now.
3. Keep, tune or drop the drifting light after playing it.
4. Keep, tune or drop the era crossroads; more crossroads (Minds at 80, Archives at 60) once these feel right.

## 8. Step 4: one screen, one goal (Martin, 2026-12-08: "too overloaded … no goal, no guidance … think big")

**Problem.** The main screen showed everything from the first second: the Order, era, lives lived,
Light with its rate, Meaning, Tension dots, the heat line, a "next · …" strip with aim dots, a Cascade
with a projection line, %, gains, weakest-link marks and costs, and a dock. The first-run guide was a
series of pop-up cards that explained, but the player still had to work out what to *do*. A newcomer
sees an expert's dashboard and no goal.

**Answer (PROVISIONAL, presentation only, no balance change):**

1. **The Path: one goal, always visible.** A goal card on top of the Cascade sheet (it stays when the
   sheet is collapsed) says the one thing to do next, with a count (`1/3`, `in 8 s`, `6 epochs`) and a
   thin bar. Tapping it opens the why, the universe's aims and laws, and "skip guide". A met goal
   flashes `done · …` in gold, then the next one slides in. It replaces the hint cards and the
   goal strip. Code: `PresentationLogic/GuidePath.cs`, `Ui/GoalsView.cs`.
2. **Universe 1 teaches in ten steps:** buy your first Star → tap a glowing Star (stir) → own 3
   Stars → Planets are forming (countdown) → buy a Planet → drag from a Star to a Planet (threads
   countdown first) → catch the drifting light → Life is coming (countdown) → buy Life → raise
   Meaning to 3 %. A player who is ahead skips met steps at once. With the `active` bot the Path ends
   about 11 minutes in (Epoch ~99), long before the Heat Death.
3. **Progressive disclosure.** A newcomer sees the falling Order, the era, Light, the Stars row
   (name, bar, buy button) and the goal. Each step brings in what it needs, with a `new · …` line:
   stir marks (step 2), Tension (Weave), waste heat and drifting lights (Drift), Meaning with the
   lives counter and the Cascade's numbers (Meaning), crossroads and aims (when the Path is done).
   The dock already shows only Menu in universe 1. Saves from before the Path count as done and
   see everything. Universe 2 always starts with everything visible.
4. **Show me.** The goal's target glows: the buy button and its row, a finger tapping the first
   Star, the ghost Thread from a Star to a Planet, the drifting light's hint.
5. **Guidance never stops.** After the Path the same card is an advisor that names the single most
   useful move now, in this order: choose a law (open crossroads) → catch the drifting light (into
   the weakest tier) → too hot, cut a Thread → buy the best Form the Light covers (the weakest
   link first, with its gain) → Tension is full, weave → save up for the next Form (and stir) →
   the next beat with its countdown ("Life awakens · 6 epochs", "Heat death · …").

Open for Martin: is the Path's order right, and should universe 1's crossroads at Epochs 116 and
104 stay hidden (they pass while the newcomer is still learning; the one at 40 shows)?
