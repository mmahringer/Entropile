#!/usr/bin/env python3
"""Writes the Python side of the parity test: one trace per case in cases.json.

    python3 tools/parity/generate.py                 # writes tools/parity/fixtures/*.json
    python3 tools/parity/generate.py --out DIR       # somewhere else (CI compares against the C# core)
    python3 tools/parity/generate.py --check         # fails if the committed fixtures are stale

The C# test (tools/parity/Entropile.Parity.Tests) replays every case with Entropile.Core and
compares the traces. Python leads: change balance.json or balance_sim.py, re-run --checks, then
regenerate the fixtures and make the C# side green again.
"""
import argparse
import json
import os
import sys
import tempfile

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.normpath(os.path.join(HERE, "..", ".."))
sys.path.insert(0, os.path.join(ROOT, ".claude", "skills", "idle-economy-math", "scripts"))
import balance_sim as b  # noqa: E402


def build_setup(spec):
    spec = dict(spec or {})
    preset = spec.pop("preset", None)
    setup = dict(b.BALANCE["presets"][preset]) if preset else {}
    setup.update(spec)
    return setup or None


def build_presence(spec):
    if spec is None:
        return None
    if spec == "never":
        return b.never
    if spec == "always":
        return lambda t: True
    if isinstance(spec, dict) and "checkin_once" in spec:
        minutes, start = spec["checkin_once"]
        return b.checkin_once(minutes, start)
    raise ValueError(spec)


def run_case(case):
    trace = {}
    r = b.simulate(case["policy"], build_setup(case.get("setup")), params=case.get("params"),
                   presence_fn=build_presence(case.get("presence")),
                   dt_away=case.get("dt_away", 1.0), trace=trace)
    result = {k: r[k] for k in ("real_min", "meaning", "constants", "constants_per_h", "max_h", "new_scars",
                                "shaped", "attune", "hand_acts", "present", "fever_seen", "size")}
    return {"case": case["name"], "balance_version": b.BALANCE["version"], "result": result,
            "rows": trace["rows"], "events": trace["events"]}


def run_journey(case):
    saved = b.TUNING_STEPS, b.INSCRIBE
    b.TUNING_STEPS, b.INSCRIBE = case["tuning_steps"], case["inscribe"]
    try:
        cosmos = case.get("cosmos", 1)
        rec, log, briefs, offer = b.simulate_journey(case["profile"], days=case["days"], cosmos=cosmos,
                                                     seed_k=case.get("seed_k", 0))
    finally:
        b.TUNING_STEPS, b.INSCRIBE = saved
    curve = b.clarity_curve(rec, b.COSMOS_C if cosmos == 1 else b.COSMOS_C2)
    return {"case": case["name"], "balance_version": b.BALANCE["version"], "records": rec,
            "log": [list(x) for x in log], "briefs": [list(x) for x in briefs],
            "offer": list(offer) if offer else None, "clarity": [list(x) for x in curve]}


def write_all(out_dir):
    with open(os.path.join(HERE, "cases.json"), encoding="utf-8") as f:
        doc = json.load(f)
    os.makedirs(out_dir, exist_ok=True)
    jobs = [(c, run_case) for c in doc["cases"]] + [(c, run_journey) for c in doc.get("journeys", [])]
    for case, fn in jobs:
        with open(os.path.join(out_dir, case["name"] + ".json"), "w", encoding="utf-8") as f:
            json.dump(fn(case), f, indent=0, sort_keys=True)
            f.write("\n")
    return [c["name"] for c, _ in jobs]


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--out", default=os.path.join(HERE, "fixtures"))
    ap.add_argument("--check", action="store_true", help="fail if committed fixtures differ from a fresh run")
    a = ap.parse_args()
    if a.check:
        with tempfile.TemporaryDirectory() as tmp:
            names = write_all(tmp)
            stale = [n for n in names if not os.path.exists(os.path.join(a.out, n + ".json"))
                     or open(os.path.join(tmp, n + ".json")).read() != open(os.path.join(a.out, n + ".json")).read()]
        if stale:
            print("stale parity fixtures (run tools/parity/generate.py):", ", ".join(stale))
            sys.exit(1)
        print(f"{len(names)} parity fixtures up to date")
        return
    names = write_all(a.out)
    print(f"wrote {len(names)} traces to {a.out}")


if __name__ == "__main__":
    main()
