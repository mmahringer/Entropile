#!/usr/bin/env python3
"""Entropile balance simulator — concept v0.5.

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
  python3 balance_sim.py --journey       # 16 weeks x 3 player profiles: Clarity pacing (~1-2 min)

v0.4 additions: Minds (4th tier, universe 2+; Meaning may exceed 100 % - memory adds meaning),
Knots (capture above the cap, plus heat; profiles knotter/reckless), expansion dilution (capture
cap x Lambda^-0.25), Directed Self-Organization and Self-Weaving (automation Invariants), Self-
Organization from the Big Bang once discovered, witnessed universes, and the journey mode.
v0.5: universes grow with each inscribed Invariant (10^(120*(1+0.25n))), witnessed universes earn
x1.75 Constants, tier-skipping Threads leak heat (profile shortcut), Daily Anomaly (Lambda x1.5,
Constants x1.4).
"""
import argparse
import math

LN10 = math.log(10)

C = {
    "lamO": 0.07,                 # Order decay (1/universe-s): ~33 s per Epoch, ~66 min unshaped
    # vents and comet are timeline-only here (content beats; mechanics not modelled yet)
    "unlock": {"P": 116, "L": 104, "M": 80, "threads": 113, "supernovae": 92, "selforg": 86,
               "radiators": 80, "vents": 68, "comet": 55, "reddwarfs": 40, "blackholes": 25,
               "lastlight": 10},
    "k": {"S": 0.18, "P": 0.144, "L": 0.126, "M": 0.10},
    "cap": 0.97,
    "scar_cap": 0.04,
    "dilution": 0.25,             # capture cap x Lambda^-0.25: fast universes form less structure
    "slope": 1 / 120,              # difficulty: D = 1 + (120 - epoch) * slope
    "aging": 0.015,               # Forms lost per Epoch (fraction)
    "fever_aging_mult": 2.0,
    "cost0": {"S": 4.0, "P": 14.0, "L": 40.0, "M": 90.0, "R": 80.0, "RD": 60.0},
    "cost_r": 1.11,
    "light_base": 0.5,
    "light_w": {"S": 1.0, "P": 1.5, "L": 2.5, "M": 3.5},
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
    # Knots (universe 3+): crossing Threads -> capture burst on all tiers, plus heat
    "knot_tension": 3, "knot_bonus": 0.06, "knot_heat": 0.45, "knot_half_life": 480.0,
    "knot_safe_h": 0.40, "knot_cut_h": 0.55,
    "skip_leak": 0.12,            # heat added per tier-skipping Thread (full strength)
    "anomaly_reward": 1.4,        # Daily Anomaly: Lambda x1.5, Constants x1.4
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
    "knotter": ("always", 30, "smart", {"knots": "managed"}),   # needs setup knots=True
    "reckless": ("always", 30, "smart", {"knots": "reckless"}),
    "shortcut": ("always", 30, "shortcut", {}),                # tier-skipping Threads
    "journey": ("always", 30, "smart", {"knots": "managed"}),  # presence comes from presence_fn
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


def simulate(policy="active", setup=None, params=None, presence_fn=None, t0=0.0, dt_away=1.0):
    """One universe. `setup` carries meta state (tuning, Invariants, Scars, feature flags):
    lam_mult, k_mult, scars, line_shift, offline_scale, extra_tension, start_forms,
    minds (bool), knots (bool), directed_auto (bool), self_weave (bool).
    `presence_fn(abs_t)` overrides the policy's presence schedule (journey mode); while away the
    step is `dt_away` real seconds (coarser, for speed)."""
    p = dict(C)
    if params:
        p.update(params)
    setup = setup or {}
    schedule, act_every, weave, extra = POLICIES[policy]
    lam_mult = setup.get("lam_mult", 1.0)
    lamO_base = p["lamO"] * lam_mult
    kmult = setup.get("k_mult", 1.0)
    scars = setup.get("scars", 0)
    line_shift = setup.get("line_shift", 0.0)
    offline = setup.get("offline_scale", p["offline_scale"])
    tension_cap = p["tension_cap"] + setup.get("extra_tension", 0)
    lines = {n: v + line_shift for n, v in p["lines"].items()}
    has_minds = setup.get("minds", False)
    has_knots = setup.get("knots", False)
    directed_auto = setup.get("directed_auto", False)
    self_weave = setup.get("self_weave", False)
    knot_mode = extra.get("knots")              # None / "managed" / "reckless"

    F = {"S": 0.0, "P": 0.0, "L": 0.0, "M": 0.0, "R": 0.0, "RD": 0.0}
    for t_, v in p["start_forms"].items():
        F[t_] += v
    for t_, v in setup.get("start_forms", {}).items():
        F[t_] += v
    order0 = setup.get("order0", 120.0)          # universe size: 10^order0 Order
    logO, light, h = order0, 0.0, 0.0
    tension = float(tension_cap)
    threads = []                       # dicts: tiers covered, strength, accel
    knots = []                         # strengths
    meaning_acc = 0.0
    t = 0.0                            # real seconds since this Big Bang
    last_act = -1e9
    last_auto = -1e9
    hot_timer = 0.0
    granted, unlock_times = set(), {}
    extinctions, max_h, scar_new = [], 0.0, 0
    stop_min = extra.get("stop_buying_min")
    witnessed = False
    tiers = ("S", "P", "L", "M") if has_minds else ("S", "P", "L")

    auto_from_start = setup.get("auto_from_start", False)

    def unlocked(name, e):
        if name == "selforg" and auto_from_start:
            return True                               # discovered once, runs from every Big Bang
        if name == "M":
            return has_minds and e <= p["unlock"]["M"]
        return e <= p["unlock"][name]

    def etas(e, Fx, thr, kn):
        D = 1 + (120 - e) * p["slope"]
        out = {}
        knot_b = sum(kn) * p["knot_bonus"]
        for tier in tiers:
            f = Fx[tier] / D
            if tier == "S" and e <= p["unlock"]["reddwarfs"]:
                f += Fx["RD"]                     # Red Dwarfs ignore difficulty
            cap = min(0.99, p["cap"] * lam_mult ** -p["dilution"])   # faster expansion dilutes
            cap -= p["scar_cap"] * scars if tier in ("L", "M") else 0.0
            base = cap * (1 - math.exp(-p["k"][tier] * kmult * f))
            base += sum(th["strength"] * p["thread_bonus"] for th in thr if tier in th["tiers"])
            out[tier] = min(0.995, min(cap, base) + knot_b)          # Knots break the ceiling
        return out

    def shares(eta, e):
        sS = eta["S"]
        sP = sS * eta["P"] if unlocked("P", e) else 0.0
        sL = sP * eta["L"] if unlocked("L", e) else 0.0
        sM = sL * eta["M"] if unlocked("M", e) else 0.0
        return sS, sP, sL, sM

    def value(Fx, e):
        # what the player optimizes: Echo rate once Life exists, else the deepest share
        s = shares(etas(e, Fx, threads, knots), e)
        if unlocked("L", e):
            return s[2] + s[3]
        return s[1] if unlocked("P", e) else s[0]

    def product_gain(tier, e):
        F2 = dict(F)
        F2[tier] += 1
        return value(F2, e) - value(F, e)

    def cost(tier):
        return p["cost0"][tier] * p["cost_r"] ** F[tier]

    def buy_options(e):
        opts = [tr for tr in tiers if tr == "S" or unlocked(tr, e)]
        if unlocked("reddwarfs", e):
            opts.append("RD")
        return opts

    def smart_thread(e):
        et = etas(e, F, threads, knots)
        pairs = [("S", "P")]
        if unlocked("L", e):
            pairs.append(("P", "L"))
        if unlocked("M", e):
            pairs.append(("L", "M"))
        pair = min(pairs, key=lambda pr: et[pr[0]] * et[pr[1]])
        return {"tiers": pair, "strength": 1.0, "accel": pair[0] == "S"}

    while logO > 0:
        e = 120.0 * logO / order0                    # normalized Epoch: unlocks/difficulty scale with size
        for name in p["unlock"]:
            if name not in unlock_times and (name != "M" or has_minds) and unlocked(name, e):
                unlock_times[name] = round(t / 60, 1)
        for tier in ("P", "L", "M"):
            if tier not in granted and unlocked(tier, e):
                granted.add(tier)
                F[tier] += p["unlock_forms"]

        is_present = presence_fn(t0 + t) if presence_fn else present(schedule, t)
        witnessed = witnessed or is_present
        acting = is_present and t - last_act >= act_every
        if acting:
            last_act = t
        active_now = is_present and (t - last_act) < p["idle_after"]
        dt = 1.0 if (active_now or is_present or not presence_fn) else dt_away
        scale = 1.0 if active_now else offline
        buying_allowed = not (stop_min and t / 60 >= stop_min)

        # ---- player actions --------------------------------------------------
        if acting and buying_allowed:
            for _ in range(50):
                best, best_val = None, 0.0
                for tr in buy_options(e):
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
            elif weave == "shortcut" and tension >= 2:
                tension -= 2                              # Nebula -> Biosphere, skipping tiers
                tiers_ = ("S", "L") if unlocked("L", e) else ("S", "P")
                threads.append({"tiers": tiers_, "strength": 1.0, "accel": True,
                                "leak": p["skip_leak"] if unlocked("L", e) else 0.0})
            elif weave == "smart":
                want_knot = (has_knots and knot_mode and unlocked("L", e)
                             and (knot_mode == "reckless" or h < p["knot_safe_h"]))
                if want_knot and tension >= p["knot_tension"]:
                    tension -= p["knot_tension"]
                    knots.append(1.0)
                elif tension >= 2 and knot_mode != "reckless" and not (want_knot and not knots):
                    tension -= 2
                    threads.append(smart_thread(e))
            if knot_mode == "managed" and h > p["knot_cut_h"] and knots:
                knots.pop(0)                          # cut the oldest Knot when it runs hot
        # Self-Organization (also while away): cheapest Form, or the bottleneck when directed
        auto_every = p["autobuy_interval"] / (1.0 if active_now else offline ** 0.5)  # keeps pace
        if unlocked("selforg", e) and buying_allowed and t - last_auto >= auto_every:
            last_auto = t
            opts = [tr for tr in tiers if tr == "S" or unlocked(tr, e)]
            for _ in range(3 if directed_auto else 1):       # directed: up to 3 per tick
                if directed_auto:
                    tr = max(opts, key=lambda x: product_gain(x, e) / cost(x))
                else:
                    tr = min(opts, key=cost)
                if light < cost(tr):
                    break
                light -= cost(tr)
                F[tr] += 1
            if self_weave and unlocked("threads", e) and tension >= 2 and not active_now:
                tension -= 2
                threads.append(smart_thread(e))

        # ---- dynamics -----------------------------------------------------------
        step = scale * dt
        eta = etas(e, F, threads, knots)
        over = max(0.0, (h - lines["fever"]) / (1 - lines["fever"]))
        for tr in eta:
            eta[tr] *= 1 - p["heat_penalty"] * over
        sS, sP, sL, sM = shares(eta, e)
        total = 1 + (sS if unlocked("P", e) else 0) + (sP if unlocked("L", e) else 0) \
            + (sL if unlocked("M", e) else 0)
        waste = (1 - sS) + ((sS - sP) if unlocked("P", e) else 0) + ((sP - sL) if unlocked("L", e) else 0) \
            + ((sL - sM) if unlocked("M", e) else 0)
        x = waste / total + p["knot_heat"] * sum(knots) \
            + sum(th.get("leak", 0.0) * th["strength"] for th in threads)
        x *= math.exp(-p["radiator_k"] * F["R"])
        h += (x - h) * min(1.0, step / p["tau_h"])
        if not active_now:
            h = min(h, lines["scorch"] - 0.01)
        h = min(h, 1.0)
        max_h = max(max_h, h)

        accel = sum(th["strength"] * p["thread_accel"] for th in threads if th["accel"])
        lam = lamO_base * (1 + accel)
        d_epoch = lam * step / LN10
        logO -= d_epoch
        meaning_acc += (sL + sM) * d_epoch           # Minds: memory adds meaning beyond life
        light += (p["light_base"] + p["light_w"]["S"] * sS + p["light_w"]["P"] * sP
                  + p["light_w"]["L"] * sL + p["light_w"]["M"] * sM) \
            * (1 + p["light_per_form"] * (F["S"] + F["P"] + F["L"] + F["M"])) * step
        aging = p["aging"] * (p["fever_aging_mult"] if h >= lines["fever"] else 1.0)
        for tr in F:
            F[tr] *= math.exp(-aging * d_epoch)
        fray = math.exp(-math.log(2) * step / p["thread_half_life"])
        for th in threads:
            th["strength"] *= fray
        threads = [th for th in threads if th["strength"] > 0.15]
        kfray = math.exp(-math.log(2) * step / p["knot_half_life"])
        knots = [k_ * kfray for k_ in knots if k_ * kfray > 0.15]
        tension = min(tension_cap, tension + dt / p["tension_regen_s"])

        # Scorch: only while present and active, after a fuse, not in the Last Light
        if active_now and h >= lines["scorch"] and unlocked("L", e) and e > p["unlock"]["lastlight"]:
            hot_timer += dt
            if hot_timer >= p["scorch_fuse"]:
                hot_timer = -600                     # re-arm only after a while
                F["L"] *= 0.6
                F["M"] *= 0.6
                threads = [th for th in threads if "L" not in th["tiers"]]
                knots = []
                extinctions.append(round(e, 1))
                scar_new += 1
        elif hot_timer > 0:
            hot_timer = 0
        elif hot_timer < 0:
            hot_timer += dt
        t += dt

    meaning = meaning_acc / order0
    size = order0 / 120.0
    constants = p["constants_c0"] * meaning ** 0.7 * size      # bigger universes give more
    return {"policy": policy, "real_min": t / 60, "meaning": meaning, "constants": constants,
            "constants_per_h": constants / (t / 3600), "max_h": max_h, "extinctions": extinctions,
            "new_scars": scar_new, "unlock_times": unlock_times, "witnessed": witnessed, "size": size,
            "forms": {k: round(v, 1) for k, v in F.items()}}


def fmt(r):
    return (f"[{r['policy']:8}] {r['real_min']:5.1f} min | Meaning {r['meaning']*100:5.1f} % | "
            f"Constants {r['constants']:5.1f} ({r['constants_per_h']:6.1f}/h) | max h {r['max_h']:.2f}"
            f" | extinctions {r['extinctions']}")


# ---------------------------------------------------------------------------------------------
def p_anom():
    return C["anomaly_reward"]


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
    adv = {"minds": True, "knots": True}
    am = simulate("active", {"minds": True})
    kn, rk = simulate("knotter", adv), simulate("reckless", adv)
    check("Minds (universe 2+) raise the Meaning ceiling", am["meaning"] > m["active"] * 1.3,
          f"{am['meaning']*100:.0f} vs {m['active']*100:.0f} %")
    check("Managed Knots beat no Knots by >= 3 %", kn["meaning"] >= am["meaning"] * 1.03,
          f"{kn['meaning']*100:.0f} vs {am['meaning']*100:.0f} %, max h {kn['max_h']:.2f}")
    check("Reckless Knots lose to managed Knots and cause an Extinction",
          rk["meaning"] < kn["meaning"] and len(rk["extinctions"]) >= 1,
          f"{rk['meaning']*100:.0f} % , extinctions {rk['extinctions']}")
    da = simulate("idle", {"directed_auto": True, "self_weave": True})
    check("Automation Invariants make away play >= 25 % richer", da["meaning"] >= m["idle"] * 1.25,
          f"{da['meaning']*100:.0f} vs {m['idle']*100:.0f} %")
    sc_ = simulate("shortcut")
    check("Tier-skipping Threads are tempting but heat into Haze+", sc_["max_h"] >= 0.25 and
          sc_["real_min"] < a["real_min"], f"max h {sc_['max_h']:.2f}, {sc_['real_min']:.0f} vs "
          f"{a['real_min']:.0f} min, Meaning {sc_['meaning']*100:.0f} %")
    an = simulate("active", {"lam_mult": 1.5})
    an_rate = an["constants"] * p_anom() / (an["real_min"] / 60)
    check("Daily Anomaly (Lambda x1.5) is worth playing (Constants/h)", an_rate >= ch["active"],
          f"{an_rate:.0f} vs {ch['active']:.0f} /h")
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


# ---------------------------------------------------------------------------------------------
# Journey: weeks of real play with daily check-ins, Invariants, tuning and the Cosmos/Clarity track
JOURNEY_INVARIANTS = [  # (name, cost in Constants, setup effect) — bought in this order
    ("Stellar Nurseries", 60, {"start_forms": {"S": 4, "P": 2}}),
    ("Emergence", 150, {"minds": True}),
    ("Directed Self-Organization", 1500, {"directed_auto": True}),
    ("Wider Weave", 3000, {"extra_tension": 1}),
    ("Knotwork", 6000, {"knots": True}),
    ("Self-Weaving Patterns", 10000, {"self_weave": True}),
    ("Thermal Inertia", 15000, {"line_shift": 0.05}),
    ("Deep Time", 25000, {"offline_scale": 2.5}),
    ("Multiverse", 70000, {"constants_mult": 1.5, "cap_lift": 1}),   # stage 5: lifts 40 % cap
    ("Deep Time II", 110000, {"offline_scale": 3.0}),
    ("Archives", 170000, {"cap_lift": 2}),                            # stage 6: lifts 80 % cap
]
SCHEDULES = {   # daily check-ins: (hour, minutes)
    "casual": [(8, 6), (20, 6)],
    "steady": [(8, 8), (12, 8), (17, 8), (21, 8)],
    "engaged": [(h, 10) for h in range(8, 23, 2)],
}
CLARITY_CAPS = {0: 48.0, 1: 96.0, 2: 120.0}   # Cosmic Epochs: 40 % / 80 % / 100 %
UNWITNESSED_WEIGHT = 0.25  # a universe nobody looked in on moves the Cosmos only faintly
WITNESS_BONUS = 1.75       # witnessed universes earn +75 % Constants (v0.5)
SIZE_PER_INVARIANT = 0.25  # each inscribed Invariant makes the next universe larger: 10^(120*(1+0.25n))
COSMOS_C = 0.0455           # Cosmic Epochs per witnessed size-1 universe at Meaning 100 % (steady -> day ~77)


def make_presence(profile):
    windows = [(h * 3600, h * 3600 + m * 60) for h, m in SCHEDULES[profile]]

    def presence(abs_t):
        tod = abs_t % 86400
        return any(a <= tod < b for a, b in windows)
    return presence


def simulate_journey(profile="steady", tuning="quality", days=100, dt_away=5.0):
    """Returns per-universe records [(end_day, meaning, cap_level, inscribed_count)] and a log."""
    presence = make_presence(profile)
    budget, inscribed, scars, T = 0.0, [], 0, 0.0
    records, log = [], []
    while T < days * 86400:
        setup = {"scars": scars, "start_forms": {}, "auto_from_start": bool(records)}
        cap_level, cmult = 0, 1.0
        for name, _, eff in JOURNEY_INVARIANTS:
            if name in inscribed:
                for key, val in eff.items():
                    if key == "start_forms":
                        for tr, v in val.items():
                            setup["start_forms"][tr] = setup["start_forms"].get(tr, 0) + v
                    elif key == "cap_lift":
                        cap_level = max(cap_level, val)
                    elif key == "constants_mult":
                        cmult = val
                    else:
                        setup[key] = val
        # Tuning budget. Decision (v0.4): Lambda is not part of progression tuning - speed lost on
        # Constants AND Clarity in every journey tested; "speed"/"balanced" remain for analysis.
        tune = min(3.0, math.sqrt(max(budget, 0) / 200))
        q = {"quality": 1.0, "speed": 0.0, "balanced": 0.5}[tuning]
        setup["k_mult"] = 1 + 0.2 * tune * q
        setup["lam_mult"] = 1 + 0.15 * tune * (1 - q)
        setup["order0"] = 120.0 * (1 + SIZE_PER_INVARIANT * len(inscribed))
        r = simulate("journey", setup, presence_fn=presence, t0=T, dt_away=dt_away)
        T += r["real_min"] * 60
        earned = r["constants"] * cmult * (WITNESS_BONUS if r["witnessed"] else 1.0)
        budget += earned
        scars = max(0, min(3, scars + r["new_scars"] - (0 if r["extinctions"] else 1)))
        for name, c, _ in JOURNEY_INVARIANTS:
            if name not in inscribed and budget >= c:
                inscribed.append(name)
                budget -= c
                log.append((T / 86400, name))
            if name not in inscribed:
                break
        records.append((T / 86400, r["meaning"], cap_level, r["witnessed"], r["size"]))
    return records, log


def clarity_curve(records, c, p_exp=1.0):
    """Cosmos fall per universe = c * w * Meaning^p_exp Cosmic Epochs (w = 1 witnessed, else
    UNWITNESSED_WEIGHT), held at the stage soft cap."""
    cosmic, out = 0.0, []
    for day, meaning, cap_level, witnessed, size in records:
        w = 1.0 if witnessed else UNWITNESSED_WEIGHT
        cosmic = min(CLARITY_CAPS[cap_level], cosmic + c * w * size * meaning ** p_exp)
        out.append((day, cosmic / 120 * 100))
    return out


def day_reaching(curve, pct):
    for day, cl in curve:
        if cl >= pct - 1e-9:
            return day
    return None


def calibrate(records, target_day, p_exp=1.0):
    lo, hi = 1e-4, 10.0
    for _ in range(60):
        mid = (lo + hi) / 2
        d = day_reaching(clarity_curve(records, mid, p_exp), 100)
        if d is None or d > target_day:
            lo = mid
        else:
            hi = mid
    return hi


def _journey_job(profile):
    return profile, simulate_journey(profile, "quality", days=112)


def journey_report():
    """~1-2 min: three player profiles over 16 weeks, Clarity pacing and stage checks."""
    from multiprocessing import Pool
    with Pool(3) as pool:
        res = dict(pool.map(_journey_job, ["casual", "steady", "engaged"]))
    days100 = {}
    for prof, (rec, log) in res.items():
        cur = clarity_curve(rec, COSMOS_C)
        inv = {n: d for d, n in log}
        d = [day_reaching(cur, x) for x in (40, 80, 100)]
        days100[prof] = d[2]
        wit = sum(r[3] for r in rec) / 112
        f = lambda v: f"{v:5.1f}" if v is not None else "  -  "
        print(f"{prof:8} witnessed/day {wit:4.1f} | Clarity 40 % day {f(d[0])} | 80 % day {f(d[1])} | "
              f"100 % day {f(d[2])} | Multiverse day {f(inv.get('Multiverse'))} | Archives day {f(inv.get('Archives'))}")
    steady_inv = {n: d for d, n in res["steady"][1]}
    late = [r for r in res["steady"][0] if r[0] >= 98]
    upd = len(late) / 14 if late else 0
    mv = {pr: {n: d for d, n in res[pr][1]}.get("Multiverse") for pr in res}
    print(f"steady universes/day in weeks 15-16: {upd:.1f}; Multiverse day casual {mv['casual']} / "
          f"engaged {mv['engaged']}")
    out = [
        ("Steady player reaches the finale in weeks 10-12", days100["steady"] and 70 <= days100["steady"] <= 84),
        ("Engaged < steady < casual (finale day)",
         all(days100.values()) and days100["engaged"] < days100["steady"] < days100["casual"]),
        ("Casual player finishes within 16 weeks", bool(days100["casual"]) and days100["casual"] <= 112),
        ("Multiverse (stage 5) in weeks 3-5", 14 <= steady_inv.get("Multiverse", 0) <= 35),
        ("Archives (stage 6) in weeks 5-9", 35 <= steady_inv.get("Archives", 0) <= 63),
        ("Late-game universes/day (steady) between 8 and 25", 8 <= upd <= 25),
        ("Engaged reaches the Multiverse 15-40 % sooner than casual",
         bool(mv["casual"] and mv["engaged"]) and 0.60 <= mv["engaged"] / mv["casual"] <= 0.85),
    ]
    for name, ok in out:
        print(f"{'PASS' if ok else 'FAIL'}  {name}")


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--policy", default="all")
    ap.add_argument("--checks", action="store_true")
    ap.add_argument("--meta", type=int, default=0)
    ap.add_argument("--journey", action="store_true", help="weeks of play, Clarity pacing (slow)")
    a = ap.parse_args()
    if a.journey:
        journey_report()
        return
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
