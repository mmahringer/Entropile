# Prototypes

Throwaway prototypes to test a design idea before it touches the Unity game. Not part of the game
build; the Pages deploy copies them next to the WebGL build.

| Prototype | What it tests | Play |
|---|---|---|
| [outgrow](outgrow/index.html) | Option B of [docs/Fun_Redesign.md](../docs/Fun_Redesign.md), with physics (gravity, real orbits, thrown stars, collisions and merges, shockwaves that push, comets that slingshot): Order as a burning fuse, hold to ignite stars, touch dying stars for supernova chain reactions, drag worlds into orbit, throw comets to seed life, compounding lives lived, an ~8-minute universe, a crescendo Heat Death and a law pick | `/proto/` on the Pages site after merge, or open the file in a browser |

Bot check used while tuning (good play ≈ 8.5 min, ~10^440 lives lived; never using supernovae ends
with no worlds or life): a Playwright script calls `window.__g()` / `window.__api` at ×8 speed.
