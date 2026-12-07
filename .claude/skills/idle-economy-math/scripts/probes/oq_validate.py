import sys, pickle
sys.path.insert(0, __import__('os').path.join(__import__('os').path.dirname(__file__), '..'))
import balance_sim as b
b.C["auto_seed"] = 8; b.BRIEF_UNLOCK = "Knotwork"; b.COSMOS_C = 0.0507
if __name__ == "__main__":
    out, _ = b.checks()
    for n, ok, d in out: print(f"{'PASS' if ok else 'FAIL'}  {n:62} {d}")
    print(f"{sum(ok for _,ok,_ in out)}/{len(out)} checks passed", flush=True)
    res = b.run_journeys()
    pickle.dump(res, open(__import__('os').path.join(__import__('os').environ.get('PROBE_OUT', __import__('tempfile').gettempdir()), 'oqD.pkl'), 'wb'))
    c2 = b.calibrate(res[("steady", 2)][0], 42); print("calib II", c2)
    b.journey_report(res)
