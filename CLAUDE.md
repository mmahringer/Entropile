# Entropile

Mobile incremental/idle game (Unity, iOS/Android) where the numbers go down: the universe
decays from 10^120 Order to heat death, and the player shapes what the decay becomes.

- Game concept: `docs/Entropile_Concept.md` — read it before designing or implementing features.
- Project skills (`.claude/skills/`):
  - `idle-game-design` — loops, pacing, prestige, offline design, Entropile design invariants
  - `idle-economy-math` — cost/production/prestige formulas, decay chains, big numbers, `scripts/balance_sim.py`
  - `unity-idle-architecture` — Unity C# structure, simulation/presentation split, LogNum, saves, offline progress
  - `unity-mobile-idle-platform` — lifecycle, notifications, ads/IAP, analytics, remote config, builds

The game has two modes (`Presentation/GameMode.cs`, PlayerPrefs `entropile.mode`):

- **Outgrow** (default since Dec 2026, `docs/Fun_Redesign.md` option B; code in `Core/Outgrow`,
  `Presentation/Outgrow`, numbers in the `outgrow` block of `balance.json`). Invariants: the universe
  is a fuse (10^120 burns to heat death in about eight minutes) and the player outgrows it by building
  a chain that compounds (gas, stars, supernova chains, worlds in orbit, life, minds) into ridiculous
  numbers; decay is progress, never a fail state; prestige = heat death + new Big Bang with a law the
  player picks and Constants that brighten every later star; time away burns the universe faster
  (`away_speed`) under a careless autopilot that plays worse than the player; active play is direct
  touch on physical bodies (hold gas, touch a dying star, drag and throw stars, worlds and comets),
  never tapping for currency; the physics is real (softened N-body star gravity, binaries, chaotic
  three-body systems, slingshots, ejections, orbits) and deterministic for a seed; one hint at a time
  teaches the verbs, and each hint goes once it was done.
- **Classic** (the original concept, `docs/Entropile_Concept.md`; kept until Martin drops it). Its
  invariants apply only to it: upgrades shape decay, they don't stop it; active play is Weaving
  (gestures, no tapping); Waste Heat punishes via Fever Lines and cross-reset Heat Scars; every element
  is classified as resetting or persisting (concept §5.12); the faint narrator (the Witness) never
  instructs.
