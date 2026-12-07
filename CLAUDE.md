# Entropile

Mobile incremental/idle game (Unity, iOS/Android) where the numbers go down: the universe
decays from 10^120 Order to heat death, and the player shapes what the decay becomes.

- Game concept: `docs/Entropile_Concept.md` — read it before designing or implementing features.
- Project skills (`.claude/skills/`):
  - `idle-game-design` — loops, pacing, prestige, offline design, Entropile design invariants
  - `idle-economy-math` — cost/production/prestige formulas, decay chains, big numbers, `scripts/balance_sim.py`
  - `unity-idle-architecture` — Unity C# structure, simulation/presentation split, LogNum, saves, offline progress
  - `unity-mobile-idle-platform` — lifecycle, notifications, ads/IAP, analytics, remote config, builds

Core invariants: decay is progress (never a fail state); upgrades shape decay, they don't stop it;
idle/offline time accelerates decay; prestige = heat death + new Big Bang with new constants;
active play is Weaving (gestures, no tapping); Waste Heat punishes via Fever Lines and
cross-reset Heat Scars; every element is classified as resetting or persisting (concept §5.11);
the faint narrator (the Witness) never instructs.
