# Entropile screen mockups

47 phone-screen concept mockups (430 × 932 pt, PNG at 2×) covering every screen and state that
concept v0.8 implies, in the same visual style as the pitch mockups (`pitch/mock.html`).
There is no playable build yet: every screen is a concept mockup.

- `Entropile_Mockups_Overview.png` / `.pdf` — overview sheet: every screen, grouped, with a note
  on the concept rule behind it (`overview.html` is its source).
- `png/` — one PNG per screen, numbered 01–47.
- `screens.json` — section, title, note and file for each screen.
- `src/` — HTML source: `p1.html` … `p5.html` hold the screens (each `.scr` div carries
  `data-sec`, `data-title`, `data-note`); `style.css`, `draw.js` and `scenes.js` hold the
  shared style and the canvas skies.

Sections: first launch · the Sky and Weaving · Cascade and economy · Waste Heat · Heat Death and
Big Bang · away and return · Constants and memory · side slot · the journey to the end · menus
and settings.

Notes:
- The bottom dock (Invariants, Patterns, Observatory, Side slot, Menu) is a design proposal;
  the concept does not define navigation.
- Numbers come from the concept and its simulations where it gives them; Invariant prices, Form
  costs and some Constants payouts are placeholders.

Rebuild (needs Node with Playwright, Python 3 and the Inter, JetBrains Mono and Bitstream
Charter fonts):

```
python3 mockups/src/build.py     # p1..p5 -> src/screens.html
node mockups/src/render.js       # -> png/*.png and screens.json
python3 mockups/src/overview.py  # -> overview.html
node mockups/src/shot.js         # -> Entropile_Mockups_Overview.png and .pdf
```
