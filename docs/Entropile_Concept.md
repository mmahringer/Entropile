# Entropile — Game Concept

**An incremental where the numbers go down.**

| | |
|---|---|
| Genre | Incremental / idle, ambient strategy |
| Platform | iOS & Android (Unity), PC/Steam later |
| Session | 2–7 min check-ins, runs of 1–3 h (early) to 1–2 days (late) |
| Audience | Idle/incremental fans (Antimatter Dimensions, Universal Paperclips, Cell to Singularity players), ambient/cozy game players, science-curious adults |
| Monetization | Free-to-play, cosmetic + comfort IAP, opt-in rewarded ads, one-time "Ad-free Observatory" |
| Status | Concept v0.1 |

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
   and coming back is always a story worth seeing.

## 3. Player fantasy

A quiet, cosmic gardener at the end of time. Not a god who creates from nothing, but one
who guides what's left. The emotional tone: melancholic, awe-struck, gentle — the feeling
of watching embers or a sunset, with the satisfaction of a well-tuned machine.

## 4. Core loops

| Loop | Duration | What the player does |
|---|---|---|
| Moment | seconds | Buy **Forms** that capture decay flux; **weave Threads** that accelerate and direct the decay; watch the Temperature |
| Session | 2–7 min | Reach the next **Epoch** (one order of magnitude of Order lost), unlock a new Form, rebalance flows, set the shape before leaving |
| Run (Universe) | 1 h → days | Ride the decline from 10^120 to 10^0 through eras: Stellar → Planetary → Living → Mindful → Fading |
| Meta (Multiverse) | weeks | At Heat Death, convert **Echo** into **Constants**, choose new physics for the next Big Bang, tune physics (resets) or inscribe permanent **Invariants** (persist) |

## 5. Core systems

### 5.1 Order — the falling number

- Every universe starts with **Order (Ω)** at 10^120 (a nod to the cosmological-constant
  problem). Order decays exponentially: `dΩ/dt = −λ·Ω`.
- Shown primarily as its exponent: a large, elegant **"10^87"** counting down. Each integer
  step is an **Epoch** — the run's natural progress bar (120 epochs per universe).
- The decaying amount per second is the **Flux**. Flux is the only real "income" in the game.
- Flux that nobody captures becomes **Waste Heat** — visually a dim red haze that grows as
  the universe ages, and a real threat (see 5.10). Efficiency (captured / total flux) and
  Temperature are headline stats.

### 5.2 The Cascade — shaping the decay

Decay flows down a cascade of tiers. Each tier is itself a **decaying stock** that feeds
the next. Nothing lasts; everything passes its energy on.

| Tier | Captures flux from | Decays into | Visual |
|---|---|---|---|
| **Stars** | Order (primordial gas) | Stellar ash, heavy elements | Blue-white points, nebulae |
| **Planets** | Dying stars | Eroded worlds | Orbits, rocky/oceanic spheres |
| **Life** | Planets | Fossils (feed Echo) | Bioluminescent spreads on planets |
| **Minds** | Life | Memories (strong Echo) | Thin network lines between worlds |
| **Archives** *(late)* | Minds | — (preserve Echo past heat death) | Crystalline structures in the dark |

- Each tier has **Forms** (buyable upgrades/generators) that raise its capture efficiency
  `η = 1 − e^(−k·forms)` or change its behavior (e.g. *Red Dwarfs*: low capture, very long
  life; *Supernovae*: burst capture, seeds planets fast).
- Tiers unlock as the universe ages: Planets around epoch 110, Life ~95, Minds ~70,
  Archives in later universes. The cascade grows *while the source shrinks*.

### 5.3 Paying in what remains

A sinking economy cannot use fixed prices. **Every Form costs a fraction of its paying stock**
(e.g. 0.4 % of current Order, growing ×1.12 per Form owned). Buying is literally spending the
universe:

- Star Forms are paid with Order → each purchase pushes the falling number down faster.
- Planet Forms are paid with Stars, Life Forms with Planets, etc.
- The central tension: **shape more now** (more capture, faster decline) **or let it fall
  naturally** (longer run, more waste heat).

### 5.4 Echo — what existed

- **Echo** is the only number that only goes up. It accumulates from structures existing over
  time (`Echo += Life·dt`, Minds count much more). It measures *how much the universe meant*.
- Echo is shown small and warm, below the big falling number — a quiet ratchet.
- At Heat Death, Echo becomes the prestige currency.

### 5.5 Eras

The run passes through named eras with distinct visuals, music layers and mechanics:

| Era | Epochs (approx.) | New mechanic |
|---|---|---|
| Primordial Light | 120–110 | Tutorial: Stars, first Forms |
| Stellar Age | 110–90 | Planets, first Threads (Weaving), supernova bursts |
| Age of Worlds | 90–70 | Life, Fever Lines matter, Knots |
| Age of Minds | 70–40 | Minds, Vent Threads, Witness speaks clearly when Minds exist |
| The Long Dusk | 40–10 | Red dwarfs, black holes as late flux sources |
| The Last Light | 10–0 | Archives, final choices, Heat Death sequence |

### 5.6 Idle accelerates decay

- **Offline, the universe runs faster** (offline time scale, e.g. ×2, upgradable). Leaving is a
  decision: if your cascade is well shaped, deep time is enormously productive; if not, much
  of the flux becomes Waste Heat (5.10) — and Waste Heat has teeth. The run still advances
  and meta progress is never lost, but a careless departure can scar the universe.
- Woven Threads (5.9) keep working offline and fray at the offline rate, so the last thing a
  player usually does before leaving is **weave the shape they want the universe to fall into**.
- **Return screen — "While you looked away…"**: a short time-lapse of the sky with epochs
  passed, structures born and died, extinctions, peak life, Echo gained — and one line from
  the narrator (5.12).

### 5.7 Heat Death — prestige

- When Order drops below 10^0 the last stars go out. The player can also trigger an early
  **Big Rip** (reduced reward) once the Age of Minds is reached.
- Heat Death is a cinematic: lights fade one by one, the music resolves, and the narrator
  writes the universe's **epitaph**. Then: silence, a single point, a new **Big Bang**.
- Reward: **Constants** = f(Echo), sub-linear (≈ √ of log-scaled Echo), with projected
  gain and gain-per-hour visible during the run.

### 5.8 Constants — new physics each Big Bang

Constants have **two uses**, and that choice is the heart of the meta game:

1. **Tuning (resets every universe).** Your total Constants form a *tuning budget*. Before each
   Big Bang you distribute it across physical constants. Tuning is not consumed: at Heat
   Death all sliders return to neutral and the full budget is free to redistribute.
2. **Inscribing (persists across all resets).** You can permanently *inscribe* Constants into
   an **Invariant** — a law of physics that holds in every future universe. Inscribed
   Constants leave the tuning budget forever. Strong permanence vs. flexible power.

Tunable constants are trade-off sliders, not pure buffs:

| Constant | Higher value | Lower value |
|---|---|---|
| Gravity (G) | Stars form fast, burn short | Slow, long-lived stars, more planets |
| Fine-Structure (α) | Rich chemistry → more Life capture | Simple chemistry, sturdier planets |
| Cosmological Constant (Λ) | Faster expansion: shorter run, bigger flux, **cools Waste Heat faster** | Longer, slower universes, heat lingers |
| Thread Tension (τ) | More Weaving tension, threads fray faster | Fewer, longer-lasting threads |
| Dimensions | 3 (default); 2 or 4 unlock exotic Forms | — |
| Arrow of Time | Unlockable: brief local reversals (rare event) | — |

**Invariants** (permanent, inscribed) — examples: *Conservation of Memory* (carry a share of
Echo into the next universe), *Stellar Nurseries* (start with Stars unlocked), *Self-Weaving
Patterns* (saved Weave patterns re-weave themselves after a Big Bang), *Thermal Inertia*
(Fever Lines start higher), *Deep Time* (longer offline time scale), Form-buying automation.

Later meta layers: **Multiverse** (run several universes with different constants and braid
their Echo), and **Challenge universes** (e.g. no Planets, Λ fixed at maximum).

### 5.9 Weaving — active play without tapping

Active play accelerates progress through **Weaving**: the player draws **Threads** of bent
spacetime through the sky, linking structures into chains. It is a calm, deliberate gesture —
closer to drawing a constellation than to tapping a button. A session typically has 2–6
weaving decisions, not hundreds of taps.

**The gesture**
- Press on a structure, drag through other structures, release. The ordered chain of
  structures becomes a Thread (a luminous filament along the drawn path).
- Swipe *across* an existing Thread to cut it (returns part of its Tension).
- Pinch on a Thread to tighten it (faster, shorter-lived) or loosen it (slower, longer-lived).

**What a Thread does**
- **Accelerates decay locally**: the source structures on the Thread decay ×3 faster.
  Faster decay = more flux *now*, so epochs pass faster and the cascade fills sooner.
- **Pipes flux down the chain** with a capture bonus (+η per link), so the accelerated
  decay is turned into structure instead of heat.
- **Resonance**: a Thread that follows the cascade order (Star → Planet → Life → Mind) gains a
  multiplier per correct link. Skipping a tier (Star → Life) works but **leaks Waste Heat**.
- **Knots**: where two Threads cross, a Knot forms — a pulsing convergence (supernova,
  planetary collision, cambrian burst) that releases periodic flux bursts but also heat.
  Knots are high-risk, high-reward.

**Limits**
- **Tension** is the weaving resource; each link costs Tension, it regenerates slowly and is
  capped (both upgradable, both affected by the constant τ). Max simultaneous Threads: 3 at
  start, upgradable.
- Threads **fray** — they have a half-life like everything else. Nothing is permanent.
- Weaving never stops decay; it only speeds it up and directs it (pillar: *shape, don't stop*).

**Progression of Weaving**
- Universe 1: simple 2-node Threads (Star → Planet), introduced in the Stellar Age.
- Later: longer chains, Knots, Vent Threads (5.10), and **Patterns** — saved Weave layouts
  that can be re-applied in one gesture (and, with an Invariant, auto-weave each Big Bang).

Accessibility: an alternative input lets players select chain nodes one after another and
confirm; the effect is identical. Weaving is never required — an idle-only player progresses,
just more slowly and with more Waste Heat.

### 5.10 Waste Heat — the punishment

All flux that is not captured becomes **Waste Heat (W)**. Unlike everything else, Waste Heat
does not decay on its own; it only spreads. Its share of the universe is the **Temperature**:

```
h = W / (W + Order + all structure stocks)          0 … 1
```

Physics as rule: structures live on **temperature gradients**. The hotter the background, the
smaller the gradient, the less any tier can capture. Fragile tiers suffer first:
`capture × (1 − h)^s`, with sensitivity s = 1 for Stars, 2 for Planets, 3 for Life, 4 for Minds.

**Fever Lines** — crossing a temperature threshold triggers an escalating penalty:

| Line | Temperature | Penalty |
|---|---|---|
| **Haze** | h ≥ 0.25 | Sky dims, red haze, Echo gain −15 %, the narrator notices |
| **Fever** | h ≥ 0.50 | Forms start to **fray**: the most heat-sensitive tier loses 1 Form every few minutes; Tension regen halved |
| **Scorch** | h ≥ 0.70 | **Extinction Event**: 60 % of Life and Minds die instantly, 25 % of their Forms are lost, all Threads touching Life snap |
| **Boil** | h ≥ 0.85 | Minds cannot form; Life Echo halved; Knots detonate (burst of heat) |

- Each line re-arms only after cooling below it again (hysteresis), so repeated sloppy play
  causes repeated extinctions.
- In a well-shaped universe the Temperature only reaches the high lines in the **Long Dusk**,
  when there is little left to lose. A badly shaped one hits Scorch in the Age of Worlds —
  that is the real cost.

**Heat Scars — punishment that survives the reset.** Every Extinction Event leaves a **Scar**.
Scars carry over Heat Death into the next universes: each Scar raises the starting background
temperature (+3 % h) and is visible as a faint red wound in the next Big Bang. Scars heal
one per **clean universe** (a run with no Extinction) or through the *Thermal Inertia*
Invariant. The Observatory shows each Scar with the universe that caused it.

**Cooling tools** (the player is never helpless):
- **Vent Threads**: weave a Thread from a hot region to the edge of the sky to radiate heat into
  the void (costs Tension, no flux gain).
- **Radiator Forms**: paid in Order — cooling costs the future.
- **Expansion**: higher Λ cools passively.
- **Black Holes** (Long Dusk): swallow heat and return it as a trickle of Hawking flux.

### 5.11 What resets and what persists

Some things reset with every universe; some survive across resets. The split is explicit
and shown on the Big Bang screen ("What will remain").

| Element | Heat Death (universe reset) | Multiverse reset (layer 2) | Never resets |
|---|---|---|---|
| Order, tier stocks, Forms | resets | resets | |
| Waste Heat / Temperature | resets | resets | |
| Threads, Knots, Tension | resets | resets | |
| Era, Echo of the run | resets (Echo → Constants) | resets | |
| Tuning of constants (G, α, Λ, τ …) | **resets to neutral, budget refunded** | resets | |
| Constants budget (uninscribed) | persists | resets (→ Multiverse currency) | |
| **Inscribed Invariants** | persists | persists | |
| **Heat Scars** | **persist** (heal over clean runs) | cleared | |
| Saved Weave Patterns | persist | persist | |
| Echo carried by *Conservation of Memory* | partly persists | resets | |
| Observatory (past universes, epitaphs, Scars) | persists | persists | ✔ |
| Narrator's memory (5.12) | persists | persists | ✔ |
| Cosmetics, achievements, settings | persist | persist | ✔ |

Design intent: **resetting things** give each run a fresh shape and a fast early game;
**persisting things** make every universe a chapter of one story — both the gifts
(Invariants, Patterns) and the wounds (Scars).

### 5.12 The faint narrator — the Witness

A single, barely-there voice accompanies the decline: **the Witness**. It writes short lines
of text at the edge of the sky — faint, small, lowercase italic serif at ~35 % opacity, fading
after a few seconds. It is never a tutorial and never gives orders; it observes.

**Faintness as progression.** In the first universe the Witness is almost illegible: lines
appear in fragments with missing words (*"…was… so much light…"*). It grows clearer with every
universe whose Echo was carried over (*Conservation of Memory*), with Archives, and with Minds
in the current run. A player who invests in memory literally hears the voice more clearly.

**Rules of voice**
- At most one line every ~3 minutes of active play; never during menus or purchases.
- Max ~12 words. No exclamation marks. No numbers except when writing epitaphs.
- Speaks of the universe as something loved and passing; gentle, occasionally dry humor.
- Remembers across resets (past constants, extinctions, scars, epitaphs) and refers to them.
- Never tells the player what to do — but its observations are reliable hints.
- Can be turned off or set to "clear" (full legibility) in settings.

**Triggers & sample lines**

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

**Epitaphs.** At each Heat Death the Witness writes an epitaph composed from the run's data
(constants, peak life, extinctions, longest-lived world, Echo), e.g.:

> *here lay a universe of heavy gravity and short, bright stars.
> one world held life for nine epochs. it was enough.*

Epitaphs are stored in the Observatory and can be shared as images with the universe's seed.

**The mystery.** Who is the Witness? Hints accumulate across universes; the Multiverse layer
reveals that the Witness is the accumulated Echo of every universe the player has shaped —
the only thing that has ever survived a Heat Death. The faint voice was the player's own past.

## 6. Progression & pacing targets

| Milestone | Target |
|---|---|
| First Form bought | < 10 s |
| Planets unlocked | ~3 min |
| Life unlocked / "wow" moment (first living world) | ~8–12 min |
| First automation | ~20 min |
| First Heat Death (natural) | 60–90 min |
| Second universe to Heat Death | 40–60 min |
| Minds / Invariants meaningful | universe 3–5 |
| Multiverse layer | ~2–3 weeks of normal play |

Balancing is supported by `.claude/skills/idle-economy-math/scripts/balance_sim.py`, which
simulates the Order → Stars → Planets → Life cascade.

## 7. UX & screens

1. **Sky (main screen)**: full-screen generative universe; huge falling exponent at the top,
   Echo below, Flux/Efficiency gauge and Temperature ring with Fever Lines. Draw Threads
   directly on the sky; tap only inspects. The Witness writes at the sky's edge.
2. **Cascade panel** (bottom sheet): vertical flow diagram of tiers with capture %,
   waste heat, Forms to buy, time-to-afford.
3. **Constants (Big Bang) screen**: tuning sliders, Inscribe action, active Scars, and a
   "What will remain" summary of persisting elements.
4. **Invariants**: constellation-shaped tree of inscribed, permanent laws of physics.
5. **Observatory**: archive of past universes (snapshot image, constants, Echo, Scars, epitaph).
6. Settings: notation (exponent / scientific / named), battery saver, notifications, audio.

One-hand portrait layout; all key actions in the lower 40 % of the screen.

## 8. Art & audio direction

- **Visuals**: generative, shader- and particle-driven; minimal UI in thin serif + mono
  numerals. Palette shifts with age: blue-white → gold → amber → deep red → infrared black.
  Fewer, larger, slower particles as the universe ages. Waste heat as a red haze.
- **Audio**: generative ambient score; each tier adds a layer (stars = high glassy tones,
  planets = drones, life = organic plucks, minds = choir pads). Overall pitch and tempo drop
  with each era. Heat Death ends on one sustained note.
- Haptics: soft pulses on Epochs, a long fading vibration at Heat Death.

## 9. Monetization (ethical, on-theme)

- **Ad-free Observatory** (one-time): removes ads, grants rewarded-ad bonuses free.
- **Cosmetics**: universe palettes, star shapes, soundscapes, Heat Death cinematics.
- **Comfort**: extra offline time scale, extra Constants preset slots, Observatory size.
- **Rewarded ads (opt-in)**: double the offline Echo summary, one free Constants reroll,
  one Tension refill. Daily caps.
- Never sell Scar healing or extinction protection — the punishment must stay earned.
- Never sell "stop the decay" — it would break the core fantasy.

## 10. Retention & live ops

- Local notifications from predicted events ("First life emerged", "Heat death in ~1 h").
- Daily "Anomaly": a seeded universe modifier with a small reward.
- Seasonal **Cosmic Events** (e.g. "The Year of Supernovae") with cosmetic rewards.
- Shared seeds: share a universe's constants with friends and compare epitaphs/Echo.
- Later: asynchronous leaderboards per weekly seed (Echo achieved).

## 11. Technical overview (Unity)

- Unity 6 LTS, URP 2D, IL2CPP, iOS/Android. Simulation in plain C# separated from
  presentation (see `.claude/skills/unity-idle-architecture`).
- Numbers stored in **log space** (`LogNum`), decay applied analytically; offline progress
  via closed-form decay-chain (Bateman) solutions with step-simulation fallback.
- Data-driven tiers/Forms/Constants as ScriptableObjects, balance overridable by Remote Config.
- JSON saves with versioned migrations, cloud save via UGS; notifications, IAP, mediation
  per `.claude/skills/unity-mobile-idle-platform`.

## 12. MVP scope (vertical slice)

- One full universe: Order, Stars, Planets, Life (no Minds/Archives).
- 3 eras of visuals and music, Heat Death cinematic, Big Bang with 3 tunable Constants.
- Weaving with 2–3-node Threads (no Knots), Waste Heat with Haze/Fever/Scorch and Heat Scars.
- The Witness: ~30 lines plus template epitaphs, faintness progression.
- Offline progress + return screen, save/load, notation settings.
- 6–8 Invariants, Observatory with last 5 universes.
- Analytics on the key funnel; no monetization in the first closed test.

**Success criteria for the closed test:** D1 ≥ 40 %, ≥ 50 % of D1 players reach first Heat
Death, ≥ 60 % of those start a second universe, qualitative feedback that decline "feels
good / beautiful".

## 13. Risks & mitigations

| Risk | Mitigation |
|---|---|
| Falling numbers feel like losing | Big Echo/epoch celebrations, framing as "eras", efficiency stat, gorgeous visuals per epoch |
| Fraction-based costs feel abstract | Show costs as "epochs of Order" (time the run loses) and as the visual dimming |
| Offline acceleration feels punishing | Never lose meta progress; return screen highlights what was created |
| Theme too niche / melancholic | Warm tone, gentle humor in epitaphs and Form descriptions, short sessions |
| Waste Heat punishment frustrates | Clear Temperature ring and Fever Line warnings, Witness foreshadowing, cooling tools always available, Scars heal |
| Weaving gesture unclear or fiddly | Guided first Thread, generous hit areas, snap-to-structure, alternative sequential-select input |
| Narrator becomes noise | Strict line budget, fades fast, toggle in settings |
| Exponent-heavy UI hard to read | Exponent-first notation, color-coded tiers, onboarding tooltips |
| Balance across wildly different constants | Headless bot-run tests for every constants preset |

## 14. Roadmap (high level)

1. **Prototype (4–6 weeks)**: grey-box cascade in Unity, sim tests, find the fun of "shaping".
2. **Vertical slice (8–10 weeks)**: MVP scope above, art/audio target quality.
3. **Closed test (4 weeks)**: Android, analytics funnel, tune pacing.
4. **Soft launch (8 weeks)**: monetization, notifications, cloud save, 2 more tiers.
5. **Global launch** + live ops cadence; Steam version with longer sessions.

## 15. Decisions log

- **Manual interaction**: no tapping for progress; active play is **Weaving** (5.9).
- **Waste Heat**: a real punishment — Fever Lines, Extinction Events and cross-reset Heat Scars (5.10).
- **Reset vs. persist**: explicit split; tuning resets, inscribed Invariants and Scars persist (5.8, 5.11).
- **Narrative**: a faint narrator, the Witness, growing clearer with memory (5.12).

## 16. Open questions

- Exact Fever Line thresholds and Scar strength — to be tuned with the balance simulator.
- Should Knots be available in universe 1 or unlocked via an Invariant?
- Should epitaphs be fully template-driven or hand-written for special runs?
