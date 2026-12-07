---
name: idle-game-design
description: Design guidance for incremental / idle mobile games — core loops, progression layers, prestige design, pacing targets, offline progress design, retention and session design. Use when designing or reviewing game mechanics, writing a concept or GDD section, adding a new resource/upgrade/prestige layer, or judging whether a feature fits an idle game (including Entropile's "numbers go down" twist).
---

# Idle / Incremental Game Design

Use this skill when designing mechanics, writing design docs, or reviewing features for an
incremental or idle mobile game. For the math behind curves see `idle-economy-math`; for
Unity implementation see `unity-idle-architecture` and `unity-mobile-idle-platform`.

## 1. The anatomy of an incremental

Every incremental is a stack of loops running at different time scales. Name each one
explicitly in any design doc and give it a target duration.

| Loop | Time scale | Player question | Typical content |
|---|---|---|---|
| Moment | 1–10 s | "What do I tap / buy now?" | Tap, buy next unit, collect |
| Session | 2–10 min | "What goal can I reach before I put the phone down?" | Next milestone, unlock, upgrade tier |
| Run | 30 min – few days | "When do I reset?" | Prestige timing, build choice |
| Meta | Weeks – months | "What permanent thing am I building?" | Prestige trees, challenges, collections |

Rules of thumb:
- Each layer must **change how the layer below is played**, not only multiply it.
  A prestige that is "x2 to everything" is a speed-up, not a layer.
- The player should always see **the next goal and the goal after that**. Unknown
  third goals create curiosity; hiding the first two creates confusion.
- New mechanics should arrive roughly every **10–20 minutes in the first hour**, then
  spread out (logarithmic unlock pacing).

## 2. Pacing targets (mobile)

- First purchase: < 10 s. First automation (no tapping needed): 1–3 min.
- First "wow" moment (visual/system change): < 5 min.
- First prestige available: 20–45 min; first prestige *recommended*: 45–90 min.
- Second prestige should be ~40–60 % faster than the first (players must *feel* the meta).
- Session length design target: 2–10 min check-ins (Entropile: ≤ 10 min, 3 min must already count); check-in cadence: 4–8 per day for engaged players.
- Day-1 retention goal for the genre: 35–45 %; D7: 12–18 %; D30: 5–8 %.

## 3. Growth, walls and the "hit the wall → prestige" rhythm

- Costs grow **exponentially**, production grows **polynomially or via discrete multipliers**.
  The gap between them is the wall. Walls are intentional: they are where the player
  thinks about prestige.
- Soft walls (progress slows) are good. Hard walls (progress stops) only when a prestige
  is clearly signposted and worth it.
- Milestone multipliers (e.g. x2 at 25/50/100 owned) create "just one more" moments.
- Show **time-to-afford** for every upcoming purchase. Players optimize; let them.

## 4. Prestige design checklist

1. **Reward formula** grows sub-linearly with run progress (e.g. `floor((total/1e6)^0.5)`)
   so pushing longer always helps, but resetting earlier is often better.
2. Show the **projected reward and its rate** ("+12 / hour at current pace") so the
   player can judge the optimal reset moment.
3. The first prestige must unlock **something new to do**, not only bigger numbers.
4. Offer **choice** at reset (trees, cards, rule modifiers) so runs differ.
5. Provide a post-reset **burst** (first minutes of a run feel fast) — the "speedrun" feel
   is the core prestige reward.
6. Multiple prestige layers: each higher layer resets the lower ones and must arrive
   once the lower one has become routine (≈ after 5–15 resets of the lower layer).

## 5. Offline / idle progress

- Offline progress is the genre's promise: *the game respects your time away*.
- Compute offline gains **analytically** where possible (closed forms) rather than by
  simulating ticks; fall back to coarse step simulation for coupled systems.
- Cap or compress offline time (e.g. full rate for 8 h, diminishing afterwards) and
  communicate the cap; upgrades that extend it are popular.
- Return screen ("While you were away…") is a key retention moment — make it
  emotional and visual, not a bare number.
- **Never punish absence** with loss the player cannot recover from. In a decline-themed
  game, decay while away must still read as *progress* (see Entropile notes below).

## 6. Active vs idle balance

- Idle should be the main source of progress; active play should give **decisions**,
  not mandatory tapping. Tapping for income should become obsolete within the first hour.
- Good active mechanics: timed choices, short boosts with cooldowns, routing / allocation
  decisions, mini-events, optimizing a build before going idle.
- Avoid active mechanics that make idle players feel they are losing ("you missed 40 %").

## 7. Number presentation

- Use suffix notation early (K, M, B, T), then switch to scientific (1.23e45) or an
  option for engineering / letter notation. Let the player choose.
- Always show **rates** next to stocks. Rates are what players actually optimize.
- Animate number changes; big leaps deserve a flourish.
- For log-scale fantasies (cosmic scales, decay), showing the **exponent** as the primary
  number ("10^87") is often more readable and dramatic than the mantissa.

## 8. Feature-fit review questions

Ask these about any new feature:
- Which loop does it belong to, and does it change decisions in the loop below?
- What does the player see/feel in the first 5 seconds of encountering it?
- Does it work offline? If not, is that clearly communicated?
- What does it do to the time-to-first-prestige and to prestige #2–#5 timings?
- Can it be explained in one sentence and one icon?
- Does it add a resource? (Each new currency costs clarity — justify it.)

## 9. Entropile-specific design notes

Entropile inverts the genre: the main number (Order) falls. Keep these invariants when
designing for it (full concept: `docs/Entropile_Concept.md`):
- **Decay is progress.** Order falling is the clock of the run, never a fail state.
  The player's agency is *what the decay becomes* (stars, planets, life, minds).
- **Shape, don't stop.** Upgrades redirect decay flux; nothing should simply halt decay
  permanently. Temporary slowdowns are allowed as tactical tools only.
- **Something must still accumulate** quietly (Echo / Witness) so the meta has a
  ratchet, but it should be secondary in the UI to the falling number.
- **Idle accelerates decay.** Leaving the game is a deliberate act: "set the shape,
  then let it fall." Offline must still be rewarding when the shape is decent.
- **Heat death = prestige.** It must feel like a beautiful ending, not a game over.
- **Every Epoch must be shaped again.** Tiers live on Epoch timescales and Forms age, so the
  cascade never coasts on old stock; late decisions must keep moving Meaning.
- **Every Epoch counts equally.** Light, Meaning and Temperature are shares of the current
  flux, never absolute amounts. Meaning is the live yardstick; Constants (∝ Meaning^1.5) per
  hour is shown only on the Big Bang screen, so quality always beats speed.
- **Light is the only wallet.** Forms cost Light; the "sacrifice" of a Nebula is presentation
  only. New spendables need a strong reason.
- **Reward acts, not logins.** Presence pays through what the player does (a shaped, attuned
  universe), never through a flag for opening the app; no "you missed …" notifications. Rewards
  for presence are continuous (Attunement level, Cosmos weight by Meaning lifted): a 3-min
  check-in must already shape, and longer check-ins pay smoothly, without steps.
- **Check-ins stay ≤ 10 min.** Extra playtime comes as optional side-slot sessions (Brief
  Universes, Trials) with Cosmos weight 0, on demand — never a bank that fills or expires.
- **Late Constants need a sink and a decision.** Tuning (α vs. G) must not saturate; late
  Invariants are choices with costs, not multipliers.
- **No tapping for progress.** Active play is *Weaving* — drawing Threads between structures
  that accelerate and direct decay. New active mechanics should be deliberate gestures or
  decisions (few per session), never tap-spam.
- **Waste Heat punishes, but fairly.** Temperature = smoothed waste share + Knot, Thread and
  Dusk heat; Fever Lines (Haze/Fever/Scorch) cause escalating penalties incl. Extinction Events.
  Heat must appear in the ordinary arc, not only for experts. Always telegraph a line before it
  is crossed, always offer a cooling tool, never *light* a Scorch fuse while the player is away
  (a fuse they saw lit burns on), never monetize protection from it.
- **Be explicit about reset vs. persist.** Every new element must be classified in the
  concept's reset matrix (§5.12): resets at Heat Death, resets at Afterlight, or never.
  Persisting things can be gifts (Invariants, Patterns) or wounds (Heat Scars).
- **The Witness stays faint.** Narrator lines: ≤ 12 words, lowercase, no exclamation marks,
  never instructions, max ~1 line / 3 min, remembers past universes. Legibility grows with
  carried-over memory.
