# Entropile — Game Concept

**An incremental where the numbers go down.**

| | |
|---|---|
| Genre | Incremental / idle, ambient strategy |
| Platform | iOS & Android (Unity), PC/Steam later |
| Session | 2–7 min check-ins; universes of ~45–75 min early, multi-hour *Deep Universes* late |
| Audience | Idle/incremental fans (Antimatter Dimensions, Universal Paperclips, Cell to Singularity players), ambient/cozy game players, science-curious adults |
| Business model | Free to start, one-time unlock of the full Multiverse, cosmetic packs, no ads |
| Status | Concept v0.5 — open questions answered and simulated (growing universes, witnessing bonus, skip-leak heat, Daily Anomaly); 19/19 universe checks and 7/7 journey checks pass |

---

## 1. Pitch

You begin with a vast, perfect universe — 10^120 units of pure **Order** — and everything
is falling apart. Idle time speeds up the decay. Your upgrades don't slow it down; they
**shape** it: dying stars become planets, planets become life, life becomes minds that
remember. A prestige is the **Heat Death**, followed by a new Big Bang with different
physical constants.

> **Hook:** You're not waiting for *more*. You are steering a decline — and it looks beautiful.

## 2. Design pillars

1. **Decline is progress.** The main number falls. That fall is the clock, the progress
   bar and the spectacle — never a fail state.
2. **Shape, don't stop.** The player never fights entropy; they choose what it becomes.
   Every decision is about *where the flow goes*.
3. **Beauty in the fall.** Each order of magnitude lost changes the sky. Color, sound and
   motion are the reward; numbers are the language.
4. **Every universe is different.** Prestige changes the rules of physics, not just
   multipliers. Each run is a new build.
5. **Respect absence.** Leaving is a strategic act ("set the shape, then let it fall"),
   and coming back is always a story worth seeing. Absence is never punished with an
   Extinction.

## 3. Player fantasy

A quiet, cosmic gardener at the end of time. Not a god who creates from nothing, but one
who guides what's left. The emotional tone: melancholic, awe-struck, gentle — the feeling
of watching embers or a sunset, with the satisfaction of a well-tuned machine.

## 4. Core loops and the player's objective

| Loop | Duration | What the player does |
|---|---|---|
| Moment | seconds | Spend **Light** on **Forms**; **weave Threads** that accelerate and direct decay; watch the Temperature |
| Session | 2–7 min | Reach new Epochs and unlocks, fix leaks, **set the shape before leaving** |
| Run (Universe) | ~45–75 min early | Ride the decline from 10^120 to 10^0 through the eras (5.6) |
| Meta (Multiverse) | weeks | Convert **Meaning** into **Constants**; tune physics (resets) or inscribe **Invariants** (persist) |
| Journey | ~10–12 weeks | Bring the **Cosmos** to rest / make the Witness clear, then **the Letting Go** (5.14) |

### 4.1 The objective

Within a universe the player maximizes **Meaning** — *how much of the falling universe became
life* (5.5). Across universes the player maximizes **Constants per hour**, which is shown live
together with the projected prestige reward. This makes both quality (Meaning) and pace
(Weaving, offline time, bold constants) matter, and gives every decision a clear yardstick.

## 5. Core systems

### 5.1 Order — the falling number

- Every universe starts with **Order (Ω)** at 10^120 (a nod to the cosmological-constant
  problem). Order decays exponentially: `dΩ/dt = −λ·Ω`.
- Shown primarily as its exponent: a large, elegant **"10^87"** counting down. Each integer
  step is an **Epoch** — the run's natural progress bar (120 Epochs per universe).
- The decaying amount per second is the **Flux** — the raw stream every system draws on.
- **Every Epoch counts equally.** Because decay is exponential, almost all absolute energy is
  released in the first Epoch. All gameplay measures (Light, Meaning, Temperature) are
  therefore defined as *shares of the current flux*, never as absolute amounts. Epoch 40
  matters as much as Epoch 119.

### 5.2 The Sky — what the player touches

The universe holds ~10^100 stars; the screen shows **12–30 nodes**, each an aggregate that
represents a share of its tier:

| Node | Represents | Look |
|---|---|---|
| **Nebula** | A share of remaining Order | Soft, drifting gas clouds |
| **Cluster** | A share of Stars | Groups of bright points |
| **System** | A share of Planets | A star with visible orbits |
| **Biosphere** | A share of Life | A planet glowing with bioluminescence |
| **Mind** *(universe 2+)* | A share of Minds | Thin network lines between Systems |

- Nodes appear, merge and fade as tier stocks change; they drift slowly (never faster than
  a finger can follow) and have a minimum touch size of 44 pt.
- Max ~24 nodes visible on phones; the layout reserves the lower 40 % of the screen for the
  Cascade panel handle and keeps nodes in the upper area.

### 5.3 The Cascade — shaping the decay

Decay flows down a cascade of tiers. **Every tier lives on the timescale of an Epoch**: the
stars born from an Epoch's gas burn out within that Epoch, its worlds erode, its life passes.
Nothing carries over from Epoch to Epoch except what the player has built — so **every
Epoch's flux has to be shaped again**. (v0.2 let Stars and Planets outlive Order; the cascade
then ran on old stock and nothing after minute 13 mattered — review N1.)

| Tier | Captures flux from | Unlocks (universe 1) | Decays into |
|---|---|---|---|
| **Stars** | Order (primordial gas) | start (3 free Forms) | Stellar ash |
| **Planets** | Dying stars | Epoch 116 (≈ 2 min), 3 free Forms | Eroded worlds |
| **Life** | Planets | Epoch 104 (≈ 8 min), 3 free Forms | Fossils |
| **Minds** | Life | Epoch 80, from universe 2 (Invariant *Emergence*) | Memories |
| **Archives** | Minds | Deep Universes | — (preserve memory past Heat Death) |

The share of the falling Order that reaches each tier is the product of the capture
efficiencies above it: Stars `ηS`, Planets `ηS·ηP`, Life `ηS·ηP·ηL`. The weakest tier is the
bottleneck — that is where shaping matters.

```
η_tier = cap × (1 − e^(−k · Forms / D(epoch)))  + Thread bonus,  then heat penalty
D(epoch) = 1 + (120 − epoch) / 120      the universe grows colder and thinner: structure gets harder
cap      = 0.97  (Life: −0.04 per Heat Scar)
```

- **Forms age.** Like everything, Forms fade: each loses ~1.5 % per Epoch (×2 in Fever). Together
  with rising difficulty this creates a gentle **maintenance economy** — a cascade left alone
  slowly degrades and must be re-shaped. Stopping all purchases at minute 20 costs ~30 % Meaning.
- Flux a tier doesn't capture becomes **Waste Heat** (5.9). The decay of the *last unlocked* tier
  is natural ash/fossils, not waste.
- Special Forms: *Supernovae* (burst capture, seed Systems fast), *Red Dwarfs* (Long Dusk: star
  capture that ignores difficulty — the late-game engine), *Black Holes* (absorb heat, return
  Hawking flux), *Radiators* (cooling).

### 5.4 Light and Forms — the economy

**Light** is the only wallet. It is the glow of captured flux; its income measures *how well
the universe is shaped*, not how big it is:

```
Light per universe-second = (base starlight + Σ_tier weight × share reaching the tier)
                            × (1 + 6 % per Form owned)
Light per Epoch           = Light/s × seconds per Epoch
```

Because Light is earned per *universe* second, a faster universe (high Λ, accelerating
Threads) leaves less Light per Epoch to shape with — speed has a quality cost.

- Every Form costs Light, growing ×1.11 per Form owned in that tier: the "wait → buy" rhythm.
  Aging makes owned Forms slowly cheaper again, so the economy settles into a maintenance
  equilibrium instead of running dry or running away.
- **Paying in what remains — as theme, not ledger.** Buying a Star Form visibly draws a wisp out
  of a Nebula and the falling exponent flickers. (v0.2's 0.4 % Order sacrifice was numerically
  invisible — 0.002 Epochs — so it is now presentation only.)
- **Self-Organization** (≈ Epoch 86, ~17 min into universe 1): automation buys the *cheapest*
  affordable Form every 30 s, also while away. Manual buying targets the bottleneck and is
  clearly better (it is the difference between the check-in and the rarely-checking player).
  Once discovered, Self-Organization runs **from the Big Bang in every later universe** — otherwise
  universes that begin while the player is away reach only ~2 % Meaning (journey simulation).
  While away it keeps pace with the faster clock (interval ÷ √offline speed).
- **Automation Invariants make away-universes richer**: *Directed Self-Organization* buys for the
  bottleneck (up to 3 Forms per tick), *Self-Weaving Patterns* re-weaves the weakest link while
  away. Together they lift a rarely-checking player from 31 % to 71 % Meaning. Manual play stays
  ahead through Knots, Thread placement and buying every moment.

### 5.5 Meaning, Echo and the prestige reward

- **Echo** is the only number that only goes up: it grows by the *share of current flux that
  reaches Life* (Minds count extra from universe 2), per Epoch passed. Scale-free: every Epoch
  contributes equally.
- **Meaning** = Echo ÷ 120 Epochs, shown as a percentage: *"62 % of this universe became life."*
  The ceiling in universe 1 is ≈ 79 % (capture cap, and no Life in the first 16 Epochs).
- **Minds make Meaning exceed 100 %** (universe 2+, *Emergence*): what Minds capture of Life's
  passing counts again as memory — *"a universe can mean more than it held."* Simulated active
  play: 131 % with Minds, 138 % with managed Knots on top.
- Simulated universe 1 Meaning by play style: active 78 % · check-in every 15 min 62 % · app
  open but acting every 5 min 57 % · stops buying at minute 20 53 % · checks every 2 h 27 %.
  Quality now has a 50-point range (v0.2: 7 points — review M4).
- At Heat Death, **Constants = C₀ × Meaning^0.7 × multipliers**. Constants per hour is shown
  only after the first Heat Death (onboarding, review N6).

### 5.6 Eras and the first hour

Universe 1 runs ~55 min of active play (≈ 0.5 min per Epoch). Something new arrives at least
every ~7 minutes (simulated, active play):

| Min | Epoch | New | Era |
|---|---|---|---|
| 0 | 120 | Nebulae, Stars, Light, first Forms | Primordial Light |
| 2 | 116 | Planets | Stellar Age |
| 4 | 113 | First Thread (guided), Tension | Stellar Age |
| 8 | 104 | Life — first living world | Age of Worlds |
| 14 | 92 | Supernovae | Age of Worlds |
| 17 | 86 | Self-Organization; Fever Lines explained when first approached | Age of Worlds |
| 20 | 80 | Radiators | Age of Worlds |
| 25 | 68 | Vent Threads | Age of Worlds |
| 31 | 55 | A comet (one-time event: a free burst of Order to shape) | Age of Worlds |
| 37 | 40 | Red Dwarfs | The Long Dusk |
| 44 | 25 | Black Holes | The Long Dusk |
| 51 | 10 | Last Light — Fever Lines disarmed, Heat Death sequence | The Last Light |

From universe 2 the *Age of Minds* (Epochs 80–40) replaces the late Age of Worlds.

### 5.7 Idle accelerates decay — presence and absence are both fair

- **While the player is away, universe time runs ×2** (upgradable via *Deep Time*). An app that is
  open but untouched for 60 s counts as away — leaving the sky on screen as ambient art is
  treated exactly like closing the app (review N3).
- **The same rules apply online and away**: Temperature, Fever penalties and Form aging work
  identically. Only **Scorch** differs: while away, Temperature is held just below the Scorch line —
  absence never causes an Extinction. Present players get a 2-minute fuse with a visible warning
  before an Extinction, so they can always react.
- **Auto Big Bang**: when a universe dies while the player is away, the next one begins with the
  last tuning (and, with *Self-Weaving Patterns*, the saved Threads). A night chains several
  universes instead of ending one and idling for hours.
- **Universes grow (v0.5).** Each inscribed Invariant makes every later universe larger:
  Order starts at 10^(120 × (1 + 0.25 n)) for n Invariants, and its Constants and Cosmos effect
  scale with that size. Late universes last ~1.3 h instead of minutes, so the flood of v0.4
  (~50–80 universes/day) becomes **~18 per day** (simulated steady player, weeks 15–16).
- **Witnessed universes.** A universe the player looked in on at least once is **witnessed**:
  it gets the Heat Death ceremony and an epitaph, earns **Constants ×1.75**, and moves the Cosmos
  fully (5.14). Unwitnessed universes earn normal Constants (absence is never punished, only
  presence rewarded) and move the Cosmos at 25 %. They are summarized as **Ashfall** — one line
  on the return screen and in the Observatory (*"6 universes passed while you slept"*); the best
  of them still receives an epitaph, so nothing good goes unremembered.
- **The witnessing moment.** Late in the game a check-in is mainly a choice of *which* running
  universe to witness and how to shape it — the contemplative endgame is intended. Saved
  **Patterns** are the long-term skill: a better Pattern raises every away universe.
- Simulated (journey): engaged players reach the Multiverse **19 % sooner** than casual players
  (day 16.7 vs. 20.5) — attention now has an economic edge, absence still costs nothing.
- Simulated universe 1, Constants per hour: check-in every 15 min 111 · constant active play 91 ·
  active without Weaving 70 · checks every 2 h 63 (80 with *Deep Time* ×3 — still below active).
- **Return screen — "While you looked away…"**: a short time-lapse of the sky with Epochs
  passed, universes ended, Meaning gained — and one line from the Witness (5.13).

### 5.8 Weaving — active play without tapping

Active play shapes the universe through **Weaving**: the player draws **Threads** of bent
spacetime through the sky, linking nodes into chains. It is a calm, deliberate gesture —
closer to drawing a constellation than to tapping. The question is ***where*** to weave, not
*whether*.

**The gesture**
- Press on a node, drag through other nodes, release. The ordered chain becomes a Thread.
  Snap-to-node with generous hit areas; the sky pans with one thumb so every node is reachable.
- **Cut**: long-press a Thread and drag it off the sky. (Crossing a Thread while drawing never
  cuts — it creates a Knot from universe 3 on. This resolves the v0.2 gesture conflict, N5.)
- Pinch on a Thread to tighten it (faster, shorter-lived) or loosen it (slower, longer-lived).

**What a Thread does**
- **Adds capture** (+0.04 η at full strength) to every tier it links. A Thread through the two
  weakest tiers lifts the bottleneck — weaving where the cascade is weakest beats weaving
  anywhere (simulated: 78 % vs. 65 % Meaning).
- **Threads that start at a Nebula accelerate Order** (+10 % each): Epochs pass faster, but less
  Light is earned per Epoch. Speed is a choice with a cost, not a free fast-forward.
- **Resonance**: Threads that follow the cascade order (Nebula → Cluster → System → Biosphere →
  Mind) gain a multiplier per correct link; skipping a tier **leaks Waste Heat** (+0.12 to the waste share per skipping Thread). Simulated:
  a shortcut weaver finishes 6 min sooner (50 vs. 56 min) at slightly lower Meaning (76 vs. 78 %)
  but runs into Haze (h 0.31) — the second, ordinary way players meet heat besides Knots.
- **Knots** *(universe 3+, Invariant Knotwork)*: crossing Threads form a Knot (costs 3 Tension):
  +0.06 capture on **every** tier, *above* the normal cap — the only way past the ceiling — plus a
  lot of heat (+0.45 to the waste share). Knots fray (half-life ~8 min). Simulated: a player who
  knots only while cool and cuts Knots when hot gains ~5 % Meaning and stays in Haze; a player who
  spends all Tension on Knots overheats, ends lower and suffers an Extinction. **Knots are how
  engaged players meet the heat system.**

**Limits**: **Tension** — each link costs 1, cap 3 (+1 per 90 s, upgradable). Threads **fray**
(half-life ~10 universe-minutes). Weaving never stops decay.

Simulated value: Weaving adds ~29 % Constants/hour over the same active play without it.
Patterns (saved layouts) re-apply a design in one gesture. Accessibility: sequential node
selection gives the identical effect.

### 5.9 Waste Heat — the punishment

All flux a tier fails to capture becomes **Waste Heat**. **Temperature** is the smoothed share of
current flux turning into heat, reduced by cooling:

```
h = smoothed( waste flux / total flux ) × radiator cooling        0 … 1, smoothing ≈ 2 min
```

| Line | Temperature | Effect (identical online and away, except Scorch) |
|---|---|---|
| **Haze** | h ≥ 0.25 | Sky dims, red haze, the Witness notices. A warning |
| **Fever** | h ≥ 0.50 | Capture falls gradually with heat (up to −50 % at h = 1); Forms age twice as fast; Tension regen halved |
| **Scorch** | h ≥ 0.70 for 2 min while present | **Extinction Event**: 40 % of Life Forms lost, Threads touching Life snap, a Heat Scar. Never while away |

- **Graded, not a cliff**: the capture penalty is linear and capped, so heat cannot run away. In
  simulation every ±20 % parameter change moves results smoothly (v0.2: a 5 % change dropped
  idle Meaning from 74 % to 17 % — review N2).
- **Playtest target (v0.5)**: ≥ 60 % of players see Fever at least once in week 1. If fewer do,
  lower the Fever Line to 0.45.
- **Heat Scars**: each Extinction leaves a Scar that persists through Heat Death and lowers the
  Life capture cap by 0.04 — it hurts every player, engaged or not (3 Scars ≈ −12 % Meaning).
  Max 3; a clean universe heals one; *Annealing* heals one more. Never sold.
- **Cooling tools**: Radiator Forms, Vent Threads, Black Holes (and high Λ in Challenge universes).
- Simulated: engaged play stays below Haze; an app left open with rare actions sits in Fever and
  loses ~27 % Meaning; nobody suffers an Extinction without ignoring a 2-minute warning.
  Extinctions are reserved for risky play — Knots, tier-skipping, aggressive constants.

### 5.10 Heat Death — prestige

- When Order drops below 10^0 the last stars go out. After the first natural Heat Death, an
  early **Big Rip** (reduced reward) is available from the Age of Worlds on.
- Heat Death is a cinematic: lights fade one by one, the music resolves, and the Witness
  writes the universe's **epitaph**. Then: silence, a single point, a new **Big Bang**.

### 5.11 Constants — new physics each Big Bang

Constants have **two uses**, and that choice is the heart of the meta game:

1. **Tuning (resets every universe).** Your Constants form a *tuning budget*: it limits how far
   from neutral the sliders may be pushed in total. Tuning is not consumed — at Heat Death all
   sliders return to neutral and the full budget is free to redistribute.
2. **Inscribing (permanent).** You can permanently *inscribe* Constants into an **Invariant** —
   a law of physics that holds in every future universe. Inscribed Constants leave the tuning
   budget forever. Strong permanence vs. flexible power.

| Tunable constant | Higher value | Lower value |
|---|---|---|
| Gravity (G) | Stars form fast, burn short | Slow, long-lived stars, more Planets |
| Fine-Structure (α) | Rich chemistry → more Life capture | Simple chemistry, sturdier Planets |
| Thread Tension (τ) | More Tension, Threads fray faster | Fewer, longer-lasting Threads |
| Dimensions *(late)* | 3 default; 2 or 4 unlock exotic Forms | — |
| Arrow of Time *(late)* | Brief local reversals (rare event) | — |

**The Cosmological Constant Λ is not a tuning slider** (decision v0.4). Faster expansion dilutes
matter (capture cap × Λ^−0.25) and leaves less Light per Epoch. In every simulated journey a
speed-tuned player lost on *both* Constants and Clarity — a trap, not a trade-off. Λ instead
belongs to **Challenge universes** and **Daily Anomalies** ("a brief universe": Λ ×1.5,
Constants ×1.4), where its pressure is the point. Simulated: an Anomaly yields 144 Constants/h
vs. 91 for a normal universe at lower Meaning (56 vs. 78 %) — worth playing once a day, never a
replacement for the main universe.

**Invariants** — the journey simulation inscribes them in this order (steady player, day of
inscription): *Stellar Nurseries* (more starting Forms, day 0.2) · *Emergence* (Minds, day 0.4) ·
*Directed Self-Organization* (day 2) · *Wider Weave* (+1 Tension, day 3) · *Knotwork* (Knots,
day 4) · *Self-Weaving Patterns* (day 7) · *Thermal Inertia* (Fever Lines +0.05, day 10) ·
*Deep Time* (away ×2.5, day 15) · **Multiverse** (stage 5, lifts the 40 % Clarity cap,
Constants ×1.5, day ≈ 19) · *Deep Time II* (away ×3, day 30) · **Archives** (stage 6, lifts the
80 % cap, day ≈ 40). Day numbers are from v0.4/v0.5 runs (steady player). Also: *Conservation of Memory*, *Annealing* (heals one extra Scar).
*Deep Time* is a trade-off, not a pure buff: more universes per day, slightly lower Meaning each.

**Meta progression: universes get richer, then deeper.**
- *Richer*: Minds, Knots and automation Invariants. Simulated steady player, average Meaning per
  universe: week 1 ≈ 40 % → week 2 onward ≈ 110–125 %, mostly from away-play automation.
- *Deeper*: every Invariant enlarges the universe (5.7); by the Archives a universe starts near
  10^390 and lasts over an hour. Deep Universes with extra tiers build on this (tiers not yet
  simulated).

Later meta layers: **Multiverse** (run several universes and braid their Echo) and **Challenge
universes** (e.g. no Planets, Λ fixed at maximum).

### 5.12 What resets and what persists

| Element | At Heat Death | At Multiverse reset |
|---|---|---|
| Order, tier stocks, Forms, Light | resets | resets |
| Temperature, Threads, Knots, Tension | resets | resets |
| Era, Echo/Meaning of the run | resets (→ Constants) | resets |
| Tuning of constants (G, α, τ …) | resets to neutral, budget refunded | resets |
| Constants budget (uninscribed) | persists | resets (→ Multiverse currency) |
| Cosmos / Clarity | persists | persists (resets only in Afterlight / New Cosmos+) |
| Archives | persist | persist |
| Heat Scars | **persist** (heal through clean universes) | cleared — *by design: a new multiverse forgets its wounds; the Witness does not* |
| Echo carry-over (*Conservation of Memory*) | partly persists | resets |
| **Inscribed Invariants** | **permanent** | **permanent** |
| Saved Weave Patterns | **permanent** | **permanent** |
| Observatory, the Witness's memory, cosmetics, achievements, settings | **permanent** | **permanent** |

Design intent: **resetting things** give each run a fresh shape and a fast early game;
**persisting things** make every universe a chapter of one story — both the gifts
(Invariants, Patterns) and the wounds (Scars). The Big Bang screen shows "What will remain".

### 5.13 The faint narrator — the Witness

A single, barely-there voice accompanies the decline: **the Witness**. It writes short lines
of text at the edge of the sky — small, lowercase italic serif at ~35 % opacity, fading after a
few seconds. It is never a tutorial and never gives orders; it observes.

**Faintness as progression.** The first three lines in a new player's first universe are fully
legible, so the voice is clearly intentional. Then it starts to slip — words go missing
(*"…was… so much light…"*) — *"the voice is losing you."* It grows clearer again with every
universe completed, with *Conservation of Memory*, with Minds alive in the current universe,
and with Archives. A player who invests in memory literally hears the voice more clearly.

**Rules of voice**
- At most one line every ~3 minutes of active play; never during menus or purchases.
- Max ~12 words. No exclamation marks. No numbers except in epitaphs.
- Speaks of the universe as something loved and passing; gentle, occasionally dry humor.
- Remembers across resets (past constants, extinctions, scars, epitaphs) and refers to them.
- Never tells the player what to do. Hints only ever appear in fully legible lines, so nobody
  has to catch fading fragments.
- Can be turned off or set to "clear" (full legibility) in settings.

| Trigger | Sample line |
|---|---|
| First Big Bang | *"…light. everywhere. it won't last."* |
| First Star Form | *"you didn't stop it. you gave it somewhere to go."* |
| First Thread woven | *"pull gently. everything wants to fall the same way."* |
| First life | *"something here is looking back."* |
| Haze reached | *"it's getting warm. warmth forgets things."* |
| Extinction Event | *"they were small. they were trying."* |
| Scar carried into new universe | *"this one remembers being burned."* |
| Returning after a long absence | *"so much happened. let me show you."* |
| Clean universe (Scar healed) | *"cool, quiet, whole."* |
| Big Rip (early prestige) | *"too soon. but you knew that."* |
| A brief universe (high-Λ Anomaly) | *"you like them brief."* |
| Last Light | *"nearly everyone has gone home."* |

**Epitaphs.** At each Heat Death the Witness writes an epitaph from the run's data (constants,
Meaning, extinctions, longest-lived world):

> *here lay a universe of heavy gravity and short, bright stars.
> a third of it became life. it was enough.*

Epitaphs are built from **~40 template fragments** (constants, Meaning, Scars, longest-lived
world) plus **~30 hand-written lines** reserved for special runs (first Mind, a clean universe
after three Scars, the first Extinction, Meaning above 150 %). Witnessed universes and the best
universe of each Ashfall get one. In the Letting Go the player assembles a **12-word epitaph**
from their own past epitaphs — the only one the player writes.
Epitaphs are stored in the Observatory and can be shared as images with the universe's seed.

**The mystery.** Who is the Witness? Hints accumulate across universes; at the Multiverse layer
the Witness quotes the player's first epitaph verbatim — it is the accumulated Echo of every
universe the player has shaped, the only thing that has ever survived a Heat Death. Its Clarity
is the long-term progress track, and letting it go is the ending (5.14).

### 5.14 Final goal — bring the Cosmos to rest, let the Witness go

Full design: `docs/Final_Goal_and_Stages.md` (result of a two-designer brainstorm).

- **The Cosmos** is the multiverse's own Order, starting at 10^120. Each Heat Death lowers it by
  `0.0455 × size × Meaning × w` Cosmic Epochs — `size = 1 + 0.25 n` (n Invariants, 5.7),
  `w = 1` for a witnessed universe and `0.25` for an unwitnessed one. Only well-shaped,
  *witnessed* universes really move it. Read the other way, the same value is the Witness's **Clarity %** = (120 − log10 Cosmos) / 120. One number: as the
  multiverse runs down, its memory becomes clearer. Soft caps: 40 % until the *Multiverse*
  Invariant, 80 % until *Archives*.
- **Simulated journey** (`balance_sim.py --journey`, 16 weeks, three daily check-in schedules):

  | Player | Check-ins | Witnessed/day | Multiverse | Archives | Clarity 40 % | 80 % | Letting Go |
  |---|---|---|---|---|---|---|---|
  | Casual | 2 × 6 min | 2.0 | day 20.5 | day 43.1 | day 43 | day 79 | **day 97** (week 14) |
  | Steady | 4 × 8 min | 4.2 | day 18.9 | day 39.9 | day 35 | day 63 | **day 77** (week 11) |
  | Engaged | 8 × 10 min | 8.3 | day 16.7 | day 35.4 | day 26 | day 47 | **day 57** (week 8) |

  The witnessing bonus gives attention an economic edge (Invariants up to 4 days sooner); the
  story's pace still depends most on how often the player looks in.
- **The Letting Go** (opt-in, at 100 % Clarity): a final universe at 10^120 whose nodes are the
  player's best past universes (≤ 24), labelled with their epitaphs; Scars return as hot nodes.
  Offline runs it to Epoch 10, then it pauses — the Last Light plays only with the app open. The
  Witness speaks one clear line per Epoch and fades; the player chooses 12 words from their own
  epitaphs. The ending's score is the Meaning of this final universe.
- **Afterlight** (endless): New Cosmos+ with harder constants and a fresh Clarity track; the 12
  words name the player's first self-authored Invariant and become the first line of a new voice.

| # | Stage | When | Introduces |
|---|---|---|---|
| 1 | Spark | Universe 1, 0–10 min | Cascade, Light, Forms, first Thread |
| 2 | The Fall | Universe 1, 10–75 min | Life, Temperature, first Heat Death; the Cosmos appears dimly |
| 3 | Clay | Universes 2–8, days 1–5 | Tuning vs. inscribing, Minds, Big Rip (free tier ends) |
| 4 | Wounds & Craft | Weeks 1–3 | Cross-reset Scars, Knots, Patterns, Challenges |
| 5 | The Many | Weeks 3–5 | Multiverse braid, the reveal, Clarity % labelled |
| 6 | Deep Time | Weeks 5–9 | Deep Universes, Archives |
| 7 | The Dimming | Weeks 9–11 | Dimmer Big Bangs, the Witness's goodbyes (no budget cuts) |
| 8 | The Letting Go | ~Weeks 10–12, opt-in | Final universe of memory |
| ∞ | Afterlight | Endless | New Cosmos+, the new voice |

## 6. Progression & pacing targets

Checked with `.claude/skills/idle-economy-math/scripts/balance_sim.py` — run `--checks` (19 design
targets, all passing), `--journey` (7 journey targets over 16 weeks, all passing) and `--meta 10`:

| Milestone | Target | Simulated |
|---|---|---|
| First Form bought | < 10 s | ✔ (starlight + 3 free Forms) |
| Planets / first Thread / Life | ~2 / ~4 / 8–12 min | 2.2 / 3.9 / 8.2 min |
| First automation (Self-Organization) | ~15–20 min | 16.9 min |
| Largest gap between new content, first hour | ≤ 15 min | 7 min |
| First Heat Death | 55–90 min | active 56 · check-in 39 · rare checks 38 min (auto-chained) |
| Universe 2 → 10 (check-in play) | faster each time | 36 → 25 min; Constants/h 122 → 172 |
| Minds / Invariants meaningful | universe 2–4 | 4 Invariants inscribed by universe 5 |
| The Letting Go | ~10–12 weeks | casual 14 · steady 11 · engaged 8 weeks (`--journey`) |
| Multiverse / Archives | weeks 3–5 / 5–9 | day 17–21 / day 35–43 |
| Late universes per day (steady) | 8–25 | 18 |
| Daily Anomaly worth playing | > normal Constants/h | 144 vs. 91 /h |

**Meta (simulated, v0.5):** universes get *richer* through Minds, Knots and automation
Invariants (steady player: ≈ 40 % Meaning in week 1, ≈ 110–125 % from week 2) and *larger* with
every Invariant. Constants per day come mostly from away-play, with the ×1.75 witnessing bonus
giving engaged players Invariants a few days sooner; Clarity is driven by witnessed universes,
so the story moves with attention.

## 7. UX & screens

1. **Sky (main screen)**: full-screen generative universe with 12–30 nodes; huge falling
   exponent at the top; Meaning % and Light below; Temperature ring with Fever Lines.
   Draw Threads directly on the sky; tap only inspects. The Witness writes at the sky's edge.
2. **Cascade panel** (bottom sheet): flow diagram of tiers with capture %, waste, Forms to buy
   with Light cost and time-to-afford, projected Constants and Constants/hour.
3. **Big Bang screen**: tuning sliders with budget, Inscribe action, active Scars, and a
   "What will remain" summary.
4. **Invariants**: constellation-shaped tree of inscribed, permanent laws of physics.
5. **Observatory**: archive of past universes (snapshot, constants, Meaning, Scars, epitaph).
6. Settings: notation (exponent / scientific / named), battery saver, notifications, audio,
   Witness (on / faint / clear).

One-hand portrait layout; all buttons in the lower 40 % of the screen.

## 8. Art & audio direction

- **Visuals**: generative, shader- and particle-driven; minimal UI in thin serif + mono
  numerals. Palette shifts with age: blue-white → gold → amber → deep red → infrared black.
  Fewer, larger, slower particles as the universe ages. Waste heat as a red haze.
- **Audio**: generative ambient score; each tier adds a layer (stars = high glassy tones,
  planets = drones, life = organic plucks, minds = choir pads). Overall pitch and tempo drop
  with each era. Heat Death ends on one sustained note.
- Haptics: soft pulses on Epochs and Thread completion, a long fading vibration at Heat Death.

## 9. Business model

An ad-free, contemplative game: ads would break the tone (review M6).

- **Free to start**: universes 1–3 are free. The unlock is offered after the 2nd–3rd Heat Death
  (day 1–2), when universes have shown they differ and the Witness has first "remembered".
- **One-time unlock — "The Multiverse"** (**€6.99**): the full meta game, Deep Universes, Observatory.
- **Supporter Pack** (€4.99): cosmetic only, plus a hand-written Witness line in the credits.
- **Seasonal cosmetic universes** (€2.99): palettes, node styles, soundscapes, Heat Death cinematics.
- **Validation**: a fake-door test in the closed test; if fewer than **4 %** of players who see
  the offer tap "buy", revisit the model (light F2P with cosmetic-only purchases, still no ads).
- Never sold: stopping decay, Scar healing, extinction protection, offline time scale.
- PC/Steam: premium price, same content.

## 10. Retention & live ops

- Local notifications from predicted events ("First life emerged", "Fever approaching",
  "Heat death in ~1 h"), max 1–2 per day.
- Daily **Anomaly**: a short seeded universe with Λ ×1.5 and Constants ×1.4 (5.11).
- Seasonal **Cosmic Events** (e.g. "The Year of Supernovae") with cosmetic rewards.
- Shared seeds: share a universe's constants with friends and compare epitaphs and Meaning.
- Later: asynchronous weekly-seed leaderboards (Meaning achieved).

## 11. Technical overview (Unity)

- Unity 6 LTS, URP 2D, IL2CPP, iOS/Android. Simulation in plain C# separated from
  presentation (see `.claude/skills/unity-idle-architecture`).
- Numbers stored in **log space** (`LogNum`); all gameplay measures are flux *shares*, which
  keeps them in 0..1 and numerically stable.
- Offline progress: **step simulation with event detection** (unlocks, Fever Lines, Thread
  fraying, auto-buy), adaptive steps and a CPU budget (< 200 ms on low-end devices). Closed-form
  decay-chain solutions are used only for event-free segments.
- Data-driven tiers/Forms/Constants as ScriptableObjects, balance overridable by Remote Config.
- JSON saves with versioned migrations, cloud save; notifications and IAP per
  `.claude/skills/unity-mobile-idle-platform`.

## 12. MVP scope (vertical slice)

- One full universe: Order, Stars, Planets, Life; Light economy; Self-Organization.
- Eras Primordial Light → Age of Worlds → Long Dusk (Red Dwarfs, Black Holes) → Last Light.
- Weaving: Nebula/Cluster/System/Biosphere Threads, max 3, Tension, fraying (no Knots, no Patterns).
- Waste Heat with Haze/Fever/Scorch, Heat Scars, Vent Threads.
- Heat Death cinematic, Big Bang with 3 tunable constants (G, α, τ), 4 Invariants.
- The Witness: ~30 lines plus template epitaphs; Observatory with the last universe only.
- Offline progress + return screen, save/load, notation settings, analytics on the key funnel.
- Not in MVP: Minds, Knots, Big Rip, Patterns, Multiverse, monetization.

**Success criteria for the closed test:** D1 ≥ 40 %, ≥ 50 % of D1 players reach first Heat
Death, ≥ 60 % of those start a second universe, qualitative feedback that decline "feels
good / beautiful", ≥ 70 % of players weave at least one Thread per session.

## 13. Risks & mitigations

| Risk | Mitigation |
|---|---|
| Falling numbers feel like losing | Meaning % rises while Order falls; Epoch celebrations; era framing; gorgeous visuals |
| Two currencies (Order falling, Light) confuse | Order is the clock, never spent directly except as visible sacrifice; Light is the only wallet |
| Heat system tips into a runaway spiral | Capture penalties only above Fever; offline clamp below Scorch; simulator checks per change |
| Punishment too rare to matter | Knots and tier-skipping Threads are the designed heat sources (simulated: reckless Knots → Extinction, shortcuts → Haze); playtest target ≥ 60 % see Fever in week 1 |
| Waste Heat frustrates | Temperature ring, Fever warnings + notification, Witness foreshadowing, cooling tools, Scars heal |
| Weaving gesture unclear or fiddly | Guided first Thread, snap-to-node, ≥ 44 pt nodes, sequential-select alternative; paper prototype first |
| Narrator becomes noise | Strict line budget, fades fast, toggle in settings |
| Exponent-heavy UI hard to read | Exponent-first notation, color-coded tiers, onboarding tooltips |
| Balance across wildly different constants | Headless bot-run tests for every constants preset |
| Premium-unlock model limits revenue | Strong free first universe, Steam premium version, cosmetics; revisit after closed test |

## 14. Roadmap (high level)

1. **Paper prototype (1–2 weeks)**: Weaving on a phone-sized mock with 12–30 nodes.
2. **Grey-box prototype (4–6 weeks)**: cascade + Light + Weaving + Temperature in Unity; port the
   simulator to EditMode tests. Key question: *is shaping a decline fun minute to minute?*
3. **Vertical slice (8–10 weeks)**: MVP scope above, art/audio target quality.
4. **Closed test (4 weeks)**: Android, analytics funnel, tune pacing.
5. **Soft launch (8 weeks)**: Minds, Knots, Patterns, unlock purchase, cloud save.
6. **Global launch** + live ops cadence; Steam version.

## 15. Decisions log

- **Manual interaction**: no tapping for progress; active play is **Weaving** (5.8).
- **Waste Heat**: a real punishment — Fever Lines, Extinction Events and cross-reset Heat Scars (5.9).
- **Reset vs. persist**: explicit split; tuning resets, inscribed Invariants and Scars persist (5.11, 5.12).
- **Narrative**: a faint narrator, the Witness, growing clearer with memory (5.13).
- **Final goal**: bring the Cosmos to rest (= Witness Clarity 100 %), then the opt-in Letting Go; Afterlight endless (5.14).
- **v0.5 (answers to the v0.4 open questions, simulated)**:
  - Universe flood: universes grow with each Invariant (size 1 + 0.25 n) → ~18 universes/day late; Ashfall summary.
  - Attention: witnessed universes earn Constants ×1.75. The first proposal (+25 %) was measured at
    only 4–7 % sooner Invariants, too weak to feel; ×1.75 gives engaged players the Multiverse 19 % sooner.
    Unwitnessed universes move the Cosmos at 25 % (was 10 %); Cosmos rate recalibrated (0.0455 × size).
  - Late-game skill: the witnessing moment and Patterns are the intended contemplative endgame.
  - Heat: tier-skipping Threads leak heat (+0.12) as a second path to Haze; Fever target ≥ 60 % in week 1.
  - Λ lives in the Daily Anomaly (×1.5, Constants ×1.4 → 144 vs. 91 /h).
  - Business: €6.99 unlock, €4.99 Supporter Pack, €2.99 seasonal cosmetics, no ads, fake door at 4 %.
  - Epitaphs: templates plus hand-written lines for special runs; the finale's 12-word epitaph is the player's.
- **v0.4 (open issues from the v0.3 analysis)**:
  - Minds (Meaning beyond 100 %) and Knots (capture above the cap, heavy heat) raise the skill ceiling;
    Knots are how engaged players meet heat; reckless Knots end in an Extinction.
  - Λ leaves progression tuning (dilution + less Light per Epoch made speed a trap); Challenges and Anomalies own it.
  - Self-Organization runs from the Big Bang once discovered; automation Invariants make away-play richer.
  - Witnessed universes move the Cosmos fully, unwitnessed ones at 10 %; Clarity calibrated to week 11 (steady).
- **v0.3 (cascade rework, after the independent review)**:
  - Tiers live on Epoch timescales; Forms age; difficulty rises with age → decisions matter all run (N1, M4).
  - Light earned per universe-second → speed costs quality; Threads add capture, acceleration optional (N4, N5).
  - Graded heat penalty; Scars lower the Life cap; Fever identical online/away; Scorch only when present, with a fuse (N2, N3).
  - Idle screen counts as away; auto Big Bang chains universes overnight (N3).
  - Unlock curve without gaps > 7 min; unlock purchase after the 2nd–3rd Heat Death (N6, N7).
- **v0.2 (review fixes)**:
  - Temperature is the smoothed waste share of current flux, not a heat stock (C1).
  - Light is the purchase gate; Forms cost Light plus a stock sacrifice (C2).
  - Objective: Meaning per universe, Constants per hour across universes; Meaning is scale-free (C3).
  - Heat penalties start at Fever; absence never causes Extinctions; Scars capped at 3.
  - Sky nodes defined; Threads can start at Nebulae; Minds unlock via *Emergence* (universe 2).
  - Business model: free to start + one-time unlock, no ads.

## 16. Open questions

- **Not yet in the simulator**: Deep-Universe tiers, Archives as a tier, Vents, Black Holes, the
  comet, Supernovae, Challenge universes, Conservation of Memory, the Letting Go itself.
- **Witnessing bonus feel**: ×1.75 is strong; playtest that absent players do not feel punished
  (communicate it as a gift for looking, never as a penalty for leaving).
- **Fever exposure**: verify the ≥ 60 % week-1 target in the closed test; fallback Fever Line 0.45.
- **Monetization**: fake-door result decides between the premium unlock and a cosmetic-only F2P variant.
- **Ashfall presentation**: how many unwitnessed universes can one line summarize before it feels
  like loss? Prototype the return screen with 1, 6 and 20 universes.
