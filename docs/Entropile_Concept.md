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
| Moment | seconds | Buy **Forms** that capture decay flux; tap a collapsing structure to channel a burst |
| Session | 2–7 min | Reach the next **Epoch** (one order of magnitude of Order lost), unlock a new Form, rebalance flows, set the shape before leaving |
| Run (Universe) | 1 h → days | Ride the decline from 10^120 to 10^0 through eras: Stellar → Planetary → Living → Mindful → Fading |
| Meta (Multiverse) | weeks | At Heat Death, convert **Echo** into **Constants**, choose new physics for the next Big Bang, unlock permanent **Laws** |

## 5. Core systems

### 5.1 Order — the falling number

- Every universe starts with **Order (Ω)** at 10^120 (a nod to the cosmological-constant
  problem). Order decays exponentially: `dΩ/dt = −λ·Ω`.
- Shown primarily as its exponent: a large, elegant **"10^87"** counting down. Each integer
  step is an **Epoch** — the run's natural progress bar (120 epochs per universe).
- The decaying amount per second is the **Flux**. Flux is the only real "income" in the game.
- Flux that nobody captures becomes **Waste Heat** — visually a dim red haze that grows as
  the universe ages. Efficiency (captured / total flux) is a headline stat.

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
| Primordial Light | 120–110 | Tutorial: Stars, tapping collapses |
| Stellar Age | 110–90 | Planets, supernova bursts |
| Age of Worlds | 90–70 | Life, habitable-zone placement mini-decision |
| Age of Minds | 70–40 | Minds, Memory routing, first Laws |
| The Long Dusk | 40–10 | Red dwarfs, black holes as late flux sources |
| The Last Light | 10–0 | Archives, final choices, Heat Death sequence |

### 5.6 Idle accelerates decay

- **Offline, the universe runs faster** (offline time scale, e.g. ×2, upgradable). Leaving is a
  decision: if your cascade is well shaped, deep time is enormously productive; if not, much
  of the flux becomes waste heat — but the run still advances, so nothing is ever "lost".
- **Observation (active play)**: while watching, the player can hold the *Zeno Lens*
  (quantum Zeno effect) to slow decay briefly for precise timing — a tactical tool with a
  cooldown, never a way to stop the decline.
- **Return screen — "While you looked away…"**: a short time-lapse of the sky with epochs
  passed, structures born and died, peak life, Echo gained.

### 5.7 Heat Death — prestige

- When Order drops below 10^0 the last stars go out. The player can also trigger an early
  **Big Rip** (reduced reward) once the Age of Minds is reached.
- Heat Death is a cinematic: lights fade one by one, the music resolves, the Echo total is
  read like an epitaph. Then: silence, a single point, a new **Big Bang**.
- Reward: **Constants** = f(Echo), sub-linear (≈ √ of log-scaled Echo), with projected
  gain and gain-per-hour visible during the run.

### 5.8 Constants — new physics each Big Bang

Before each Big Bang, the player spends Constants to **tune physical constants**. Each is a
trade-off slider, not a pure buff:

| Constant | Higher value | Lower value |
|---|---|---|
| Gravity (G) | Stars form fast, burn short | Slow, long-lived stars, more planets |
| Fine-Structure (α) | Rich chemistry → more Life capture | Simple chemistry, sturdier planets |
| Cosmological Constant (Λ) | Faster expansion: shorter run, bigger flux | Longer, slower universes |
| Dimensions | 3 (default); 2 or 4 unlock exotic Forms | — |
| Arrow of Time | Unlockable: brief local reversals (rare event) | — |

Plus a permanent **Laws** tree (bought with Constants) — e.g. "Conservation of Memory" (keep a
share of Echo between universes), "Stellar Nurseries" (start with Stars unlocked), automation
of Form buying, longer offline time scale.

Later meta layers: **Multiverse** (run several universes with different constants and weave
their Echo), and **Challenge universes** (e.g. no Planets, Λ fixed at maximum).

## 6. Progression & pacing targets

| Milestone | Target |
|---|---|
| First Form bought | < 10 s |
| Planets unlocked | ~3 min |
| Life unlocked / "wow" moment (first living world) | ~8–12 min |
| First automation | ~20 min |
| First Heat Death (natural) | 60–90 min |
| Second universe to Heat Death | 40–60 min |
| Minds / Laws tree meaningful | universe 3–5 |
| Multiverse layer | ~2–3 weeks of normal play |

Balancing is supported by `.claude/skills/idle-economy-math/scripts/balance_sim.py`, which
simulates the Order → Stars → Planets → Life cascade.

## 7. UX & screens

1. **Sky (main screen)**: full-screen generative universe; huge falling exponent at the top,
   Echo below, Flux/Efficiency gauge. Tap structures to inspect or channel.
2. **Cascade panel** (bottom sheet): vertical flow diagram of tiers with capture %,
   waste heat, Forms to buy, time-to-afford.
3. **Constants (Big Bang) screen**: sliders and cards with predicted effects.
4. **Laws tree**: constellation-shaped meta tree.
5. **Observatory**: archive of past universes (snapshot image, constants, Echo, epitaph).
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
  temporary Zeno Lens charge. Daily caps.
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
- 3 eras of visuals and music, Heat Death cinematic, Big Bang with 3 Constants.
- Offline progress + return screen, save/load, notation settings.
- 6–8 Laws, Observatory with last 5 universes.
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
| Exponent-heavy UI hard to read | Exponent-first notation, color-coded tiers, onboarding tooltips |
| Balance across wildly different constants | Headless bot-run tests for every constants preset |

## 14. Roadmap (high level)

1. **Prototype (4–6 weeks)**: grey-box cascade in Unity, sim tests, find the fun of "shaping".
2. **Vertical slice (8–10 weeks)**: MVP scope above, art/audio target quality.
3. **Closed test (4 weeks)**: Android, analytics funnel, tune pacing.
4. **Soft launch (8 weeks)**: monetization, notifications, cloud save, 2 more tiers.
5. **Global launch** + live ops cadence; Steam version with longer sessions.

## 15. Open questions

- Should tapping/channeling exist at all, or only allocation decisions?
- How visible should Waste Heat be — punishment or just information?
- Do Constants reset each universe or persist as presets?
- Narrative voice: silent universe, or a faint narrator (the "last mind") writing epitaphs?
