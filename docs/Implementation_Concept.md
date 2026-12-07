# Entropile — Implementation Concept

**How to build the game described in concept v0.8, from paper prototype to global launch.**

| | |
|---|---|
| Version | 0.1, 7 December 2026 |
| Based on | `docs/Entropile_Concept.md` v0.8, `balance_sim.py` (v0.8, 34/34 + 15/15 checks), the 47 screen mockups (`mockups/`), the pitch deck (`pitch/`), the project skills in `.claude/skills/` |
| Reading of the request | "A concept for Implantation" is read as a **technical implementation concept**: how to build, test, ship and run the game. It does not change the game design; where building it raises a design question, the question is listed in section 13 |
| Marking | **[G]** marks a guess or estimate that no document or simulation in the repo backs. Everything without [G] follows from the concept, the simulator or a checked external source |

---

## 0. Summary

- **Engine:** Unity 6.3 LTS (supported until December 2027), URP, IL2CPP, iOS + Android, Steam later.
  The concept's "Unity 6 LTS" is kept, but the 6.0 LTS ran out of support in October 2026, so the
  project should start on 6.3.
- **The simulator becomes the game's core.** `simulate()` in `balance_sim.py` is ported almost line
  by line to a plain C# library (`Entropile.Core`) with no Unity dependency. Python stays the design
  tool; both read **one shared `balance.json`**, and a **parity test** compares per-Epoch traces of
  Python and C# for every policy. A drift between the designed and the built game becomes a red CI
  run, not a playtest surprise.
- **Away time** is simulated, not estimated: the current universe is finished with the same rules
  at a coarse step, and every later universe of the absence is a **cached Ashfall outcome** keyed by
  its setup. A two-day absence costs a few table lookups and at most a handful of fresh headless
  runs on a worker thread.
- **The Sky** is a custom 2D renderer: a few shaders for the six node types, instanced particles,
  ribbon meshes for Threads, an era palette LUT and a heat post-effect. UI panels use UI Toolkit.
  Budget: 60 fps while weaving, 30 fps while watching, < 5 % battery per 30 min of watching **[G]**.
- **Saves** follow the reset/persist table (concept 5.12) one to one: four save sections, each with
  its own reset rule, JSON with versioned migrations, atomic writes and cloud save from soft launch.
- **Store:** Unity IAP with four product types, all non-consumable or cosmetic; one `Entitlements`
  service is the only place that unlocks content, and a test asserts that no product touches the
  never-sold list (decay, Scars, extinction protection, offline speed, Clarity).
- **Analytics:** ~25 events built around the concept's own targets (`fever_seen_present`,
  attended minutes at the offer, shaped/attuned universes, Clarity by day).
- **Roadmap:** paper prototype → grey box → vertical slice → closed test → soft launch → launch,
  as in concept 14, with exit criteria per phase. With one full-time developer plus contracted art
  and audio, the closed test starts ~6–7 months after the paper prototype and global launch
  ~12–14 months after it **[G]**.

---

## 1. Scope and assumptions

**What is built, in which order** (from concept 12–14):

| Release | Content |
|---|---|
| **MVP / vertical slice** | One full universe (Order, Stars, Planets, Life), Light economy, Self-Organization, all eras through the Last Light, Weaving with up to 3 Threads, Tension, fraying, Flares, full Waste Heat (Haze, Fever, Scorch, Scars, Vents, Dusk heat, acceleration heat, tier-skip leak), Heat Death cinematic, Big Bang with α ↔ G, 4 Invariants, the Witness (~30 lines + template epitaphs), Observatory (last universe), offline progress and return screen, save/load, notation setting, analytics funnel, fake-door unlock screen |
| **Soft launch** adds | Minds, Knots, Patterns, the real unlock purchase, cloud save — nothing else |
| **Post-launch updates** | Braid and Archives; Brief Universes and Trials; Dimensions, Arrow of Time, Conservation of Memory; the Letting Go; Cosmos II *Ember* (€3.99, only if ≥ 25 % of buyers reach the Braid) |

**Assumptions** (all **[G]** unless the concept says so):
- Team: one full-time developer (Unity/C#), contracted 2D/shader artist and a composer/sound designer,
  part-time writer for the Witness from the vertical slice on. Section 11 scales the timeline.
- Launch languages: English and German **[G]** — the Witness's grammar templates make every extra
  language expensive (section 7).
- Minimum devices: Android 8.0 (API 26) with 3 GB RAM and an OpenGL ES 3.0 / Vulkan GPU; iOS 16 on
  iPhone XS and newer **[G]**.

---

## 2. Engine and technology stack

### 2.1 Engine choice

| Option | For | Against | Verdict |
|---|---|---|---|
| **Unity 6.3 LTS** (recommended) | Concept and skills already assume it; mature IAP, notifications, cloud services; IL2CPP on both stores; Steam with the same code; C# port of the simulator is direct | Licence and pricing policy risk; heavier runtime than needed for a 2D game | **Use it** |
| Godot 4 (C#) | Free, light, good 2D | Mobile IAP/notifications via community plugins; C# on iOS still less proven; no first-party cloud save | Fallback if Unity licensing becomes a problem |
| Native (Swift/Kotlin) or Flutter | Small binaries, best battery | Two codebases or no shader-heavy renderer; Steam needs a third port | No |

Unity 6.3 is the current LTS (supported until December 2027); Unity 6.0 LTS support ended in
October 2026. Upgrade to the next LTS between soft launch and global launch, never during a test phase.

### 2.2 Packages and services

| Concern | Choice | Notes |
|---|---|---|
| Rendering | URP with the 2D Renderer, custom shaders (Shader Graph for prototypes, HLSL for final) | Bloom and a custom heat pass as URP renderer features |
| UI | **UI Toolkit** for panels, sheets and menus; world-space text for the Witness and the exponent | UI Toolkit's data binding fits the throttled, event-driven updates the architecture skill asks for **[G: verify that runtime UI Toolkit performance on low-end Android is acceptable in the grey box; fallback uGUI + TextMeshPro]** |
| Input | Input System with EnhancedTouch | Gestures: draw, pan, long-press-cut, pinch (section 6.4) |
| Text | SDF fonts: a thin serif (exponent, Witness) and a mono for numerals, as in the mockups | Licence the fonts for app embedding |
| Localization | Unity Localization package | Witness fragments as string tables with grammar tags |
| Content loading | Addressables | Era palettes, Cosmos II assets, seasonal cosmetics as remote bundles later |
| Purchases | Unity IAP (In-App Purchasing 5.x) | Non-consumables + restore; Steam via Steamworks.NET |
| Notifications | `com.unity.mobile.notifications` | Local only |
| Backend | Unity Gaming Services: Authentication (anonymous + Game Center / Play Games), Cloud Save, Remote Config, Analytics | One vendor, one consent flow. Alternative: Firebase **[G: both work; UGS keeps it inside Unity]** |
| Haptics | Small native plugin (Core Haptics on iOS, `VibrationEffect` on Android) | Unity has no fine-grained haptics API |
| Audio | Unity Audio + AudioMixer with scheduled playback (`AudioSettings.dspTime`) | FMOD only if the generative score outgrows it **[G]** |
| CI | GitHub Actions: Python balance checks on every push; GameCI for Unity tests and builds | Unity tests in CI need a Unity licence seat |

### 2.3 Store requirements to plan for

- **Google Play:** new apps and updates must target Android 16 (API 36) since 31 August 2026; expect
  the next level (API 37) to be required from August 2027, i.e. around global launch **[G]**. AAB, ARM64, IL2CPP.
- **App Store:** builds must be made with Xcode 26 and the iOS 26 SDK since 28 April 2026; the next
  SDK requirement usually follows each spring **[G]**. Privacy manifest listing SDKs and
  required-reason APIs. No ads and no IDFA, so **no ATT prompt** is needed.
- Both: privacy policy, data-safety / privacy labels that match the analytics events (section 9), age rating.

---

## 3. Architecture

### 3.1 Layers and assemblies

```
Definitions   balance.json (shared with Python) + ScriptableObjects (content: Forms, Invariants, eras, Witness)
     │
Entropile.Core            plain C#, no UnityEngine, deterministic, double precision
     │  commands in / read-only views + events out
Entropile.Meta            journey state: Constants, Invariants, Scars, Cosmos, Clarity, Observatory, side slot
     │
Entropile.Presentation    Sky renderer, UI Toolkit views, Witness text, audio, haptics, cinematics
Entropile.Platform        save, cloud, IAP, notifications, analytics, remote config, lifecycle
Entropile.Tests.EditMode  parity, unit, bot runs, offline equivalence, save migration
```

Rules (from the `unity-idle-architecture` skill, made concrete):
- Presentation never mutates state. It sends **commands** — `WeaveThread(nodeIds)`, `CutThread(id)`,
  `PinchThread(id, tighten)`, `BuyForm(tier, special)`, `SetTimeFlow(x)`, `SetTuning(alphaSteps)`,
  `Inscribe(invariantId)`, `ChooseDimension(d)`, `BigRip()`, `StartBrief(seed)` — that the core
  validates and logs. The command log makes bugs reproducible and is what the attunement logic needs
  anyway ("the player's own longest chain").
- Core has no `UnityEngine` reference, so it runs in EditMode tests, on a worker thread for
  catch-up, and as a .NET console tool on CI without Unity.
- All randomness comes from a seeded PCG generator per universe (seed stored in the save and on
  shared epitaph images). The Python simulator uses `random` only for journey attendance, so the
  universe itself is already deterministic.

### 3.2 Core systems, mapped to the concept and to the simulator

The simulator's `simulate()` (lines 149–508 of `balance_sim.py`) is one loop. It becomes one
`UniverseSim` with ordered systems, each a few dozen lines:

| System | Concept | Simulator source | Notes |
|---|---|---|---|
| `TimeSystem` | 5.7 presence, Time Flow, away ×2 | `present_scale`, `offline`, `dt` | Present step 1 s real, away step adaptive (5 s in the simulator) |
| `DecaySystem` | 5.1 Order, Epochs | `logO`, `d_epoch = lam·step/ln10` | Order in log10 space; Epoch = floor(logO) |
| `UnlockSystem` | 5.6 eras and unlock table | `C["unlock"]`, `unlocked()` | Emits `TierUnlocked`, `EraChanged` events for the Witness and the UI |
| `CaptureSystem` | 5.3 η per tier, D(epoch), caps, Scars, dilution | `eta` block | Pure functions, unit-tested against Python |
| `FormSystem` | 5.3 aging, 5.4 costs | `F`, `cost0`, `cost_r`, aging | Bulk buy closed form (geometric series) |
| `LightSystem` | 5.4 Light per universe-second | Light block | Ember bell curve for Cosmos II |
| `WeaveSystem` | 5.8 Threads, Tension, Resonance, skip leak, fraying, Knots, pinch | `threads`, `knots`, weave modes | The player's chain comes from the gesture; the simulator's "smart/naive/shortcut" policies become bot players |
| `FlareSystem` | 5.8 Flares, present-only | `flare_every`, `flare_len` | In the game a Flare is a node event (which node, where); the simulator's fixed cycle is a model shortcut (concept 16) |
| `HeatSystem` | 5.9 h, Haze/Fever/Scorch, fuse, Extinction, Scars, Dusk heat, radiators | `h`, `hot_timer`, `extinctions` | Away clamp below Scorch; lit fuse burns on |
| `EchoSystem` | 5.5 Echo, Meaning, Minds/Archives above 100 % | `meaning_acc` | Meaning live, projected Constants |
| `AutomationSystem` | 5.4 Self-Organization (seeding rule), Directed, Self-Weaving, Attunement | autobuy block, `attune` | Interval ÷ √offline speed while away |
| `LateLawSystem` | 5.11 Dimensions, Arrow of Time window, Conservation of Memory | `dim`, `arrow`, `memory_carry` | Post-launch |
| `HeatDeathSystem` | 5.10 end of universe, Big Rip | loop end, `constants` | Emits the run summary used by the epitaph, Observatory and Cosmos |

`Entropile.Meta` holds what lives across universes: Constants budget, tuning steps
(`log2(1 + budget/100)`), Invariants and their setup effects (`journey_setup()`), universe size,
Scars and the healing rule, Cosmos value and weight `w` against the cached unattended baseline M₀,
Clarity, Observatory, Atlas, Patterns, the Witness's memory and the side slot.

### 3.3 Reusing the simulator: one balance, two implementations

The risk of porting is two games that slowly drift apart. Plan:

1. **Extract all numbers** from the `C` dict, `JOURNEY_INVARIANTS`, `AFTERLIGHT` and the journey
   constants into `balance/balance.json` in the repo. Python loads it at import; Unity loads it as a
   TextAsset (and Remote Config can overlay it, section 9.3). One file, one truth.
2. **Add a trace export** to the simulator: `balance_sim.py --trace POLICY --setup NAME` writes, per
   Epoch, logO, η per tier, Forms, Light, h, Tension, Threads, Echo, and the event list (unlocks,
   Fever entered, fuse lit, Extinction, Heat Death). ~120 rows per run.
3. **Port the policies too** (`active`, `checkin`, `idle`, `sloppy`, `noweave`, `naive`, `stop20`,
   `knotter`, `reckless`, `dodger`, `shortcut`) as `IBotPlayer` implementations that issue the same
   commands a human would. They are the headless bot runs the concept's risk table asks for.
4. **Parity test** (EditMode + .NET CI tool): for each policy × setup in a fixed list (~30 runs),
   C# trace vs. Python trace must agree within 0.5 % on Meaning and Constants, ±1 Epoch on every
   event, and exactly on event order **[G: tolerances to tune in the grey box]**.
5. **Who leads:** design changes are made in Python first and pass `--checks` (1 min) and nightly
   `--journey` (25 min); then the same change lands in C# and the parity test goes green. A C#-only
   balance change is not allowed. A C# bug fix that changes behaviour gets mirrored in Python.

Expected cost: the universe loop is ~360 lines of Python; the C# port with systems, tests and
policies ~2,500–3,500 lines, 3–4 developer-weeks **[G]**.

### 3.4 Time, presence and the game loop

- One `GameLoop` MonoBehaviour accumulates `Time.unscaledDeltaTime` and calls `Simulation.Tick` at a
  fixed **1 s real step** while present (the simulator's present step) and interpolates visuals
  every frame. Sub-steps of 0.25 s are used while a gesture is active, so a Thread drawn mid-second
  applies at once **[G]**.
- `PresenceService` is a small state machine: **Present** (foreground and an input event within
  60 s), **Away** (background, or 60 s idle with the app open — the sky as ambient art counts as
  away, concept 5.7). Transitions are commands, so the simulation sees them at a tick boundary.
- The first touch after Away restores Tension (5.7) and starts the return screen if more than ~2 min
  passed **[G: threshold]**.

### 3.5 Away time and catch-up

On resume (or cold boot) the elapsed real time `Δ = now − lastSaveUtc` is applied in three parts:

1. **Finish the running universe** with the same `UniverseSim` under Away rules (×2 or Deep Time,
   Scorch clamped just below the line unless a fuse was lit while present, automation at its away
   behaviour). Adaptive step: 5 s real by default, 1 s within 2 Epochs of an unlock, a Fever line or
   Thread expiry; event detection as in the simulator. A late universe is ~1.5 h of universe time,
   at ×2–×3 away speed a few hundred steps — well under 10 ms in C# **[G]**.
2. **Chain the following universes as Ashfall.** Each unattended universe depends only on its
   setup (Invariants, tuning steps, Scars, size, Dimension, Cosmos, balance version), never on
   presence (concept 11, review R13). `AshfallCache` maps a setup hash to
   `{universe minutes, Meaning, Constants, epitaph seed, palette keyframes}`. Hit: a table lookup.
   Miss: a headless run on a worker thread (`Task.Run`), budget < 200 ms on the main thread in
   total; misses that do not fit are completed while the return screen's time-lapse plays.
3. **Summarize** for the return screen: universes ended, Constants banked, the **best** Ashfall
   universe (witnessed, Cosmos weight 1), Meaning gained, one Witness line.

Two implementation details the concept leaves open:
- **Tuning while away changes the setup every universe.** The budget grows with every Ashfall
  universe, and the steps `T = log2(1 + budget/100)` grow with it, so the cache key changes each
  time. Proposal: Auto Big Bang keeps the last **integer** α/G step allocation and only adds a step
  at a budget doubling (as the Big Bang screen shows it), so keys repeat. Check in Python that this
  matches the journey within ±1 % (the journey currently rounds T to 0.1). **Design question Q1.**
- **Inscribing while away.** The journey simulation inscribes Invariants automatically while the
  player is away; in the game inscribing is a decision on the Big Bang screen. The game must not
  auto-inscribe, and the simulator should model "inscribe at the next check-in" to keep its dates
  honest. **Design question Q2.** *Decided 2026-12-07: the player queues the next Invariant; while
  away only the queued one is inscribed, once affordable (`journey.inscribe = "queued"`, see
  `docs/Implementation_Status.md`).*

**Clock tampering:** nothing is sold that a time jump could skip, and there is no leaderboard at
launch, so the policy is lenient: a backwards clock grants 0 and keeps the old timestamp; forward
jumps are accepted. When weekly-seed leaderboards arrive, validate time against the server.

### 3.6 Save data

The concept's reset/persist table (5.12) is the schema. Each section has one reset rule, which
makes the Heat Death and Afterlight resets two short, testable functions:

| Section | Contents | Heat Death | Afterlight |
|---|---|---|---|
| `RunState` | Order, Forms, Light, h, fuse, Threads, Knots, Tension, Attunement, Echo, era, hand-act log, universe seed, tuning, Dimension | reset | reset |
| `MetaState` | Constants budget, inscribed Invariants, Scars (+ last heal day), Self-Organization discovered, Time Flow, Ashfall cache | persists | Constants, size, Scars reset; Invariants → Echoes |
| `CosmosState` | Cosmos value, Clarity, Cosmos id, Conservation-of-Memory carry | persists | new Cosmos |
| `ArchiveState` | Observatory entries, Ashfall-by-night log, epitaph history, Witness memory, Patterns, Atlas, cosmetics, achievements, settings, entitlements cache | persists | persists |

- **Compact Observatory:** a steady player reaches ~190 shaped and ~250 witnessed universes before
  the finale (5.13). Store per universe the seed, setup and a 20–40-value summary, never text or
  images; epitaphs and snapshots are regenerated deterministically from the seed and the fragment
  table version. Estimated save size after 16 weeks: < 500 KB **[G]**.
- JSON, invariant culture, round-trip doubles; `version` + `Migrate_vN_to_vN+1` chain; write to a
  temp file and rename; keep one backup; save on pause/focus loss, every 30 s, after purchases, at
  Heat Death and Big Bang. Save < 50 ms.
- **Cloud save** (soft launch): UGS Cloud Save behind anonymous auth, linked to Game Center / Play
  Games for device moves. Conflict rule: higher Cosmos progress (Clarity), then more lifetime
  Constants, then newer timestamp; if two saves diverge by more than one day of progress each, ask
  the player with both summaries **[G]**.

---

## 4. Screens and UI, mapped to the mockups

Navigation model: **one Main scene** in which the Sky is always rendered. Everything else is a
bottom sheet, an overlay or a full-screen "moment" over the Sky (Heat Death, Big Bang, return,
Braid, Letting Go). A Boot scene loads the save, applies away time and hands over. Thumb reach:
every control in the lower 40 % (concept 7).

| # | Mockup | Unity view | Tech | Release |
|---|---|---|---|---|
| 01 | Title | Boot → first point of light, no menu | Sky renderer | MVP |
| 02–05 | First Big Bang, first Form, guided first Thread, first life | `OnboardingDirector` driving the Sky, ghost-path hint, Witness lines | Timeline + Sky | MVP |
| 06 | The Sky | `SkyView` + top HUD (exponent, Epoch/era, Meaning, Light, Temperature ring) + collapsed `CascadeSheet` + dock | Sky renderer, UI Toolkit | MVP (dock entries appear as unlocked) |
| 07 | Inspect a node | `NodeInspector` popover | UI Toolkit | MVP |
| 08 | Weaving a resonant chain | `WeaveController` live preview (cost, Resonance, effect) | Sky + gesture | MVP |
| 09 | A Flare | `FlareView` on a node, window timer | Sky VFX | MVP |
| 10 | Knots, pinch and cut | Knot VFX, gesture legend | Sky + gesture | Soft launch |
| 11 | Weave Patterns | `PatternsSheet` | UI Toolkit | Soft launch |
| 12–13 | Cascade panel (universe 1 / late) | `CascadeSheet` expanded: tiers, capture %, bottleneck, Forms, Waste, Meaning, projected Constants; Time Flow, Attunement | UI Toolkit | MVP / soft launch |
| 14 | Self-Organization discovered | Moment card | UI Toolkit | MVP |
| 15 | A comet | Event VFX + Order burst | Sky VFX | MVP (timeline-only in the simulator, mechanic to define, Q3) |
| 16–19 | Haze, Fever, Scorch fuse, Extinction | `HeatPresenter`: post-effect, ring states, fuse timer, Extinction sequence, ring crack | Renderer feature + UI | MVP |
| 20–21 | Last Light, Heat Death epitaph | `HeatDeathCinematic` | Timeline, audio | MVP |
| 22–23 | Big Bang tuning, what will remain | `BigBangScreen`: α ↔ G slider in integer steps, Inscribe, Scar cards, Constants/h history, persist summary | UI Toolkit | MVP |
| 24 | Choose a Dimension | Picker on Big Bang | UI Toolkit | Post-launch |
| 25 | Unlock offer *The Long Dark* | `UnlockOffer` with the player's own numbers | UI Toolkit + IAP | MVP as fake door, soft launch real |
| 26 | Big Rip | Confirm sheet | UI Toolkit | Soft launch **[G: not in the soft-launch list of concept 12/13 — Q4]** |
| 27–28 | Return, day-0 flood | `ReturnScreen`: time-lapse of ≤ 6 universes, three rows, witnessed epitaph | Sky replay + UI | MVP |
| 29 | Notifications | `NotificationPlanner` (OS UI) | Platform | MVP (Android closed test) |
| 30 | Arrow of Time window | Window VFX + Echo replay | Sky | Post-launch |
| 31–32 | Invariants constellation, inscribe | `InvariantsView` (constellation layout from data) | UI Toolkit + vector lines | MVP (4 Invariants) |
| 33–34 | Observatory, a past universe | `ObservatoryView` (virtualized list), `UniverseCard` with share image | UI Toolkit + offscreen render | MVP (last universe only), full later |
| 35–38 | Side slot, Brief Universe, its end, Atlas | Second `UniverseSim` instance in the side slot; main chain keeps ticking | Same renderer, own palette | Post-launch |
| 39–40 | The Braid, the Cosmos on the Sky | Moment + second, slow exponent in HUD | Timeline | Post-launch |
| 41–43 | Letting Go invitation, final universe, twelve words | `FinaleDirector`, word picker from epitaph history | Sky + UI | Post-launch |
| 44 | Afterlight *Ember* | Cosmos II rules + palette + new voice | Data | Post-launch, if built |
| 45–47 | Menu, Settings, Store | Full-height sheet, settings (notation, battery saver, notifications, audio/haptics, Witness off/faint/clear, sequential selection, cloud save), `StoreView` incl. the never-sold list | UI Toolkit | MVP (store as fake door) |

The mockups are concept art (HTML, 860×1864 px). They define layout, hierarchy and type; the
grey box should rebuild **06, 08, 12, 17, 22, 27** first, since they carry the core loop.

**Number display:** one `NumberFormatter` (exponent-first "10^87", scientific, named), cached
strings, refresh at ≤ 10 Hz; Meaning as an integer percentage, Light short form ("2.4K").

---

## 5. Rendering the Sky

### 5.1 Model → view

- The simulation knows tier stocks and shares; it does **not** know nodes. A presentation-side
  `NodeLayout` turns tier shares into 12–30 nodes (max ~24 on phones): the count per tier follows
  the tier's share, nodes appear, merge and fade with hysteresis, positions come from a seeded
  Poisson-disc layout in the upper 60 % of the screen and drift slower than a finger can follow.
- A node's identity must survive merges and fades so that Threads stay attached: when a node a
  Thread passes through fades, the Thread re-anchors to the nearest node of the same tier, or frays
  out faster **[G: rule to confirm in the paper prototype]**.
- The Weaving rules in the core work on **tier sequences** (Nebula → Cluster → System → Biosphere…);
  the view resolves which nodes those were. This keeps the core free of geometry and the parity
  test meaningful.

### 5.2 Visual building blocks

| Element | Technique | Cost |
|---|---|---|
| Background starfield | One static mesh of ~2,000 points, era palette from a 1D LUT; slow parallax | 1 draw call |
| Nebula | Quad with layered noise (fbm), soft additive edge, slow drift | Fill-rate heavy: render at half resolution into a buffer **[G]** |
| Cluster | Instanced point sprites (10–30 per node) | Instancing |
| System | Star sprite + 1–3 orbit ellipses (line mesh) + orbiting dot | Cheap |
| Biosphere | Sphere impostor shader with bioluminescent rim and pulse | Cheap |
| Mind | Thin animated lines between Systems | Line mesh |
| Archive | Pale crystal sprite with slow refraction shimmer | Cheap |
| Thread | Catmull-Rom spline → ribbon mesh, additive glow, width/alpha from strength; fraying = dashes and fading; Resonance = brighter core; Knot = crossing flare | One mesh per Thread |
| Flare | Burst sprite + ring countdown | Pooled |
| Heat | Full-screen URP renderer feature: red haze, desaturation and dim at Haze, shimmer at Fever, pulsing vignette with the fuse | One extra pass |
| Era palette | Global LUT shifting blue-white → gold → amber → deep red → infrared black; fewer, larger, slower particles with age | Shader globals |

- **Payment as theme** (5.4): buying a Form draws a wisp from a Nebula into the node and makes the
  exponent flicker — a pooled particle and a text-shader parameter.
- **Return time-lapse:** each universe records ~10 palette/node keyframes in its summary; the return
  screen replays up to 6 universes from those keyframes, never by re-simulating.
- **Share images:** the past-universe card renders the Sky from its seed and keyframes into a
  RenderTexture offscreen, adds the epitaph, and hands the PNG to the OS share sheet with the seed.

### 5.3 Performance and battery

- 60 fps while the player touches or a moment plays; 30 fps when watching; battery saver 20 fps
  and half-resolution effects. The away rule (60 s idle counts as away) already means the
  simulation runs at away speed then; the renderer may drop to 15–20 fps in that state **[G]**.
- Budget on the minimum Android device: < 8 ms GPU, < 40 draw calls, < 300 MB memory, cold start
  < 4 s, AAB < 150 MB **[G for the first two; the rest from the platform skill]**.
- No allocations in the tick or the HUD refresh; profile with the Unity Profiler and Android GPU
  Inspector in the grey box.

### 5.4 Weaving input

| Gesture | Meaning | Implementation |
|---|---|---|
| Press on node → drag through nodes → release | Weave a Thread | Snap radius ≥ 44 pt around each node, chain preview with live cost/effect; Tension checked per node |
| Press on empty sky → drag | Pan the sky | Distinguishes from weaving by the start point |
| Tap | Inspect a node | Never progress |
| Long-press a Thread, drag off | Cut | 400 ms threshold **[G]** |
| Pinch on a Thread | Tighten / loosen | Two-finger gesture whose centre is on the Thread |
| Crossing a Thread while drawing | Knot (universe 3+), never a cut | Segment intersection test on release |
| Sequential selection (setting) | Same as drawing, for accessibility | Tap nodes in order, confirm |

The paper prototype (concept 14) decides whether this set is learnable; the grey box repeats its
pass lines (≥ 0.4 Threads/min with Flares, ≥ 50 % of Flares used, score ≥ 3.5).

---

## 6. Audio and haptics

- Generative ambient score as stems per tier (stars glassy, planets drones, life plucks, minds
  choir pads), mixed by tier share; pitch and tempo stepped down per era via AudioMixer snapshots;
  plucks scheduled on `dspTime` so they never drift. Heat Death resolves on one sustained note.
- Composer delivers stems in the same key per era plus one-shots (Form bought, Thread complete,
  Flare, Extinction, Big Bang). Estimated 25–35 min of stems for MVP **[G]**.
- Haptics: soft pulse per Epoch and Thread completion, long fading vibration at Heat Death;
  respects the system setting and the in-game toggle.

---

## 7. The Witness and epitaphs

- **Lines** are data: trigger id, conditions, text key, priority, cooldown. A `WitnessDirector`
  enforces the voice rules in code (≤ 1 line per ~3 min of active play, none in menus or purchases,
  ≤ 12 words, no numbers outside epitaphs) so writers cannot break them by accident.
- **Faintness:** a deterministic word-dropout function of Clarity (plus Minds alive and Conservation
  of Memory); the first three lines of a new player are always legible; hint lines are always
  legible; the "clear" setting turns dropout off.
- **Epitaphs:** a small grammar (constants clause, Meaning clause, Scars, longest-lived world, era
  of death) over **150+ fragments** plus **~30 hand-written special lines**, with repetition tracking
  per player. Side-slot universes use their own ~40-fragment set. Generation is a pure function of
  (universe summary, fragment table version, player's repetition history), so the Observatory can
  regenerate any epitaph.
- **Localization cost:** grammar templates do not translate word for word. Each language needs a
  writer, not a translator, and its own grammar rules. Budget: English at MVP, German at soft launch
  **[G]**, further languages only with data.
- **Twelve words** (Letting Go): the word pool is every word of the player's past epitaphs, which
  the regenerable Observatory provides.

---

## 8. Monetization and store integration

### 8.1 Products

| Product | Type | Price | Unlocks |
|---|---|---|---|
| `long_dark` | Non-consumable | €6.99 (A/B €4.99 if the fake door lands at 4–8 %) | Every Invariant after *Emergence*, Braid and beyond, Observatory history, the Letting Go |
| `cosmos_ember` | Non-consumable | €3.99 | Cosmos II *Ember* (post-launch, only if built) |
| `supporter` | Non-consumable | €4.99 | Cosmetics + a credits line |
| `season_<id>` | Non-consumable | €2.99 | Palettes, node styles, soundscapes, Heat Death cinematics |

### 8.2 How it is wired

- One `Entitlements` service maps products to **content ids** (`invariant.*`, `cosmos.ember`,
  `cosmetic.*`). Game code asks `Entitlements.Has(contentId)`; it never asks about products. Steam
  and a "premium" build set every entitlement to true.
- **Never-sold guard:** a unit test enumerates every content id that any product unlocks and fails
  if any of them touches decay, Scar healing, extinction protection, offline time scale or Clarity.
- **Offer trigger** in code exactly as in concept 9: shown on the Big Bang screen when *Directed
  Self-Organization* is affordable **and** the player has ≥ 60 attended minutes or was present at a
  Heat Death; **never** on the return screen. The offer screen shows the player's own away Meaning
  beside what *Directed* gives.
- Without the unlock, Auto Big Bang keeps running on free rules and Constants keep banking; the
  Invariants screen shows locked laws as "ahead", not as a paywall popup.
- **Closed test:** the same screen as a fake door ("coming soon — tell me when"), logging taps.
- Unity IAP: restore purchases button (iOS requirement), local receipt validation at soft launch,
  server validation once revenue justifies it **[G]**; refunds revoke entitlements on next launch.
- Store screen (47) shows the list of what is never sold.

---

## 9. Analytics, remote config, notifications

### 9.1 Event set

Concept targets drive the events, so every closed-test and soft-launch criterion is measurable:

| Event | Key parameters | Serves |
|---|---|---|
| `session_start` / `session_end` | length, sessions today, away seconds | D1/D7, sessions per day cohorts |
| `onboarding_step` | step id, seconds | First-hour funnel |
| `tier_unlocked`, `era_reached` | universe #, real minutes | Pacing vs. 5.6 |
| `thread_woven` | nodes, tiers, resonant, skipping, in Flare, accelerating, Knot | ≥ 70 % weave per session, ≥ 0.4 Threads/min |
| `flare_used` / `flare_missed` | | Flares used ≥ 50 % |
| `fever_seen_present` | universe #, sessions/day bucket | ≥ 60 % of D7 players |
| `scorch_fuse_lit`, `extinction`, `scar_gained`, `scar_healed` | cause | Scars < 10 % of players |
| `universe_end` | shaped, attunement, Meaning, M₀, weight w, Constants, minutes, present share, Big Rip | Presence vs. Ashfall |
| `big_bang` | tuning steps α/G, Dimension, Invariant inscribed | Tuning use (Q: simplify to presets?) |
| `return_screen` | away hours, universes ended, best Meaning | Day-0 flood |
| `clarity_daily` | Clarity %, day since install | Casual alarm (Clarity on day 30 < 17 %) |
| `offer_shown` / `offer_tapped` | attended minutes, day, away Meaning shown | Fake door ≥ 8 %, conversion by attended minutes |
| `iap_purchase` / `iap_restore` | product | Real purchase ≥ 2.5 % of D7 by D14 |
| `notification_opened` | type | Notification value |
| `perf_sample` (sampled) | fps, catch-up ms, device class | Budgets |

No personal data, no device ids beyond the analytics service's own pseudonymous id; consent screen
in the EU before analytics start **[G: exact consent flow to check with the chosen provider]**.

### 9.2 Dashboards

Closed test (concept 12): D1 ≥ 40 %, ≥ 50 % of D1 players reach a first Heat Death, ≥ 60 % of
those shape a second universe, ≥ 60 % see Fever in week 1, ≥ 70 % weave at least one Thread per
session. Soft launch adds the monetization gates (concept 9) and the Cosmos II build gate (≥ 25 % of
buyers reach the Braid within 35 days, buyer D30 ≥ 2× non-buyer).

### 9.3 Remote config

- Overlays `balance.json` values; applied **only at a Big Bang**, never mid-universe. The balance
  version is part of the Ashfall cache key, so a config change invalidates cached outcomes.
- Every remote change has passed `--checks` in Python first; the config payload carries the hash of
  the Python run that approved it **[G: process, not a tool]**.
- Used for the levers the concept names: Dusk heat 0.8 → 0.9, Dusk ramp 20 → 15 Epochs, Flare
  cadence, Tension regen. Never the Fever Line.

### 9.4 Notifications

Scheduled at pause from simulator predictions of the running universe ("First life emerged",
"Fever approaching", "Heat death in ~1 h"); max 1–2 per day; quiet hours; never "you missed" or
"universe ending unshaped". Permission asked after the first return screen, with an in-game
pre-prompt.

---

## 10. Testing and balance assurance

| Layer | What | Where / when |
|---|---|---|
| Python design checks | `--checks` (34 targets incl. ±20 % sweep), `--journey` (15 targets, 5 seeds) | CI on every change to `balance.json` or the simulator; journey nightly |
| Unit tests | LogNum, cost and bulk-buy formulas, η, Light, heat smoothing, Scar rules, tuning steps, Cosmos weight, reset functions per save section | EditMode / .NET, every push |
| **Parity tests** | C# vs. Python per-Epoch traces for ~30 policy × setup runs (3.3) | Every push |
| Bot runs | The ported policies reproduce the core pillars in C# (careful > sloppy/naive/shortcut/no-weave per hour; stop-at-20 scorches; reckless Knots scorch) | Nightly |
| Offline equivalence | Same universe: real-time present-rules run with presence off vs. away catch-up vs. Ashfall cache → identical Meaning and Constants within 0.1 % | Every push |
| Property tests | h ∈ [0,1], η ≤ cap (Knots excepted), Echo never falls, no negative Forms, Scars ≤ 3, absence never lights a fuse | Every push |
| Save tests | Round trip, every migration from every past version (keep fixture saves), corrupt-file fallback to backup, cloud conflict rule | Every push |
| PlayMode tests | Gesture recognizer with synthetic touches (draw, pan, cut, pinch, knot), onboarding flow | Nightly |
| Device tests | Low-end Android + oldest supported iPhone: fps, catch-up time after 1 h / 1 day / 1 week, save time, memory, battery over 30 min | Weekly from vertical slice |
| Playtests | Paper prototype protocol (concept 14), grey-box repeat, closed-test questionnaire | Phase gates |

The named post-launch checks (concept 14) get Python checks before content work: Big Rip never
beats a natural Heat Death per hour; the Letting Go's Meaning differs ≥ 15 % between best-24 and
random-24 universes; Trials have Cosmos weight 0 and side slots stay ≤ 5 % of Constants.

---

## 11. Milestones and roadmap

Durations from concept 14; calendar dates assume one full-time developer with contracted art and
audio, starting in January 2027 **[G]**.

| # | Phase | Duration | Deliverables | Exit criteria |
|---|---|---|---|---|
| 0 | **Foundations** (parallel to 1) | 2–3 weeks | Repo layout, `balance.json` extraction, trace export, Unity 6.3 project with assemblies, CI for Python and .NET | Python checks green from `balance.json`; empty Unity build on both stores' test tracks |
| 1 | **Paper prototype** | 1–2 weeks | Phone-sized mock, 8–10 players, two sessions each, counterbalanced Flares | Pass lines of concept 14, or the fallback chain applied |
| 2 | **Core port** | 3–4 weeks | `Entropile.Core` universe loop, policies, parity tests | Parity green for all policies; bot pillars hold |
| 3 | **Grey box** | 4–6 weeks | Sky with placeholder nodes, gestures, Cascade sheet, Temperature, one full universe playable, away catch-up | "Is shaping a decline fun minute to minute?" — internal + 5 external testers; paper-prototype pass lines repeated in the game |
| 4 | **Vertical slice** | 8–10 weeks | MVP scope (section 1) at target art/audio quality; Witness MVP; save/load; return screen; analytics; fake door | Feature-complete MVP; device budgets met; no known save-loss bug |
| 5 | **Closed test** | 4 weeks | Android closed track (Google Play closed testing), 300+ players for the fake door | Concept 12 success criteria; fake-door decision |
| 6 | **Soft launch** | 8 weeks | Minds, Knots, Patterns, real unlock, cloud save, iOS build; 1–2 markets **[G: e.g. Canada, Nordics]** | ≥ 2.5 % of D7 buy by D14 (or the concept's fallback); D7/D30 |
| 7 | **Global launch** | — | Store pages, localization, live-ops cadence; Steam build planning | — |
| 8 | **Post-launch** | 4–8 weeks per update **[G]** | Braid + Archives → Brief Universes + Trials → Dimensions, Arrow of Time, Conservation of Memory → the Letting Go → Cosmos II (if the gate passes) | Each with its Python check before content work |

Calendar estimate **[G]**: foundations and paper prototype January 2027; core port and grey box
February–April; vertical slice May–July; closed test August; soft launch September–October;
global launch early 2028. The Letting Go (the game's ending) arrives with the fourth post-launch
update, roughly mid-2028. A second developer shortens phases 3–4 by about a third, not by half **[G]**.

**Content production alongside:** Witness MVP (~30 lines + template set) during the vertical slice;
the 150+ fragments and 30 special lines before global launch; ~60 lines per Cosmos voice post-launch.
Art: 6 node types × 5 era palettes, Thread/Knot/Flare VFX, heat pass, Heat Death and Big Bang
cinematics, UI kit from the mockups. Audio: tier stems per era, one-shots, Heat Death cue.

---

## 12. Risks

| Risk | Likelihood / impact | Mitigation |
|---|---|---|
| Weaving is not fun on a real screen | Medium / high | Paper prototype first, grey-box repeat of its pass lines, fallback chain in concept 14; never add tapping |
| Built game drifts from the simulated balance | High without parity / high | Shared `balance.json`, Python leads, parity tests on every push |
| Catch-up too slow on low-end phones after long absences | Medium / medium | Ashfall cache, integer tuning while away (Q1), worker thread, time-lapse hides remaining work; device test after 1 week away |
| Cache key never repeats (tuning grows every universe) | High as specified / medium | Q1 proposal; otherwise a per-universe run costs ~5–20 ms in C# **[G]**, still affordable for ~40 universes |
| Generative visuals drain battery when left on screen | Medium / medium | Away state drops fps, battery saver, half-res nebulae; measure in the vertical slice |
| Nodes merging/fading break Threads visually | Medium / low | Re-anchoring rule (5.1) tested in the grey box |
| Save loss over a 10–16-week journey | Low / very high | Atomic writes + backup, migration fixtures, cloud save from soft launch, conflict rule |
| Remote config changes break cached outcomes or mid-run state | Medium / medium | Apply at Big Bang only; balance version in the cache key |
| Witness content cost (fragments × languages) | High / medium | English first, grammar per language, writer budget per language |
| Store rule changes (target API level each August, Apple SDK each spring) | Certain / low | Budget one maintenance week per year per store; stay on a supported Unity LTS |
| Unity licensing or pricing changes | Low / medium | Core is engine-independent C#; Godot fallback keeps the core |
| Fake door / real purchase below thresholds | Medium / high for revenue | The concept's decision table; Steam premium as anchor |
| Scope: 47 screens vs. one developer | High / high | Release column in section 4 is the fence; post-launch content only after its Python check and the launch data |
| Single developer (bus factor) | High / high | Everything in the repo, CI, written concepts; core readable by a second developer |

---

## 13. Open design questions raised by implementation

| # | Question | Proposal |
|---|---|---|
| Q1 | Auto Big Bang tuning: does the budget's growth re-tune every away universe? | Keep the last integer α/G allocation; add a step only at a budget doubling. Check the effect in Python (journey ±1 %) |
| Q2 | The journey simulation inscribes Invariants while the player is away; the game does not | **Decided:** the player queues the next Invariant, inscribed while away once affordable; journey checks 15/15, v0.8 pacing kept |
| Q3 | The comet, Supernovae, Vents and Black Holes are timeline-only in the simulator | Define their mechanics and add them to the simulator before the vertical slice (all four are in MVP scope) |
| Q4 | Big Rip has a mockup but no release slot | Soft launch with its Python check (never beats a natural Heat Death per hour), or post-launch |
| Q5 | Thread anchoring when a node fades or merges | Re-anchor to the nearest node of the same tier; test in the paper prototype |
| Q6 | Return-screen threshold: how long away before the return screen shows | 2 min **[G]**; shorter returns just restore Tension |
| Q7 | Launch languages | English at MVP, German at soft launch |
| Q8 | Backend: UGS or Firebase | UGS (one vendor, inside Unity) |

---

## Appendix A — Proposed repository layout

```
Entropile/
  docs/                         concept, reviews, this implementation concept
  balance/balance.json          shared numbers (Python + Unity)
  .claude/skills/...            design skills, balance_sim.py (reads balance.json)
  tools/parity/                 trace fixtures + .NET parity runner
  unity/Entropile/              Unity 6.3 project
    Assets/_Project/Scripts/{Core,Meta,Presentation,Platform}
    Assets/_Project/Definitions/   Forms, Invariants, eras, Witness tables
    Assets/_Project/Art, Audio, UI (UXML/USS)
    Assets/Tests/{EditMode,PlayMode}
  .github/workflows/            python-checks.yml, unity-tests.yml, builds.yml
```

## Appendix B — Sources

- Concept v0.8, reviews and open-question answers in `docs/`; `balance_sim.py` v0.8; skills in `.claude/skills/`.
- Mockups: `mockups/screens.json` and `mockups/png/01–47` in the project files; pitch deck `pitch/`.
- Unity release support (6.3 LTS supported until December 2027, 6.0 LTS through October 2026): https://unity.com/releases/unity-6-releases
- Google Play target API level (Android 16 / API 36 from 31 August 2026): https://developer.android.com/google/play/requirements/target-sdk
- App Store upload requirement (Xcode 26, iOS 26 SDK from 28 April 2026): https://developer.apple.com/news/upcoming-requirements/?id=04282026a
