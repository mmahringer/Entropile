# Entropile — Final Goal & Stages (brainstorm result)

Result of a two-designer brainstorm (Designer A: systems & progression; Designer B: narrative &
player experience), two rounds: independent proposals, then cross-critique and merge.
Moderated synthesis below; open disagreements are listed at the end.

## 1. The final goal

> **Bring the Cosmos to rest — and let the Witness go.**

**One number, two readings.** The multiverse has its own Order: the **Cosmos**, starting at
10^120. Every Heat Death lowers it — by how much depends on that universe's Meaning and on
whether the player shaped it, so only well-shaped universes really move it. The same value, read the other
way, is the Witness's **Clarity**:

```
Clarity % = (120 − log10 Cosmos) / 120 × 100
ΔCosmic Epochs per universe = 0.051 × size × Meaning × w     size = 1 + 0.25·Invariants
w = 0.25 + 0.75 · min(1, (M/M₀ − 1)/0.25)   M₀ = the same universe's unattended Meaning
w = 1 for the best Ashfall universe witnessed on return, 0.25 unshaped, 0 for side slots
```

(Concept v0.8: linear in Meaning, weighted continuously by how much the player lifted the universe
above its unattended self. Simulated finale with missed check-ins: casual week 14, steady week 11,
engaged week 9–10.)

- *Decline is progress* holds at the largest scale (Designer A): the meta goal is a falling exponent.
- *Memory is the story* (Designer B): as the multiverse runs down, its memory becomes clearer.
  One stat, no confusing second economy.

**The ending — "The Letting Go"** (opt-in). At 100 % Clarity a point of light appears on the Big
Bang screen. The final universe starts at 10^120 (mirroring the first). Its nodes are not
Nebulae but **your past universes** (best ones, max 24), each in its own palette and labelled
with its epitaph. You weave Threads between them; memories and epitaphs blend. Waste Heat still
exists and **your Scars return as hot nodes** — a universe you burned is harder to let go of
cleanly. It shapes the ending, never blocks it.

- Offline time runs the final universe down to Epoch 10, then **pauses** — the **Last Light** plays
  only with the app open, so nobody learns their ending from a notification (respects absence
  without a lock).
- In the Last Light the Witness speaks one fully clear line per Epoch, counting back through your
  history (the only time it uses real numbers outside epitaphs), and fades. Its final line is its
  second line ever, returned: *"you didn't stop it. you gave it somewhere to go."*
- You choose up to **12 words** from fragments of your own epitaphs (selection, not free text).
  Silence. A single point.
- **Ending score:** the Meaning of the final universe — *how much of your memory became the new
  voice*. It colours the closing lines and the last epitaph; no "loss" share is ever shown.

**Afterward — Afterlight (endless).** A fresh Big Bang in **New Cosmos+**: harder base constants,
a fresh Cosmos/Clarity track. Your 12 words name your first custom Invariant (the *first law* you
author) and become the first faint line of a **new voice** that grows with the new Clarity track.
Invariants, Archives, Observatory (with a sealed final page and shareable last-epitaph image) and
cosmetics persist. Challenge universes, weekly seeds and seasonal events stay open.

## 2. Stage map

Steady player, 3–5 check-ins per day. Target: finale reachable in **~10–12 weeks** (to be validated
with a meta model in `balance_sim.py`).

| # | Stage | When | New layer / mechanic | Player question | Feeling | The Witness | Resets / persists |
|---|---|---|---|---|---|---|---|
| 1 | **Spark** | Universe 1, 0–10 min | Cascade, Light, Forms, first Thread | *What is this falling?* | Wonder: "the number falling is fine" | 3 clear lines, then it slips | — |
| 2 | **The Fall** | Universe 1, 10–65 min | Life, Temperature, Self-Organization, first Heat Death + epitaph | *How do I shape a fall?* | First Heat Death as beautiful loss | Fragments; first epitaph | Everything resets; Witness memory, Observatory persist. A dim "10^120" appears in the Observatory and slips to 10^119.97 — the mystery hook |
| 3 | **Clay** | Day 0 to day 1–4 (universes chain automatically) | Big Bang screen: tuning α vs. G, inscribing; Minds (*Emergence*); Time Flow; Big Rip | *Which laws do I want — and which forever?* | Physics is a toy | Remembers what the game reset (uncanny hook): *"this one remembers being burned"* | Tuning resets; Invariants, Constants budget persist. **Free tier ends here**, stage-gated after *Emergence* (unlock: *The Long Dark*) |
| 4 | **Wounds & Craft** | Weeks 1–3 | Scars across resets (rare), Knots, Resonance, Flares, Patterns, Attunement, the first Trials (*Knotwork*) | *How fast can a universe fall cleanly?* | Care means coolness; mastery | Grieves specific lost worlds, never blames | Scars, Patterns persist. At 40 % Clarity the Cosmos moves onto the Sky (a reveal point, not a cap) |
| 5 | **The Many** | Weeks 3–4 | The *Braid* Invariant; Clarity % gets its label ("how well it remembers you") | *What does the multiverse remember?* | Revelation | Quotes your **first epitaph verbatim**, in your universe-1 constants — it is you | No reset (v0.6: the v0.5 Multiverse reset is gone); everything of stage 4 persists |
| 6 | **Deep Time** | Weeks 5–7 | Deep Time II; universes ~10^400+ and over an hour long (they grow with every Invariant); the **Archives** tier — memory that outlives the Heat Death | *What is worth keeping past the end?* | Patience; long absences as offerings | Nearly clear, almost conversational, gently tired: *"i have held a lot. it's heavy, in a good way."* | Archives persist through every reset |
| 7 | **The Dimming** | Cosmos < 10^20, weeks 8–11 | Late Invariants *Dimensions* (2D vs. 4D) and *Arrow of Time* (a present-only reversal window); Big Bangs visibly dimmer and slower; **no** budget cuts or closed features | *What do I want the last universes to be?* | Convergence, anticipation | Speaks less; lines read like goodbyes | As stage 6 |
| 8 | **The Letting Go** | ~Weeks 9–14 (steady: 11), opt-in | Final universe of memory nodes (no new systems) | *What should my memory become?* | Letting go as an act of love | Fully clear for the first time, one line per Epoch, then fades | Final run; its Meaning is recorded as the ending's score |
| ∞ | **Afterlight** | Cosmos II *Ember* (€3.99 expansion, ~5–8 weeks), then endless | Authored Cosmos with its own Clarity track and end; heat feeds Light (peaks near Haze); custom Invariant from your 12 words, new voice | *Can I remember more this time?* | Quiet authorship | A new faint voice speaking your words | Constants, Cosmos/Clarity, universe size reset; Invariants become Echoes (re-inscribe at half cost); Ember's constants (cap ×0.97, Fever Lines −0.05); Patterns, Observatory, cosmetics persist |

## 3. Pillar check

| Pillar | How the final goal honours it |
|---|---|
| Decline is progress | The meta goal is the Cosmos falling to rest; the finale is a decline you shape |
| Shape, don't stop | The Cosmos only falls through Heat Deaths; you decide what each fall becomes (Meaning → Clarity) |
| Idle accelerates decay | Offline speeds universes, hence the Cosmos; the best Ashfall universe is witnessed on return; the finale runs offline to Epoch 10 |
| Prestige = heat death + Big Bang | The ending is the last Heat Death; Afterlight begins with a Big Bang whose first law you author |
| Waste Heat punishes | Scars return as hot nodes in the finale and lower its Meaning — shaping, never blocking |
| The Witness never instructs | Its clarity *is* the progress track; it narrates, never commands; it is let go, not deleted — your words seed the next voice |

## 4. Decisions taken by the moderator

| Disagreement | Decision | Why |
|---|---|---|
| Driver: falling Cosmos (A) vs. rising Clarity (B) | **Same value, two readings** | Keeps decline-as-progress and story-centred progress without a second economy |
| Finale Order 10^N (B) vs. fixed (A) | **Fixed 10^120**, nodes = best universes (≤ 24) | Bounded length, mirrors the opening, phone-friendly |
| Last Light online-only (B) vs. respect absence (A) | **Offline to Epoch 10, then pause** | Both agreed to this compromise |
| Ending score: Remembered ratio (A) vs. only-rising (B) | **Meaning of the final universe** | Both accepted; no retroactive "loss" share |
| The Dimming: budget cuts (A) vs. story-only (B) | **Story/visual convergence, no cuts** | Don't shrink the fun right before the finale |
| Witness in Afterlight: gone (B) vs. evolving (A) | **New voice from your 12 words, grows with the new Clarity track** | Gives Afterlight a narrative engine |
| Length: 8–12 weeks (B) vs. 10–14 (A) | **~10–12 weeks**, validate with meta model | Mobile attention vs. premium meta depth |

## 5. Risks & mitigations

- **Few players reach the ending** → the stage-5 reveal is a full payoff on its own; Clarity bar shows
  the finale approaching; no grind wall.
- **Endings hurt retention** → opt-in ending, Afterlight with New Cosmos+, challenges, seasons. The
  one-time-unlock model suits a finite game.
- **Clarity grinding** → per-universe gain ∝ Meaning, weighted by how much the player lifted the
  universe (continuous, v0.7) plus one witnessed Ashfall per return; side slots count 0; reveal
  points at 40 % and 80 % (v0.6 — the soft caps never bound in simulation).
- **Tone reads nihilistic** → write *transformation*, not deletion; playtest for "sad but warm".
- **Mobile constraints** → finale cinematic 5–8 min, resumable; works with Witness "clear" and "off"
  settings (with "off", the voice returns once, for the finale, opt-out possible).
- **Localisation** → 12-word selection from fragments, no free text (also avoids moderation of
  shared images).
- **Paywall** → free players get the universe-1 epitaph and the stage-3 "it remembers" hook as
  their landing and as the reason to unlock.
