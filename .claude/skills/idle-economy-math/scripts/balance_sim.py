#!/usr/bin/env python3
"""Entropile balance simulator: a decay cascade Order -> Stars -> Planets -> Life.

Illustrative pacing tool, not the game's source of truth. Tune CONFIG, run it
before and after a change, and compare the printed milestones.

Model (per second):
  Order  O: dO = -lamO * O                         (the falling main number)
  Stars  S: dS = etaS * lamO * O - lamS * S
  Planets P: dP = etaP * lamS * S - lamP * P
  Life   L: dL = etaL * lamP * P - lamL * L
  Echo   E: dE = L                                  (what existed; the prestige ratchet)
  eta_i = 1 - exp(-k * forms_i)                     (capture efficiency, rest -> waste heat)

Purchases cost a *fraction of the paying stock* (a sinking economy cannot use fixed
costs): Star forms are paid in Order, Planet forms in Stars, Life forms in Planets.
  fraction(n) = min(maxFrac, c0 * r**n)

Usage:
  python3 balance_sim.py [--hours 4] [--dt 1] [--check-every 0] [--bonus 1.0]
  --check-every N : player only acts every N seconds (0 = every step, a greedy player)
  --bonus B       : prestige multiplier on capture constant k (simulates later runs)
"""
import argparse
import math

CONFIG = {
    "log10_order0": 120.0,      # universe starts at 10^120 Order
    "lamO": 0.035,              # Order decay constant (1/s)  -> ~2.2 h to heat death unshaped
    "lamS": 0.010,              # stellar burn-out
    "lamP": 0.004,              # planetary erosion
    "lamL": 0.020,              # life turnover
    "k": 0.12,                  # capture per form
    "tiers": {                  # c0, r, maxFrac of paying stock
        "stars":   (0.004, 1.12, 0.5),
        "planets": (0.010, 1.13, 0.5),
        "life":    (0.020, 1.15, 0.5),
    },
    "buy_threshold": 0.05,      # greedy AI buys while cost fraction <= this
}


def eta(forms, k):
    return 1.0 - math.exp(-k * forms)


def frac(tier, n):
    c0, r, mx = CONFIG["tiers"][tier]
    return min(mx, c0 * r ** n)


def run(hours, dt, check_every, bonus):
    c = CONFIG
    k = c["k"] * bonus
    O = 10 ** c["log10_order0"]
    S = P = L = E = 0.0
    forms = {"stars": 0, "planets": 0, "life": 0}
    payer = {"stars": "O", "planets": "S", "life": "P"}
    peaks = {"S": 0.0, "P": 0.0, "L": 0.0}
    next_epoch = math.floor(c["log10_order0"]) - 10
    t = 0.0
    last_check = -1e9
    print(f"{'time':>8} {'log10 O':>8} {'log10 S':>8} {'log10 P':>8} {'log10 L':>8} forms(S/P/L)")

    def lg(x):
        return math.log10(x) if x > 0 else float("-inf")

    while t < hours * 3600:
        # --- player decisions -------------------------------------------------
        if check_every == 0 or t - last_check >= check_every:
            last_check = t
            bought = True
            while bought:
                bought = False
                for tier in ("life", "planets", "stars"):  # downstream first
                    f = frac(tier, forms[tier])
                    stock = {"O": O, "S": S, "P": P}[payer[tier]]
                    if f <= c["buy_threshold"] and stock > 1:
                        if payer[tier] == "O":
                            O *= 1 - f
                        elif payer[tier] == "S":
                            S *= 1 - f
                        else:
                            P *= 1 - f
                        forms[tier] += 1
                        bought = True
        # --- dynamics ----------------------------------------------------------
        fO = c["lamO"] * O
        fS = c["lamS"] * S
        fP = c["lamP"] * P
        O *= math.exp(-c["lamO"] * dt)
        S += (eta(forms["stars"], k) * fO - fS) * dt
        P += (eta(forms["planets"], k) * fS - fP) * dt
        L += (eta(forms["life"], k) * fP - c["lamL"] * L) * dt
        S, P, L = max(S, 0.0), max(P, 0.0), max(L, 0.0)
        E += L * dt
        for name, v in (("S", S), ("P", P), ("L", L)):
            peaks[name] = max(peaks[name], v)
        t += dt

        if lg(O) <= next_epoch:
            print(f"{t/60:7.1f}m {lg(O):8.1f} {lg(S):8.1f} {lg(P):8.1f} {lg(L):8.1f} "
                  f"{forms['stars']}/{forms['planets']}/{forms['life']}")
            next_epoch -= 10
        if O < 1:
            break

    print("-" * 60)
    print(f"Heat death at {t/60:.1f} min" if O < 1 else f"Stopped at {t/60:.1f} min (O not yet < 1)")
    print("Peaks log10:  " + "  ".join(f"{n}={lg(v):.1f}" for n, v in peaks.items()))
    log_e = lg(E)
    reward = math.floor(max(0.0, log_e - 60) ** 1.5) if log_e > 60 else 0
    print(f"Echo log10 = {log_e:.2f}  ->  Constants (illustrative) = {reward}")


if __name__ == "__main__":
    ap = argparse.ArgumentParser()
    ap.add_argument("--hours", type=float, default=4)
    ap.add_argument("--dt", type=float, default=1.0)
    ap.add_argument("--check-every", type=float, default=0)
    ap.add_argument("--bonus", type=float, default=1.0)
    a = ap.parse_args()
    run(a.hours, a.dt, a.check_every, a.bonus)
