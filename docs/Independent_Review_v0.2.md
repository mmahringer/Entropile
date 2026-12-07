# Entropile Concept v0.2 — Independent Review

Reviewed: `docs/Entropile_Concept.md` v0.2, against `docs/Concept_Review.md` (v0.1 review) and
`balance_sim.py`. Date: 2026-12-07.

## Verdict

v0.2 fixes the formula-level problems of v0.1: Temperature is now a rate, Light is a real
gate, and there is an objective. But the simulator the concept cites shows that **only the
first ~13 minutes of a universe involve decisions**. By then Order's share of the flux is about
10⁻¹⁷, Life capture sits at its 0.98 cap, and Meaning ends at 77–85 % whatever the player
does. Constants/hour therefore measures **speed only** (Weaving, offline ×2, Λ), not shaping.
Heat does nothing to players who weave and is a cliff for those who don't, and the only
penalties that actually happen fall on players who keep the app open. Rework the cascade model
before the grey-box.

| Area | v0.1 | v0.2 | Note |
|---|---|---|---|
| Hook & fantasy | ●●●●● | ●●●●● | Unchanged, still the main asset |
| Core economy | ●●○○○ | ●●●○○ | Gate works; second half of the run has no effect on the result |
| Objective / prestige reward | ●○○○○ | ●●○○○ | Defined, but quality has ~7 % range |
| Waste Heat | ●○○○○ | ●●○○○ | Two states only: harmless or collapse; only the online player gets punished |
| Weaving | ●●●○○ | ●●○○○ | Works as a fast-forward button; gestures conflict |
| Meta / resets | ●●●○○ | ●●●○○ | Matrix is clean; meta not simulated |
| Witness | ●●●●○ | ●●●●● | First-session fix is good |
| Business / scope | ●●○○○ | ●●○○○ | Paid unlock comes ~week 3; MVP still large |

## Status of earlier issues

| # | Status | Evidence |
|---|---|---|
| C1 Temperature always → 1 | **Resolved, new problem** | Rate formula works (active max h 0.22). But h has only two states, 0.02–0.3 or 0.69–1.0 (see N2) |
| C2 No purchase gate | **Resolved, new problem** | Light gates purchases spread over the run (12/20/54/9). But purchases after epoch 90 change nothing (N1) |
| C3 Objective undefined | **Partly** | Constants/h defined (§4.1). It reduces to speed: Meaning stays at 77–85 % for every policy |
| M1 Meta doesn't speed runs | **Partly** | "Richer/faster/deeper" is stated (§5.11). Universe 2 at 40–50 min is not 40–60 % faster than a 45-min casual first run. Not simulated |
| M2 Absence punished | **Partly** | No offline Extinction. But offline h is clamped at 0.69, deep in Fever: idle Meaning falls 74 % → 17 % when capture drops 10 % (`--bonus 0.9` vs `0.85`) |
| M3 On-screen structures | **Partly** | 12–30 nodes and 44 pt touch size are specified (§5.2). What node topology does mechanically, and gesture conflicts, are not (N5) |
| M4 Reward dynamic range | **Not resolved** | `Meaning^0.7` is fine, but Meaning has no range: Constants 83–89 across policies; "never buy anything" active = 56 |
| M5 Witness legibility | **Resolved** | First 3 lines legible; several sources make it clearer again (§5.13) |
| M6 Monetization | **Partly** | No-ads direction is right. Unlock timing is wrong (N7) |
| M7 Offline closed forms | **Resolved on paper** | §11 step sim with events. Undefined what happens at a Heat Death while the player is away (N3) |
| I1 Pacing numbers | **Partly** | Self-Organization "~20 min" (§5.4, §6) happens at **6.9 min** in the sim; Epoch 106 is in the Stellar Age, but §5.6 lists it under Age of Worlds |
| I2, I3, I4, I8, I9 | **Resolved** | Thermal Inertia vs Annealing split; reset matrix explicit; Scar clearing at Multiverse reset is now marked "by design" |
| I5, I6 | **Resolved by scoping** | Big Rip out of MVP; Long Dusk/Last Light in |
| I7 Flux/stock income | **Resolved, false claim** | "the falling number dips visibly" (§5.4): a 0.4 % Order sacrifice is 0.0017 Epochs, so invisible on a "10^87" display |
| I10 Sim lacks heat/weave | **Partly** | Heat, Fever, Scorch and threads are in. Not modelled: Tension, Resonance, tier-skip leaks, Knots, Vents, Radiators, Scar carry-over, Red Dwarfs/Black Holes, constants, universe 2+ |

## New critical issues

**N1 — Nothing the player does after ~13 minutes matters.** Stars λ=0.02 and Planets λ=0.01 decay
*slower* than Order (0.032–0.08). So within minutes the cascade runs on stocks it has already
built, and Order no longer feeds anything: Order's share of the flux is 6·10⁻¹⁷ at 10 min and
10⁻³⁵ at 20 min. Life share is pinned at the 0.98 cap and h at 0.02 for the last 40 minutes. At Heat
Death **10^104 Planets and 10^89 Stars remain**. Stopping all purchases after epoch 90 gives the
identical result for an active player (88.3 Constants), so ~70 of ~97 purchases are inert.
Order, the falling headline number, ends up as only a timer; Red Dwarfs and Black Holes have nothing to act on.
*Fix:* make downstream tiers decay *faster* than or with Order (or make tier inflow ∝ Order flux
with no stock lag), so each Epoch's flux has to be re-shaped. Make the capture cap lower and
era-dependent (e.g. Long Dusk lowers η unless Red Dwarfs are present). Re-check that late purchases
move Meaning.

**N2 — Heat does nothing to engaged players and collapses everyone else.** Weaving players never
pass 0.22–0.30, even with 3 Scars (+0.09): Constants are unchanged, so Scars do nothing to them.
Non-weavers sit on a cliff: idle Meaning 74 % → 17 % between `--bonus 0.9` and `0.85`. An
online player who acts every 5 min without weaving gets **Meaning 0.1 %**, Extinction at Epoch 105
and h = 1.0. The runaway spiral that §5.9 says is fixed still exists above Fever.
*Fix:* add a restoring force (e.g. radiative cooling ∝ h², or penalty capped so x≤0.5 can't
self-amplify). Then tune for a graded outcome: a "sloppy" run should reach Haze or Fever and lose
10–25 %, not 80 %. Test Scars against a sloppy profile.

**N3 — Presence is punished, absence wins.** Offline ×2 makes casual check-ins beat constant
play (114.5 vs 90.3 C/h). Fever fraying and Extinctions happen **only online** (§5.7), so when
the universe is hot, the best move is to close the app. The "Fever approaching" notification
brings the player back into the only state where Forms fray. The ambient audience (§ header) who
leave the sky on screen get the worst results. A universe also ends within ~1 h of absence, so a night
yields one universe and ~7 h of nothing, and the concept never says whether a Big Bang starts automatically.
*Fix:* treat on-screen inactivity > 60 s as "away" (same speed and clamp). Apply Fever effects
identically online and offline but gently. Define auto-Big-Bang with the last tuning (and
Self-Weaving Patterns as its upgrade) so overnight runs chain universes.

## New major issues

**N4 — The objective reduces to "go faster".** C/h ≈ 85 Constants ÷ run length. Λ is described as
faster *and* cooler (§5.11); its only cost is "less time to shape", and N1 shows shaping is
finished by min 13, so maxing Λ always wins. The *Deep Time* Invariant (×3) flips the target
ordering: idle 91.4 C/h > active 90.3. This contradicts the hook "steering a decline". *Fix:*
after N1, make Meaning range 20–90 % depending on shaping, and give Λ a real cost (e.g. a
heat floor).

**N5 — Weaving is a fast-forward button with gesture conflicts.** In the sim, threads add global
capture (already capped) and speed up Order. Their real value is clock speed: removing Weaving
doubles the run to **144 min** (35 C/h). The concept claims ≈ 69 C/h and "~30 %". Measured: +76 %
casual, +158 % active. The sim re-weaves 3 threads for free **every 60 s**, which contradicts
"2–6 decisions per session" and Tension. On the phone: swipe-across-to-cut vs. drawing a Thread
that crosses another (which makes a Knot in universe 3+) are the same gesture. Pinching a thin
filament is fiddly. Nodes sit in the upper 60 %, which is hard to reach one-handed, against the
"one-hand portrait" goal (§7). *Fix:* cut = long-press + drag off. Model topology (which
nodes, Resonance, tier-skip leak) and Tension in the sim. Make the choice of *where* to weave
matter more than *whether* to weave.

**N6 — First 10 minutes are overloaded, then 30 minutes have no new content.** By min 7.3 (sim): Order, Epochs, Flux,
Light, Forms ×3 tiers, sacrifice, Threads, Tension, Planets, Supernovae, Haze, Life, Self-Organization,
Fever Lines, Meaning and projected Constants. Then nothing new until the Long Dusk at **39 min**
(universe 1 has no Age of Minds). Tension is a second spendable despite "Light is the only wallet"
(§13). *Fix:* move Tension cap and Supernovae to ~15–20 min. Put a mid-run unlock (Radiators,
Vents, or a one-time "comet" event) at 20 and 30 min. Hide Constants/h until the first Heat Death.

**N7 — Paywall arrives too late.** The Multiverse unlock is the only purchase, and the layer
comes at "~2–3 weeks" (§6). Genre D14 is ~10 %, so >90 % of installs never see the offer. Also unclear:
what is free between "first Invariants" and the Multiverse (§9)? Is the Observatory (in the MVP,
§7) paid? *Fix:* sell the unlock after the 2nd–3rd Heat Death (day 1–2), at the point where
universes have shown they differ. Add the purchase to the closed test as a fake door.

## Minor issues

- §5.4 vs §5.6 vs §6: Self-Organization timing and era (see I1). Life unlocks at 7.3 min, not 9.
- §6 "rare checks 77 min": that profile never checks again. Heat Death happens unattended and the
  real rate including dead time is **41.7 C/h**, not 65.
- §5.9 Boil (0.85) is unreachable offline (0.69 clamp), and online Scorch comes first.
- Witness: "observations are reliable hints" + fading, word-dropping text = players feel forced
  to catch them. Keep hints in legible lines only. "you were gone a long time" reads as guilt
  (pillar 5). "thank you" is close to rewarding compliance.
- CLAUDE.md and the `idle-game-design` skill cite the reset matrix as §5.11; it is §5.12.

## Simulator findings

Commands (probe scripts: `/tmp/claude-0/s/637867683726/scratchpad/probe.py`, `probe2.py`; they
patch a copy of the sim source, the repo file is unchanged):

```
python3 .claude/skills/idle-economy-math/scripts/balance_sim.py [--bonus 0.6…1.5]
python3 probe.py noweave|milestones|stocks|scars|bonuscliff|neglect|return|params
python3 probe2.py      # stop buying after epoch N / never buy
```

| Probe | Result |
|---|---|
| Baseline active / casual / idle | 58.7 / 45.3 / 76.9 min; Meaning 83.8 / 81.1 / 77.1 %; C/h 90.3 / 114.5 / 65.0. **Matches §5.7/§6** |
| No Weaving (active / casual) | 143.8 min, 35.0 C/h / 77.0 min, 65.0. **§5.7's "≈ 69" not reproduced** |
| Milestones (active) | Epoch 115 @ 2.5 min, 106 @ 6.9, 105 @ 7.3, 80 @ 19.6, 40 @ 39.1 |
| Order flux share | 6e-17 @ 10 min → 3e-88 @ 50 min; Life share 0.98 from 20 min |
| No buys after epoch 90 / never buy (active) | 88.3 (identical) / 56.4 Constants |
| Scar offset +0.09 | active/casual unchanged; idle 83 → 31 Constants |
| `--bonus` 0.9 → 0.85 (idle) | Meaning 74.4 % → 17.1 % (cliff) |
| App open, acts every 5 min, no weave | Meaning 0.1 %, Extinction @ 105, h 1.0 |
| `offline_scale` 3.0 | idle 91.4 > active 90.3 C/h |
| ±12 % `lamO`, `k` 0.07, `cost_r` 1.2 | Run length ±15 %; Meaning ≤ 4 points |

**Conclusion:** the quoted numbers are honest except "≈ 69" and "~30 %". Pace changes smoothly
with parameters; heat outcomes have two states and flip when a parameter changes by about 5 %.

## Strengths to protect

- Hook, pillars and the "10^87" exponent-as-progress-bar remain excellent.
- The rate-based Temperature and the Fever-only penalty start are the right structure. They only
  need a restoring force.
- Light + stock sacrifice: a real gate with a thematic cost.
- Tuning (refunded) vs. Inscribing (permanent), and the explicit reset/persist matrix (§5.12).
- Witness: legible-then-fading opening, memory-driven clarity, epitaphs, the "your own past" reveal.
- An ethical, ad-free stance with a clear "never sold" list (§9).

## Top 5 next steps

1. **Fix the cascade dynamics (N1):** tier decay ≥ Order decay or flux-coupled inflow, and an
   era-dependent capture cap. Target: stopping purchases at min 20 costs ≥ 25 % Meaning, and
   Meaning spans 20–90 % across profiles.
2. **Re-tune heat for graded outcomes (N2):** add a restoring force. Target: sloppy play loses 10–25 %
   with no cliff within ±20 % of any parameter. Model tier-skip leaks, Vents and Scar carry-over.
3. **Make presence and absence fair (N3):** inactive screen counts as away, the same Fever rules
   online and offline, auto-Big-Bang chaining for overnight play.
4. **Model Weaving properly (N5):** Tension cost, topology, Resonance. No free refresh. Fix the
   cut/Knot gesture conflict before the paper prototype. Re-measure the "~30 %" claim.
5. **Add a meta loop to the sim** (universes 1–5, constants, Λ cost, Deep Time) and move the paid
   unlock to after the 2nd–3rd Heat Death (N4, N7). Smooth the first-hour unlock curve (N6).
