import sys, pickle
sys.path.insert(0, __import__('os').path.join(__import__('os').path.dirname(__file__), '..'))
import balance_sim as b
from multiprocessing import Pool
VARIANTS = {"D_seed8": (8, 700, None), "E_seed8_dso300": (8, 300, None), "F_E_install20": (8, 300, 20)}
def job(args):
    v, prof = args
    seed, dso, inst = VARIANTS[v]
    b.BRIEF_UNLOCK = "Knotwork"; b.C["auto_seed"] = seed; b.INSTALL_MIN = inst
    b.JOURNEY_INVARIANTS[2] = (b.JOURNEY_INVARIANTS[2][0], dso, b.JOURNEY_INVARIANTS[2][2])
    return (v, prof), b.simulate_journey(prof, days=112)
if __name__ == "__main__":
    jobs = [(v, p) for v in VARIANTS for p in ("casual", "steady", "engaged")]
    with Pool(4) as pool:
        res = dict(pool.map(job, jobs))
    pickle.dump(res, open(__import__('os').path.join(__import__('os').environ.get('PROBE_OUT', __import__('tempfile').gettempdir()), 'oq2.pkl'), 'wb'))
