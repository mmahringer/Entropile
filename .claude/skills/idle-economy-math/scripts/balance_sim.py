#!/usr/bin/env python3
"""Entropile balance simulator (concept v0.2).

Models one universe: Order -> Stars -> Planets -> Life, with
  * Light       : the purchase currency (gate). Light/s = shape quality, not stock size.
  * Forms       : cost Light (geometric) + a small sacrifice of the paying stock.
  * Temperature : h = smoothed share of current flux that becomes Waste Heat.
  * Fever Lines : armed once Life exists; Fever frays Forms, Scorch = Extinction (+Scar).
  * Weaving     : threads accelerate source decay and add capture.
  * Meaning     : epoch-average share of current flux that reaches Life (0..1). Order decays
                  exponentially, so absolute energy is ~all released in the first Epoch;
                  a scale-free measure makes every Epoch count equally.
  * Constants   : prestige reward = C0 * Meaning^0.7; the player optimizes Constants/hour.

Policies: active (checks every 60 s, weaves), casual (every 15 min, weaves),
idle (every 2 h, never weaves). Between checks casual/idle players are away: time runs at
OFFLINE_SCALE and Temperature is clamped below Scorch, so absence never causes an Extinction.

Targets (universe 1, bonus 1.0): active 55-90 min, casual >= active > idle in Constants/h,
idle >= ~25 % of casual, active stays below Fever, nobody suffers an Extinction while away.

Usage:  python3 balance_sim.py [--policy all|active|casual|idle] [--bonus 1.0] [--verbose]
Illustrative pacing tool: compare outputs before/after a change.
"""
import argparse
import math

LN10 = math.log(10)
C = {
    "log10_order0": 120.0,
    "lamO": 0.032,                      # ~144 min unshaped universe
    "lam": {"S": 0.02, "P": 0.010, "L": 0.03},
    "unlock_epoch": {"S": 120, "P": 115, "L": 105},
    "k": 0.08,                         # capture per Form: eta = 1 - exp(-k*forms)
    "sens": {"S": 1, "P": 2, "L": 3},   # heat sensitivity exponent
    "cost0": {"S": 3.0, "P": 12.0, "L": 30.0},
    "cost_r": 1.16,
    "sacrifice": {"S": 0.004, "P": 0.004, "L": 0.004},  # fraction of paying stock per Form
    "light_w": {"S": 1.0, "P": 1.5, "L": 2.5},
    "light_per_form": 0.04,             # +4 % Light per Form owned
    "light_base": 0.5,                  # starlight: base Light/s so a cold universe can start
    "start_forms": {"S": 3},            # primordial seeds
    "unlock_forms": 4,                  # free Forms granted when a tier unlocks
    "penalty_from": "fever",            # heat starts to cut capture above this line
    "tau_h": 300.0,                     # Temperature smoothing (s)
    "lines": {"haze": 0.25, "fever": 0.50, "scorch": 0.70, "boil": 0.85},
    "fever_fray_s": 180.0,
    "threads_max": 3,
    "thread_half_life": 600.0,
    "thread_accel": 1.5,                # +60 % source decay per full-strength thread
    "thread_capture": 0.08,             # +eta per full-strength thread
    "offline_scale": 2.0,
    "autobuy_epoch": 106,               # "Self-Organization": auto-buys cheapest affordable Form
    "constants_c0": 100.0,
}
# (check interval s, weaves, active first session s)
POLICIES = {"active": (60, True, 0), "casual": (900, True, 600), "idle": (7200, False, 600)}


def simulate(policy, bonus=1.0, verbose=False):
    check_every, weaves, first_session = POLICIES[policy]
    O0 = 10 ** C["log10_order0"]
    O, st = O0, {"S": 0.0, "P": 0.0, "L": 0.0}
    forms = {"S": 0, "P": 0, "L": 0}
    forms.update(C["start_forms"])
    light, echo, h = 0.0, 0.0, 0.0
    threads = []                        # strengths 0..1, decaying
    t_sim = t_real = 0.0
    dt = 1.0
    last_check, fray_timer = -1e9, 0.0
    armed = {"fever": True, "scorch": True}
    extinctions, scars, max_h = [], 0, 0.0
    first_cross = {}
    buys_by_era = {}
    k = C["k"] * bonus

    def epoch():
        return math.log10(O) if O > 0 else -1

    def era(e):
        return ("Primordial" if e > 115 else "Stellar" if e > 105 else "Worlds" if e > 40
                else "LongDusk" if e > 10 else "LastLight")

    unlocked = lambda tier: epoch() <= C["unlock_epoch"][tier]
    granted = {"S"}

    while O >= 1:
        e = epoch()
        in_first = t_real < first_session
        checking = in_first and t_real - last_check >= 60 or t_real - last_check >= check_every
        online = in_first or checking or policy == "active"
        scale = 1.0 if online else C["offline_scale"]
        for tier in ("P", "L"):
            if tier not in granted and unlocked(tier):
                granted.add(tier)
                forms[tier] += C["unlock_forms"]
        # ---- player turn ----------------------------------------------------
        autobuy = e <= C["autobuy_epoch"] and int(t_real) % 30 == 0
        if checking:
            last_check = t_real
            if weaves:
                threads = [1.0] * C["threads_max"]
        if checking or autobuy:
            bought = True
            while bought:
                bought = False
                for tier in ("L", "P", "S"):
                    if not unlocked(tier):
                        continue
                    cost = C["cost0"][tier] * C["cost_r"] ** forms[tier]
                    if light >= cost:
                        light -= cost
                        frac = C["sacrifice"][tier]
                        if tier == "S":
                            O *= 1 - frac
                        elif tier == "P":
                            st["S"] *= 1 - frac
                        else:
                            st["P"] *= 1 - frac
                        forms[tier] += 1
                        buys_by_era[era(e)] = buys_by_era.get(era(e), 0) + 1
                        bought = True
        # ---- dynamics (sim time advances dt*scale) ----------------------------
        step = dt * scale
        tw = sum(threads)
        eta = {}
        for tier in ("S", "P", "L"):
            base = 1 - math.exp(-k * forms[tier]) + C["thread_capture"] * tw
            pen0 = C["lines"][C["penalty_from"]]
            over = max(0.0, h - pen0) / (1 - pen0)  # continuous capture penalty above this line
            eta[tier] = min(0.98, base) * (1 - over) ** C["sens"][tier]
        lamO = C["lamO"] * (1 + C["thread_accel"] * tw / C["threads_max"])
        fO = lamO * O
        fS = C["lam"]["S"] * st["S"]
        fP = C["lam"]["P"] * st["P"]
        fL = C["lam"]["L"] * st["L"]
        inflow = {"S": eta["S"] * fO,
                  "P": eta["P"] * fS if unlocked("P") else 0.0,
                  "L": eta["L"] * fP if unlocked("L") else 0.0}
        # the decay of the last unlocked tier is ash/fossils, not waste
        total = fO + (fS if unlocked("P") else 0) + (fP if unlocked("L") else 0)
        waste = (fO - inflow["S"]) + ((fS - inflow["P"]) if unlocked("P") else 0) \
            + ((fP - inflow["L"]) if unlocked("L") else 0)
        x = waste / total if total > 0 else 0.0
        O *= math.exp(-lamO * step)
        st["S"] = max(0.0, st["S"] + (inflow["S"] - fS) * step)
        st["P"] = max(0.0, st["P"] + (inflow["P"] - fP) * step)
        st["L"] = max(0.0, st["L"] + (inflow["L"] - fL) * step)
        boil = h >= C["lines"]["boil"]
        # Meaning is scale-free: share of current flux reaching Life, integrated per Epoch
        d_epoch = lamO * step / LN10
        echo += (inflow["L"] / total if total else 0.0) * d_epoch * (0.5 if boil else 1.0)
        h += (x - h) * min(1.0, step / C["tau_h"])
        if not online:
            h = min(h, C["lines"]["scorch"] - 0.01)   # absence never causes Extinction
        max_h = max(max_h, h)
        for name, v in C["lines"].items():
            if h >= v and name not in first_cross:
                first_cross[name] = round(e, 1)
        # Light income: shape quality, Forms and threads multiply it
        light_rate = sum(C["light_w"][tr] * (inflow[tr] / total if total else 0) for tr in inflow)
        light_rate = (light_rate + C["light_base"]) * (1 + C["light_per_form"] * sum(forms.values()))
        light += light_rate * step
        # ---- Fever Lines (armed once Life exists, off in Last Light) -----------
        if unlocked("L") and e > 10:
            if h >= C["lines"]["fever"]:
                fray_timer += step if online else 0.0   # no fraying while away
                if fray_timer >= C["fever_fray_s"]:
                    fray_timer = 0.0
                    for tier in ("L", "P", "S"):
                        if forms[tier] > 0:
                            forms[tier] -= 1
                            break
            if h >= C["lines"]["scorch"] and armed["scorch"]:
                armed["scorch"] = False
                st["L"] *= 0.4
                forms["L"] = int(forms["L"] * 0.75)
                threads = [0.0 for _ in threads]
                extinctions.append(round(e, 1))
                scars = min(3, scars + 1)
            if h < C["lines"]["scorch"] - 0.1:
                armed["scorch"] = True
        threads = [s * math.exp(-math.log(2) * step / C["thread_half_life"]) for s in threads]
        t_sim += step
        t_real += dt
        if verbose and int(t_real) % 600 == 0:
            print(f"  {t_real/60:5.0f}m epoch {e:6.1f} h={h:.2f} forms {forms} light {light:,.0f}")

    meaning = echo / C["log10_order0"]   # epoch-average life share, 0..1
    constants = C["constants_c0"] * meaning ** 0.7
    hours = t_real / 3600
    return {
        "policy": policy, "real_min": t_real / 60, "meaning": meaning,
        "constants": constants, "constants_per_h": constants / hours,
        "max_h": max_h, "first_cross_epoch": first_cross, "extinctions": extinctions,
        "scars": scars, "forms": dict(forms), "buys_by_era": buys_by_era,
    }


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--policy", default="all")
    ap.add_argument("--bonus", type=float, default=1.0)
    ap.add_argument("--verbose", action="store_true")
    a = ap.parse_args()
    pols = list(POLICIES) if a.policy == "all" else [a.policy]
    for p in pols:
        r = simulate(p, a.bonus, a.verbose)
        print(f"[{p:6}] heat death after {r['real_min']:5.1f} real min | "
              f"Meaning {r['meaning']*100:5.1f} % | Constants {r['constants']:5.1f} "
              f"({r['constants_per_h']:5.1f}/h) | max h {r['max_h']:.2f}")
        print(f"         lines first crossed at epoch {r['first_cross_epoch']} | "
              f"extinctions at {r['extinctions']} | scars {r['scars']}")
        print(f"         final forms {r['forms']} | buys per era {r['buys_by_era']}")


if __name__ == "__main__":
    main()
