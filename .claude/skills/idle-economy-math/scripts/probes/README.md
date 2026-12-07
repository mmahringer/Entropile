# Probes for the v0.7 open questions

`oq_probe.py`, `oq_probe2.py` and `oq_validate.py` produced the numbers in
`docs/Open_Questions_v0.7_Recommendations.md` against the **v0.7** defaults. Concept v0.8 changed
the defaults (`auto_seed` 8, `directed_cool_present` False, `alpha_scar` 0.25, `alpha_knot_heat`
0.15, no Brief Universe on install day, unlock-offer floor, fixed attendance horizon), and
`simulate_journey` now returns `(records, log, briefs, offer)`. To reproduce the v0.7 tables exactly,
check out the commit that added these probes (`git log -- docs/Open_Questions_v0.7_Recommendations.md`).
Set `PROBE_OUT` to choose where the pickles go.
