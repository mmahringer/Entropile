#!/usr/bin/env python3
"""Entropile balance simulator — concept v0.3 (cascade rework).

Single universe model (flow model, all measures are shares of the current Order flux):
  * Tiers live on Epoch timescales (each Epoch's stars burn out within it), so the cascade is
    quasi-steady: share reaching Stars = eS, Planets = eS*eP, Life = eS*eP*eL.
    Every Epoch's flux must be shaped again — there are no long-lived stocks to coast on.
  * eta_i = cap_i * (1 - exp(-k_i * F_i / D(epoch))) + thread bonus, then heat penalty.
      D(epoch) = 1 + (120 - epoch) * slope      the universe grows colder/thinner: structure is harder
      cap_L    = cap - 0.04 * Scars             Scars always cost something
  * Forms age: F_i loses `aging` per Epoch (x2 in Fever) -> maintenance economy.
  * Light (per universe-second) = (base + weighted shares) * (1 + 6 % per Form).
    Light per Epoch = Light/s * seconds per Epoch -> faster universes leave less to shape with.
  * Temperature h = smoothed waste share * radiator cooling. Graded penalty above Fever
    (capture * (1 - 0.5 * over)); Forms age faster in Fever (online and offline alike).
    Scorch (Extinction, Scar) only while the player is present and active, after a 2-min fuse;
    while away h is held below Scorch. An idle screen (> 60 s without action) counts as away.
  * Weaving: Tension (cap 3, +1 per 90 real s). A Thread costs 1 Tension per link, frays
    (half-life 10 universe-min) and adds capture to the tiers it links. Threads starting at a
    Nebula also accelerate Order (+10 %), which costs Light per Epoch. Smart weaving targets the
    weakest tiers; naive weaving always draws Nebula -> Cluster.
  * Meaning = Epoch-average share of flux reaching Life; Constants = C0 * Meaning^0.7.

Policies: active, checkin (2 min every 15 min), idle (first 10 min, then 2 min every 2 h, never
weaves), sloppy (app open, acts every 5 min, never weaves), noweave, naive, stop20 (stops all
buying after 20 min).

Usage:
  python3 balance_sim.py                 # all policies + unlock timeline
  python3 balance_sim.py --checks        # pass/fail against the design targets
  python3 balance_sim.py --meta 8        # universes 1..8 with Constants, tuning and Invariants
"""
import argparse
import math

LN10 = math.log(10)

C = {
    "lamO": 0.07,                 # Order decay (1/universe-s): ~33 s per Epoch, ~66 min unshaped
    # vents and comet are timeline-only here (content beats; mechanics not modelled yet)
    "unlock": {"P": 116, "L": 104, "threads": 113, "supernovae": 92, "selforg": 86,
               "radiators": 80, "vents": 68, "comet": 55, "reddwarfs": 40, "blackholes": 25,
               "lastlight": 10},
    "k": {"S": 0.18, "P": 0.144, "L": 0.126},
    "cap": 0.97,
    "scar_cap": 0.04,
    "slope": 1 / 120,              # difficulty: D = 1 + (120 - epoch) * slope
    "aging": 0.015,               # Forms lost per Epoch (fraction)
    "fever_aging_mult": 2.0,
    "cost0": {"S": 4.0, "P": 14.0, "L": 40.0, "R": 80.0, "RD": 60.0},
    "cost_r": 1.11,
    "light_base": 0.5,
    "light_w": {"S": 1.0, "P": 1.5, "L": 2.5},
    "light_per_form": 0.06,
    "start_forms": {"S": 3.0},
    "unlock_forms": 3.0,
    "lines": {"haze": 0.25, "fever": 0.50, "scorch": 0.70},
    "heat_penalty": 0.5,
    "tau_h": 120.0,
    "radiator_k": 0.15,
    "scorch_fuse": 120.0,
    "tension_cap": 3,
    "tension_regen_s": 90.0,
    "thread_bonus": 0.04,
    "thread_half_life": 600.0,
    "thread_accel": 0.10,
    "offline_scale": 2.0,
    "autobuy_interval": 30.0,
    "constants_c0": 100.0,
    "idle_after": 60.0,           # seconds without action -> counts as away
}

# name: (present schedule, act interval s, weave mode, extra)
POLICIES = {
    "active":  ("always", 30, "smart", {}),
    "checkin": ("checkin", 30, "smart", {}),
    "idle":    ("idle", 30, None, {}),
    "sloppy":  ("always", 300, None, {}),
    "noweave": ("always", 30, None, {}),
    "naive":   ("always", 30, "naive", {}),
    "stop20":  ("always", 30, "smart", {"stop_buying_min": 20}),
}


def present(schedule, t):
    m = t / 60
    if schedule == "always":
        return True
    if schedule == "checkin":
        return m < 10 or (m % 15) < 2
    if schedule == "idle":
        return m < 10 or (m % 120) < 2
    raise ValueError(schedule)


def simulate(policy="active", setup=None, params=None):
    p = dict(C)
    if params:
        p.update(params)
    setup = setup or {}
    schedule, act_every, weave, extra = POLICIES[policy]
    lamO_base = p["lamO"] * setup.get("lam_mult", 1.0)
    kmult = setup.get("k_mult", 1.0)
    scars = setup.get("scars", 0)
    line_shift = setup.get("line_shift", 0.0)
    offline = setup.get("offline_scale", p["offline_scale"])
    tension_cap = p["tension_cap"] + setup.get("extra_tension", 0)
    lines = {n: v + line_shift for n, v in p["lines"].items()}

    F = {"S": 0.0, "P": 0.0, "L": 0.0, "R": 0.0, "RD": 0.0}
    for t_, v in p["start_forms"].items():
        F[t_] += v
    for t_, v in setup.get("start_forms", {}).items():
        F[t_] += v
    logO, light, h = 120.0, 0.0, 0.0
    tension = float(tension_cap)
    threads = []                       # dicts: tiers covered, strength, accel
    meaning_acc = 0.0
    t = 0.0                            # real seconds
    last_act = -1e9
    last_auto = -1e9
    hot_timer = 0.0
    granted, unlock_times = set(), {}
    extinctions, max_h, scar_new = [], 0.0, 0
    stop_min = extra.get("stop_buying_min")

    def unlocked(name, e):
        return e <= p["unlock"][name]

    def etas(e, Fx, thr):
        D = 1 + (120 - e) * p["slope"]
        out = {}
        for tier in ("S", "P", "L"):
            f = Fx[tier] / D
            if tier == "S" and e <= p["unlock"]["reddwarfs"]:
                f += Fx["RD"]                     # Red Dwarfs ignore difficulty
            cap = p["cap"] - (p["scar_cap"] * scars if tier == "L" else 0.0)
            base = cap * (1 - math.exp(-p["k"][tier] * kmult * f))
            base += sum(th["strength"] * p["thread_bonus"] for th in thr if tier in th["tiers"])
            out[tier] = min(cap, base)
        return out

    def shares(eta, e):
        sS = eta["S"]
        sP = sS * eta["P"] if unlocked("P", e) else 0.0
        sL = sP * eta["L"] if unlocked("L", e) else 0.0
        return sS, sP, sL

    def depth_share(Fx, e):
        s = shares(etas(e, Fx, threads), e)
        return s[2] if unlocked("L", e) else (s[1] if unlocked("P", e) else s[0])

    def product_gain(tier, e):
        F2 = dict(F)
        F2[tier] += 1
        return depth_share(F2, e) - depth_share(F, e)

    def cost(tier):
        return p["cost0"][tier] * p["cost_r"] ** F[tier]

    while logO > 0:
        e = logO
        for name in p["unlock"]:
            if name not in unlock_times and unlocked(name, e):
                unlock_times[name] = round(t / 60, 1)
        for tier in ("P", "L"):
            if tier not in granted and unlocked(tier, e):
                granted.add(tier)
                F[tier] += p["unlock_forms"]

        is_present = present(schedule, t)
        acting = is_present and t - last_act >= act_every
        if acting:
            last_act = t
        active_now = is_present and (t - last_act) < p["idle_after"]
        scale = 1.0 if active_now else offline
        buying_allowed = not (stop_min and t / 60 >= stop_min)

        # ---- player actions --------------------------------------------------
        if acting and buying_allowed:
            for _ in range(50):
                opts = [tr for tr in ("S", "P", "L") if tr == "S" or unlocked(tr, e)]
                if unlocked("reddwarfs", e):
                    opts.append("RD")
                best, best_val = None, 0.0
                for tr in opts:
                    if light >= cost(tr):
                        g = product_gain(tr, e) / cost(tr)
                        if g > best_val:
                            best, best_val = tr, g
                if unlocked("radiators", e) and h > lines["haze"] and light >= cost("R"):
                    best = "R"
                if best is None:
                    break
                light -= cost(best)
                F[best] += 1
        if acting and weave and unlocked("threads", e):
            if weave == "naive" and tension >= 1:
                tension -= 1
                threads.append({"tiers": ("S",), "strength": 1.0, "accel": True})
            elif weave == "smart" and tension >= 2:
                et = etas(e, F, threads)
                pairs = [("S", "P")]
                if unlocked("L", e):
                    pairs.append(("P", "L"))
                pair = min(pairs, key=lambda pr: et[pr[0]] * et[pr[1]])
                tension -= 2
                threads.append({"tiers": pair, "strength": 1.0, "accel": pair[0] == "S"})
        # Self-Organization: cheapest affordable Form, also while away
        if unlocked("selforg", e) and buying_allowed and t - last_auto >= p["autobuy_interval"]:
            last_auto = t
            opts = [tr for tr in ("S", "P", "L") if tr == "S" or unlocked(tr, e)]
            tr = min(opts, key=cost)
            if light >= cost(tr):
                light -= cost(tr)
                F[tr] += 1

        # ---- dynamics -----------------------------------------------------------
        step = scale                                  # dt = 1 real second
        eta = etas(e, F, threads)
        over = max(0.0, (h - lines["fever"]) / (1 - lines["fever"]))
        for tr in eta:
            eta[tr] *= 1 - p["heat_penalty"] * over
        sS, sP, sL = shares(eta, e)
        total = 1 + (sS if unlocked("P", e) else 0) + (sP if unlocked("L", e) else 0)
        waste = (1 - sS) + ((sS - sP) if unlocked("P", e) else 0) + ((sP - sL) if unlocked("L", e) else 0)
        x = waste / total
        x *= math.exp(-p["radiator_k"] * F["R"])
        h += (x - h) * min(1.0, step / p["tau_h"])
        if not active_now:
            h = min(h, lines["scorch"] - 0.01)
        max_h = max(max_h, h)

        accel = sum(th["strength"] * p["thread_accel"] for th in threads if th["accel"])
        lam = lamO_base * (1 + accel)
        d_epoch = lam * step / LN10
        logO -= d_epoch
        meaning_acc += sL * d_epoch
        light += (p["light_base"] + p["light_w"]["S"] * sS + p["light_w"]["P"] * sP
                  + p["light_w"]["L"] * sL) * (1 + p["light_per_form"] * (F["S"] + F["P"] + F["L"])) * step
        aging = p["aging"] * (p["fever_aging_mult"] if h >= lines["fever"] else 1.0)
        for tr in ("S", "P", "L", "R", "RD"):
            F[tr] *= math.exp(-aging * d_epoch)
        fray = math.exp(-math.log(2) * step / p["thread_half_life"])
        for th in threads:
            th["strength"] *= fray
        threads = [th for th in threads if th["strength"] > 0.15]
        tension = min(tension_cap, tension + 1 / p["tension_regen_s"])

        # Scorch: only while present and active, after a fuse, not in the Last Light
        if active_now and h >= lines["scorch"] and unlocked("L", e) and e > p["unlock"]["lastlight"]:
            hot_timer += 1
            if hot_timer >= p["scorch_fuse"]:
                hot_timer = -600                     # re-arm only after a while
                F["L"] *= 0.6
                threads = [th for th in threads if "L" not in th["tiers"]]
                extinctions.append(round(e, 1))
                scar_new += 1
        elif hot_timer > 0:
            hot_timer = 0
        elif hot_timer < 0:
            hot_timer += 1
        t += 1

    meaning = meaning_acc / 120
    constants = p["constants_c0"] * meaning ** 0.7
    return {"policy": policy, "real_min": t / 60, "meaning": meaning, "constants": constants,
            "constants_per_h": constants / (t / 3600), "max_h": max_h, "extinctions": extinctions,
            "new_scars": scar_new, "unlock_times": unlock_times,
            "forms": {k: round(v, 1) for k, v in F.items()}}


def fmt(r):
    return (f"[{r['policy']:8}] {r['real_min']:5.1f} min | Meaning {r['meaning']*100:5.1f} % | "
            f"Constants {r['constants']:5.1f} ({r['constants_per_h']:6.1f}/h) | max h {r['max_h']:.2f}"
            f" | extinctions {r['extinctions']}")


# ---------------------------------------------------------------------------------------------
def checks():
    res = {pol: simulate(pol) for pol in POLICIES}
    m = {k: v["meaning"] for k, v in res.items()}
    ch = {k: v["constants_per_h"] for k, v in res.items()}
    out = []

    def check(name, ok, detail):
        out.append((name, ok, detail))

    a = res["active"]
    check("U1 active length 55-90 min", 55 <= a["real_min"] <= 90, f"{a['real_min']:.1f} min")
    spread = max(m.values()) - min(m.values())
    check("Meaning spans >= 30 points across profiles", spread >= 0.30,
          " / ".join(f"{k} {v*100:.0f}%" for k, v in m.items()))
    check("Stopping purchases at 20 min costs >= 25 % Meaning", m["stop20"] <= 0.75 * m["active"],
          f"{m['stop20']/m['active']*100:.0f} % of active")
    check("Check-in >= active > idle (Constants/h)", ch["checkin"] >= ch["active"] > ch["idle"],
          f"{ch['checkin']:.0f} / {ch['active']:.0f} / {ch['idle']:.0f}")
    gain = ch["active"] / ch["noweave"] - 1
    check("Weaving adds 15-50 % Constants/h", 0.15 <= gain <= 0.50, f"+{gain*100:.0f} %")
    check("Smart weaving beats naive weaving (Meaning)", m["active"] > m["naive"],
          f"{m['active']*100:.1f} vs {m['naive']*100:.1f} %")
    sl = m["sloppy"] / m["active"]
    check("Sloppy play loses 10-35 % Meaning (graded, no collapse)", 0.65 <= sl <= 0.90,
          f"{sl*100:.0f} % of active")
    vals = [simulate("idle", {"k_mult": kb})["meaning"] for kb in (0.8, 0.9, 1.0, 1.1, 1.2)]
    jumps = [abs(vals[i + 1] - vals[i]) / max(vals[i], 1e-9) for i in range(len(vals) - 1)]
    check("No cliff: idle Meaning changes < 25 % per 10 % capture step", max(jumps) < 0.25,
          " -> ".join(f"{v*100:.0f}" for v in vals))
    dt3 = simulate("idle", {"offline_scale": 3.0})
    check("Deep Time x3: active still beats fully idle (Constants/h)", ch["active"] > dt3["constants_per_h"],
          f"{ch['active']:.0f} vs {dt3['constants_per_h']:.0f}")
    sc = simulate("active", {"scars": 3})
    loss = 1 - sc["meaning"] / m["active"]
    check("3 Scars cost an engaged player >= 5 % Meaning", loss >= 0.05, f"-{loss*100:.0f} %")
    fast = simulate("active", {"lam_mult": 1.5})
    check("High Lambda trades quality for speed", fast["meaning"] < m["active"] and
          fast["constants_per_h"] > ch["active"] * 0.9,
          f"Meaning {fast['meaning']*100:.0f} vs {m['active']*100:.0f} %, "
          f"{fast['constants_per_h']:.0f} vs {ch['active']:.0f} /h")
    ut = sorted(a["unlock_times"].values())
    ut = [0.0] + [u for u in ut if u <= 60]
    gap = max(ut[i + 1] - ut[i] for i in range(len(ut) - 1))
    check("No unlock gap > 15 min in the first hour", gap <= 15, f"max gap {gap:.1f} min; {a['unlock_times']}")
    check("No Extinction for away-heavy profiles", not res["idle"]["extinctions"] and not res["checkin"]["extinctions"],
          f"idle {res['idle']['extinctions']}, checkin {res['checkin']['extinctions']}")
    return out, res


# ---------------------------------------------------------------------------------------------
INVARIANTS = [  # (name, cost, effect)
    ("Stellar Nurseries", 40, {"start_forms": {"S": 4, "P": 2}}),
    ("Wider Weave", 60, {"extra_tension": 1}),
    ("Thermal Inertia", 80, {"line_shift": 0.05}),
    ("Deep Time", 120, {"offline_scale": 2.5}),
]


def simulate_meta(n=8, policy="checkin"):
    """Universes 1..n. Uninscribed Constants are the tuning budget (split between alpha -> capture
    and Lambda -> speed, both with diminishing returns); an Invariant is inscribed when the budget
    covers it and the last universe earned at least half its cost."""
    budget, inscribed, scars = 0.0, [], 0
    rows, hours = [], 0.0
    for u in range(1, n + 1):
        setup = {"scars": scars, "start_forms": {}}
        for name, _, eff in INVARIANTS:
            if name in inscribed:
                for key, val in eff.items():
                    if key == "start_forms":
                        for tr, v in val.items():
                            setup["start_forms"][tr] = setup["start_forms"].get(tr, 0) + v
                    else:
                        setup[key] = val
        tune = math.sqrt(budget / 50)
        setup["k_mult"] = 1 + 0.15 * tune
        setup["lam_mult"] = 1 + 0.12 * tune
        r = simulate(policy, setup)
        hours += r["real_min"] / 60
        scars = max(0, min(3, scars + r["new_scars"] - (1 if not r["extinctions"] else 0)))
        budget += r["constants"]
        for name, c, _ in INVARIANTS:
            if name not in inscribed and r["constants"] >= c * 0.5 and budget >= c:
                inscribed.append(name)
                budget -= c
                break
        rows.append((u, r["real_min"], r["meaning"], r["constants"], r["constants_per_h"], budget,
                     list(inscribed), hours))
    return rows


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--policy", default="all")
    ap.add_argument("--checks", action="store_true")
    ap.add_argument("--meta", type=int, default=0)
    a = ap.parse_args()
    if a.checks:
        out, _ = checks()
        for name, ok, detail in out:
            print(f"{'PASS' if ok else 'FAIL'}  {name:58} {detail}")
        print(f"\n{sum(ok for _, ok, _ in out)}/{len(out)} checks passed")
        return
    if a.meta:
        print(" U   min  Meaning  Const   C/h  budget  hours  inscribed")
        for u, mins, mean, c, ch, b, ins, hrs in simulate_meta(a.meta):
            print(f"{u:2} {mins:5.1f} {mean*100:7.1f}% {c:6.1f} {ch:5.0f} {b:7.0f} {hrs:6.1f}  {', '.join(ins)}")
        return
    pols = list(POLICIES) if a.policy == "all" else [a.policy]
    for pol in pols:
        print(fmt(simulate(pol)))
    print("unlock timeline (active, real min):", simulate("active")["unlock_times"])


if __name__ == "__main__":
    main()
