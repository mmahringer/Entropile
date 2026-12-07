# Entropile — Game Concept

**An incremental where the numbers go down.**

| | |
|---|---|
| Genre | Incremental / idle, ambient strategy |
| Platform | iOS & Android (Unity), PC/Steam later |
| Session | 2–10 min check-ins; universes of ~35–65 min early, ~1–1.5 h late (they grow with every Invariant) |
| Audience | Idle/incremental fans (Antimatter Dimensions, Universal Paperclips, Cell to Singularity players), ambient/cozy game players, science-curious adults |
| Business model | Free through stage 3 (*Clay*), one-time unlock *The Long Dark*, cosmetic packs, no ads |
| Status | Concept v0.6 — all v0.5 review findings (R1–R14) addressed and simulated; 27/27 universe checks and 11/11 journey checks pass |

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
| Meta (Constants) | weeks | Convert **Meaning** into **Constants**; tune physics (resets) or inscribe **Invariants** (persist) |
| Journey | ~10–12 weeks | Bring the **Cosmos** to rest / make the Witness clear, then **the Letting Go** (5.14) |

### 4.1 The objective

Within a universe the player maximizes **Meaning** — *how much of the falling universe became
life* (5.5). Meaning is the only yardstick shown live, together with the projected Constants.
**Constants per hour** appears only on the Big Bang screen, as a look back across universes.

Constants grow with **Meaning^1.5** (v0.6, review R1), so quality beats speed: a well-shaped
universe is worth more per hour than a fast, careless one. Simulated with Time Flow (5.7),
Constants per hour: careful play 123 · tier-skipping 110 · no Weaving 104 · Nebula-only
Weaving 88 · app left open, acting every 5 min 74. (v0.5 paid sloppy, naive and shortcut play
*more* than careful play.)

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
| **Archive** *(Invariant Archives, week 6+)* | A share of Archives | Slow, pale crystals at the sky's edge |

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
| **Archives** | Minds | Epoch 60, after the *Archives* Invariant (≈ week 6) | — (memory that outlives the Heat Death; counts towards Meaning) |

The share of the falling Order that reaches each tier is the product of the capture
efficiencies above it: Stars `ηS`, Planets `ηS·ηP`, Life `ηS·ηP·ηL`. The weakest tier is the
bottleneck — that is where shaping matters. Minds and Archives extend the chain the same way.

```
η_tier = cap × (1 − e^(−k · Forms / D(epoch)))  + Thread bonus,  then heat penalty
D(epoch) = 1 + (120 − epoch) / 120      the universe grows colder and thinner: structure gets harder
cap      = 0.97  (Life: −0.04 per Heat Scar)
```

- **Forms age.** Like everything, Forms fade: each loses ~1.5 % per Epoch (×2 in Fever). Together
  with rising difficulty this creates a gentle **maintenance economy** — a cascade left alone
  slowly degrades and must be re-shaped. Stopping all purchases at minute 20 costs ~32 % Meaning —
  and, with no radiators bought, the Long Dusk overheats into an Extinction at Epoch 10 (simulated).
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
Threads) leaves less Light per Epoch to shape with. Faster expansion also **dilutes** matter:
the capture cap falls with (Λ × Thread acceleration)^−0.25. Speed always has a quality cost.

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
- **Automation Invariants make away-universes richer, but never as rich as attended ones**:
  *Directed Self-Organization* buys for the bottleneck (up to 3 Forms per tick, Red Dwarfs and
  radiators included); *Self-Weaving Patterns* re-weaves the weakest pair while away at **half
  strength**. Together they lift a rarely-checking player from 29 % to 67 % Meaning. A universe
  the player has woven in is **attuned** (5.7): its automation then weaves and knots the way the
  player does. Late-game simulation: unattended 133 % · one 8-min check-in mid-universe 157 % ·
  fully present 184 %.

### 5.5 Meaning, Echo and the prestige reward

- **Echo** is the only number that only goes up: it grows by the *share of current flux that
  reaches Life* (Minds count extra from universe 2), per Epoch passed. Scale-free: every Epoch
  contributes equally.
- **Meaning** = Echo ÷ 120 Epochs, shown as a percentage: *"62 % of this universe became life."*
  The ceiling in universe 1 is ≈ 79 % (capture cap, and no Life in the first 16 Epochs).
- **Minds make Meaning exceed 100 %** (universe 2+, *Emergence*): what Minds capture of Life's
  passing counts again as memory — *"a universe can mean more than it held."* Archives (week 6+)
  add a fifth layer. Simulated active play: 133 % with Minds, 142 % with managed Knots on top.
- Simulated universe 1 Meaning by play style: active 78 % · check-in every 15 min 57 % · app
  open but acting every 5 min 57 % · stops buying at minute 20 53 % · Nebula-only Weaving 40 % ·
  checks every 2 h 29 %. Quality has a ~50-point range (v0.2: 7 points — review M4).
- At Heat Death, **Constants = C₀ × Meaning^1.5 × size × multipliers** (size: 5.7). Constants
  per hour is shown only on the Big Bang screen, from the first Heat Death on (review N6, R1).

### 5.6 Eras and the first hour

Universe 1 runs ~65 min of active play (≈ 0.5 min per Epoch). Something new arrives at least
every ~8 minutes (simulated, active play):

| Min | Epoch | New | Era |
|---|---|---|---|
| 0 | 120 | Nebulae, Stars, Light, first Forms | Primordial Light |
| 2 | 116 | Planets | Stellar Age |
| 4 | 113 | First Thread (guided), Tension | Stellar Age |
| 8 | 104 | Life — first living world | Age of Worlds |
| 15 | 92 | Supernovae | Age of Worlds |
| 18 | 86 | Self-Organization | Age of Worlds |
| 21 | 80 | Radiators | Age of Worlds |
| 27 | 68 | Vent Threads | Age of Worlds |
| 34 | 55 | A comet (one-time event: a free burst of Order to shape) | Age of Worlds |
| 43 | 40 | Red Dwarfs; **Dusk heat** rises — Fever Lines explained as the Temperature climbs | The Long Dusk |
| 51 | 25 | Black Holes | The Long Dusk |
| 59 | 10 | Last Light — Fever Lines disarmed, Heat Death sequence | The Last Light |

From universe 2 the *Age of Minds* (Epochs 80–40) replaces the late Age of Worlds; from the
*Archives* Invariant the *Age of Archives* (Epochs 60–40) follows.

### 5.7 Idle accelerates decay — presence and absence are both fair

- **While the player is away, universe time runs ×2** (upgradable via *Deep Time*). An app that is
  open but untouched for 60 s counts as away — leaving the sky on screen as ambient art is
  treated exactly like closing the app (review N3).
- **Time Flow** (from universe 2, v0.6): a present player may run time at any speed up to the
  current away speed. Watching is never slower than leaving, so the faster away clock can never
  make absence the better strategy per hour (review R1, R6). Universe 1 runs at ×1 while present
  so the first hour can teach.
- **The same rules apply online and away**: Temperature, Fever penalties and Form aging work
  identically. Only **Scorch** differs: absence never *lights* the fuse — while away, Temperature
  is held just below the Scorch line. A fuse the player saw lit (2-minute warning) burns on even
  if they look away; only cooling or the Last Light puts it out (review R3).
- **Auto Big Bang**: when a universe dies while the player is away, the next one begins with the
  last tuning. A night chains several universes instead of ending one and idling for hours.
- **Universes grow.** Each inscribed Invariant makes every later universe larger: Order starts at
  10^(120 × (1 + 0.25 n)) for n Invariants. Constants scale with size, so size changes *pacing*
  (fewer, longer universes: ~18 per day late, ~1–1.5 h each), not the rate per hour.

**Shaped universes and Attunement** (v0.6, replaces the v0.5 witnessing bonus — review R2).
- A universe the player **wove in** (a Thread or a Knot, by hand) is **shaped**. Simply opening the
  app is not enough; there is no flat bonus for logging in.
- A shaped universe is **attuned**: for the rest of its life, Self-Weaving weaves and knots the
  way the player did (best chain, full strength, Knots only while cool). An unattended universe
  gets the simple weakest-pair Thread at half strength. The reward is the Meaning the act adds:
  late-game simulation, unattended 133 % → one 8-min check-in mid-universe 157 % (+18 %), which
  is worth +27 % Constants through Meaning^1.5.
- Journey (week 9+): shaped universes average 164 % Meaning, unshaped ones 144 %.

**Ashfall** — the universes nobody shaped.
- They earn normal Constants (absence is never punished), move the Cosmos at 25 % (5.14) and are
  summarized in one line on the return screen and in the Observatory
  (*"6 universes passed while you slept"*).
- **On every return the player witnesses the best Ashfall universe**: the return screen shows its
  epitaph and it counts fully for the Cosmos. A long absence is therefore never worth less than
  a short one.
- The day-0 flood (~30–40 short universes on the first day) is summarized the same way; the
  Observatory groups Ashfall by night.
- Simulated universe 1 (Time Flow off), Constants per hour: check-in every 15 min 67 · constant
  active play 63 · checks every 2 h 25. With Time Flow (universe 2+): active 123 · check-in 97.

**The return screen — "While you looked away…"**: a short time-lapse of the sky with Epochs
passed and universes ended, the witnessed Ashfall epitaph, Meaning gained, and one line from the
Witness (5.13).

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
- **Adds capture** (+0.04 η at full strength) to every tier it links, below the capture cap.
  Weaving where the cascade is weakest beats weaving anywhere (simulated: 78 % vs. 40 % Meaning
  for a player who only draws Nebula Threads).
- **Threads that start at a Nebula accelerate Order** (+10 % each), and pay for it three ways:
  less Light per Epoch, **dilution** (lower capture cap, like Λ) and **heat** (+0.06 each).
  Speed is a choice with a cost, not a free fast-forward.
- **Resonance** (modelled in v0.6): a Thread that follows the cascade order through three or more
  tiers (Nebula → Cluster → System → Biosphere → Mind → Archive) gains **+35 % strength per extra
  tier**, but costs 1 Tension per node. A skilled weaver saves Tension for a resonant chain where
  it matters; the automation only knows the weakest pair. Skipping a tier gains no Resonance and
  **leaks Waste Heat** (+0.12 per skipping Thread). Simulated: the shortcut weaver is 15 min
  faster but reaches Fever (h 0.60) and ends at 59 % Meaning and 10 % fewer Constants per hour.
- **Knots** *(universe 3+, Invariant Knotwork)*: crossing Threads form a Knot (costs 3 Tension):
  +0.06 capture on **every** tier, *above* the normal cap — the only way past the ceiling — plus a
  lot of heat (+0.45 to the waste share). Knots fray (half-life ~8 min). Simulated: a player who
  knots only while cool and cuts Knots when hot gains ~7 % Meaning (142 vs. 133 %) and +11 %
  Constants per hour, staying below Fever (h 0.44); a player who spends all Tension on Knots
  overheats, ends lower and suffers an Extinction — also if they put the phone down once the
  warning shows. **Knots are how engaged players meet the heat system.**

**Limits**: **Tension** — each node of a Thread costs 1, cap 3 (+1 per 90 s, upgradable). Threads **fray**
(half-life ~10 universe-minutes). Weaving never stops decay.

Simulated value (universe 1, Time Flow): Weaving adds +13 % Meaning and +18 % Constants per hour
— all of it from quality, none from speed (v0.5: half the gain was speed — review R8). Threads
cannot lift a tier above its cap; Knots and Resonance are where the skill ceiling lives.
Patterns (saved layouts) re-apply a design in one gesture. Accessibility: sequential node
selection gives the identical effect.

*Open for the paper prototype*: a sustained cadence of one Thread per ~1.5–3 min must feel like
play, not like waiting. Event windows (supernova bursts, the comet) that reward a Thread through a
specific node are the next depth layer (not yet simulated).

### 5.9 Waste Heat — the punishment

All flux a tier fails to capture becomes **Waste Heat**. **Temperature** is the smoothed share of
current flux turning into heat, plus the heat of what the player does, reduced by cooling:

```
h = smoothed( waste share + Knot heat + Thread heat + Dusk heat ) × radiator cooling   0 … 1, ≈ 2 min
Thread heat = 0.06 per accelerating (Nebula) Thread + 0.12 per tier-skipping Thread
Dusk heat   = 0.55 × (40 − Epoch)/40 × e^(−0.35 × Red Dwarf Forms)      from Epoch 40 on
```

**Heat in the ordinary arc** (v0.6, review R3). Every universe's Long Dusk runs hot unless the
player places Red Dwarfs or radiators; speed Threads, tier-skipping and Knots add heat on top.
So heat is met by everyone — not only by Knot players.

| Line | Temperature | Effect (identical online and away, except Scorch) |
|---|---|---|
| **Haze** | h ≥ 0.25 | Sky dims, red haze, the Witness notices. A warning |
| **Fever** | h ≥ 0.50 | Capture falls gradually with heat (up to −50 % at h = 1); Forms age twice as fast; Tension regen halved |
| **Scorch** | h ≥ 0.70 for 2 min; the fuse is lit only while present | **Extinction Event**: 40 % of Life, Mind and Archive Forms lost, Threads touching Life snap, a Heat Scar. A lit fuse burns on if the player looks away; absence never lights one |

- **Graded, not a cliff**: the capture penalty is linear and capped, so heat cannot run away. In
  simulation every ±20 % parameter change moves results smoothly (v0.2: a 5 % change dropped
  idle Meaning from 74 % to 17 % — review N2).
- **Who meets heat** (simulated): careful play peaks at h 0.18 (radiators in time); a player who
  checks every 2 h reaches Fever in the Dusk (0.69); a player who stops caring at minute 20
  Scorches at Epoch 10; reckless Knots cause an Extinction. In the 16-week journey every profile
  sees Fever while present in week 1 (2–8 universes). Extinctions stay rare for managed play —
  Scars are a consequence of choices, not of absence.
- **Playtest target**: ≥ 60 % of players see Fever at least once in week 1. If fewer do, raise
  Dusk heat before lowering the Fever Line.
- **Heat Scars**: each Extinction leaves a Scar that persists through Heat Death and lowers the
  Life capture cap by 0.04 — it hurts every player, engaged or not (3 Scars ≈ −12 % Meaning).
  A Scar heals only after a clean **shaped** universe (v0.6): it outlasts an absence instead of
  expiring unseen overnight. Max 3; *Annealing* heals one more. Never sold.
- **Cooling tools**: Radiator Forms, Vent Threads, Black Holes (and high Λ in Challenge universes).
- Nobody suffers an Extinction without a 2-minute warning they saw. Extinctions are reserved for
  risky or neglectful *present* play — Knots, tier-skipping, abandoning the Dusk.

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
belongs to **Challenge universes** and **Daily Anomalies**, where its pressure is the point.
Simulated: a Λ ×1.5 universe reaches 56 % instead of 78 % Meaning and earns fewer Constants per
hour (58 vs. 63) — the decision holds under Meaning^1.5.

**Daily Anomaly** (v0.6, review R7): once a day a small seeded universe (10^120, Λ ×1.5) opens in
a **separate slot beside the main chain** — it never pauses the main universe. Its Constants are
×1.4 and **scale with the player's current universe size**, so it stays worth one late universe
(simulated: ~520 vs. ~575 Constants, ~3–4 % of a day's Constants in weeks 2 and 12). It is played
in the day's check-ins, follows the normal presence rules, moves the Cosmos like a normal
universe and grants a palette fragment for the Observatory.

**Invariants** — the journey simulation inscribes them in this order (steady player, v0.6 run,
day since install): *Stellar Nurseries* (more starting Forms, 60, day 0.2) · *Emergence* (Minds,
150, day 1.2) · *Directed Self-Organization* (700, day 2.7 — **first Invariant of the unlock**, 9) ·
*Wider Weave* (+1 Tension, day 3.2) · *Knotwork* (Knots, day 4.2) · *Self-Weaving Patterns*
(day 5.7) · *Thermal Inertia* (Fever Lines +0.05, day 7.9) · *Deep Time* (away ×2.5, day 11.4) ·
**Braid** (stage 5: the reveal of the many universes, Constants ×1.5, day 19.4) · *Deep Time II*
(away ×3, day 27.7) · **Archives** (stage 6: the fifth tier, day 39.3). Not yet simulated:
*Conservation of Memory*, *Annealing* (heals one extra Scar).

**Meta progression: universes get richer, then deeper** (simulated steady player, average
Meaning per universe): week 1 ≈ 69 % → weeks 2–4 ≈ 133 % (Minds, Knots, automation) → weeks
11–16 ≈ 147 % (Archives). Universe size grows with every Invariant, but only changes pacing (5.7).

Later meta layers: **Challenge universes** (e.g. no Planets, Λ fixed at maximum) and the late
constants *Dimensions* and *Arrow of Time* (5.14, content map).

### 5.12 What resets and what persists

| Element | At Heat Death | At Afterlight (New Cosmos+) |
|---|---|---|
| Order, tier stocks, Forms, Light | resets | resets |
| Temperature, Threads, Knots, Tension, Attunement | resets | resets |
| Era, Echo/Meaning of the run | resets (→ Constants) | resets |
| Tuning of constants (G, α, τ …) | resets to neutral, budget refunded | resets |
| Constants budget (uninscribed) | persists | resets |
| Universe size | derived from Invariants (5.7) | back to 10^120 |
| Self-Organization discovered, Time Flow setting | persists | persists |
| Cosmos / Clarity | persists | a fresh Cosmos (new track) |
| Heat Scars | **persist** (heal through clean shaped universes) | cleared — *the new cosmos forgets its wounds; the Witness does not* |
| Echo carry-over (*Conservation of Memory*) | partly persists | resets |
| **Inscribed Invariants** | **permanent** | become **Echoes**: re-inscribe at half cost |
| Saved Weave Patterns | **permanent** | **permanent** |
| Observatory, epitaphs, Ashfall log, the Witness's memory, cosmetics, achievements, settings | **permanent** | **permanent** |
| Daily Anomaly | its own slot; nothing carries over | — |

The v0.5 "Multiverse reset" column described a reset the game never performed; it is replaced
by Afterlight, the one real reset after the finale (review R4, R11). Afterlight's "harder
constants": capture ×0.85 and Fever Lines −0.05, so mastery — not the old automation — carries
the second cosmos.

Design intent: **resetting things** give each run a fresh shape and a fast early game;
**persisting things** make every universe a chapter of one story — both the gifts
(Invariants, Patterns) and the wounds (Scars). The Big Bang screen shows "What will remain".

### 5.13 The faint narrator — the Witness

A single, barely-there voice accompanies the decline: **the Witness**. It writes short lines
of text at the edge of the sky — small, lowercase italic serif at ~35 % opacity, fading after a
few seconds. It is never a tutorial and never gives orders; it observes.

**Faintness as progression.** The first three lines in a new player's first universe are fully
legible, so the voice is clearly intentional. Then it starts to slip — words go missing
(*"…was… so much light…"*) — *"the voice is losing you."* It grows clearer again with
**Clarity %** (5.14) — not with the number of universes, which saturates on day 0 (review R12).
Minds alive in the current universe and *Conservation of Memory* add a little. A player who
invests in memory literally hears the voice more clearly.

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
| A brief universe (high-Λ Anomaly) | *"brief, and bright. like a held breath."* |
| Last Light | *"nearly everyone has gone home."* |

**Epitaphs.** At each Heat Death the Witness writes an epitaph from the run's data (constants,
Meaning, extinctions, longest-lived world):

> *here lay a universe of heavy gravity and short, bright stars.
> a third of it became life. it was enough.*

A steady player sees ~300 shaped and ~100 witnessed-Ashfall epitaphs over 16 weeks, so the budget
is **150+ template fragments** (constants, Meaning, Scars, longest-lived world, era of death) with
repetition tracking, plus **~30 hand-written lines** reserved for special runs (first Mind, a
clean universe after three Scars, the first Extinction, Meaning above 150 %). In the Letting Go
the player assembles a **12-word epitaph** from *any word* of their past epitaphs, in any order —
the only one the player writes.
Epitaphs are stored in the Observatory and can be shared as images with the universe's seed.

**The mystery.** Who is the Witness? Hints accumulate across universes; at the Braid (stage 5)
the Witness quotes the player's first epitaph verbatim — it is the accumulated Echo of every
universe the player has shaped, the only thing that has ever survived a Heat Death. Its Clarity
is the long-term progress track, and letting it go is the ending (5.14).

### 5.14 Final goal — bring the Cosmos to rest, let the Witness go

Full design: `docs/Final_Goal_and_Stages.md` (result of a two-designer brainstorm).

- **The Cosmos** is the multiverse's own Order, starting at 10^120. Each Heat Death lowers it by
  `0.0395 × size × Meaning × w` Cosmic Epochs — `size = 1 + 0.25 n` (n Invariants, 5.7),
  `w = 1` for a shaped universe and for the best Ashfall universe witnessed on each return,
  `0.25` for the rest of Ashfall. Read the other way, the same value is the Witness's
  **Clarity %** = (120 − log10 Cosmos) / 120: as the multiverse runs down, its memory becomes
  clearer. `0.0395` is calibrated so the steady profile finishes on day ~77; the other profiles
  are the test.
- **Reveal points, not caps** (v0.6, review R5): the v0.5 soft caps (40 % until the Multiverse,
  80 % until Archives) never bound in simulation, so they are gone. At 40 % Clarity the Cosmos
  moves onto the Sky and the Witness's voice changes; at 80 % the goodbyes begin (stage 7).
- **Simulated journey** (`balance_sim.py --journey`, 16 weeks from install, three daily
  check-in schedules, 15 % of check-ins and one day a week missed):

  | Player | Check-ins | Shaped/day | Braid | Archives | Clarity 40 % | 80 % | Letting Go |
  |---|---|---|---|---|---|---|---|
  | Casual | 2 × 6 min | 1.2 | day 21.7 | day 41.8 | day 49 | day 85 | **day 102** (week 15) |
  | Steady | 4 × 8 min | 2.7 | day 19.4 | day 39.3 | day 38 | day 64 | **day 77** (week 11) |
  | Engaged | 8 × 10 min | 5.5 | day 17.9 | day 37.5 | day 29 | day 50 | **day 59** (week 9) |

  Engaged players reach the Braid 18 % sooner than casual ones through the Meaning their check-ins
  add (Attunement), not through a login bonus; the story's pace still depends most on how often
  the player shapes.
- **The Letting Go** (opt-in, at 100 % Clarity): a final universe at 10^120 whose nodes are the
  player's best past universes (≤ 24), labelled with their epitaphs; Scars return as hot nodes.
  Offline runs it to Epoch 10, then it pauses — the Last Light plays only with the app open. The
  Witness speaks one clear line per Epoch and fades; the player chooses 12 words from their own
  epitaphs. The ending's score is the Meaning of this final universe.
- **Afterlight** (endless): a New Cosmos with a fresh Clarity track, universes back at 10^120,
  harder constants and Invariants re-inscribed as Echoes (5.12); the 12 words name the player's
  first self-authored Invariant and become the first line of a new voice.

| # | Stage | When (simulated) | Introduces |
|---|---|---|---|
| 1 | Spark | Universe 1, 0–10 min | Cascade, Light, Forms, first Thread |
| 2 | The Fall | Universe 1, 10–65 min | Life, Temperature, Dusk heat, first Heat Death; the Cosmos appears dimly |
| 3 | Clay | Day 0 – day 1–5 | Tuning vs. inscribing, Minds (*Emergence*), Time Flow, Big Rip. **Free tier ends** when the third Invariant is offered (day 1.4–4.8) |
| 4 | Wounds & Craft | Weeks 1–3 | Cross-reset Scars, Knots, Resonance, Patterns, Attunement, Challenges |
| 5 | The Many | Weeks 3–5 | The **Braid** Invariant, the reveal, Clarity % labelled |
| 6 | Deep Time | Weeks 5–9 | Deep Time II, the **Archives** tier, Age of Archives |
| 7 | The Dimming | Weeks 9–11 | Dimmer Big Bangs, the Witness's goodbyes (no budget cuts) |
| 8 | The Letting Go | ~Weeks 9–15, opt-in | Final universe of memory |
| ∞ | Afterlight | Endless | New Cosmos, the new voice |

## 6. Progression & pacing targets

Checked with `.claude/skills/idle-economy-math/scripts/balance_sim.py` — `--checks` (27 design
targets, all passing) and `--journey` (11 targets over 16 weeks, all passing). Thresholds keep a
margin and the journey checks every profile (review R6):

| Milestone | Target | Simulated |
|---|---|---|
| First Form bought | < 10 s | ✔ (starlight + 3 free Forms) |
| Planets / first Thread / Life | ~2 / ~4 / 8–12 min | 2.2 / 3.9 / 8.4 min |
| First automation (Self-Organization) | ~15–20 min | 17.8 min |
| Largest gap between new content, first hour | ≤ 15 min | 8.3 min |
| First Heat Death | 55–90 min | active 65 · check-in 39 · rare checks 38 min (auto-chained) |
| Careful play beats sloppy, naive, shortcut, no-weave (C/h, Time Flow) | ≥ +10 % each | 123 vs. 74 / 88 / 110 / 104 |
| Heat in the ordinary arc | rare checks reach Fever; careful play does not | 0.69 vs. 0.18 |
| Late check-in (Attunement) adds Meaning | ≥ +8 % | +18 % |
| First paid Invariant offered | days 1–5 | day 1.4 (engaged) – 4.8 (casual) |
| Braid / Archives, every profile | weeks 3–5 / 5–9 | day 17.9–21.7 / day 37.5–41.8 |
| Meaning rises late (weeks 2–4 → 11–16) | ≥ +10 % | 133 → 147 % (steady) |
| Late universes per day (steady) | 8–25 | 18 |
| Daily Anomaly share of Constants | 2–15 % | 3–4 % |
| The Letting Go | ~10–12 weeks (steady) | casual 15 · steady 11 · engaged 9 weeks |

**Content map, weeks 2–16** — at least one new decision per stretch (review R5):

| Weeks | New decision | Simulated effect |
|---|---|---|
| 1 | Minds; tuning vs. inscribing; Time Flow | Meaning > 100 % |
| 1–2 | Directed automation vs. hand-shaping; Wider Weave; Knots (heat vs. capture) | +7 % Meaning (managed Knots) |
| 1–2 | Resonant chains vs. cheap pairs; Patterns | Weaving +13 % Meaning |
| 2–3 | Thermal Inertia; Deep Time (more universes vs. attention) | pacing |
| 3–5 | Braid: Constants ×1.5, the reveal; Challenge universes | not yet simulated (Challenges) |
| 4–6 | Deep Time II; which universe to shape at a check-in | Attunement +18 % |
| 6–9 | Archives tier: a fifth link to weave and keep cool | +11 % Meaning |
| 7–12 | Late constants *Dimensions* (exotic Forms) and *Arrow of Time* | not yet simulated |
| 9–16 | The Dimming, the goodbyes; the Letting Go | story |

## 7. UX & screens

1. **Sky (main screen)**: full-screen generative universe with 12–30 nodes; huge falling
   exponent at the top; Meaning % and Light below; Temperature ring with Fever Lines.
   Draw Threads directly on the sky; tap only inspects. The Witness writes at the sky's edge.
2. **Cascade panel** (bottom sheet): flow diagram of tiers with capture %, waste, Forms to buy
   with Light cost and time-to-afford, live Meaning and projected Constants (no Constants/hour —
   that is on the Big Bang screen). **Time Flow** control from universe 2.
3. **Big Bang screen**: tuning sliders with budget, Inscribe action, active Scars, Constants per
   hour across recent universes, and a "What will remain" summary.
4. **Invariants**: constellation-shaped tree of inscribed, permanent laws of physics.
5. **Observatory**: archive of past universes (snapshot, constants, Meaning, Scars, epitaph);
   Ashfall grouped by night, each group with its witnessed epitaph.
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

- **Free tier, gated by stage, not by universe count** (v0.6, review R4). Universes chain
  automatically (~30–40 on the first day), so a count would end the free tier within ~2 h,
  mostly while the player is away. Free: stages 1–3 up to and including *Emergence* (the first
  Mind universe). The unlock is offered on the Big Bang screen when the third Invariant
  (*Directed Self-Organization*) becomes affordable — simulated day 1.4 (engaged) to 4.8
  (casual). **Never on the return screen.** Without the unlock, Auto Big Bang keeps running on
  free rules and Constants keep banking, so nothing is lost by waiting.
- **One-time unlock — "The Long Dark"** (**€6.99**): every Invariant after *Emergence*, the
  Braid and beyond, Observatory history, the Letting Go and Afterlight. (Renamed: "Multiverse"
  named four different things in v0.5.)
- **Supporter Pack** (€4.99): cosmetic only, plus a hand-written Witness line in the credits.
- **Seasonal cosmetic universes** (€2.99): palettes, node styles, soundscapes, Heat Death cinematics.
- **Validation**: a fake-door screen in the closed-test build (the only monetization element
  there). Fake-door taps overstate purchases by ~2–4×, so the go signal is **≥ 8 % taps**; the
  real test is soft launch, target **≥ 2.5 % of D7 players buy**. Below that, switch to a
  cosmetic-only free model (still no ads).
- **Steam premium** (full game, no unlock) is the planned revenue anchor; with no ads, paid
  mobile acquisition is not expected to pay back at €6.99.
- Never sold: stopping decay, Scar healing, extinction protection, offline time scale, Clarity.

## 10. Retention & live ops

- Local notifications from predicted events ("First life emerged", "Fever approaching",
  "Heat death in ~1 h"), max 1–2 per day. **Never** a "universe ending unshaped" or "you missed
  …" notification — it would turn attention into an obligation (review R13).
- Daily **Anomaly**: a small seeded universe with Λ ×1.5 in its own slot, Constants ×1.4 scaled
  to the current universe size (5.11).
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
- **Unattended universes are cached outcomes** (review R13): an Ashfall universe depends only on
  its setup (Invariants, tuning, Scars, size), never on presence. Its result (length, Meaning,
  Constants, epitaph seed) is computed once per setup and reused, so a multi-day absence costs a
  table lookup per universe instead of a full simulation (CPython reference: ~0.27 s per
  simulated day — far over budget on a phone without the cache).
- Data-driven tiers/Forms/Constants as ScriptableObjects, balance overridable by Remote Config.
- JSON saves with versioned migrations, cloud save; notifications and IAP per
  `.claude/skills/unity-mobile-idle-platform`.

## 12. MVP scope (vertical slice)

- One full universe: Order, Stars, Planets, Life; Light economy; Self-Organization.
- Eras Primordial Light → Age of Worlds → Long Dusk (Red Dwarfs, Black Holes) → Last Light.
- Weaving: Nebula/Cluster/System/Biosphere Threads, max 3, Tension, fraying (no Knots, no Patterns).
- Waste Heat with Haze/Fever/Scorch, Heat Scars, Vent Threads, and the ordinary-arc heat sources
  (Dusk heat, acceleration heat, tier-skip leak) — so the closed test can measure the Fever target.
- Heat Death cinematic, Big Bang with 3 tunable constants (G, α, τ), 4 Invariants.
- The Witness: ~30 lines plus template epitaphs; Observatory with the last universe only.
- Offline progress + return screen, save/load, notation settings, analytics on the key funnel.
- Not in MVP: Minds, Knots, Big Rip, Patterns, Braid, Archives, purchases (only the fake-door screen, 9).

**Success criteria for the closed test:** D1 ≥ 40 %, ≥ 50 % of D1 players reach first Heat
Death, ≥ 60 % of those *shape* a second universe (start is automatic), ≥ 60 % see Fever in
week 1, qualitative feedback that decline "feels good / beautiful", ≥ 70 % of players weave at
least one Thread per session.

## 13. Risks & mitigations

| Risk | Mitigation |
|---|---|
| Falling numbers feel like losing | Meaning % rises while Order falls; Epoch celebrations; era framing; gorgeous visuals |
| Two currencies (Order falling, Light) confuse | Order is the clock, never spent directly except as visible sacrifice; Light is the only wallet |
| Heat system tips into a runaway spiral | Capture penalties only above Fever; offline clamp below Scorch; simulator checks per change |
| Punishment too rare to matter | Dusk heat in every universe, speed and tier-skip heat, Knots; a lit fuse cannot be dodged; Scars heal only through shaped universes; playtest target ≥ 60 % see Fever in week 1 |
| Presence becomes a login counter | No flag bonus; Attunement rewards the act with Meaning; the best Ashfall is witnessed on return; no guilt notifications |
| The meta plays itself | Automation at half strength unless attuned; Meaning rises with the Archives tier; content map (6) |
| Waste Heat frustrates | Temperature ring, Fever warnings + notification, Witness foreshadowing, cooling tools, Scars heal |
| Weaving gesture unclear or fiddly | Guided first Thread, snap-to-node, ≥ 44 pt nodes, sequential-select alternative; paper prototype first |
| Narrator becomes noise | Strict line budget, fades fast, toggle in settings |
| Exponent-heavy UI hard to read | Exponent-first notation, color-coded tiers, onboarding tooltips |
| Balance across wildly different constants | Headless bot-run tests for every constants preset |
| Premium-unlock model limits revenue | Stage-gated free tier, Steam premium as anchor, cosmetics; real-purchase test in soft launch (≥ 2.5 % of D7) |
| Scope creep | MVP fixed (12); soft launch adds only Minds, Knots, Patterns, unlock, cloud save; Braid, Archives, Challenges, Anomaly, the Letting Go and Afterlight are post-launch updates |

## 14. Roadmap (high level)

1. **Paper prototype (1–2 weeks)**: Weaving on a phone-sized mock with 12–30 nodes.
2. **Grey-box prototype (4–6 weeks)**: cascade + Light + Weaving + Temperature in Unity; port the
   simulator to EditMode tests. Key question: *is shaping a decline fun minute to minute?*
3. **Vertical slice (8–10 weeks)**: MVP scope above, art/audio target quality.
4. **Closed test (4 weeks)**: Android, analytics funnel, tune pacing.
5. **Soft launch (8 weeks)**: Minds, Knots, Patterns, unlock purchase, cloud save — nothing else
   (review R14).
6. **Global launch** + live ops cadence; Steam version.
7. **Post-launch updates**: Braid and Archives, Daily Anomaly, Challenges, the Letting Go and
   Afterlight — each with its simulator check before content work starts.

## 15. Decisions log

- **Manual interaction**: no tapping for progress; active play is **Weaving** (5.8).
- **Waste Heat**: a real punishment — Fever Lines, Extinction Events and cross-reset Heat Scars (5.9).
- **Reset vs. persist**: explicit split; tuning resets, inscribed Invariants and Scars persist (5.11, 5.12).
- **Narrative**: a faint narrator, the Witness, growing clearer with memory (5.13).
- **Final goal**: bring the Cosmos to rest (= Witness Clarity 100 %), then the opt-in Letting Go; Afterlight endless (5.14).
- **v0.6 (fixes for the v0.5 independent review, simulated)**:
  - R1 yardstick: Meaning is the live yardstick, Constants/h only on the Big Bang screen; Constants ∝ Meaning^1.5;
    Nebula acceleration heats (+0.06) and dilutes capture; Time Flow lets present players run at the away speed.
  - R2 presence: the ×1.75 witnessing flag is removed. A universe the player wove in is *shaped* and *attuned*
    (automation weaves and knots like the player; unattended Self-Weaving runs at half strength); the best
    Ashfall universe is witnessed on every return.
  - R3 heat: Dusk heat in every universe; a fuse lit while present burns on; Scars heal only through clean
    shaped universes; ordinary-arc heat sources join the MVP.
  - R4 business: stage-gated free tier (through *Emergence*), offer on the Big Bang screen only; product renamed
    *The Long Dark*, Invariant renamed *Braid*; the Multiverse-reset column replaced by Afterlight; fake door
    ≥ 8 % taps, real purchase ≥ 2.5 % of D7 in soft launch; Steam as revenue anchor.
  - R5 late content: Archives is a real fifth tier (+11 % late Meaning); Clarity soft caps replaced by reveal
    points; weeks 2–16 content map.
  - R6 simulator: journey starts at install, 15 % missed check-ins plus one missed day a week; every profile
    checked with margins; `--meta` retired; Cosmos rate labelled as calibration.
  - R7 Anomaly: own slot, reward scaled to the current universe size (~3–4 % of daily Constants).
  - R8 Weaving: Resonance modelled (+35 % per extra tier); Weaving's gain is now all quality.
  - R9–R14: numbers refreshed; Archives contradiction resolved; reset matrix completed; Witness legibility tied
    to Clarity, 150+ epitaph fragments; cached Ashfall outcomes; no guilt notifications; scope fence.
  - Tuning found along the way: *Directed Self-Organization* costs 700 (was 1500), so casual players are not
    stuck with near-empty away universes for a week (casual week-1 Meaning 11 % → 36 %).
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

- **Not yet in the simulator**: Challenge universes, the late constants (*Dimensions*, *Arrow of
  Time*), Vents, Black Holes, the comet and Supernovae as mechanics, event windows for Weaving,
  *Conservation of Memory*, *Annealing*, the Letting Go and Afterlight.
- **Weaving feel**: one Thread per ~1.5–3 min — does it feel like play? (paper prototype).
- **Heat exposure**: the simulated steady player sees Fever in only 1–2 week-1 universes. Verify the
  ≥ 60 % target in the closed test; raise Dusk heat first if it misses.
- **Day-0 flood**: ~30–40 short universes on the first day. Prototype the Ashfall return screen
  with 1, 6 and 20 universes; consider a slower Auto Big Bang before the first Invariant.
- **Monetization**: the fake-door and soft-launch results decide between the premium unlock and a
  cosmetic-only free model.
- **Casual finale at week 15** is close to the 16-week horizon with realistic attendance; watch
  the real casual curve in soft launch.
