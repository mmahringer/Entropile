import sys, pickle
sys.path.insert(0, __import__('os').path.join(__import__('os').path.dirname(__file__), '..'))
import balance_sim as b
from multiprocessing import Pool
VARIANTS = {"A_base": (None, 700), "B_briefKnot": ("Knotwork", 700), "C_briefKnot_dso500": ("Knotwork", 500)}
def job(args):
    v, prof = args
    unlock, dso = VARIANTS[v]
    b.BRIEF_UNLOCK = unlock
    b.JOURNEY_INVARIANTS[2] = (b.JOURNEY_INVARIANTS[2][0], dso, b.JOURNEY_INVARIANTS[2][2])
    return (v, prof), b.simulate_journey(prof, days=112)
if __name__ == "__main__":
    jobs = [(v, p) for v in VARIANTS for p in ("casual", "steady", "engaged")]
    with Pool(4) as pool:
        res = dict(pool.map(job, jobs))
    pickle.dump(res, open(__import__('os').path.join(__import__('os').environ.get('PROBE_OUT', __import__('tempfile').gettempdir()), 'oq.pkl'), 'wb'))
