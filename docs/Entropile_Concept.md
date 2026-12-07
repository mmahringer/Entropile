# Entropile — Game Concept

**An incremental where the numbers go down.**

| | |
|---|---|
| Genre | Incremental / idle, ambient strategy |
| Platform | iOS & Android (Unity), PC/Steam later |
| Session | 2–7 min check-ins; universes of ~45–75 min early, multi-hour *Deep Universes* late |
| Audience | Idle/incremental fans (Antimatter Dimensions, Universal Paperclips, Cell to Singularity players), ambient/cozy game players, science-curious adults |
| Business model | Free to start, one-time unlock of the full Multiverse, cosmetic packs, no ads |
| Status | Concept v0.2 + final goal. Reviewed in `docs/Independent_Review_v0.2.md` — open critical issues listed in §16 |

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

Decay flows down a cascade of tiers. Each tier is itself a **decaying stock** that feeds
the next. Nothing lasts; everything passes its energy on.

| Tier | Captures flux from | Unlocks | Decays into |
|---|---|---|---|
| **Stars** | Order (primordial gas) | start (3 free Forms) | Stellar ash |
| **Planets** | Dying stars | Epoch 115 (≈ 3 min), 4 free Forms | Eroded worlds |
| **Life** | Planets | Epoch 105 (≈ 9 min), 4 free Forms | Fossils |
| **Minds** | Life | Epoch 80, from universe 2 (Invariant *Emergence*) | Memories |
| **Archives** | Minds | Deep Universes | — (preserve memory past Heat Death) |

- Each tier's capture efficiency is `η = 1 − e^(−k·Forms)` (plus Thread bonuses). Flux a tier
  doesn't capture becomes **Waste Heat** (5.9). The decay of the *last unlocked* tier is
  natural ash/fossils, not waste.
- Special Forms change behavior: *Red Dwarfs* (low capture, very long-lived — the Long Dusk
  engine), *Supernovae* (burst capture, seed Systems fast), *Black Holes* (Long Dusk: absorb
  heat, return Hawking flux).

### 5.4 Light and Forms — the economy

**Light** is the currency. It is the glow of captured flux, and its income measures *how well
the universe is shaped*, not how big it is:

```
Light/s = (base starlight + Σ_tier weight × share of current flux this tier captures)
          × (1 + 4 % per Form owned)
```

Every Form costs **Light** (the gate) **and a small sacrifice of its paying stock** (the theme):

- Light cost grows ×1.16 per Form owned in that tier — the classic idle "wait → buy" rhythm.
- Sacrifice: 0.4 % of the paying stock — Star Forms burn Order, Planet Forms burn Stars, Life
  Forms burn Planets. Buying is still literally spending the universe. (Numerically this is
  only ~0.002 Epochs per Form, so the dip must be sold by VFX, or the sacrifice made larger —
  see review N-items.)
- **Self-Organization** (≈ Epoch 106, ~7 min into universe 1): the first automation —
  the cheapest affordable Form is bought automatically every 30 s. Manual buying stays
  better for targeted shaping.

Simulated universe 1: purchases spread over the whole run (≈ 12 in the Primordial Light,
20 in the Stellar Age, 55 in the Age of Worlds, 10 in the Long Dusk) — no dead phases.

### 5.5 Meaning, Echo and the prestige reward

- **Echo** is the only number that only goes up: in every moment it grows by the *share of
  current flux that reaches Life* (Minds count extra from universe 2). Because it is
  scale-free, every Epoch contributes equally.
- **Meaning** = Echo ÷ 120 Epochs, shown as a percentage: *"31 % of this universe became
  life."* It is the run's score, readable at a glance, and the narrator speaks of it.
- At Heat Death, **Constants = C₀ × Meaning^0.7 × multipliers**. The exponent keeps a strong
  but fair gradient: a universe with 4× the Meaning yields ~2.6× the Constants.
- During the run the UI shows **projected Constants** and **Constants per hour**, so the player
  can judge pace vs. quality and the moment for an early Big Rip.

### 5.6 Eras

Universe 1 runs ~60 min of active play (≈ 0.5 min per Epoch).

| Era | Epochs | New content |
|---|---|---|
| Primordial Light | 120–115 | Tutorial: Nebulae, Stars, first Forms, first Thread (Nebula → Cluster) |
| Stellar Age | 115–105 | Planets, 2-node Threads, Supernovae, Haze becomes visible |
| Age of Worlds | 105–80 | Life, Fever Lines armed, Self-Organization, 3-node Threads |
| Age of Minds *(universe 2+)* | 80–40 | Minds, Vent Threads, the Witness speaks more |
| The Long Dusk | 40–10 | Red Dwarfs, Black Holes (cooling + Hawking flux); in universe 1 the Age of Worlds runs until here |
| The Last Light | 10–0 | Fever Lines disarmed, final choices, Heat Death sequence |

### 5.7 Idle accelerates decay — and absence is safe

- **While the player is away, universe time runs ×2** (upgradable via *Deep Time*). Leaving is
  a decision: a well-shaped cascade converts deep time into Meaning; a poor one wastes it.
- **Absence never causes an Extinction.** Offline, the Temperature can rise into Haze and
  Fever (lower Meaning) but is held just below the Scorch line, and Fever does not fray
  Forms while away. A notification warns when Fever is approaching.
- Threads keep working offline and fray at the offline rate, so the last thing a player
  usually does before leaving is **weave the shape they want the universe to fall into**.
- Because away-time runs faster, the most efficient pattern is **check in, shape, leave** —
  exactly the play pattern the game wants (pillar 5). Simulated universe 1, Constants/hour:
  check-in every 15 min with Weaving ≈ 114 · constant active play ≈ 90 · active without
  Weaving ≈ 69 · checking only every 2 h ≈ 65.
- **Return screen — "While you looked away…"**: a short time-lapse of the sky with Epochs
  passed, structures born and died, Meaning gained — and one line from the Witness (5.13).

### 5.8 Weaving — active play without tapping

Active play accelerates progress through **Weaving**: the player draws **Threads** of bent
spacetime through the sky, linking nodes into chains. It is a calm, deliberate gesture —
closer to drawing a constellation than to tapping a button. A session typically has 2–6
weaving decisions, not hundreds of taps.

**The gesture**
- Press on a node, drag through other nodes, release. The ordered chain becomes a Thread
  (a luminous filament along the drawn path). Snap-to-node with generous hit areas.
- Swipe *across* a Thread to cut it (returns part of its Tension).
- Pinch on a Thread to tighten it (faster, shorter-lived) or loosen it (slower, longer-lived).

**What a Thread does**
- **Accelerates decay** of the nodes it starts from. Threads may start at **Nebulae**, so they
  speed up Order itself — Epochs pass faster. Three fresh Threads ≈ 2.5× the base pace.
- **Pipes flux down the chain** with a capture bonus (+0.08 η per Thread), so the accelerated
  decay becomes structure, not heat.
- **Resonance**: a Thread that follows the cascade order (Nebula → Cluster → System →
  Biosphere → Mind) gains a multiplier per correct link. Skipping a tier works but **leaks
  Waste Heat**.
- **Knots** *(universe 3+)*: where two Threads cross, a Knot forms — periodic flux bursts plus
  heat. High risk, high reward; Knots are the main way an active player can overheat.

**Limits**
- **Tension** is the weaving resource; each link costs Tension, regenerates slowly and is
  capped (both upgradable, affected by the constant τ). Max 3 Threads at start.
- Threads **fray** (half-life ~10 min). Nothing is permanent.
- Weaving never stops decay; it only speeds it up and directs it.

Simulated value: +30 % Constants/hour vs. always-online play without Weaving, but +76–158 % vs.
no Weaving at all, and the simulator gives Threads for free (no Tension, no layout) — Weaving
currently acts mostly as a fast-forward (review N5).
Patterns (saved Weave layouts) re-apply a design in one gesture. Accessibility: an
alternative input selects nodes one after another and confirms; the effect is identical.

### 5.9 Waste Heat — the punishment

All flux a tier fails to capture becomes **Waste Heat**. The universe's **Temperature** is the
smoothed share of current flux that is turning into heat:

```
h = smoothed( waste flux / total flux )        0 … 1, smoothing ≈ 5 min
```

So Temperature reflects *how well the universe is shaped right now*: a well-shaped universe
stays cool all run; neglect, tier-skipping Threads and Knots heat it up. (Version 0.1 used a
heat stock that inevitably reached 100 % every run; see review C1.)

**Fever Lines** are armed once Life exists and disarmed in the Last Light:

| Line | Temperature | Penalty |
|---|---|---|
| **Haze** | h ≥ 0.25 | Sky dims, red haze, the Witness notices. Purely a warning |
| **Fever** | h ≥ 0.50 | Capture of every tier falls with heat (Life ×(1−x)³, Planets ², Stars ¹, x = how far above Fever); the most heat-sensitive tier loses 1 Form every 3 min (online only); Tension regen halved |
| **Scorch** | h ≥ 0.70 | **Extinction Event**: 60 % of Life and Minds die, 25 % of their Forms are lost, Threads touching Life snap |
| **Boil** | h ≥ 0.85 | Minds cannot form; Echo gain halved; Knots detonate |

- Capture penalties start only at Fever: below it, heat is information. (Penalties from
  Haze upwards created a runaway spiral in simulation — heat → less capture → more heat.)
- Lines re-arm only after cooling 0.1 below them (hysteresis): repeated neglect means
  repeated Extinctions.

**Heat Scars — punishment that survives the reset.** Every Extinction Event leaves a **Scar**
that persists through Heat Death: each Scar adds +0.03 to the Temperature of the following
universes and shows as a faint red wound in the next Big Bang. Max 3 Scars. A **clean universe**
(no Extinction) heals one Scar; the *Annealing* Invariant heals one more. Scars are never sold
away.

**Cooling tools**: Vent Threads (radiate heat into the void, costs Tension), Radiator Forms
(paid with Light and an Order sacrifice), higher Λ (cools passively), Black Holes (Long Dusk).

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
| Cosmological Constant (Λ) | Faster universe (more Constants/hour), cools faster, but less time to shape | Slower, longer universes, heat lingers |
| Thread Tension (τ) | More Tension, Threads fray faster | Fewer, longer-lasting Threads |
| Dimensions *(late)* | 3 default; 2 or 4 unlock exotic Forms | — |
| Arrow of Time *(late)* | Brief local reversals (rare event) | — |

**Invariants** (examples): *Emergence* (unlocks Minds), *Conservation of Memory* (Echo carry-over
bonus; the Witness grows clearer), *Stellar Nurseries* (more starting Forms), *Thermal Inertia*
(all Fever Lines +0.05), *Annealing* (heals one extra Scar per universe), *Self-Weaving Patterns*
(saved Patterns auto-weave after a Big Bang), *Deep Time* (offline ×2.5, ×3), *Wider Weave*
(+1 Thread).

**Meta progression: universes get richer, then faster, then deeper.**
- *Richer*: Invariants and starting Forms raise the Meaning a universe can reach.
- *Faster*: a stronger setup can afford a high Λ without overheating — universe 2 ≈ 40–50 min,
  later standard universes ≈ 20–30 min.
- *Deeper*: around the Multiverse layer, **Deep Universes** unlock (Order 10^240, Archives, more
  tiers) that last several hours and are designed for long absences.

Later meta layers: **Multiverse** (run several universes and braid their Echo) and **Challenge
universes** (e.g. no Planets, Λ fixed at maximum).

### 5.12 What resets and what persists

| Element | At Heat Death | At Multiverse reset |
|---|---|---|
| Order, tier stocks, Forms, Light | resets | resets |
| Temperature, Threads, Knots, Tension | resets | resets |
| Era, Echo/Meaning of the run | resets (→ Constants) | resets |
| Tuning of constants (G, α, Λ, τ …) | resets to neutral, budget refunded | resets |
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
- Never tells the player what to do — but its observations are reliable hints.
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
| Returning after a long absence | *"you were gone a long time. so were they."* |
| Clean universe (Scar healed) | *"cool, quiet, whole. thank you."* |
| Big Rip (early prestige) | *"too soon. but you knew that."* |
| High Λ chosen | *"you like them brief."* |
| Last Light | *"nearly everyone has gone home."* |

**Epitaphs.** At each Heat Death the Witness writes an epitaph from the run's data (constants,
Meaning, extinctions, longest-lived world):

> *here lay a universe of heavy gravity and short, bright stars.
> a third of it became life. it was enough.*

Epitaphs are stored in the Observatory and can be shared as images with the universe's seed.

**The mystery.** Who is the Witness? Hints accumulate across universes; at the Multiverse layer
the Witness quotes the player's first epitaph verbatim — it is the accumulated Echo of every
universe the player has shaped, the only thing that has ever survived a Heat Death. Its Clarity
is the long-term progress track, and letting it go is the ending (5.14).

### 5.14 Final goal — bring the Cosmos to rest, let the Witness go

Full design: `docs/Final_Goal_and_Stages.md` (result of a two-designer brainstorm).

- **The Cosmos** is the multiverse's own Order, starting at 10^120. Each Heat Death lowers it by
  an amount ∝ Meaning^0.5, so only well-shaped universes move it. Read the other way, the same
  value is the Witness's **Clarity %** = (120 − log10 Cosmos) / 120. One number: as the
  multiverse runs down, its memory becomes clearer. Soft caps: 40 % before the Multiverse layer,
  80 % before Archives.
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

Checked with `.claude/skills/idle-economy-math/scripts/balance_sim.py` (universe 1):

| Milestone | Target | Simulated |
|---|---|---|
| First Form bought | < 10 s | ✔ (starlight + 3 free Forms) |
| Planets unlocked | ~3 min | Epoch 115 ≈ 2.5–3 min |
| Life unlocked / first living world | ~8–12 min | Epoch 105 ≈ 9 min |
| First automation (Self-Organization) | ~20 min | Epoch 106 ≈ 7 min — too early, retune |
| First Heat Death | 60–90 min | Active 59 min · check-in 45 min · rare checks 77 min |
| Universe 2 | 40–50 min | — (needs meta model) |
| Minds / Invariants meaningful | universe 2–4 | — |
| Multiverse layer | ~2–3 weeks of normal play | — |

Simulated Temperature: active play peaks ≈ 0.22 (below Haze); rare-check play ≈ 0.43 (Haze);
no simulated profile reaches Scorch without neglect. Extinctions therefore come from
neglect while online, Knots, tier-skipping Threads and aggressive constants — to be verified
once those are modelled.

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

- **Free to start**: Spark, The Fall and Clay are free — the universe-1 epitaph and the "it
  remembers" hook are the free player's landing (the review recommends unlocking after the
  2nd–3rd Heat Death).
- **One-time unlock — "The Multiverse"** (€5–8): the full meta game, Deep Universes, Observatory.
- **Cosmetic packs**: palettes, node styles, soundscapes, Heat Death cinematics.
- **Supporter pack**: optional, cosmetic only.
- Never sold: stopping decay, Scar healing, extinction protection, offline time scale.
- PC/Steam: premium price, same content.

## 10. Retention & live ops

- Local notifications from predicted events ("First life emerged", "Fever approaching",
  "Heat death in ~1 h"), max 1–2 per day.
- Daily "Anomaly": a seeded universe modifier with a small reward.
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
- Heat Death cinematic, Big Bang with 3 tunable constants (G, α, Λ), 4 Invariants.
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
| Punishment too rare to matter | Knots, tier-skipping and aggressive Λ are designed heat sources; tune with simulator once modelled |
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
- **v0.2 (review fixes)**:
  - Temperature is the smoothed waste share of current flux, not a heat stock (C1).
  - Light is the purchase gate; Forms cost Light plus a stock sacrifice (C2).
  - Objective: Meaning per universe, Constants per hour across universes; Meaning is scale-free (C3).
  - Heat penalties start at Fever; absence never causes Extinctions; Scars capped at 3.
  - Sky nodes defined; Threads can start at Nebulae; Minds unlock via *Emergence* (universe 2).
  - Business model: free to start + one-time unlock, no ads.

## 16. Open questions

From `docs/Independent_Review_v0.2.md` (critical, block the grey-box prototype):
- **N1 — late decisions don't matter.** Stars/Planets decay slower than Order, so the cascade
  runs on built-up stocks; an active player who stops buying after Epoch 90 gets the identical
  result (confirmed). Rework tier decay rates / Meaning so purchases matter all run.
- **M4 — Meaning saturates (77–85 % for everyone)**, so Constants/hour rewards only speed. With
  *Deep Time* ×3, idle beats active.
- **N2 — heat is binary**: weavers never get hot (Scars irrelevant), others fall off a cliff.
  Add cooling that scales with heat so a sloppy run loses 10–25 %, not everything.
- **N3 — being in the app is punished** (fraying/Extinctions only online, offline ×2); one
  universe per night. Treat idle screen as away, apply Fever symmetrically, chain universes
  automatically overnight.
- Model Weaving properly (Tension, layout, Resonance) and universes 2–5 + the Cosmos in the simulator.
- Move the paid unlock earlier (after the 2nd–3rd Heat Death); onboarding density (≈15 concepts
  in 7 min, then nothing until ~min 39).

Further:
- Fever Line thresholds and Scar strength once Knots and tier-skipping are simulated.
- Is the premium-unlock model viable on mobile, or is a light F2P variant needed?
- Should epitaphs be fully template-driven or hand-written for special runs?
