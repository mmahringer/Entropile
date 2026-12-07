# Entropile pitch deck

- `Entropile_Pitch.pdf` — 16-slide pitch deck (English), built from concept v0.8.
- `deck.html` — slide source (1920×1080 per slide).
- `mock.html` — the five phone-screen concept mockups; `screens/` holds the rendered PNGs.
  There is no playable build yet: every screen is a concept mockup.

Rebuild (needs Node with Playwright and the Inter, JetBrains Mono and Bitstream Charter fonts):

```
node pitch/shots.js    # renders screens/mock_*.png from mock.html
node pitch/render.js   # renders Entropile_Pitch.pdf from deck.html
```
