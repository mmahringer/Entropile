# Outgrow: Martin's four ideas, challenged

Martin, 2026-12-09, after Outgrow became the default game:

> big bang at the beginning of a universe · the screen should be endless (like the universe is), you
> should be able to scroll around · there should be this life cycle of gas clouds, suns, planets and so
> on · the player's taps are like god's finger, it can accelerate events, alter them, interact with the
> simulation

Each idea is tested against what makes Outgrow fun today (`docs/Fun_Redesign.md` §4): a dense sky where
things collide, chains that compound, verbs that touch real bodies, an eight-minute fuse. Verdicts first,
then the design, then the build order.

| Idea | Verdict | In one line |
|---|---|---|
| Big Bang at the start | **Kept, made playable** | You hold the singularity and let go: the bang's strength decides how the gas spreads |
| Endless screen | **Kept (after a detour): a truly endless sky** | First built as a 2 × 2 wrap-around; Martin asked for a real endless universe instead. New regions are made as you look at them, so density stays where you are; you pan and zoom, arrows point at what happens off screen |
| Life cycle | **Kept and made the heart of the economy** | Gas → protostar → star → giant or supernova → white dwarf, neutron star or black hole → enriched gas → stars with planets |
| God's finger | **Kept, as force and time, never as currency** | Hold empty sky: a gravity well. Hold a star: its time runs fast. Tap a dying star: it goes now |

## 1. The Big Bang

**For it.** Today a universe just appears. Every universe is a prestige reset, and the reset is the moment
the player should feel most powerful. A bang is free spectacle (flash, shock, sound) that also teaches the
fiction: everything on screen came from this point.

**Against it.** A cutscene at the start of every 8-minute universe gets old by the tenth. It must be one
second long and the player's own act, not a movie.

**Design.** A universe opens dark, with one white point in the middle and the chosen law written under it.
Hold the point: it brightens and the tone rises (as with gas). Let go: the bang. A flash, a shockwave across
the sky, and the primordial gas flies outward and slows down. The hold decides the bang's strength:

- short hold: a soft bang, fewer clouds, close together (dense clusters, early binaries and three-body
  tangles, but less matter overall);
- long hold: more clouds, flung far apart (more matter, but stars are isolated and chains are harder).

That is a real choice with no right answer, decided by physics, not by a number. The fuse starts at the
bang. Away autopilot bangs on its own (medium strength). Universe 1's first hint is "hold the light, then
let go".

## 2. An endless sky

**For it.** A box with walls feels like a toy box, not a universe. Looking around is how the classic game
made the sky feel big (PR 31), and Martin liked that.

**Against an infinite sky.** The fun comes from density: a supernova chain needs old stars inside a shock's
reach, a three-body tangle needs three stars close together, a comet needs a world to hit. An infinite
plane empties out: gas drifts apart, events happen where you are not looking, and scrolling to hunt for them
is a chore. A phone screen is small; most of the universe would be unseen most of the time. N-body physics
also costs more with every body.

**Design: no edges, finite size.** The universe wraps around like a torus: what leaves on the right comes
back on the left, gravity reaches across the seam (nearest image), so there are no walls anywhere and you can
scroll forever in any direction. It is 2 × 2 screens (800 × 1280 sky units) so it stays dense.

- Drag empty sky to pan (with momentum); pinch to zoom between "whole universe" (0.5×) and close (1.2×).
- Small arrows at the screen's edge point at off-screen moments that want you: a dying star, a comet, life,
  a black hole eating. Tap an arrow to fly there.
- Gas still appears everywhere; the bang fills the whole torus.

Walls go away entirely (stars, worlds, gas and comets wrap). Comets now leave by fading after a crossing
instead of flying off screen.

### 2b. Truly endless (Martin, 2026-12-09: "make endless universe not endless scrolling")

The wrap-around was endless scrolling over the same 2 × 2 screens: pan long enough and you are back where
you started. Martin wants the universe itself to be endless. The density argument above still holds, so the
endless sky is made *where the player looks*:

- **No edges and no wrap.** The Big Bang fills the first sky (800 × 1280); everything else is open space.
- **Regions are made when first seen.** The sky is cut into regions of one screen (400 × 640). When the
  camera comes next to a region that was never seen, it is made: 2–4 clouds, sometimes (35 %) an old star
  close to its death, sometimes (20 %) a comet passing through. A region is the same for a seed whenever it is
  found, and the seen regions are saved with the universe.
- **Farther is richer.** Gas is one metal step richer every 3 regions from the Big Bang (up to Z 2), so
  exploring finds gas that makes planets at once. Exploring pays: a bot that wanders reaches ~10^670–840
  lives against ~10^630–710 for one that stays home.
- **Gas and comets come where you look.** The steady trickle of new gas appears around the camera, and the
  gas cap counts only gas in view, so the place you look at never runs dry.
- **A little space dust.** Without walls, stars drifted apart and the sky thinned out (and every far star
  still burned the fuse). A lone star (no other star within 120) now feels a small friction (0.3/s: a thrown
  star coasts to a stop over a few seconds); binaries and three-body tangles keep their dance, so the chaos
  stays. Each star burns the fuse less (0.009). Good play is back at ~10 min.
- The far starfield moves slower than the sky (depth), and edge arrows point at dying stars, comets and black
  holes in any direction, so there is always a reason to go somewhere.

## 3. The life cycle

**For it.** This is the best of the four. Today the chain is linear and a bit arbitrary: supernova ash
becomes a world. Real stellar evolution is a cycle, and a cycle is exactly what an incremental needs: every
death feeds the next generation, so the universe gets richer as it burns down. It also makes the physics
matter more (black holes are gravity monsters) and it is true, which fits Entropile's tone.

**Against it.** More states means more to learn. Keep every phase visible on the body itself (size, colour,
ring) and teach none of them with text: the player sees a star swell and redden, then puff off a cloud.

**Design.** Gas carries **metals** (a generation number, Z = 0 primordial, +1 per stellar death that made it).

| Phase | What you see | What it does |
|---|---|---|
| Gas cloud | coloured puffs; enriched gas is golder | hold to ignite; shocks ignite it (triggered star formation) |
| Protostar (first 3 s) | small, red, a faint disk | **planets form from the disk if Z ≥ 1** (1 world, 2 if Z ≥ 3); primordial stars have no planets |
| Star | as today, colour by age | light; heavier = brighter, shorter life |
| Light star's old age (mass < 1.6) | swells into a **red giant**, then puffs off a ring | leaves a **white dwarf** (small, dim, light ×0.25, lives to the end) and **one enriched cloud** |
| Heavy star's end (mass ≥ 1.6), or touched while dying | **supernova** (chain rules as today) | leaves a **neutron star** (mass < 2.6, pulses, light ×0.5) or a **black hole** (≥ 2.6) and **two enriched clouds** flung outward |
| Black hole | dark disc with a bright accretion ring | strong gravity; swallows gas, stars and worlds that come within its horizon; each meal flares light; worlds can orbit it |

So supernovae no longer make worlds directly. Worlds come from enriched gas, and the fastest way to make
enriched gas is a supernova, whose shock ignites the clouds it just made: one chain reaction becomes a wave of
second-generation stars with planets. A generation counter shows on the HUD ("third generation").

Comets still carry life to worlds; minds and the lives counter stay as they are.

## 4. God's finger

**For it.** The player is the hand of a god; the verbs should feel like bending physics, not pressing
buttons.

**Against "taps accelerate events".** Tapping to speed things up becomes tap-spam, which Martin's own
playtest called boring ("taps give no value"), and the Outgrow rule is never tapping for currency. So the
finger is a **force** and a **clock**, not a multiplier you farm.

**Design.**

- **Hold empty sky: a gravity well.** Everything near the finger falls toward it; move the finger and the
  well moves; let go and what was falling keeps its speed (a slingshot). Gather gas into one heavy star, pull
  a world into orbit, drag a comet's path, tear a binary apart. With the endless sky, a drag on empty sky
  pans; a hold that stays still for 0.3 s becomes the well.
- **Hold a star: its time runs 6× faster** while you hold it (a ring fills). Hurry a giant to its white
  dwarf, line up a supernova with a cluster of old stars for a longer chain. It costs that star's future
  light, so it is a timing tool, not a free gain.
- **Tap a dying star: it goes now** (as today). Hold gas: ignite (as today). Drag stars, worlds and comets
  to throw them (as today).

## Build order (each step its own PR, tests and pacing check green)

1. **Concept, Big Bang and god's finger.** Singularity and bang in the sim (strength from the hold), gravity
   well and time touch, hints, sound. Pacing tests stay at 7–11 min for good play.
2. **The life cycle.** Metals, protostars and disks, giants, white dwarfs, neutron stars, black holes,
   enriched gas; worlds from disks instead of ash; generation counter. Re-tune pacing.
3. **The sky without edges.** Torus physics (nearest image), 2 × 2 screens, pan with momentum, pinch zoom,
   off-screen arrows; re-tune density. Then (3b) truly endless: no wrap, regions made where the player looks.

Each step keeps the classic mode untouched and the Outgrow tests deterministic for a seed.
