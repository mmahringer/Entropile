# Entropile: implementation status

What is built from `docs/Implementation_Concept.md`, what was measured along the way, and what is
provisional. Updated with every implementation PR.

## Outgrow: the rebuilt core (default mode since Dec 2026)

Martin approved building the prototype (`prototype/outgrow`) into the game on 2026-12-08, with more
physics ("like the three-body problem"). Design: `docs/Fun_Redesign.md` option B.

| Area | Where | Tests |
|---|---|---|
| Universe sim: fuse, gas, stars, supernova chains, worlds, comets, life, minds, upgrades, laws | `Core/Outgrow/OutgrowSim.cs`, numbers in `balance.json` `outgrow` | `OutgrowTests`: determinism, hold to ignite, chain reaction, comet → life → mind, upgrades, pacing (good play 7–11 min), every law |
| Physics: Plummer-softened N-body star gravity (symplectic Euler, 120 Hz), merges or bounces, birth spin, binaries, three-body chaos, ejections; worlds in gameplay gravity with tidal circularization and capture | `OutgrowSim.Physics`, `Watch` | stable binary; three-body divergence vs a two-body control; throw through a binary ejects; a world in orbit stays bound |
| Snapshot of a running universe (bodies, shocks in flight, chain novae due) | `Core/Outgrow/OutgrowSnapshot.cs` | `OutgrowJourneyTests`: every body and counter round-trips; JSON is stable |
| Journey: Constants, law offer, Big Bang, time away (autopilot at `away_speed`, at most two universes, a short absence waits at the Heat Death) | `Core/Outgrow/OutgrowJourney.cs`, `Autopilot.cs` | booking once, offer stable, away chains and caps |
| Guide (one hint at a time) and synthesised sound | `PresentationLogic/OutgrowGuide.cs`, `OutgrowSynth.cs` | guide order and memory; sound bounded |
| Unity mode: sky (Painter2D), gestures, HUD, Heat Death tally, law pick, return card, menu, save in PlayerPrefs `entropile.outgrow` | `Presentation/Outgrow`, `Resources/UI/Outgrow.uss` | compile-checked against stubs; PlayMode `OutgrowBootsTests` |
| Big Bang (held singularity, strength sets gas count and spread), god's finger (gravity well on empty sky, time ×6 on a held star), clouds merging into heavier stars (`docs/Outgrow_Ideas_v2.md` step 1) | `OutgrowSim` (Bang, Well, Hasten), `OutgrowSky` gestures | `OutgrowFingerTests` |
| Star life cycle: protostars (planets only from metal-rich gas), giants and white dwarfs, supernovae leaving neutron stars or black holes (which swallow and evaporate), every death returns a richer cloud, generations (`docs/Outgrow_Ideas_v2.md` step 2) | `OutgrowSim` (Economy phases, Nova, Disk, Swallow), `OutgrowSky.DrawStar` | `OutgrowLifeCycleTests`; pacing: good ~506 s and 10^403–422, away 10^368–408, lazy 10^170–184 (heavy stars now go off by themselves) |
| A sky without edges: the universe is 2 × 2 screens (800 × 1280) and wraps around (a torus, minimum-image distances); drag empty sky to pan with momentum, pinch or wheel to zoom 0.5–1.4×, edge arrows point at dying stars, comets and black holes (tap to fly there), a far starfield on the sky; comets age out; remnant gas calms before it can be set off; time away plays as a time-lapse in slices (`docs/Outgrow_Ideas_v2.md` step 3) | `OutgrowSim` (DX/DY, Wall wrap), `OutgrowJourney.AwayRun`, `OutgrowSky` camera, `OutgrowRoot.PlayAway` | `OutgrowSkyTests`; pacing: good ~600 s and 10^683–728, away 10^613–706, lazy 10^176–240 |
| A truly endless sky (`docs/Outgrow_Ideas_v2.md` 2b): no edges and no wrap; every screen-sized region is made the first time the camera comes near (clouds, sometimes an old dying star or a comet, richer gas farther out), the same for a seed and saved; new gas and comets come where the player looks; a lone star feels a little dust (friction 0.3 with no star within 120) so the sky stays dense and binaries keep their dance | `OutgrowSim` (Look, Explore, MakeRegion, Regions in the snapshot), `OutgrowSky` (Look each frame, far starfield with depth) | `OutgrowSkyTests`; pacing: good ~620 s and 10^630–710 (10^630–870 when exploring), away 10^490–590, lazy 10^70–105 |
| Mode switch (classic kept) | `Presentation/GameMode.cs`; classic Settings > GAME; Outgrow menu "Play the classic game" | classic PlayMode tests switch to classic first |

Measured with the C# autopilot (seconds of universe, lives lived as log10): Good ~535 s and 10^420–455;
Sloppy 10^460–508; Away 10^370–415; Lazy makes no life. About 25 ejections per universe. Merges stay
near 45 % of ignitions; the sky shows them quietly. Not in `balance_sim.py` (Python) yet: Outgrow has no
parity fixtures, its tests are the C# ones above.

## Built and tested (classic mode)

| Area | Where | Tests (`dotnet test dotnet/Entropile.sln`) |
|---|---|---|
| Shared numbers | `balance/balance.json` | Python `--checks` 35/35; fixture freshness in CI |
| Universe simulation (Entropile.Core) | `unity/.../Scripts/Core` | 42 per-Epoch parity cases, **bit-identical** to `balance_sim.py`; bot pillars; ±20 % sweep; properties |
| Journey layer (Entropile.Meta) | `unity/.../Scripts/Meta` | 6 journey cases (Invariants, tuning, Scars, Brief Universes, offer, Cosmos weight, Clarity) **bit-identical** to `simulate_journey` |
| Snapshot / restore of a running universe | `UniverseSim.Snapshot`, `Restore` | continues bit for bit after a JSON round trip |
| Saves | `Meta/Save` | four sections with their reset rules (Heat Death, Afterlight), migration chain, v1 fixture, atomic write with backup, corrupt-file fallback, exact round trip |
| Away catch-up | `GameSession.CatchUp` | Ashfall cache gives the same result as simulating every universe; two absences across a save = one long absence; a clock that went backwards grants nothing; absence never inscribes |
| Services | `unity/.../Scripts/Services` | presence state machine, analytics event set with consent gate, entitlements + never-sold guard, offer rule, notification planner (cap, quiet hours, never an unshaped end), remote-config overlay (named levers only, applied at the Big Bang), number formatting |
| The Witness | `Services/Witness`, `Definitions/witness.json` | voice rules on every line, first three lines legible, cooldown, no lines in menus, deterministic fading by Clarity, epitaph generator with repetition tracking; notification texts keep the same voice |
| Weaving logic (Entropile.PresentationLogic) | `unity/.../Scripts/PresentationLogic` | gesture → command (Weave, Knot, Cut, Inspect, Pan), cascade order and tier skips, node layout with hysteresis and re-anchoring, era names |
| Unity game (Platform, Presentation) | `unity/.../Scripts/Platform`, `Presentation` | **compile-checked against Unity API stubs only** (`tools/unitycheck`, in CI); not run in the editor yet |

Performance on the CI machine: a late unattended universe takes ~10 ms; a two-day absence late in
the journey takes 26 ms (whole tuning steps) to 103 ms (tenths).

## Q1 and Q2: tuning and inscribing while away (measured)

Both proposals of implementation concept section 13 are now switches in `balance.json`
(`journey.tuning_steps`, `journey.inscribe`) and on the command line
(`--tuning-steps whole|tenths`, `--inscribe auto|next_checkin|present_big_bang|queued`). 5-seed
journey runs, 15 checks each:

| Setting | Checks | Casual unlock offer | Casual finale | Steady finale | Engaged finale |
|---|---|---|---|---|---|
| v0.8 (tenths, inscribe while away) | 15/15 | day 3.5 | day 95.7 | day 77.0 | day 66.2 |
| Q2 only (tenths, inscribe at a check-in) | 13/15 | day 8.0 (6.5–8.5) | day 98.8 | day 77.9 | day 64.5 |
| Q1 + Q2 (whole steps, inscribe at a check-in) | 13/15 | day 8.0 (6.5–8.5) | day 99.1 | day 78.2 | day 64.9 |
| Inscribe only at a watched Heat Death (1 seed) | 11/15 | day 8.0 | day 103.1 | day 78.8 | day 67.5 |
| **Decided: the player queues the next Invariant** (tenths) | **15/15** | day 3.5 (3.5–8.0) | day 95.8 | day 77.5 | day 64.8 |

Failing checks with Q2: **O5** (casual unlock offer median day 8 instead of 1–5) and **S1** (on some
seed one gap between late Invariants exceeds 16 days).

Findings:
- **Q1 is not needed for speed.** With tenths the cache hits less often, but a two-day absence still
  takes ~0.1 s. Whole steps change pacing by less than a day. Recommendation: keep tenths.
- **Q2 is what costs pacing**, mainly for casual players: when the game no longer inscribes on its
  own, a casual player's next Invariant waits for a check-in, and the unlock offer moves from day 3.5
  to day 8.
- **Decision (Martin, 2026-12-07): the player queues the next Invariant.** At a check-in the player
  inscribes what they can afford and picks the next one; while away, only that one is inscribed,
  as soon as the budget covers it. This keeps v0.8 pacing (15/15, casual offer day 3.5) without
  the game choosing for the player. `journey.inscribe` is now `queued`; the game implements it in
  `GameSession.Queue` and the catch-up, and the Heat Death screen offers "next" on an Invariant the
  player can't afford yet. Two parity journeys cover it.

`balance.json` keeps the v0.8 values (`tenths`, `auto`) until that decision, so all checks stay green.

## Provisional: Trials (flagged for Martin)

The concept names Trials ("no Planets", "Λ fixed at maximum", Re-shaping) but gives no rules. The
game ships three provisional Trials built only from existing setup keys, so the core is unchanged:
**Λ at maximum** (Λ ×2.5), **Three Scars** (Λ ×1.5, 3 Scars carried), **Thin light** (Λ ×1.5,
capture ×0.8). A Trial pays no Constants; its **seal** needs Meaning at least 1.75× what the same
Trial reaches unattended (the Ashfall baseline). Checked on the bots early (6 Invariants) and late
(12): the active bot earns every seal, the idle bot none. "No Planets" (Stars feed Life) and
Re-shaping a past seed need core rules and are left out.

Measured: a Brief Universe takes ~21 min for a present player early in the journey and ~15 min
late (Deep Time). The concept's "≤ 15 min" holds only late.

## Provisional rules (design gap Q3, flagged for Martin)

The comet, Supernovae, Vent Threads and Black Holes had no rules. Proposed rules, **off by default**
(`universe.beats = false`), implemented in Python first and mirrored in C# (4 parity cases,
bit-identical):

| Beat | Unlock | Provisional rule | Numbers |
|---|---|---|---|
| Supernovae | Epoch 92 | A Form (`SN`) that seeds Planets ignoring difficulty, like Red Dwarfs do for Stars, but burns out 8× faster | cost 30, `sn_aging_mult` 8 |
| Vent Threads | Epoch 68 | A 1-Tension Thread that links no tiers and carries heat away while it frays | `vent_cool` 0.10 per strength |
| The comet | Epoch 55 | Once per universe: +2 Epochs of Order to shape (a late second wind) | `comet_epochs` 2 |
| Black Holes | Epoch 25 | A Form (`BH`) that absorbs heat and returns Hawking flux as Light | cost 150, `bh_k` 0.25, `hawking` 0.25 |

With `--beats`: 33/34 checks. The one failure is a sweep edge: with Dusk heat ×0.8, a player who stops
caring at minute 20 no longer goes extinct (the comet and Black Holes soften the Dusk). Turning the
beats on would need that margin back, for example a slightly hotter Dusk.

## The Unity game (grey box)

`GameRoot` builds everything in code at start-up, so an empty scene runs the game:

- **Sky** (mockup 06): nodes per tier from the tier shares, Threads between them, era tint and heat
  tint, drawn with UI Toolkit `Painter2D`. Weaving by dragging across nodes, Knots by crossing
  Threads, cutting by a long press on a Thread. A tap only inspects. Gestures that do nothing say
  why softly ("the light only falls one way").
- **HUD**: Order exponent, era, Light, Meaning so far, Tension pips, heat bar with the Fever colour,
  the Witness line (faded by Clarity).
- **Cascade sheet** (mockup 08): share per tier and the Forms to buy; collapses to the grab handle.
- **Heat Death / Big Bang** (mockups 17, 22): epitaph, Meaning and Constants, Invariants to
  inscribe, the unlock offer, Big Bang. While Unity IAP is not in, the offer is a free **test
  purchase** (`StubStore`, PROVISIONAL; `GameRoot.StubPurchases = false` brings back the closed
  test's fake door, where taps are only counted).
- **Dock and menu** (mockups 06, 45): a dock under the Cascade sheet (Invariants, Patterns,
  Observatory, Side slot, Menu; entries appear as the journey opens them) and the menu sheet with
  every place as a tile, and Clarity once the Braid has named it. The Big Rip is left out of the
  menu until its rule exists (Q4).
- **Store** (mockup 47): every product of `Definitions/products.json` with its name, line and price
  or OWNED, restore purchases, and the never-sold list. All game code asks `Entitlements` for
  content ids; owned products are kept outside the save (PlayerPrefs), as a real store keeps them.
- **The Braid reveal** (mockup 39): once the Braid is inscribed (on the Big Bang screen, the
  Invariants view or queued while away) a full screen "The Many": one strand per past universe in
  the colour of how it ended, the player's first epitaph quoted verbatim, the Witness's "you wrote
  that. i kept it.", and Clarity with its label "how well it remembers you" (also in the menu).
  Once per game (`PresentationLogic/Revelations`).
- **The Cosmos on the Sky** (mockup 40): from 40 % Clarity a second, slow exponent above the
  universe's own ("Cosmos 10^72 · CLARITY 40 %"), and the Witness says "i can see further now.
  there were so many." once. The voice otherwise changes only through its Clarity fading.
- **Invariants** (mockups 31, 32): the constellation (gold inscribed, outlined affordable, faint
  ahead, dimmed beyond the free tier), and a sheet per Invariant with both costs of inscribing
  (tuning steps before → after, universe size before → after). An Invariant the budget does not
  cover yet can be made "the next one" (the queue). Logic in `PresentationLogic/InvariantsModel`.
- **Weave Patterns** (mockup 11): save the Threads and Knots on the Sky (up to 6), re-apply them
  with Apply. Applying costs Tension like weaving by hand; Threads over tiers that are not alive
  yet are left out. Patterns sit in the save's Archive section and survive Afterlight. The
  "draw the first stroke" gesture is not built yet; Apply covers it (and sequential selection).
- **Observatory** (mockups 33, 34): every universe ever, newest first, with filters (all, shaped,
  Ashfall, Scars). Ashfall runs are grouped by the absence they ran in ("night of 5 December ·
  ashfall") with the best one's epitaph as the witnessed one. Every universe now gets a number and
  an epitaph at its Heat Death, also while away, so the archive has them. Tapping one opens it
  (Meaning, Constants, size, Scars, Extinctions, Fever). Sharing as an image comes with the art pass.
- **Settings** (mockup 46): notation, the Witness (off / faint / clear), notifications per kind,
  battery saver (30 → 20 fps), weaving by tapping nodes in turn (tap the last node again to weave;
  the same Thread as drawing). Music and haptics are stored but do nothing until the sound pass;
  cloud save is not connected. Settings live in the Archive and never reset.
- **Side slot** (mockups 35–38): Brief Universes (10^120, Λ ×1.5, open after the first Heat Death,
  on demand, one at a time, no bank) and Trials (open with *Knotwork*) as a second `UniverseSim`
  beside the main chain (`Meta/SideSlot`). The side universe has its own Sky, HUD and Cascade sheet
  and a chip back to the main chain; leaving it lets it go on unattended, and an absence finishes
  it. Time in the side view counts instead of main-chain presence, never on top. Cosmos weight 0:
  an ended side universe goes to the Observatory (filter "Brief"), never onto the Cosmos track. A
  Brief pays Constants scaled to the main universe's size and Braid (the journey simulation's
  rule), a world for the Atlas, a Witness memory and a palette fragment (three make a palette),
  and a one-line epitaph from its own fragment set. Content: `Definitions/sideslot.json`
  (starter set).
- **Atlas** (mockup 38): worlds, palettes, memories, seals. Permanent (save Archive).
- **The Letting Go** (mockups 41–43): at 100 % Clarity (Cosmos I, unlocked game) the Heat Death
  screen shows "a point of light"; the invitation is opt-in ("Not yet · a new Big Bang"). The final
  universe starts at 10^120; its Sky nodes carry the epitaphs of the player's best 24 universes,
  and nodes of universes that left a Scar burn red. Away time runs it down to Epoch 10 and then it
  waits (no Auto Big Bang after it); the Last Light only moves with the player present. In the Last
  Light the Witness speaks one clear line per Epoch from 10 to 1, counting back through the
  player's history with real numbers, and ends on its second line ever. Then the twelve words:
  up to 12 words picked from the player's own epitaphs. The ending's score (the final universe's
  Meaning) is shown with them. Logic in `GameSession` (BeginLettingGo, the finale path in Play and
  CatchUp) and `PresentationLogic/FinaleText`.
- **Cosmos II gate** (concept 9: a €3.99 expansion, product `cosmos_ember`, content
  `cosmos.ember`): after the twelve words the Afterlight screen begins Ember if it is owned, or
  offers it. PROVISIONAL (the concept has no rule for an ending without it): the player may
  instead **stay in Cosmos I at rest**; the first law is kept, nothing resets, universes go on and
  the Letting Go is not offered again. Every later Big Bang screen then has "afterlight · cosmos II"
  (`GameSession.RestAfterLettingGo`, `AfterlightReady`).
- **The first law** (PROVISIONAL effect, the concept names it but gives it none): every universe
  after the Letting Go begins with 5 % of the ending's score (the final universe's Meaning) as
  Meaning already made, like Conservation of Memory but carried from the ending
  (`JourneyConfig.FirstLawCarry`, not simulated in `balance_sim.py`; it adds on top of
  Conservation of Memory). Shown on the Afterlight screen and in the Invariants view.
- **Afterlight** (mockup 44): Cosmos II *Ember* begins with a Big Bang. Budget, Scars, size and the
  Cosmos track start over; inscribed Invariants become Echoes (half price, marked in the Invariants
  view); the twelve words are kept as the first law (shown in the Invariants view) and are the new
  voice's first, faint line. Patterns, the Observatory (with the final universe as its last page),
  the Atlas and settings stay.
- **Sky art** (mockups 06–19, ported from `mockups/src/draw.js` to Painter2D in `Ui/SkyArt`): star
  clusters for Stars, systems with orbits and a moon for Planets, living spheres for Life, wire
  constellations for Minds, crystals for Archives, Red Dwarfs, Supernovae and Black Holes; each node
  keeps its seeded shape. Threads are glowing curves; the chain being woven gets dashed rings. A
  backdrop layer (era light, two nebulae, the star field) is redrawn only when the era changes; the
  heat lies over the field as a red veil.
- **Sound** (concept 8, `PresentationLogic/Soundscape`, `Presentation/Audio/SkyAudio`): one loop per
  live tier (Stars glassy, Planets a drone that heat thickens, Minds a choir pad, Archives a bell),
  mixed by share; Life plucks a pentatonic note, slower each era; the score sinks a semitone per era;
  cues for a Form, a Thread, a Flare, an Extinction, the Big Bang and Heat Death's one sustained note.
  The voices are synthesised placeholders (`Synth`) until the composer's stems replace the clips.
  The Sound setting turns it all off.
- **Haptics** (`PresentationLogic/HapticCues`, `Platform/Haptics`): a soft pulse per Epoch, a double
  pulse per Thread, a long fading train at Heat Death, also Flares, Extinctions and the Big Bang.
  Android: VibrationEffect waveforms; WebGL: navigator.vibrate (Android browsers); iOS: only Heat
  Death and Extinction until the Core Haptics plugin. The Haptics setting turns it off.
- **Impact: every act answers on the Sky** (`PresentationLogic/Impact`, `Ui/SkyElement`, `Ui/CreationSheet`):
  a bought Form sends Light from the counter into a body of its tier, which swells, rings and shows
  "+1 Star"; bodies grow with their tier's Forms (×1 to ×1.5) and new bodies grow in with a ring;
  Self-Organization's purchases ring quietly; beads of light run along every Thread and a new
  Thread carries one bright pulse ("resonance ×1.35" for longer chains); Light drifts from the
  bodies to the Light number, Meaning from Life to the Meaning number; milestones (10/25/50/100/200
  Forms of a tier, Meaning 5 % … 200 %) ring the Sky with a large line, a chord and a haptic. The
  Light number rolls and pops, shows "+x/s"; Meaning shows a decimal. Purchases, taps and Threads
  apply in the same frame (`HumanPlayer.Flush`), not at the next whole-second step.
  Tapping the Meaning number opens **Your universe**: Meaning against the best and the last
  universe, its curve over the Epochs, Forms per tier (and how many by hand), Threads, Knots, Light.
  Its log (`CreationLog`) lives in the Archive settings.
- **Tap boost** (PROVISIONAL, Martin 2026-12-08, bends concept 5.8 "no tapping for progress"): a
  tap on a node stirs its tier: a burst of Light (`stir_light` × tier weight × Form bonus) that flies
  to the counter, then the tier rests 20 s; rested tiers carry a small gold glint. Simulated in
  `balance_sim.py` (policy `tapper`, parity case) and checked to stay feel, not power. The side
  slot's Sky still only inspects.
- **The Path: one goal, always** (PROVISIONAL, `docs/UX_Gameplay_Improvements.md` §8, replaces the
  first-run hint cards and the goal strip): a goal card on top of the Cascade sheet names the one thing
  to do next. Through universe 1 it teaches in ten steps (`PresentationLogic/GuidePath`, saved in the
  Archive settings key `path`) and reveals the screen bit by bit: a newcomer sees only the Order,
  the era, Light, the Stars row and the goal; stirring, Tension, heat, the drifting light, Meaning
  with the lives counter, the Cascade's numbers, crossroads and aims appear when a step introduces
  them. The target glows (buy button, a finger on the Sky, the ghost Thread). After that the same
  card advises (crossroads, drifting light, heat, best buy, full Tension, saving up, next beat).
  Saves from before the Path see everything. Menu > Guide replays it.
- **Goals and aims** (`docs/UX_Gameplay_Improvements.md`, step 1): the universe's next beat and the
  Epochs to go (`PresentationLogic/Goals`, now the advisor's fallback on the goal card); three
  **PROVISIONAL** aims per universe (`PresentationLogic/Aims`, pride only, nothing paid, saved in
  the Archive settings); the Cascade sheet shows Meaning and the Constants made so far, marks the
  weakest link and says what one more Form carries (`+2.1 %`, `full`) or when the Light will cover
  it (`in 8 s`, `PresentationLogic/LightIncome`, `CascadeAdvice`); the Heat Death screen shows a new
  best or the change against the last universe and the aims met. Dim text contrast 3:1 → 5.7:1.
- **Drifting light** (PROVISIONAL, `docs/UX_Gameplay_Improvements.md` step 2): while the player is
  present, from the first Thread on, a light crosses the Sky every 90 s; dragging it into a node makes
  that tier glow for 90 s (+6 % capture above the cap, no heat; a gold halo on its nodes). It fades
  unguided after 40 s and never appears while away. Core rule in `UniverseSim` (`DriftOpen`, `Guide`,
  `GlowLeft`), mirrored in `balance_sim.py` (policy `drifter`, parity case, check: +3.4 % Meaning,
  less than Weaving). Overlay `Ui/DriftView`, path and target in `PresentationLogic/Drift`. A new aim,
  "a guided light".
- **Era crossroads** (PROVISIONAL, `docs/UX_Gameplay_Improvements.md` step 3): at the first stars
  (Epoch 116), the first life (104) and the dusk (40) a card offers two laws for the rest of the
  universe (blaze / patience, fertile worlds / the weave, burn bright / go gentle); unchosen within
  4 Epochs, no law. Core: `UniverseSim.OpenCrossroads`, `ChooseLaw`, laws in the snapshot;
  `balance.json` `crossroads`; `balance_sim.py` policies `law_a` / `law_b`, two parity cases. UI:
  `Ui/CrossroadsView`; the laws are listed under the aims.
- **Ridiculous numbers** (step 3): the Order exponent is 100 pt and bold; under it, in gold, the
  lives lived so far as a huge rising number (10^(Meaning × universe size): ~10^93 at the end of
  universe 1, far past the centillion in large universes), named in words up to the centillion
  (`NumberFormatter.Huge`, `IllionName`; the Named notation setting now reaches the centillion too).
  It pops when it reaches a new word.
- **Return** (mockup 27): time away, universes that ran their course, Constants, best Meaning.
- **Lifecycle**: save on pause, quit and every 30 s; catch-up on resume and at launch; Witness
  notifications planned on pause (logged in the editor, Unity Mobile Notifications on device
  when the package is installed).
- **Presence**: idle in the app for 60 s counts as away (the decay speeds up), as in the concept.

Not wired yet in the game: the analytics consent prompt (events queue until consent), remote
config (the overlay exists, UGS is not set up), Vent Threads as a gesture (the provisional rule
exists in the core), and the Afterlight/Letting Go screens.

## Not built yet

- Shader art on the Sky (URP, particles, bloom), sharing a past universe as an image; cinematics
- The composer's stems (the score's rules are built, the voices are synthesised placeholders); the
  iOS Core Haptics plugin (iOS gets only the strong cues until then)
- Afterlight's ~60-line new voice; what follows Cosmos II's own end; real purchases (Unity IAP,
  receipts, refunds), cosmetics that do something
- Real epitaph fragments (150+) and Witness lines (~30): the starter set is marked `source: starter`
- Unity Mobile Notifications, Unity IAP and UGS packages (code paths exist behind defines or interfaces)

Unity code is written without a Unity install and is compile-checked against stubs here. The
`unity` workflow (GameCI) runs it in real Unity 6.3 once the license secrets are set: EditMode and
PlayMode tests, Android and WebGL builds as artifacts (see `unity/Entropile/README.md`). The first
open in Unity 6.3 creates the project settings and `.meta` files; please commit those.
