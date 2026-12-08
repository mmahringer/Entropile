# Entropile: why it isn't fun yet, and how to make it cool

A deep design review after Martin's iPhone playtests (2026-12-08). Martin, through the day:
*"a bit boring, taps give no value, nothing happens after buying"*, *"it is not the speed, it is
the interaction"*, *"make it more fun"*, *"make the numbers ridiculously big"*, *"UI too
overloaded, no goal, no guidance, think big"*, and finally *"the game isn't cool"*.

This document is a proposal, not a decision. Nothing here is built. Section 7 is the menu for
Martin to pick from.

---

## 0. In one page

**The diagnosis.** The problem is not missing features, juice or guidance. Ten PRs added tap
bursts, a drifting light, crossroads, a lives counter, a visual pass, tilt and a guided path, and
the game still isn't cool, because they all sit on top of a core that is built against the genre:

1. **A buy produces a percentage, not a thing.** One more Form moves a bar from 70 % to 71.1 % on a
   saturating curve that caps at 97 %. Every buy is worth less than the one before.
2. **Nothing compounds.** By design every Epoch counts the same and everything is a *share* of the
   flux. The engine of every successful idle game, growth that snowballs until a reset, is
   missing. "Lives lived" is Meaning % restated as a big number; it doesn't answer to anything the
   player does.
3. **The hero number ignores the player.** The biggest thing on screen, 10^87, falls at a fixed
   rate whatever you do.
4. **Play is rationed.** 3 Tension (+1 per 90 s), stir every 20 s, a drifting light every 90 s,
   3 crossroads per universe. The game limits how often you may play it.
5. **Everything is balanced to sameness.** Both sides of a crossroads are worth +3.5 %, the drifting
   light +3.4 %, Weaving +13 %. Choices can't feel big because they aren't.
6. **The loop is long and the payoff abstract.** The first prestige comes after ~65 minutes and pays
   "Constants" for tuning α against G. Something new arrives about every 8 minutes.
7. **25+ nouns before the first Big Bang** (Order, Epoch, Flux, Light, Forms, Meaning, Echo,
   Tension, Temperature, Haze, Fever, Scorch, Threads, Resonance, Knots, Flares, Attunement,
   Self-Organization, crossroads, drifting light, stir, aims, lives lived, Constants, Invariants…).
8. **No stakes.** Decay is never a fail state, absence is never punished, the Witness never
   instructs. Each rule is kind; together they make a screensaver.

**The big idea.** Keep the universe that dies. Flip what the player feels:

> **The universe is a fuse. Build an engine that outgrows it before it burns out.**

Order still falls from 10^120 to nothing. It becomes the *fuel gauge and the clock*, not the score.
Everything the player makes out of it (stars, worlds, lives, minds) goes **up**, compounds and
explodes into ridiculous numbers that are really earned. "Numbers go down" stays the hook on the
store page; "numbers go up, faster than the end comes" becomes the fun.

**Recommended package (Option B in section 7):** a compounding creation chain, a Sky you play with
your fingers (ignite, collide, orbit, chain-react) with no rationing, supernova chain reactions as
the signature moment, an 8-minute first universe, and six words instead of twenty-five. Test it
first as a throwaway 10-minute prototype before rewriting the core (section 8).

---

## 1. How I looked

- Read the concept (v0.8), `docs/UX_Gameplay_Improvements.md`, the playtime brainstorm,
  `balance/balance.json`, the presentation code (Path, Drift, Impact, stir) and the merged PRs
  (#26–#41).
- Looked at the screens Martin plays (the project's `ui-look/main-screen-preview.png` and the
  WebGL validation screenshots from 2026-12-08).
- Researched what makes successful idle, incremental and cosmic games compelling (sources at the end).

I did not play the live build myself in this pass; the screenshots and the code show the same
screen Martin describes.

---

## 2. Root causes, with evidence

### R1. The verb makes percentages, not things

Capture per tier is `cap × (1 − e^(−k·Forms/D))`, capped at 0.97. A buy button says `+1 · 12`
and underneath `+1.1 %`. After a buy, a bar grows by a pixel or two and a share goes from 70 % to
71 %. The best possible universe 1 ends at ≈79 % Meaning. A saturating curve means **the 30th
Star is worth less than the 3rd**, which is the exact opposite of the feeling an incremental sells:
*every purchase makes me stronger than the last one did*.

In the successful idle games the buy makes a *thing* (a cursor, a lemonade stand, a chicken, a
dimension) and that thing is visibly counted and visibly working. Kongregate's idle-math series
describes the genre's engine as exponential costs against production that keeps pace through
multipliers, for example a ×2 at 25 and 50 owned. That is what makes the 25th purchase an event.

### R2. Nothing compounds

The concept's own rule (§5.1): *"Every Epoch counts equally … all gameplay measures are shares of
the current flux, never absolute amounts."* It was a smart fix for a balance problem (v0.2's
cascade ran on old stock), but it removed snowballing. Light income measures *how well* the
universe is shaped, not how much you have built, so it plateaus. There is no moment where the
player's engine takes off.

"Lives lived" (10^(Meaning so far × size)) is a cosmetic restatement of the Meaning %. Players
feel quickly when a big number doesn't answer to them; that is why the ridiculous number didn't
make it cool.

### R3. The biggest number ignores the player

The 100-pt `10^87` is the hero of the screen and it falls at a fixed pace. Nothing the player does
changes it (Nebula Threads accelerate it a little, at a cost). The eye goes where the action
isn't. Every successful idle puts the player's own production in the hero spot.

### R4. Play is rationed

| Verb | Limit |
|---|---|
| Weave a Thread | Tension cap 3, +1 per 90 s, 1 per node |
| Stir (tap) a node | then the tier rests 20 s |
| Drifting light | one every 90 s, while present |
| Flares | 60 s in every ~150 s |
| Crossroads | 3 per universe |

A player with the phone in hand and five free minutes runs out of things to do in about thirty
seconds. *"Taps give no value"* and *"it is the interaction"* are this.

### R5. Balanced to sameness

The concept's simulator work is impressive (±20 % robustness on 10 parameters, parity tests), but
the targets push every choice toward equal value: both crossroads sides +3.5 %, drift +3.4 %,
"quality spans a 50-point range over 65 minutes". A choice the player cannot *feel* is not a
choice. Balatro is the opposite: runs live on discovering synergies that break the scoring, and
analyses of it warn that *"committee-balanced cards drift toward sameness."* Outliers inside a
run are a feature when the run resets.

### R6. Long loop, abstract payoff

- First prestige after ~65 minutes of active play. Successful incrementals hand out the first
  reset early (Antimatter Dimensions' boosts and the first Galaxy, Nodebuster's runs of a few
  minutes), then stretch.
- The reward is Constants, spent on tuning α vs G: a meta-layer about numbers, not a new toy.
- The unlock table gives something new every ~8 minutes (minute 21 radiators, 27 Vents, 34 a
  comet, 43 Red Dwarfs). Early idle games give something every 30–60 seconds.

### R7. Too many words

25+ nouns before the first Heat Death, most of them for invisible quantities. The Path (PR #41)
hides them well, but hiding is not the same as not needing them. Balatro got away with depth
because it reused poker words everyone knows.

### R8. No stakes, no drama

*Decay is progress, never a fail state. Absence is never punished. The Witness never instructs.*
Each rule is gentle and right in isolation. Together there is no risk to take, nothing to rescue
and nothing to cheer. Heat is the only threat and it is mostly a slow bar.

### R9. The patches add to the problem

Tap bursts, drifting light, crossroads, the lives counter and the Path each add ~3 % and a new
word. They treat symptoms of R1–R4 and make R7 worse. More bolt-ons will not fix it; the core verb
and the core curve have to change.

---

## 3. What compelling games do

| Game | What hooks | Lesson for Entropile |
|---|---|---|
| **Cookie Clicker** | The click makes a cookie you see; buildings stack; golden cookies reward attention; absurd scale and jokes | A verb that is fun with no strategy; random rewards for looking |
| **AdVenture Capitalist / Kongregate math** | Exponential costs vs. production kept alive by ×2 milestones at 25/50/100 owned; prestige lets you push further | The 25th purchase must be an *event* |
| **Antimatter Dimensions** | Each dimension produces the one below, so growth is polynomial-on-polynomial; frequent early resets; layer after layer of new rules | A *chain* where higher tiers feed lower ones is the cleanest way to make big numbers earned |
| **Universal Paperclips** | Three phases that change what the game *is*; new mechanics revealed by progress; the story told by the player's own behaviour | Phase shifts are content; the theme should be felt through play, not explained |
| **A Dark Room** | Starts as one button; the world opens; mystery pulls you forward | Discovery beats explanation; start with one verb |
| **Cell to Singularity** | *"The whole game is unlocking something"*; a huge visible tree that is also the history of life; you *see* the creatures you unlocked | A science theme works when each unlock is a thing you can look at and name |
| **Egg, Inc.** | You watch chickens and trucks; holding the button is tactile; boosts; drones to tap; contracts with goals | Every number has a body on screen; short, clear goals |
| **Melvor Idle** | Many small skills with visible levels; always a next goal a minute away | Granular, near goals |
| **Balatro** | Chips × Mult; each joker raises pitch and speed of the score tally to a *"euphoric crescendo"*; synergies discovered, runs that break | A crescendo moment, multiplicative stacking, run-local builds |
| **Nodebuster / The Tower** | Runs of a few minutes, a big upgrade tree between runs, active early and idle later | Short runs + permanent tree = "one more run" |

### Principles distilled

1. **Toy test.** The main verb must be fun with every number hidden.
2. **Every act makes a thing you can see, and the thing does visible work.**
3. **Growth compounds**: multipliers, milestones, higher tiers that dwarf lower ones.
4. **The player owns the hero number.**
5. **Cadence**: something new every 30–60 s at first, first reset within ~10 minutes, then stretch.
6. **Unbalanced inside a run**: choices with big, visible, synergistic effects; balance across runs.
7. **A crescendo**: one signature moment where numbers stack and sound climbs.
8. **Discover, don't explain**: start with one verb; reveal; phase shifts.
9. **A risk you choose**: push-your-luck, never a permanent loss.

---

## 4. The redesign: "Outgrow the end"

The universe, the Heat Death prestige, the melancholy art, the Witness, Invariants and the Cosmos
journey all stay. The economy and the Sky's verbs change.

### 4.1 Order is fuel, not a score (fixes R2, R3)

- Order still falls from 10^120. It is shown as a **fuse / fuel gauge** at the top, not as the
  hero number. It decays a little faster the more you burn (stars consume fuel), so there is a
  real trade-off between burning hot and lasting long.
- The hero number is **what you made**: first Stars, then Worlds, then **Lives**, later Minds. It
  only goes up, it compounds, and it reaches ridiculous scales honestly (10^6 in the first
  universe's minute 3, 10^30 by its end, past 10^300 in late universes).
- The Heat Death pays on what you made: `Constants ∝ log10(Lives)^p` (or a similar curve), so
  every order of magnitude counts and the tally is a show.

### 4.2 A compounding creation chain (fixes R1, R2)

Antimatter Dimensions' structure, told as cosmic history:

| Tier | You buy | It produces |
|---|---|---|
| Stars | ignite a Nebula | Light (the wallet) |
| Worlds | form around a Star | more Stars (ash becomes new suns) |
| Life | seed a World | more Worlds (life terraforms) |
| Minds | wake on Life | more Life |
| Archives | late | more Minds |

- Costs grow exponentially per tier; each tier has **×2 (or ×3) milestones at 10/25/50/100
  owned**, announced on the Sky ("the 25th star: the cluster ignites, all stars ×2").
- Higher tiers feed lower ones, so growth snowballs; the fuel running out is the brake. That brake
  is the theme: *you are racing the heat death.*
- **Bulk buy** (×1 / ×10 / max) as in every mature idle game.
- Balance work: the current `balance_sim.py` and parity setup carry over as tools, but the model is
  new. A first sketch showed how sharp this is: ×2 milestones are polite, ×3 runs away within three
  minutes, so the fuel brake has to be part of the formula from day one.

### 4.3 A Sky you play with your fingers (fixes R4, toy test)

Replace the rationed gestures with physical verbs, unlimited, limited only by what is on the Sky:

| Gesture | What happens |
|---|---|
| **Press and hold a Nebula** | It collapses with a rising tone and ignites into a Star. Hold longer: a bigger star, brighter, shorter-lived. |
| **Flick a dying Star** | It goes supernova; the shockwave ignites Nebulae and pushes Worlds into orbit around it (see 4.4). |
| **Drag a World into a Star's warm ring** | The orbit snaps in with a chime and the World starts to glow: Life can begin. |
| **Swipe a comet** | It seeds Life on the first World it hits (panspermia). |
| **Draw a Thread** | Kept as the advanced verb: free to draw, you see particles flow along it, it costs heat, not Tension. |

The automation (Self-Organization) does the same verbs while you are away, slower and dumber. A
present player is visibly better, never required.

### 4.4 The signature moment: chain reactions (fixes R8, principle 7)

A supernova's shockwave ignites nearby Nebulae and kills nearby old stars, which go supernova
too. **The chain is the Cascade made literal**:

- Each link: a flash, a note one step higher, a growing `×2 ×3 ×5 ×8` multiplier on everything
  the chain creates.
- A long chain floods the Sky with new stars and the hero number jumps by orders of magnitude.
- Setting up a good chain (placing stars close, letting them age, then flicking the right one) is
  the skill. It is the Balatro crescendo in a cosmic costume, and it is what players will film.

### 4.5 Heat as push-your-luck (fixes R8)

- Chains, big stars and Threads make heat. Hot universes pay more (a visible multiplier on the
  fuel gauge: "burning ×2.4").
- Too hot and the universe **runs away**: a red sky, a 20-second rescue window (cut Threads, let
  stars die), and if you fail, an early, spectacular **Big Crunch** that ends the universe now. You
  keep everything you made; you lose the fuel that was left.
- Absence stays safe: away, the automation keeps heat below runaway (today's Scorch rule).
- Heat Scars (cross-reset punishment) would go: the risk lives inside a run.

### 4.6 Short first universe, longer later (fixes R6)

- **Universe 1: ~8 minutes**, first Heat Death within 10 minutes of install. Something new every
  30–60 seconds (see the storyboard in 4.9).
- Each Invariant makes universes larger *and* longer, as today; late universes 30–90 minutes.
- Present-time speed stays at ×1 in universe 1, offline stays faster.

### 4.7 Big Bang draft: physics you can feel (fixes R5)

Replace α-vs-G tuning and the era crossroads with one system: at each Big Bang, **pick 1 of 3
laws** for this universe from a pool that grows with Invariants. Laws are deliberately swingy and
combine:

- *Heavy gravity*: every supernova leaves a black hole that eats its neighbours and pays ×3 for them.
- *Fast light*: chain reactions jump twice as far.
- *Cold vacuum*: no runaway, but stars burn half as long.
- *Fertile dust*: every supernova seeds Life on the Worlds it hits.
- *Twin suns*: Stars ignite in pairs; pairs orbit and feed each other.

From universe 5 or so, 2–3 law slots: builds emerge, some break the scoring. That's fine; the next
Big Bang resets them. Balance targets *spread* (some universes 10× better than others), not parity.

### 4.8 Life with names, and a codex (fixes R7, principle 8)

- When Life appears on a World you shaped, it gets a **generated name and one line** ("the
  Ossari, who sang to their twin suns"). Minds leave a **relic**. The Heat Death epitaph names the
  civilizations of this universe. "Lives lived" becomes people.
- A **Codex** of cosmic phenomena found by doing things on the Sky: a binary star, a pulsar, a ringed
  world, an ocean world, a Dyson swarm, a rogue planet, a magnetar chain… 60–100 entries, each a
  picture and a true science sentence. This is Cell to Singularity's pull ("the whole game is
  unlocking something") for a science-curious audience, and it gives every session a *"what was
  that?"*.
- The Witness may *hint* at undiscovered entries in its faint voice (still never an instruction).

### 4.9 Six words in universe 1 (fixes R7)

Universe 1 uses only: **Fuel** (the falling Order), **Stars**, **Worlds**, **Life**, **Light**,
**Heat**. Everything else arrives later, one at a time, each with a toy attached. Meaning %, Echo,
Tension, Flux, Forms, Epochs-as-numbers, Attunement, Resonance and aims leave the main screen (some
leave the game).

**Storyboard, new universe 1 (~8 min):**

| Time | Beat |
|---|---|
| 0:00 | Dark. One glowing Nebula. Text: *hold*. The player holds; it collapses with a rising tone and ignites. First Light ticks up. |
| 0:15 | More Nebulae drift in. Hold, ignite, hold. Light buys "ignite faster". Star count: 6. |
| 0:45 | 10th star: milestone flash, all stars ×2. Fuel gauge appears: *the universe is burning down*. |
| 1:15 | The first star dies. Text: *flick it*. Supernova; a World drops out of the ash. |
| 1:40 | Drag the World into a warm ring; orbit snaps; it starts to glow. Worlds tier opens. |
| 2:30 | First chain reaction (two stars close together). ×2, ×3, music climbs. |
| 3:00 | A comet. Swipe it into a World: **Life**. A name appears: *the Vael*. The hero number becomes Lives and starts racing. |
| 4–6 | Build the chain, set up bigger chain reactions, heat rises, first codex entries (binary star, ringed world). |
| 6:00 | Heat close to runaway: red edge, first push-your-luck decision. |
| 7:30 | Fuel nearly gone: the Last Light; stars go out one by one. |
| 8:00 | Heat Death: tally in a Balatro crescendo (stars × worlds × lives → Constants), the civilizations named, one Witness line. Big Bang: pick 1 of 3 laws. |

---

## 5. What stays, what changes in the invariants

CLAUDE.md lists core invariants. This proposal keeps most and changes three, which needs Martin's OK:

| Invariant | Status |
|---|---|
| Decay is progress, never a fail state | **Kept** (the fuel burning *is* the clock; a Big Crunch ends a run early, it doesn't fail it) |
| Upgrades shape decay, they don't stop it | **Kept** |
| Idle/offline time accelerates decay | **Kept** |
| Prestige = Heat Death + new Big Bang with new constants | **Kept**, with the law draft as the "new constants" |
| Every element classified resetting or persisting | **Kept** |
| The Witness never instructs | **Kept** (it may hint at mysteries) |
| Active play is Weaving, gestures, no tapping | **Changed**: gestures stay (hold, flick, drag, swipe); Weaving becomes one verb of several |
| Every Epoch counts equally / shares of flux | **Dropped**: growth compounds |
| Waste Heat punishes via Fever and cross-reset Heat Scars | **Changed**: heat is push-your-luck inside a run; Heat Scars go |

The meta (Invariants, Observatory, side slot, the Cosmos journey, the Letting Go, Afterlight)
can stay largely as designed, rebalanced to the new run length.

---

## 6. Cheaper things that help whatever is picked

Even without the big change, these address the root causes directly:

1. **Swap the hero**: make the player's production the big number and the falling Order a gauge.
2. **Remove Tension and the stir cooldown**; limit verbs by what is on the Sky, not by timers.
3. **Milestones**: every 10/25/50 Forms of a tier, a visible ×2 with a Sky event.
4. **Show the Form**: each buy puts a new object on the Sky that visibly does work (a star that
   pulls gas into itself, a world that circles it).
5. **Make crossroads unequal and loud** (×3 one thing, ×0.5 another) instead of +3.5 % either way.
6. **Shorten universe 1 to ~10–15 minutes.**

These are worth doing as a fallback, but on their own they keep R1 (saturating shares) and R2 (no
compounding), so I expect them to make the game better and still not cool.

---

## 7. Options for Martin

| | **A. Fix the feel** | **B. New core, same universe** (recommended) | **C. Cosmic roguelite** |
|---|---|---|---|
| What | Section 6 on the current economy | 4.1–4.4, 4.6, 4.9 (fuel, creation chain, finger verbs, chain reactions, 8-min universe 1, six words) | B + 4.5 push-your-luck heat + 4.7 law draft + 4.8 names and codex |
| Fixes | R3, R4, partly R5–R7 | R1–R4, R6, R7 | R1–R9 |
| Keeps | All balance and parity work | Meta, journey, art, Witness, UI shell | Same as B |
| Effort | Small–medium | Large: new core model, sim, parity, Sky interaction | Largest |
| Risk | Still not cool | Rework of balance and journey numbers | Scope |

B is the core; C's pieces can be added one by one after B is fun.

---

## 8. How to find out cheaply: the toy prototype

Before rewriting `UniverseSim`, build a **throwaway 10-minute prototype** of option B in the WebGL
build (a separate scene or a `?proto` URL flag, so the current game keeps working):

- One universe, ~8 minutes, Stars / Worlds / Life only.
- Hold to ignite, flick for supernova, drag into orbit, swipe a comet; chain reactions with a rising
  tone; ×2 milestones; the fuel gauge; Lives as the hero number; a crescendo tally at the end.
- No meta, no saves, no Path.

**Decision gate** after Martin plays it on the iPhone:
1. Is holding/flicking fun with the numbers hidden (toy test)?
2. Did the first chain reaction make you grin?
3. Would you start a second universe right away?

Three yeses: rebuild the core on it (core, balance.json, sim, parity, then the meta). Otherwise we
learn which verb fails for the price of a prototype.

---

## 9. Risks

- **Losing the quiet, melancholic identity.** Mitigation: the art, music and the Witness stay;
  the calm comes back at the Last Light and the Heat Death, where it is earned by contrast.
- **A lot of existing balance work is replaced.** The tools (sim, parity tests, journey sim) stay
  useful; the numbers are redone.
- **Conflicts with the UI/UX thread.** The prototype lives beside the current game, so no code
  conflicts until Martin picks.
- **Runaway numbers.** Compounding needs the fuel brake from the start (see 4.2).

---

## 10. Built (Dec 2026)

Martin played the prototype ("made fun"), asked for physics, then for the real game with "additional
physics like the three-body problem". Outgrow is now the default mode of the Unity game and the
original game is kept as "classic". What was built and measured: `docs/Implementation_Status.md`,
section "Outgrow". The invariants changed as section 5 proposed (CLAUDE.md).

## Sources

- Anthony Pecorella, *The Math of Idle Games, Part I* (Kongregate): https://gamedeveloper.com/design/the-math-of-idle-games-part-i ; Part III (prestige): https://gamedeveloper.com/design/the-math-of-idle-games-part-iii ; *Quest for Progress* (GDC Europe 2016): https://www.slideshare.net/slideshow/quest-for-progress-gdc-europe-2016/65405507
- Eric Guan, *Idle Game Design Principles*: https://ericguan.substack.com/p/idle-game-design-principles
- *Numbers Getting Bigger: What Are Incremental Games and Why Are They Fun?* (Envato Tuts+): https://code.tutsplus.com/numbers-getting-bigger-what-are-incremental-games-and-why-are-they-fun--cms-23925a
- *Balatro Hones the Art of Making Numbers Go Up* (AV Club): https://www.avclub.com/balatro-hones-the-art-of-making-numbers-go-up
- Balatro design lessons: https://saschb2b.github.io/game-mechanics/games/balatro/lessons ; GMTK, *Balatro's "Cursed" Design Problem*: https://gmtk.substack.com/p/balatros-cursed-design-problem
- *The Making of Universal Paperclips*: https://dinogame.gg/blog/making-of-universal-paperclips/ ; *Universal Paperclips is a silent game until about 5 hours in*: https://medium.com/the-strange-games-review/universal-paperclips-is-a-silent-game-until-about-5-hours-in-67412299de26
- *Click to Exist: a chat with Computer Lunch about Cell to Singularity* (TechRaptor): https://techraptor.net/content/click-to-exist-a-chat-with-computerlunch-about-cell-to-singularity
- Laura Michet, *Played: Nodebuster*: https://blog.lauramichet.com/played-nodebuster/ ; Mancunion review: https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/
- *Egg, Inc.: the gold standard of idle games* (PocketGamer.biz): https://www.pocketgamer.biz/egg-inc-idle-games-gold-standard/
- A Dark Room narrative review (GDC 2021): https://media.gdcvault.com/GDC+2021/ArthurDavis_ADarkRoomNarrativeReview.pdf
- Game feel / juice: https://gamedeveloper.com/design/6-mistakes-that-ll-drain-the-juice-out-of-your-game ; https://medium.com/@dvdfu/practical-juicing-for-game-devs-efe9b06c246b
