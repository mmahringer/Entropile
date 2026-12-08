# Entropile — Game Concept

**An incremental where the numbers go down.**

> **Dec 2026: this concept is now the "classic" mode.** The default game is **Outgrow** (`docs/Fun_Redesign.md`,
> option B): an eight-minute universe that burns like a fuse, real star physics (binaries, three-body chaos,
> slingshots), supernova chain reactions, worlds in orbit, life and minds, and a law picked at every Big Bang.
> Martin approved the rebuild on 2026-12-08, including dropping Weaving-only input, Heat Scars and
> "every Epoch counts equally" for Outgrow. This document stays the reference for the classic mode.

| | |
|---|---|
| Genre | Incremental / idle, ambient strategy |
| Platform | iOS & Android (Unity), PC/Steam later |
| Session | Check-ins of 2–10 min (a 3-min check-in already shapes); optional longer sessions; universe 1 ~65 min of active play (~40 min with check-ins), late universes ~1.5 h (they grow with every Invariant) |
| Audience | Idle/incremental fans (Antimatter Dimensions, Universal Paperclips, Cell to Singularity players), ambient/cozy game players, science-curious adults |
| Business model | Free through stage 3 (*Clay*), one-time unlock *The Long Dark* (through the Letting Go), €3.99 Cosmos expansions, cosmetic packs, no ads |
| Status | Concept v0.8 — v0.6 review (S1–S14) and the open-question review (O1–O11) applied and simulated; 34/34 universe checks (each core pillar holds under ±20 % of 10 parameters) and 15/15 journey checks over 5 attendance seeds pass |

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
| Check-in | 2–10 min | Weave during **Flares**, fix leaks, reach new unlocks, **set the shape before leaving** |
| Run (Universe) | ~65 min active (universe 1), ~1.5 h late | Ride the decline from 10^120 to 10^0 through the eras (5.6) |
| Meta (Constants) | weeks | Convert **Meaning** into **Constants**; tune α vs. G (resets) or inscribe **Invariants** (persist) |
| Journey | ~10–12 weeks | Bring the **Cosmos** to rest / make the Witness clear, then **the Letting Go** (5.14) |
| Side slot | optional, ≤ 15 min | **Brief Universes** on demand and **Trials** — never needed for the Cosmos (5.11) |

### 4.1 The objective

Within a universe the player maximizes **Meaning** — *how much of the falling universe became
life* (5.5). Meaning is the only yardstick shown live, together with the projected Constants.
**Constants per hour** appears only on the Big Bang screen, as a look back across universes.

Constants grow with **Meaning^1.5** (v0.6, review R1), so quality beats speed: a well-shaped
universe is worth more per hour than a fast, careless one. Simulated with Time Flow (5.7),
Constants per hour: careful play 124 · tier-skipping 110 · no Weaving 104 · Nebula-only
Weaving 88 · app left open, acting every 5 min 70. (v0.5 paid sloppy, naive and shortcut play
*more* than careful play.) v0.7: this ordering, and every other core pillar, holds when any of 10
balance parameters moves by ±20 % (6).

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
| **Archives** | Minds | Epoch 60, after the *Archives* Invariant (≈ weeks 6–7) | — (memory that outlives the Heat Death; counts towards Meaning) |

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
  slowly degrades and must be re-shaped. Stopping all purchases at minute 20 costs ~35 % Meaning —
  and, with no radiators bought, the Long Dusk overheats into an Extinction at Epoch 22 (simulated;
  Epoch 20–24 across the ±20 % sweep, so it is no longer an edge result — review S4).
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
- **Self-Organization** (≈ Epoch 86, ~17 min into universe 1): automation buys a Form every 30 s,
  also while away. **It never leaves a tier starving** (v0.8): it first fills any unlocked tier
  below 8 Forms, then buys the *cheapest* affordable Form. It never targets the bottleneck, never
  buys Red Dwarfs and never cools — manual buying is clearly better (it is the difference between
  the check-in and the rarely-checking player). Once discovered, Self-Organization runs **from the
  Big Bang in every later universe**. While away it keeps pace with the faster clock (interval ÷
  √offline speed).
  *Why the seeding rule* (found in the v0.7 open-question review): the cheapest Forms are always
  Stars and Planets, so plain "cheapest first" bought 0.4–0.7 Life Forms per universe. Universes
  that began while the player was away reached 3.5–6 % Meaning and paid ~1 Constant; a casual
  player earned ~35–150 Constants a day and spent a week on near-empty universes before
  *Directed Self-Organization*. Seeding lifts those universes to 13–18 % and leaves every present
  play style in universe 1 unchanged to the decimal.
- **Automation Invariants make away-universes richer, but never as rich as attended ones**:
  *Directed Self-Organization* buys for the bottleneck (up to 3 Forms per tick, Red Dwarfs
  included) and **buys radiators only while the player is away** (v0.8: present cooling is the
  player's job, so heat stays a present decision); *Self-Weaving Patterns* re-weaves the weakest pair while away at **half
  strength**. Together they lift a rarely-checking player from 28 % to 67 % Meaning. A universe
  the player has woven in is **attuned** (5.7): its automation then weaves the player's own longest
  chain, at a strength that grows with every hand act. Late-game simulation: unattended 141 % ·
  one 8-min check-in mid-universe 156 % · fully present 186 %.

### 5.5 Meaning, Echo and the prestige reward

- **Echo** is the only number that only goes up: it grows by the *share of current flux that
  reaches Life* (Minds count extra from universe 2), per Epoch passed. Scale-free: every Epoch
  contributes equally.
- **Meaning** = Echo ÷ 120 Epochs, shown as a percentage: *"62 % of this universe became life."*
  The ceiling in universe 1 is ≈ 79 % (capture cap, and no Life in the first 16 Epochs).
- **Minds make Meaning exceed 100 %** (universe 2+, *Emergence*): what Minds capture of Life's
  passing counts again as memory — *"a universe can mean more than it held."* Archives (week 6+)
  add a fifth layer. Simulated active play: 134 % with Minds, 143 % with managed Knots on top.
- Simulated universe 1 Meaning by play style: active 78 % · check-in every 15 min 59 % · app
  open but acting every 5 min 57 % · stops buying at minute 20 50 % · Nebula-only Weaving 39 % ·
  checks every 2 h 28 %. Quality has a ~50-point range (v0.2: 7 points — review M4).
- At Heat Death, **Constants = C₀ × Meaning^1.5 × size × multipliers** (size: 5.7). Constants
  per hour is shown only on the Big Bang screen, from the first Heat Death on (review N6, R1).

### 5.6 Eras and the first hour

Universe 1 runs ~65 min of active play (≈ 0.5 min per Epoch; ~40 min for a player who checks in
every 15 min and lets it run faster away). Something new arrives at least every ~8 minutes
(simulated, active play):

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
  (fewer, longer universes: ~15 per day late, ~1.5 h each), not the rate per hour.

**Shaped universes and Attunement** (v0.7: continuous, not a flag — review S2).
- A universe the player **wove in** (a Thread or a Knot, by hand) is **shaped**. Simply opening the
  app is not enough; there is no flat bonus for logging in.
- **Tension is full on return.** Unattended Self-Weaving may spend Tension while the player is
  away, but the first touch after an absence restores it, so even a short check-in can weave at
  once. (v0.6: the returning player waited ~4.5 min for Tension — a 2–4-min check-in could not
  shape at all.)
- **Attunement is a level, not a switch.** The first hand act attunes the universe to 0.9; every
  further act adds 0.05 (max 1). For the rest of its life, Self-Weaving draws **the player's own
  longest chain** (not the optimal one) at that strength, and it knots only if the player knotted
  in this universe (and only while cool). An unattended universe gets the simple weakest-pair
  Thread at half strength.
- **Longer pays smoothly.** Late universe, one check-in at minute 30 (unattended 141 %): 1 min
  152 % · 2 min 152 % · 3 min 153 % · 4 min 155 % · 5 min 155 % · 8 min 156 % · 12 min 159 % ·
  16 min 163 % · 20 min 166 % — no step larger than 5 points (v0.6: a 4-point cliff at minute 5).
  Most of the gain comes in the first minutes; what longer sessions add comes from **Flares** (5.8).
- **Present play pays per hour.** Late game, a fully present player (Time Flow) earns 685 Constants
  per hour against 462 unattended; it is Meaning, Clarity and the Cosmos that reward presence, not a
  bigger daily total (presence is ~5 % of a steady player's day, so Constants per day differ by only
  ~12 % between engaged and casual players — by design).
- Journey (week 9+): shaped universes average 153–161 % Meaning, unshaped ones 137–140 %.

**Ashfall** — the universes nobody shaped.
- They earn normal Constants (absence is never punished), move the Cosmos at 25 % (5.14) and are
  summarized in one line on the return screen and in the Observatory
  (*"6 universes passed while you slept"*).
- **On every return the player witnesses the best Ashfall universe**: the return screen shows its
  epitaph and it counts fully for the Cosmos. A long absence is therefore never worth less than
  a short one.
- The day-0 flood (~30–40 short universes on the first day) is summarized the same way; the
  Observatory groups Ashfall by night.
- Simulated universe 1 (Time Flow off), Constants per hour: check-in every 15 min 69 · constant
  active play 63 · checks every 2 h 23. Constants per hour stay hidden in universe 1, so this is
  information only. With Time Flow (universe 2+): active 124 · check-in 87 — check-in never beats
  presence, also within ±20 % of every swept parameter (review S5).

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
  faster but reaches Fever (h 0.60) and ends at 59 % Meaning and 11 % fewer Constants per hour.
- **Knots** *(universe 3+, Invariant Knotwork)*: crossing Threads form a Knot (costs 3 Tension):
  +0.06 capture on **every** tier, *above* the normal cap — the only way past the ceiling — plus a
  lot of heat (+0.55 to the waste share, v0.7: was 0.45, so the reckless Extinction survives a
  −20 % change). Knots fray (half-life ~8 min). Simulated: a player who knots only while cool and
  cuts Knots when hot gains ~7 % Meaning (143 vs. 134 %) and +10 % Constants per hour, peaking at
  h 0.53; a player who spends all Tension on Knots overheats, ends lower (131 %) and suffers an
  Extinction — also if they put the phone down once the warning shows. **Knots are how engaged
  players meet the heat system.**

**Limits**: **Tension** — each node of a Thread costs 1, cap 3 (+1 per 90 s, upgradable). Threads **fray**
(half-life ~10 universe-minutes). Weaving never stops decay.

Simulated value (universe 1, Time Flow): Weaving adds +13 % Meaning and +19 % Constants per hour
— all of it from quality, none from speed (v0.5: half the gain was speed — review R8). Threads
cannot lift a tier above its cap; Knots and Resonance are where the skill ceiling lives.
Patterns (saved layouts) re-apply a design in one gesture. Accessibility: sequential node
selection gives the identical effect.

**Flares** (v0.7, from the playtime brainstorm — present-only). For 60 s in every ~150 s a node
flares (a supernova burst, a comet passing, a Mind waking). A Thread drawn through a flaring node in
its window is **1.6× as strong**. Flares are never shown or used while away and never change the
shaped/attuned status — they give the minutes after the first Thread a decision (*where* is the next
flare, and is Tension worth saving for it?), which is why longer check-ins pay smoothly (5.7).
*Open for the paper prototype*: whether one Thread per ~1.5–3 min plus Flares feels like play, not
like waiting.

### 5.9 Waste Heat — the punishment

All flux a tier fails to capture becomes **Waste Heat**. **Temperature** is the smoothed share of
current flux turning into heat, plus the heat of what the player does, reduced by cooling:

```
h = smoothed( waste share + Knot heat + Thread heat + Dusk heat ) × radiator cooling   0 … 1, ≈ 2 min
Thread heat = 0.06 per accelerating (Nebula) Thread + 0.12 per tier-skipping Thread
Dusk heat   = 0.8 × min(1, (40 − Epoch)/20) × e^(−0.35 × Red Dwarf Forms)   from Epoch 40 on (v0.7)
```

**Heat in the ordinary arc** (v0.6, review R3). Every universe's Long Dusk runs hot unless the
player places Red Dwarfs or radiators; speed Threads, tier-skipping and Knots add heat on top.
So heat is met by everyone — not only by Knot players. v0.7: Dusk heat ramps up over 20 Epochs
instead of 40 and peaks higher, so neglect is punished in the middle of the Dusk, not half an Epoch
before the Last Light disarms Scorch (review S4).

| Line | Temperature | Effect (identical online and away, except Scorch) |
|---|---|---|
| **Haze** | h ≥ 0.25 | Sky dims, red haze, the Witness notices. A warning |
| **Fever** | h ≥ 0.50 | Capture falls gradually with heat (up to −50 % at h = 1); Forms age twice as fast; Tension regen halved |
| **Scorch** | h ≥ 0.70 for 2 min; the fuse is lit only while present | **Extinction Event**: 40 % of Life, Mind and Archive Forms lost, Threads touching Life snap, a Heat Scar. A lit fuse burns on if the player looks away; absence never lights one |

- **Graded, not a cliff**: the capture penalty is linear and capped, so heat cannot run away. In
  simulation every ±20 % parameter change moves results smoothly (v0.2: a 5 % change dropped
  idle Meaning from 74 % to 17 % — review N2).
- **Who meets heat** (simulated): careful play peaks at h 0.18 (radiators in time); a player who
  checks every 2 h reaches Fever in the Dusk (held at 0.69 while away — absence never lights the
  fuse); a player who stops caring at minute 20 Scorches at Epoch 22; reckless Knots cause an
  Extinction (Epoch 88), and so does looking away after the warning. All four hold within ±20 % of
  every swept parameter. In the 16-week journey (median of 5 attendance seeds), the player is
  present in Fever in **2 (casual) / 5 (steady) / 10 (engaged)** universes in week 1 — 18 / 19 / 21 %
  of the universes they are present in. Since *Directed Self-Organization* cools only while away
  (v0.8), heat stays a present decision after day 2. Honest limit: one in five casual attendance
  patterns sees no Fever in week 1, and raising Dusk heat (0.8 → 1.0) does not change that — a
  careful 2 × 6-min player simply is rarely present in the Dusk. For that cohort the "Fever
  approaching" notification (10) is the lever, and the closed test decides.
- **Scars are rare by design** (decision v0.7, review S4). The three journey profiles play
  managed and suffer no Extinction in 16 weeks; Scars are the consequence of risky *present* play
  (reckless Knots, abandoning the Dusk) and stay so. They are a story beat — the Witness remembers
  them, the Letting Go shows them as hot nodes — not a routine tax.
- **Playtest target and metric** (v0.8): `fever_seen_present` — the player was present while the
  Temperature was at or above the Fever Line, logged once per universe. Target: **≥ 60 % of D7
  players have at least one**, reported by sessions per day so the casual cohort is visible on its
  own. Levers if it misses, each followed by `--checks` (careful play must stay out of Fever):
  (1) Dusk heat 0.8 → 0.9, (2) Dusk ramp 20 → 15 Epochs. **Never** lower the Fever Line — that
  punishes careful players too. The first Dusk is not "taught" with a radiator prompt: it is allowed
  to reach Fever once; the Witness notices the warmth (no instruction), and the radiator unlock is
  explained after the fact.
- **Scars must be noticed when they happen**: a card on the next Big Bang screen (*"this universe
  carries a Scar: −4 % Life capture"*, once per Scar), the Witness line, and a visible crack on the
  Temperature ring until it heals. Analytics `scar_gained` / `scar_healed`; expect < 10 % of
  players ever to get one.
- **Heat Scars**: each Extinction leaves a Scar that persists through Heat Death and lowers the
  Life capture cap by 0.04 — it hurts every player, engaged or not (3 Scars ≈ −12 % Meaning).
  **One Scar heals per real day** in which the player completes a clean (never in Fever) shaped
  universe (v0.7; v0.6 healed one per shaped universe, so three Scars were gone in one evening).
  Max 3. Never sold. *Annealing* (an extra heal) is cut: it treated a rare wound as a routine one.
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

1. **Tuning (resets every universe).** Your uninscribed Constants form a *tuning budget*. It buys
   **tuning steps** T = log2(1 + budget/100): every doubling of the budget buys one more step, so it
   never saturates (v0.6: one capture scalar, saturated at 1,800 Constants on day ~1 — review S1).
   The steps are **split between Fine-Structure (α) and Gravity (G)**, which pull against each
   other. Tuning is not consumed — at Heat Death all sliders return to neutral and the full budget
   is free to redistribute.
2. **Inscribing (permanent).** You can permanently *inscribe* Constants into an **Invariant** —
   a law of physics that holds in every future universe. Inscribed Constants leave the tuning
   budget forever. Strong permanence vs. flexible power.

| Tunable constant | Per step | Cost |
|---|---|---|
| Fine-Structure (α) | Life, Minds, Archives capture +6 % (rich chemistry); **each Heat Scar cuts this gain by a quarter** (scarred life is simpler) | Dusk heat +18 % and Knot heat +15 % (complex chemistry runs hot) |
| Gravity (G) | Stars and Planets capture +12 % | none of its own — but the steps it takes are missing from α |

Thread Tension (τ) is **not** a slider (v0.8): "more Tension, faster fraying" is the choice that
pinching a Thread already gives; more Tension stays an Invariant (*Wider Weave*).

Simulated (late universe, unattended, same budget): all steps on α 135 % · balanced 141 % · all on
G 129 %. Leaning to one extreme costs 4–9 % Meaning. **The best split moves with the universe**
(v0.8; v0.7 claimed this but the simulator disagreed — Directed automation paid α's Dusk heat for
free): best α of 12 steps, unattended, clean 2D 8 vs. 3 Scars + 4D 1; fully present, 2D 11 vs.
3 Scars + 4D 9. Honest caveat: near the optimum the curve is flat (±1–2 points), so the slider is a
*direction* (rich and hot vs. sturdy and cool), not a precise puzzle.

**The Cosmological Constant Λ is not a tuning slider** (decision v0.4). Faster expansion dilutes
matter (capture cap × Λ^−0.25) and leaves less Light per Epoch. In every simulated journey a
speed-tuned player lost on *both* Constants and Clarity — a trap, not a trade-off. Λ instead
belongs to **Challenge universes** and **Brief Universes**, where its pressure is the point.
Simulated: a Λ ×1.5 universe reaches 56 % instead of 78 % Meaning and earns fewer Constants per
hour (58 vs. 63) — the decision holds under Meaning^1.5.

**Brief Universes** (v0.7, replace the Daily Anomaly — review S7, S9). A small seeded universe
(10^120, Λ ×1.5, ≤ 15 min) the player can open **on demand** in a **side slot beside the main
chain**; it never pauses the main universe. There is no bank and nothing accrues, so nothing is
lost by not playing. Its rewards are mostly **not Constants**: a palette fragment, an Atlas entry, a
Witness memory, plus a modest Constants payout scaled to the current universe size (simulated late:
370 Constants in 15 min, ~0.6 of a late universe; ~1 % of a day's Constants). It has **Cosmos
weight 0**, so it never shifts the finale, and the time spent in it is counted *instead of* main-chain
presence, never on top (the journey gives it the first check-in on three days a week). **Brief
Universes open after the first natural Heat Death and are free** (v0.8); never on install day.
Trials open with *Knotwork* and are therefore part of *The Long Dark*.

**Invariants** — the journey simulation inscribes them in this order (steady player, v0.8 run,
day since install; casual / engaged in brackets for the late beats): *Stellar Nurseries* (more
starting Forms, 60, day 0.2) · *Emergence* (Minds, 150, day 0.6) · *Directed Self-Organization*
(700, day 1.9 — **first Invariant of the unlock**, 9) · *Wider Weave* (+1 Tension, day 2.5) ·
*Knotwork* (Knots; opens the first Trials, day 3.6) · *Self-Weaving Patterns* (day 5.5) · *Thermal
Inertia* (Fever Lines +0.05, day 8.0) · *Deep Time* (away ×2.5, day 12.0) · **Braid** (stage 5:
the reveal of the many universes, Constants ×1.5, day 20.9) · *Deep Time II* (away ×3, day 30.1) ·
**Archives** (stage 6: the fifth tier, day 43.1) · then the **late Invariants**, the Constants sink
of weeks 7–13 (v0.7, review S1):

| Late Invariant | Cost | Steady (casual / engaged) | The new decision |
|---|---|---|---|
| **Dimensions** | 210k | day 56.4 (58.4 / 54.9) | Per universe: **2D** (no Knots, Resonance ×2, Dusk heat ×0.7 — cool and patient) or **4D** (Knots cost 2 Tension instead of 3 and fray twice as fast — hot and busy) or 3D. Simulated: 2D 646 vs. 4D 679 Constants/h at peak heat 0.09 vs. 0.69 — within ±10 %, two styles, not a best answer (4D fully present runs one step below Scorch) |
| **Arrow of Time** | 225k | day 70.4 (72.8 / 68.6) | A **reversal window** at Epochs 30–33 replays the universe's Echo: full value if the player is present, 0.5 × Attunement if attuned and away, nothing if unshaped. A scheduled, present-only moment in the Dusk |
| **Conservation of Memory** | 240k | day 85.3 (87.9 / 82.8) | 5 % of the last universe's Meaning carries into the next one; the Witness grows a little clearer. Reached around the finale; carries into Afterlight as an Echo |

Between the Archives and the finale a new Invariant arrives at least every 14–15 days for every
profile (check: ≤ 16 days), and each one is a choice with a cost, not a multiplier.

**Meta progression: universes get richer, then deeper** (simulated steady player, average
Meaning per universe): weeks 2–4 ≈ 124 % (Minds, Knots, automation) → weeks 11–16 ≈ 143 %
(Archives, Dimensions, Arrow of Time). Universe size grows with every Invariant, but only changes
pacing (5.7).

Later meta layers: **Trials** (curated Challenge universes, e.g. no Planets, Λ fixed at maximum)
in the side slot, opening with *Knotwork* (day 3–10) rather than at the Braid (review S12), Cosmos
weight 0, rewards in the Atlas. *Re-shaping* (replaying a past universe's seed) is a Trial type, not
a separate system (review S13).

### 5.12 What resets and what persists

| Element | At Heat Death | At Afterlight (New Cosmos+) |
|---|---|---|
| Order, tier stocks, Forms, Light | resets | resets |
| Temperature, Threads, Knots, Tension, Attunement | resets | resets |
| Era, Echo/Meaning of the run | resets (→ Constants) | resets |
| Tuning of constants (α vs. G) | resets to neutral, budget refunded | resets |
| Dimension chosen (2D / 3D / 4D) | chosen again each Big Bang | chosen again |
| Constants budget (uninscribed) | persists | resets |
| Universe size | derived from Invariants (5.7) | back to 10^120 |
| Self-Organization discovered, Time Flow setting | persists | persists |
| Cosmos / Clarity | persists | a fresh Cosmos (new track) |
| Heat Scars | **persist** (one heals per real day with a clean shaped universe) | cleared — *the new cosmos forgets its wounds; the Witness does not* |
| Echo carry-over (*Conservation of Memory*) | 5 % of the last Meaning carries into the next universe | resets (returns with the Echo) |
| **Inscribed Invariants** | **permanent** | become **Echoes**: re-inscribe at half cost |
| Saved Weave Patterns | **permanent** | **permanent** |
| Observatory, epitaphs, Ashfall log, the Witness's memory, cosmetics, achievements, settings | **permanent** | **permanent** |
| Brief Universes (free, after the first Heat Death), Trials (from *Knotwork*, paid) — the side slot | own slot, Cosmos weight 0; Atlas entries, palettes and Witness memories are permanent | Brief Universes stay open; Trials reopen when *Knotwork* is re-inscribed as an Echo |

The v0.5 "Multiverse reset" column described a reset the game never performed; it is replaced
by Afterlight, the one real reset after the finale (review R4, R11).

**Afterlight is authored Cosmoses, each with an end** (v0.7, review S3). v0.6's "capture ×0.85"
made late universes reach 58 % unattended against 141 % in Cosmos I — a slog. Instead:
- **Cosmos II, *Ember*** (the one that ships, as a €3.99 expansion, 9): capture cap ×0.97, Fever
  Lines −0.05, and **heat feeds Light** — Light income rises with Temperature on a bell curve that
  peaks near Haze (h 0.35) and falls off above Fever, so the away clamp (0.69) is *not* the optimum
  and absence cannot farm heat. Simulated late universe: one check-in 139 % vs. absent 126 % (Cosmos
  I unattended: 141 %). Its own Clarity rate: finale on day 42 (steady), 36 (engaged), 52 (casual)
  of Afterlight, re-inscribing Invariants as Echoes at half cost.
- **Cosmos III, *Glass*** (built only on data, 9): no Self-Weaving; Directed Self-Organization is
  kept, so nights still matter (simulated: unattended 124 % vs. 141 % in Cosmos I, 88 %; v0.6's "no
  automation" gave 4 %).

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
| A Brief Universe (high Λ, side slot) | *"brief, and bright. like a held breath."* |
| Last Light | *"nearly everyone has gone home."* |

**Epitaphs.** At each Heat Death the Witness writes an epitaph from the run's data (constants,
Meaning, extinctions, longest-lived world):

> *here lay a universe of heavy gravity and short, bright stars.
> a third of it became life. it was enough.*

A steady player sees ~190 shaped and up to ~250 witnessed-Ashfall epitaphs before the finale, so
the budget is **150+ template fragments** (constants, Meaning, Scars, longest-lived world, era of death) with
repetition tracking, plus **~30 hand-written lines** reserved for special runs (first Mind, a
clean universe after three Scars, the first Extinction, Meaning above 150 %). In the Letting Go
the player assembles a **12-word epitaph** from *any word* of their past epitaphs, in any order —
the only one the player writes.
Epitaphs are stored in the Observatory and can be shared as images with the universe's seed.

**Witness budget for the side slot and Afterlight** (v0.7, review S14). Brief Universes and Trials
get a **one-line epitaph** from a separate, small fragment set (~40 fragments), never the full
template. Each authored Cosmos brings one new voice of ~60 lines; Cosmos II is budgeted, Cosmos III
only if it is built.

**The mystery.** Who is the Witness? Hints accumulate across universes; at the Braid (stage 5)
the Witness quotes the player's first epitaph verbatim — it is the accumulated Echo of every
universe the player has shaped, the only thing that has ever survived a Heat Death. Its Clarity
is the long-term progress track, and letting it go is the ending (5.14).

### 5.14 Final goal — bring the Cosmos to rest, let the Witness go

Full design: `docs/Final_Goal_and_Stages.md` (result of a two-designer brainstorm).

- **The Cosmos** is the multiverse's own Order, starting at 10^120. Each main-chain Heat Death
  lowers it by `0.051 × size × Meaning × w` Cosmic Epochs — `size = 1 + 0.25 n` (n Invariants,
  5.7). **The weight w is continuous** (v0.7, review S2): `w = 0.25 + 0.75 × min(1, (M/M₀ − 1)/0.25)`,
  where M₀ is the Meaning the same universe would have reached unattended (a cached baseline). A
  universe the player lifted 25 % above its unattended self counts fully; one Thread that changed
  little counts little more than Ashfall. Unshaped universes count 0.25; the **best Ashfall
  universe witnessed on each return** counts 1. **Side slots (Brief Universes, Trials) count 0**
  (review S9), so only the main chain moves the Cosmos and there is one calibration. Read the other
  way, the same value is the Witness's **Clarity %** = (120 − log10 Cosmos) / 120: as the multiverse
  runs down, its memory becomes clearer. `0.051` is calibrated once, with every main-chain beat
  modelled, so the steady profile finishes on day ~77; the other profiles are the test. (It rose
  from 0.0395 because the average shaped weight is now ~0.55, not 1; v0.8's seeded early game
  moved it from 0.054 to 0.051.)
- **Reveal points, not caps** (v0.6, review R5): the v0.5 soft caps (40 % until the Multiverse,
  80 % until Archives) never bound in simulation, so they are gone. At 40 % Clarity the Cosmos
  moves onto the Sky and the Witness's voice changes; at 80 % the goodbyes begin (stage 7).
- **Simulated journey** (`balance_sim.py --journey`, 16 weeks from install, three daily
  check-in schedules, 15 % of check-ins and one day a week missed, Brief Universes taking the first
  check-in on three days a week, never on install day; seed 0 shown, the 5-seed median finale is
  casual 95.7 [94.3–99.1] · steady 77.2 [77.0–78.0] · engaged 64.8 [64.2–66.2]):

  | Player | Check-ins | Shaped/day | Braid | Archives | Clarity 40 % | 80 % | Letting Go | Attended hours to it |
  |---|---|---|---|---|---|---|---|---|
  | Casual | 2 × 6 min | 1.1 | day 22.5 | day 45.1 | day 48 | day 81 | **day 96** (week 14) | 13.8 h |
  | Steady | 4 × 8 min | 2.5 | day 20.9 | day 43.1 | day 39 | day 65 | **day 77** (week 11) | 31.5 h |
  | Engaged | 8 × 10 min | 5.2 | day 20.1 | day 42.0 | day 34 | day 56 | **day 66** (week 10) | 62.3 h |

  The Braid and the Archives are bought with Constants, which come mostly from absence, so they
  arrive within ~2.5 days for every profile (v0.8: the seeded early game removed the casual
  player's dead first week). **Presence shows in Clarity**: on day 21, engaged players are at
  23.6 %, steady 19.1 %, casual 14.0 % (5-seed medians; engaged 1.69× casual — the check asks
  ≥ 1.3×), through how much their check-ins lift each universe and how many they shape — not
  through a login bonus.
- **Hours, honestly counted** (v0.7, review S6). One ledger, with the same missed check-ins as the
  journey, by day bucket — attended hours in days 0–7 / 7–30 / 30–90: casual 1.0 / 3.3 / 8.8 h,
  steady 2.8 / 9.3 / 24.7 h, engaged 8.3 / 21.0 / 56.2 h. Against v0.6 (13.5 / 30 / 57 h to the
  finale) the journey itself is about as long; the added hours come from Flares and the smooth
  check-in curve (minutes that now pay), the late Invariants (weeks 7–13 have decisions), Brief
  Universes and Trials (optional sessions), and Cosmos II. The realistic target is **~3× attended
  hours per retained player** (casual ~35–40 h, steady ~90–100 h, engaged ~160–190 h including
  Cosmos II); the brainstorm's 4× only holds against nominal schedules. Fund weeks 1–6 first.
- **The Letting Go** (opt-in, at 100 % Clarity): a final universe at 10^120 whose nodes are the
  player's best past universes (≤ 24), labelled with their epitaphs; Scars return as hot nodes.
  Offline runs it to Epoch 10, then it pauses — the Last Light plays only with the app open. The
  Witness speaks one clear line per Epoch and fades; the player chooses 12 words from their own
  epitaphs. The ending's score is the Meaning of this final universe.
- **Afterlight**: authored Cosmoses, each with its own Clarity track and end — Cosmos II *Ember*
  (5.12; finale on day 36–52 of Afterlight), Cosmos III *Glass* only if data supports it. Universes
  go back to 10^120 and Invariants are re-inscribed as Echoes at half cost; the 12 words name the
  player's first self-authored Invariant and become the first line of the new voice. After the last
  authored Cosmos, Afterlight continues endlessly with seeds and seasons.

| # | Stage | When (simulated) | Introduces |
|---|---|---|---|
| 1 | Spark | Universe 1, 0–10 min | Cascade, Light, Forms, first Thread |
| 2 | The Fall | Universe 1, 10–65 min | Life, Temperature, Dusk heat, first Heat Death; the Cosmos appears dimly |
| 3 | Clay | Day 0 – day 1–4 | Tuning α vs. G, inscribing, Minds (*Emergence*), Time Flow, Big Rip, Brief Universes (after the first Heat Death). **Free tier ends** when the third Invariant is offered (day 1.3–3.5, after ≥ 60 attended min or a present Heat Death) |
| 4 | Wounds & Craft | Weeks 1–3 | Scars, Knots, Resonance, Flares, Patterns, Attunement, the first Trials (*Knotwork*) |
| 5 | The Many | Weeks 3–4 | The **Braid** Invariant, the reveal, Clarity % labelled |
| 6 | Deep Time | Weeks 5–7 | Deep Time II, the **Archives** tier, Age of Archives |
| 7 | The Dimming | Weeks 8–11 | **Dimensions**, **Arrow of Time**, dimmer Big Bangs, the Witness's goodbyes (no budget cuts) |
| 8 | The Letting Go | ~Weeks 9–14, opt-in | Final universe of memory; *Conservation of Memory* around it |
| ∞ | Afterlight | Cosmos II (~5–8 weeks), then endless | *Ember*, the new voice |

## 6. Progression & pacing targets

Checked with `.claude/skills/idle-economy-math/scripts/balance_sim.py` — `--checks` (34 design
targets, all passing, ~1 min) and `--journey` (15 targets over 16 weeks, 5 attendance seeds, plus a
Cosmos II run, all passing, ~25 min on 4 cores). Thresholds keep a margin and the journey checks
every profile. **Robustness sweep** (v0.7, review S5): `--checks` also reruns the core pillars with
each of 10 parameters (`constants_exp`, `dilution`, `dusk_heat`, `aging`, `knot_heat`, `accel_heat`,
`thread_bonus`, `radiator_k`, `skip_leak`, `attune_first`) at ×0.8 and ×1.2. The pillars: careful
play beats naive, sloppy, shortcut and no-weave play per hour; check-in ≤ active (Time Flow);
stop-at-20 scorches; reckless Knots scorch. All hold. **Seeds** (v0.8, review O8): attendance is
drawn for a fixed 130-day horizon, and the journey checks hold for every seed, except the two
Fever-exposure checks and the offer day, which use the median and report the worst seed.

| Milestone | Target | Simulated |
|---|---|---|
| First Form bought | < 10 s | ✔ (starlight + 3 free Forms) |
| Planets / first Thread / Life | ~2 / ~4 / 8–12 min | 2.2 / 3.9 / 8.4 min |
| First automation (Self-Organization) | ~15–20 min | 17.8 min |
| Largest gap between new content, first hour | ≤ 15 min | 8.3 min |
| First Heat Death | 55–90 min active | 64.6 min (check-in players ~40 min, auto-chained) |
| Careful play beats sloppy, naive, shortcut, no-weave (C/h, Time Flow) | ≥ +10 % each, ±20 % sweep | 124 vs. 70 / 88 / 110 / 104 |
| Heat in the ordinary arc | rare checks reach Fever; careful play does not; stop-at-20 scorches | 0.69 vs. 0.18; Epoch 22 |
| A 3-min check-in shapes; longer pays smoothly | ≥ +5 %; no step > 5 points | +8 % (1 min) … +18 % (20 min), max step 4 |
| Late present play vs. unattended, per hour | present ≥ unattended | 685 vs. 462 Constants/h |
| Tuning extremes cost Meaning | ≥ 3 % | α-only −4 %, G-only −9 % |
| The best α/G split moves with Scars and Dimensions | unattended ≥ 2 steps, present ≥ 1 | best α 8 vs. 1 (unattended), 11 vs. 9 (present): clean 2D vs. 3 Scars + 4D |
| Dimensions 2D vs. 4D | within ±10 % C/h | 646 vs. 679 /h |
| Afterlight *Ember* / *Glass* | check-in > absent ×1.1 / unattended ≥ 85 % of Cosmos I | 139 vs. 126 % / 88 % |
| Unlock offered (after ≥ 60 attended min or a present Heat Death) | median days 1–5, every seed ≤ 10 | day 1.3 / 1.9 / 3.5 (engaged / steady / casual); worst seed 8.0 |
| Braid / Archives, every profile and seed | weeks 3–5 / 5–9 | day 20.0–26.5 / day 41.8–48.9 |
| Presence shows in Clarity: day 21, engaged vs. casual | ≥ 1.3× every seed | 23.6 vs. 14.0 % (1.69×) |
| A new Invariant from the Archives to the finale | every ≤ 16 days | max gap 14.1–15.1 days |
| Week-1 Fever while present (median of seeds) | ≥ 2 universes and ≥ 5 % every profile | 2 / 5 / 10 universes, 18 / 19 / 21 % (casual worst seed: 0) |
| Meaning rises late (weeks 2–4 → 11–16) | ≥ +10 % | 125 → 144 % (steady) |
| Late universes per day (steady) | 8–25 | 15 |
| Brief Universes' share of Constants | ≤ 5 % | 1 % |
| The Letting Go | ~10–12 weeks (steady) | casual 14 · steady 11 · engaged 9–10 weeks |
| Cosmos II *Ember* finale | days 35–50 (steady) | day 42 (36–52) |

**Content map, weeks 1–16** — at least one new decision per stretch (review R5, S1):

| Weeks | New decision | Simulated effect |
|---|---|---|
| 1 | Minds; tuning α vs. G vs. inscribing (the best split moves with Scars); Time Flow; Brief Universes | Meaning > 100 %; extremes −4…−9 % |
| 1–2 | Directed automation vs. hand-shaping; Wider Weave; Knots (heat vs. capture); first Trials | +7 % Meaning (managed Knots) |
| 1–2 | Resonant chains vs. cheap pairs; Flares; Patterns | Weaving +13 % Meaning; check-ins pay smoothly |
| 2–3 | Thermal Inertia; Deep Time (more universes vs. attention) | pacing |
| 3–4 | Braid: Constants ×1.5, the reveal | story beat |
| 4–6 | Deep Time II; which universe to shape at a check-in | Attunement +10 % (8-min check-in) |
| 6–7 | Archives tier: a fifth link to weave and keep cool | +14 % Meaning |
| 8–9 | **Dimensions**: 2D (cool, resonant) vs. 4D (cheap, hot Knots), per universe | two styles within ±10 % |
| 10–11 | **Arrow of Time**: be present in the reversal window (Epochs 30–33) | present-only Echo replay |
| 9–14 | The Dimming, the goodbyes; *Conservation of Memory*; the Letting Go | story |

## 7. UX & screens

1. **Sky (main screen)**: full-screen generative universe with 12–30 nodes; huge falling
   exponent at the top; Meaning % and Light below; Temperature ring with Fever Lines.
   Draw Threads directly on the sky; tap only inspects. The Witness writes at the sky's edge.
2. **Cascade panel** (bottom sheet): flow diagram of tiers with capture %, waste, Forms to buy
   with Light cost and time-to-afford, live Meaning and projected Constants (no Constants/hour —
   that is on the Big Bang screen). **Time Flow** control from universe 2.
3. **Big Bang screen**: the α ↔ G slider with the tuning steps the budget buys, the Dimension
   picker (after *Dimensions*), Inscribe action, active Scars, Constants per hour across recent
   universes, and a "What will remain" summary.
4. **Invariants**: constellation-shaped tree of inscribed, permanent laws of physics.
5. **Observatory**: archive of past universes (snapshot, constants, Meaning, Scars, epitaph);
   Ashfall grouped by night, each group with its witnessed epitaph.
6. **Side slot**: Brief Universes (on demand) and Trials, with the Atlas of what they gave.
7. Settings: notation (exponent / scientific / named), battery saver, notifications, audio,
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
  (*Directed Self-Organization*) becomes affordable **and** the player has had at least 60 attended
  minutes or was present at a Heat Death (v0.8: with seeded automation the gate otherwise came after
  30 attended minutes for a casual player — less than one universe 1). Simulated (5-seed medians): day 1.3 after 120 attended min (engaged), day 1.9 after 56 min
  (steady), day 3.5 after 31 min — at a present Heat Death — (casual; worst seed day 8.0).
  **Never on the return screen.** Without the unlock, Auto Big Bang keeps running on free rules and
  Constants keep banking, so nothing is lost by waiting. The offer screen shows the player's own
  numbers: their away universes' Meaning (~15 %) beside what *Directed* gives (~60–90 %). Log the
  attended minutes at the offer and break conversion down by them.
- **One-time unlock — "The Long Dark"** (**€6.99**): every Invariant after *Emergence*, the
  Braid and beyond, Observatory history and **the Letting Go** — the whole journey to its end.
  (Renamed: "Multiverse" named four different things in v0.5.)
- **Cosmos expansions** (v0.7, review S8, **€3.99** each): each authored Afterlight Cosmos (*Ember*,
  later perhaps *Glass*) is a content expansion — new rules, a new voice, its own Clarity track. It
  is content, never Clarity, power or speed in Cosmos I. **Build Cosmos II only if soft-launch data
  shows ≥ 25 % of unlock buyers reach the Braid within 35 days of purchase** (simulated: day 20–22)
  and buyers' D30 retention is at least 2× that of non-buyers; Cosmos III only if Cosmos II sells. Decided before
  launch, so the store page never promises Afterlight inside the €6.99.
- **Supporter Pack** (€4.99): cosmetic only, plus a hand-written Witness line in the credits.
- **Seasonal cosmetic universes** (€2.99): palettes, node styles, soundscapes, Heat Death cinematics.
- **Validation — decided in this order** (v0.8). Fake-door taps overstate purchases by ~2–4×.

  | Gate | Signal (window, sample) | Decision |
  |---|---|---|
  | Closed test: fake door on the Big Bang screen | taps among players who saw it (≥ 300 viewers) | ≥ 8 %: build the €6.99 unlock · 4–8 %: build it and test €4.99 vs. €6.99 in soft launch · < 4 %: cosmetic-only free model, *The Long Dark* content free |
  | Soft launch: real purchase | bought by D14 among D7-retained players (~2,000 D7 players per arm to tell 1.5 % from 2.5 %) | ≥ 2.5 %: keep, global launch · 1.5–2.5 %: better offer screen (own numbers, above) plus the €4.99 test, retest · < 1.5 %: cosmetic-only |
  | Cosmos II build | as above | build as a €3.99 expansion, or put the effort into Trials and seasons |

  The offer is not moved earlier: after the seeding rule it already comes on day ~2–4, and an
  earlier offer would sell *Directed* before its value has been seen.
- **Steam premium** (full game including every Cosmos expansion) is the planned revenue anchor;
  with no ads, paid mobile acquisition is not expected to pay back at €6.99.
- Never sold: stopping decay, Scar healing, extinction protection, offline time scale, Clarity.

## 10. Retention & live ops

- Local notifications from predicted events ("First life emerged", "Fever approaching",
  "Heat death in ~1 h"), max 1–2 per day. **Never** a "universe ending unshaped" or "you missed
  …" notification — it would turn attention into an obligation (review R13).
- **Brief Universes** on demand: small seeded high-Λ universes (≤ 15 min) in the side slot, with
  Atlas, palette and Witness rewards; no daily bank, nothing expires (5.11).
- **Trials** from *Knotwork* on: curated rule sets in the side slot (5.11).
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
- Weaving: Nebula/Cluster/System/Biosphere Threads, max 3, Tension, fraying, Flares (no Knots, no Patterns).
- Waste Heat with Haze/Fever/Scorch, Heat Scars, Vent Threads, and the ordinary-arc heat sources
  (Dusk heat, acceleration heat, tier-skip leak) — so the closed test can measure the Fever target.
- Heat Death cinematic, Big Bang with the α ↔ G slider, 4 Invariants.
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
| Punishment too rare to matter | Dusk heat in every universe, speed and tier-skip heat, Knots; a lit fuse cannot be dodged; Dusk heat robust under ±20 %; playtest target ≥ 60 % see Fever in week 1; Scars kept rare on purpose (a story beat) |
| Presence becomes a login counter | No flag bonus; continuous Attunement and Cosmos weight reward how much the player changed; Tension full on return; Flares reward minutes; no guilt notifications |
| The meta plays itself | Automation at half strength unless attuned, and attuned automation copies the player's own chain; late Invariants are decisions with costs; content map (6) |
| Balance rests on hand-picked parameters | ±20 % sweep of 10 parameters in `--checks` |
| Waste Heat frustrates | Temperature ring, Fever warnings + notification, Witness foreshadowing, cooling tools, Scars heal |
| Weaving gesture unclear or fiddly | Guided first Thread, snap-to-node, ≥ 44 pt nodes, sequential-select alternative; paper prototype first |
| Narrator becomes noise | Strict line budget, fades fast, toggle in settings |
| Exponent-heavy UI hard to read | Exponent-first notation, color-coded tiers, onboarding tooltips |
| Balance across wildly different constants | Headless bot-run tests for every constants preset |
| Premium-unlock model limits revenue | Stage-gated free tier, Steam premium as anchor, cosmetics; real-purchase test in soft launch (≥ 2.5 % of D7) |
| Scope creep | MVP fixed (12); soft launch adds only Minds, Knots, Patterns, unlock, cloud save; Braid, Archives, late Invariants, Trials, Brief Universes, the Letting Go and Cosmos II are post-launch updates. Seals merged into the Atlas, Re-shaping into Trials; one Cosmos ships (review S13) |

## 14. Roadmap (high level)

1. **Paper prototype (1–2 weeks)**: Weaving on a phone-sized mock with 12–30 nodes (v0.8 protocol).
   8–10 players, two 20-min sessions each, one with Flares and one without, **order
   counterbalanced** (half start without). A facilitator plays the universe and reveals Flares every
   ~150 s for 60 s. Measures: Threads per minute; Flares used (a Thread through the flaring node inside
   its window); idle gaps > 60 s; "did the waiting feel like play or like waiting?" (1–5). Pass:
   median ≥ 0.4 Threads/min with Flares, ≥ 50 % of Flares used, median score ≥ 3.5 with Flares and
   ≥ 0.5 above without. If it fails: Flare cadence 150 → 90 s **with the window scaled to 36 s** (the
   40 % duty cycle stays), then Tension regen 90 → 60 s, then a Flare that rewards a *cut*. Never add
   tapping. Repeat the same pass lines in the first digital grey-box sky, where the game, not a
   facilitator, sets the pace.
2. **Grey-box prototype (4–6 weeks)**: cascade + Light + Weaving + Temperature in Unity; port the
   simulator to EditMode tests. Key question: *is shaping a decline fun minute to minute?*
3. **Vertical slice (8–10 weeks)**: MVP scope above, art/audio target quality.
4. **Closed test (4 weeks)**: Android, analytics funnel, tune pacing.
5. **Soft launch (8 weeks)**: Minds, Knots, Patterns, unlock purchase, cloud save — nothing else
   (review R14).
6. **Global launch** + live ops cadence; Steam version.
7. **Post-launch updates**: Braid and Archives; Trials and Brief Universes; Dimensions, Arrow of
   Time and Conservation of Memory; the Letting Go; then Cosmos II *Ember* as the first €3.99
   expansion if ≥ 25 % of buyers reach the Braid — each with its simulator check before content
   work starts. Named checks (v0.8): **Big Rip** — an early Rip never beats a natural Heat Death in
   Constants per hour; **the Letting Go** — its Meaning differs by ≥ 15 % between the best 24 and a
   random 24 of the player's past universes (otherwise the score is decoration); **Trials** — Cosmos
   weight 0, and with Brief Universes ≤ 5 % of Constants.

## 15. Decisions log

- **Manual interaction**: no tapping for progress; active play is **Weaving** (5.8).
- **Waste Heat**: a real punishment — Fever Lines, Extinction Events and cross-reset Heat Scars (5.9).
- **Reset vs. persist**: explicit split; tuning resets, inscribed Invariants and Scars persist (5.11, 5.12).
- **Narrative**: a faint narrator, the Witness, growing clearer with memory (5.13).
- **Final goal**: bring the Cosmos to rest (= Witness Clarity 100 %), then the opt-in Letting Go; Afterlight endless (5.14).
- **v0.8 (answers to the v0.7 open questions, after an independent review, simulated)**:
  - Q5 casual first week: basic Self-Organization seeds every tier to 8 Forms before buying the
    cheapest. Root cause: "cheapest first" never bought Life, so away universes before *Directed*
    reached 3.5–6 % Meaning and a casual player spent a week on them. Casual week-1 Meaning 7 → 76 %.
  - O4: Brief Universes open after the first natural Heat Death, free; never on install day (a
    simulator bug had put the install session in a Brief Universe). Trials stay at *Knotwork*.
  - O5: the unlock is offered only after ≥ 60 attended minutes or a present Heat Death (day
    1.3–3.5); the offer screen shows the player's own away Meaning beside *Directed*'s.
  - O2/O3: *Directed* cools only while away; Fever metric `fever_seen_present` by sessions per day;
    levers Dusk heat then ramp, never the Fever Line; the first Dusk is not taught with a radiator
    prompt. Simulated week-1 Fever: 2 / 5 / 10 universes (median); one casual seed in five sees
    none, and Dusk heat 0.8–1.0 does not change it.
  - O1: Scars cut α's Life gain by a quarter each and α adds Knot heat, so the best α/G split moves
    (8 → 1 steps unattended, 11 → 9 present); τ is no longer a slider.
  - O6/O7: presence is measured in Clarity (day 21 engaged ≥ 1.3× casual: 1.69×), not in the Braid
    day; the casual alarm is Clarity on day 30 < 17 % (simulated 21.8 %).
  - O8: journey checks over 5 attendance seeds from a fixed horizon. O9–O11: Flare window scales
    with cadence, counterbalanced prototype order; monetization windows and samples; Big Rip,
    Letting Go and Trials checks named; reset table updated.
  - `COSMOS_C` 0.054 → 0.051, `COSMOS_C2` 0.116 → 0.108 (recalibrated).
- **v0.7 (fixes for the v0.6 independent review, simulated)**:
  - S1 late meta: tuning buys log2(1 + budget/100) steps, split α (Life/Minds/Archives capture, more
    Dusk heat) vs. G (Stars/Planets capture) — extremes cost 4–9 %; late Invariants *Dimensions*
    (210k), *Arrow of Time* (225k), *Conservation of Memory* (240k) are modelled decisions and the
    Constants sink; a new Invariant every ≤ 16 days after the Archives.
  - S2 presence: Tension full on return; Attunement is a level (0.9 + 0.05 per hand act) and copies
    the player's own longest chain; Cosmos weight continuous, 0.25…1 by Meaning lifted over the
    unattended baseline; a 3-min check-in shapes and longer check-ins pay smoothly (Flares).
  - S3 Afterlight: authored Cosmoses. *Ember* (cap ×0.97, Fever Lines −0.05, heat→Light bell curve
    at h 0.35, own Clarity rate, finale day 34–54); *Glass* keeps Directed buying (88 % of Cosmos I
    unattended).
  - S4 heat: Dusk heat 0.8 ramping over 20 Epochs (stop-at-20 scorches at Epoch 22, robust); Knot
    heat 0.55; Scars heal one per real day; Scars are rare by design and *Annealing* is cut; week-1
    Fever counted as a share of present universes (33 / 21 / 15 %).
  - S5 robustness: ±20 % sweep of 10 parameters in `--checks`; check-in ≤ active with Time Flow
    (universe 1 at ×1 shown for information only, as Constants/h is hidden there). High Λ is not a
    sweep pillar (Λ is not a slider; its own check stays).
  - S6 hours: one attended-hours ledger with attendance noise; target ~3× per retained player, not 4×.
  - S7 sessions: check-ins ≤ 10 min; Brief Universes on demand (no bank), mostly non-Constants
    rewards, Cosmos weight 0; they replace the Daily Anomaly.
  - S8 business: *The Long Dark* runs through the Letting Go; Cosmos expansions €3.99; Steam includes
    all; Cosmos II only if ≥ 25 % of buyers reach the Braid.
  - S9 Cosmos budget: side slots weight 0; `COSMOS_C` calibrated once (0.054, steady day 77);
    Cosmos II has its own rate (0.116, steady day 42).
  - S10–S14: text aligned (sessions 2–10 min, universe lengths); model shortcuts listed (16); Trials
    open at *Knotwork*; Seals → Atlas, Re-shaping → Trials, one Cosmos ships; side-slot epitaphs are
    one line, each Cosmos voice ~60 lines.
  - Changed against the review's advice: the "Constants/day engaged vs. casual" gap is not a target
    (presence is ~5 % of the day; presence pays per hour, 693 vs. 462, and in Meaning and Clarity).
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

- **Model shortcuts** — do not quote the simulator for these: the journey uses a balanced α/G split
  and fixed Dimension choices per profile (casual 2D, steady 3D, engaged 4D); Flares are a fixed
  60-of-150-s cycle, not node events; Patterns, Big Rip, Supernovae, the comet, Vents and Black
  Holes are timeline-only; Trials, the Letting Go and *Glass* as a full journey are not simulated
  (each gets its named check before content work, 14); naive and tier-skip weaving attune like
  careful weaving (their own chain is what gets copied); the journey profiles are careful players,
  so real Fever exposure will be higher than simulated.
- **Weaving feel** (test-gated): the paper-prototype protocol and pass lines in 14, repeated in the
  grey box.
- **Heat exposure** (test-gated): ≥ 60 % of D7 players with `fever_seen_present`, by sessions per
  day. A careful casual player is rarely present in the Dusk; if that cohort misses the target, the
  "Fever approaching" notification is the first lever, then Dusk heat 0.9, then the ramp.
- **4D at full presence** peaks at h 0.69, one step below Scorch: a player who knots in 4D lives at
  the edge. Intended (4D is the hot style); watch Extinction rates per Dimension in soft launch.
- **The α/G slider is a direction, not a puzzle**: near the optimum the curve is flat (±1–2
  points). If players ignore it, simplify it to three presets (rich / balanced / sturdy).
- **Day-0 flood** (decided: keep the chain; return screen of three rows, time-lapse of ≤ 6
  universes). Prototype it with 1, 6, 20 and 40 universes.
- **Monetization** (test-gated): the decision table in 9.
- **Casual finale at week 14** (decided: keep). Alarm: median Clarity on day 30 < 17 % for players
  with ≤ 2 sessions a day (simulated 21.8 %). Levers, simulated against the same data: lowering
  `SHAPE_REF` to 0.20 does not help casual players (21.4 %, finale day 96); raising the unshaped
  weight to 0.30 does (22.9 %, day 93) but pays absence. If the alarm fires, first check that short
  casual check-ins actually shape (Attunement), and only then touch the weights.
