#!/usr/bin/env python3
"""Entropile balance simulator — concept v0.6.

Single universe model (flow model, all measures are shares of the current Order flux):
  * Tiers live on Epoch timescales (each Epoch's stars burn out within it), so the cascade is
    quasi-steady: share reaching Stars = eS, Planets = eS*eP, Life = eS*eP*eL, Minds, Archives.
    Every Epoch's flux must be shaped again — there are no long-lived stocks to coast on.
  * eta_i = cap_i * (1 - exp(-k_i * F_i / D(epoch))) + Thread bonus, then heat penalty.
      D(epoch) = 1 + (120 - epoch) * slope      the universe grows colder/thinner: structure is harder
      cap_L    = cap - 0.04 * Scars             Scars always cost something
  * Forms age: F_i loses `aging` per Epoch (x2 in Fever) -> maintenance economy.
  * Light (per universe-second) = (base + weighted shares) * (1 + 6 % per Form).
  * Temperature h = smoothed (waste share + Knot heat + Thread heat + Dusk heat) * radiator cooling.
    Graded penalty above Fever. Heat sources in the ordinary arc (v0.6): Threads that start at a
    Nebula (acceleration heat), tier-skipping Threads (leak), and the Long Dusk (Epoch < 40), whose
    heat only Red Dwarfs or radiators absorb. Scorch (Extinction, Scar) needs a 2-min fuse that
    can only be lit while present; once lit, looking away does not put it out.
  * Weaving: Tension (cap 3, +1 per 90 real s). A Thread costs 1 Tension per node, frays and adds
    capture to the tiers it links. Resonance (v0.6): a Thread that follows the cascade through
    3+ tiers gains +35 % strength per extra tier. Smart weaving compares candidate Threads by gain
    per Tension; naive weaving draws Nebula Threads.
  * Self-Weaving (automation) draws the simple weakest-pair Thread at 50 % strength — unless the
    player wove by hand in this universe (Attunement): then it weaves like the player (best chain,
    full strength) for the rest of that universe. Accelerating Threads dilute capture like Lambda. A universe the player wove in is "shaped".
  * Time Flow (v0.6, universe 2+): a present player may run time at the away speed.
  * Meaning = Epoch-average share of flux reaching Life (+ Minds + Archives);
    Constants = C0 * Meaning^1.5 * size (quality beats speed).

Usage:
  python3 balance_sim.py                 # all policies + unlock timeline
  python3 balance_sim.py --checks        # pass/fail against the design targets
  python3 balance_sim.py --journey       # 16 weeks x 3 player profiles (a few minutes)
"""
import argparse
import math
import random

LN10 = math.log(10)

C = {
    "lamO": 0.07,                 # Order decay (1/universe-s): ~33 s per Epoch, ~66 min unshaped
    # vents and comet are timeline-only here (content beats; mechanics not modelled yet)
    "unlock": {"P": 116, "L": 104, "M": 80, "A": 60, "threads": 113, "supernovae": 92,
               "selforg": 86, "radiators": 80, "vents": 68, "comet": 55, "reddwarfs": 40,
               "blackholes": 25, "lastlight": 10},
    "k": {"S": 0.18, "P": 0.144, "L": 0.126, "M": 0.10, "A": 0.11},
    "cap": 0.97,
    "scar_cap": 0.04,
    "dilution": 0.25,             # capture cap x Lambda^-0.25: fast universes form less structure
    "slope": 1 / 120,             # difficulty: D = 1 + (120 - epoch) * slope
    "aging": 0.015,               # Forms lost per Epoch (fraction)
    "fever_aging_mult": 2.0,
    "cost0": {"S": 4.0, "P": 14.0, "L": 40.0, "M": 90.0, "A": 200.0, "R": 80.0, "RD": 60.0},
    "cost_r": 1.11,
    "light_base": 0.5,
    "light_w": {"S": 1.0, "P": 1.5, "L": 2.5, "M": 3.5, "A": 4.5},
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
    "accel_heat": 0.06,           # v0.6: each accelerating (Nebula) Thread adds heat (R1, R3)
    "resonance": 0.35,            # v0.6: +35 % strength per tier beyond 2 on a cascade-order chain
    "self_weave_strength": 0.5,   # v0.6: unattended Self-Weaving is half as good as a hand Thread
    "dusk_heat": 0.55,            # v0.6: Long Dusk heat at Epoch 0, ramping from Epoch 40
    "rd_cool": 0.35,              # each Red Dwarf Form absorbs part of the Dusk heat
    "offline_scale": 2.0,
    "autobuy_interval": 30.0,
    "constants_c0": 100.0,
    "constants_exp": 1.5,         # v0.6 (R1): was 0.7 — speed no longer beats quality per hour
    "idle_after": 60.0,           # seconds without action -> counts as away
    # Knots (universe 3+): crossing Threads -> capture burst on all tiers, plus heat
    "knot_tension": 3, "knot_bonus": 0.06, "knot_heat": 0.45, "knot_half_life": 480.0,
    "knot_safe_h": 0.40, "knot_cut_h": 0.55,
    "skip_leak": 0.12,            # heat added per tier-skipping Thread (full strength)
    "anomaly_lam": 1.5, "anomaly_reward": 1.4,   # Daily Anomaly: Lambda x1.5, Constants x1.4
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
    "dodger":  ("always", 30, "smart", {"knots": "reckless", "dodge": True}),  # looks away when warned
    "shortcut": ("always", 30, "shortcut", {}),                # tier-skipping Threads
    "journey": ("always", 30, "smart", {"knots": "managed"}),  # presence comes from presence_fn
}
ORDER = ("S", "P", "L", "M", "A")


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
    """One universe. `setup` carries meta state: lam_mult, k_mult, scars, line_shift,
    offline_scale, extra_tension, start_forms, minds, knots, archives, directed_auto, self_weave,
    auto_from_start, time_flow, order0. `presence_fn(abs_t)` overrides the policy's presence
    schedule (journey mode); while away the step is `dt_away` real seconds."""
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
    present_scale = offline if setup.get("time_flow") else 1.0
    tension_cap = p["tension_cap"] + setup.get("extra_tension", 0)
    lines = {n: v + line_shift for n, v in p["lines"].items()}
    has_minds = setup.get("minds", False)
    has_archives = setup.get("archives", False) and has_minds
    has_knots = setup.get("knots", False)
    directed_auto = setup.get("directed_auto", False)
    self_weave = setup.get("self_weave", False)
    knot_mode = extra.get("knots")              # None / "managed" / "reckless"

    F = {"S": 0.0, "P": 0.0, "L": 0.0, "M": 0.0, "A": 0.0, "R": 0.0, "RD": 0.0}
    for t_, v in p["start_forms"].items():
        F[t_] += v
    for t_, v in setup.get("start_forms", {}).items():
        F[t_] += v
    order0 = setup.get("order0", 120.0)          # universe size: 10^order0 Order
    logO, light, h = order0, 0.0, 0.0
    tension = float(tension_cap)
    threads, knots = [], []
    meaning_acc = 0.0
    t = 0.0
    last_act = last_auto = -1e9
    hot_timer = 0.0
    granted, unlock_times = set(), {}
    extinctions, max_h, scar_new = [], 0.0, 0
    stop_min = extra.get("stop_buying_min")
    shaped, was_present, fever_seen = False, False, False
    attuned = False                    # the player wove or knotted here (Attunement)
    tiers = tuple(x for x in ORDER if x in ("S", "P", "L") or (x == "M" and has_minds)
                  or (x == "A" and has_archives))
    auto_from_start = setup.get("auto_from_start", False)

    def unlocked(name, e):
        if name == "selforg" and auto_from_start:
            return True
        if name == "M":
            return has_minds and e <= p["unlock"]["M"]
        if name == "A":
            return has_archives and e <= p["unlock"]["A"]
        return e <= p["unlock"][name]

    def thread_gain(th):
        return th["strength"] * p["thread_bonus"] * th.get("res", 1.0)

    def etas(e, Fx, thr, kn):
        D = 1 + (120 - e) * p["slope"]
        out = {}
        knot_b = sum(kn) * p["knot_bonus"]
        acc = 1 + sum(th["strength"] * p["thread_accel"] for th in thr if th["accel"])
        cap0 = min(0.99, p["cap"] * (lam_mult * acc) ** -p["dilution"])   # speed dilutes
        for tier in tiers:
            f = Fx[tier] / D
            if tier == "S" and e <= p["unlock"]["reddwarfs"]:
                f += Fx["RD"]                     # Red Dwarfs ignore difficulty
            cap = cap0 - (p["scar_cap"] * scars if tier in ("L", "M", "A") else 0.0)
            base = cap * (1 - math.exp(-p["k"][tier] * kmult * f))
            base += sum(thread_gain(th) for th in thr if tier in th["tiers"])
            out[tier] = min(0.995, min(cap, base) + knot_b)          # Knots break the ceiling
        return out

    def shares(eta, e):
        s = {"S": eta["S"]}
        prev = s["S"]
        for tier in tiers[1:]:
            prev = prev * eta[tier] if unlocked(tier, e) else 0.0
            s[tier] = prev
        return s

    def value(Fx, e, thr=None):
        s = shares(etas(e, Fx, threads if thr is None else thr, knots), e)
        if unlocked("L", e):
            return s["L"] + s.get("M", 0.0) + s.get("A", 0.0)
        return s["P"] if unlocked("P", e) else s["S"]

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

    def live_tiers(e):
        return [tr for tr in tiers if tr == "S" or unlocked(tr, e)]

    def make_thread(chain, strength=1.0):
        res = 1 + p["resonance"] * max(0, len(chain) - 2)
        return {"tiers": tuple(chain), "strength": strength, "accel": chain[0] == "S", "res": res}

    def pair_thread(e, strength):
        """The simple automation heuristic: the weakest adjacent pair."""
        et = etas(e, F, threads, knots)
        lt = live_tiers(e)
        pairs = [(lt[i], lt[i + 1]) for i in range(len(lt) - 1)] or [("S",)]
        pair = min(pairs, key=lambda pr: et[pr[0]] * (et[pr[1]] if len(pr) > 1 else 1))
        return make_thread(pair, strength)

    def best_thread(e):
        """Skilled weaving: every cascade-order chain, scored by gain per Tension. Avoids
        accelerating (hot) Threads once in Haze."""
        lt = live_tiers(e)
        base = value(F, e)
        best, best_score = None, 0.0
        for i in range(len(lt)):
            for j in range(i + 1, len(lt)):
                chain = lt[i:j + 1]
                if chain[0] == "S" and h > lines["haze"]:
                    continue
                if len(chain) > tension_cap:
                    continue
                th = make_thread(chain)
                score = (value(F, e, threads + [th]) - base) / len(chain)
                if score > best_score:
                    best, best_score = th, score
        return best

    while logO > 0:
        e = 120.0 * logO / order0
        for name in p["unlock"]:
            if name not in unlock_times and unlocked(name, e) and \
                    (name not in ("M", "A") or (has_minds if name == "M" else has_archives)):
                unlock_times[name] = round(t / 60, 1)
        for tier in ("P", "L", "M", "A"):
            if tier in tiers and tier not in granted and unlocked(tier, e):
                granted.add(tier)
                F[tier] += p["unlock_forms"]

        is_present = presence_fn(t0 + t) if presence_fn else present(schedule, t)
        if extra.get("dodge") and hot_timer > 0:
            is_present = False                   # puts the phone down when the fuse is lit
        was_present = was_present or is_present
        acting = is_present and t - last_act >= act_every
        if acting:
            last_act = t
        active_now = is_present and (t - last_act) < p["idle_after"]
        dt = 1.0 if (active_now or is_present or not presence_fn or hot_timer > 0) else dt_away
        scale = present_scale if active_now else offline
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
                threads.append(make_thread(("S",)))
                shaped = True
            elif weave == "shortcut" and tension >= 2:
                tension -= 2                              # Nebula -> Biosphere, skipping tiers
                th = make_thread(("S", "L") if unlocked("L", e) else ("S", "P"))
                th["res"] = 1.0
                th["leak"] = p["skip_leak"] if unlocked("L", e) else 0.0
                threads.append(th)
                shaped = True
            elif weave == "smart":
                want_knot = (has_knots and knot_mode and unlocked("L", e)
                             and (knot_mode == "reckless" or h < p["knot_safe_h"]))
                if want_knot and tension >= p["knot_tension"]:
                    tension -= p["knot_tension"]
                    knots.append(1.0)
                    attuned = shaped = True
                elif knot_mode != "reckless" and not (want_knot and not knots):
                    th = best_thread(e)
                    if th and tension >= len(th["tiers"]):
                        tension -= len(th["tiers"])
                        threads.append(th)
                        attuned = shaped = True
            if knot_mode == "managed" and h > p["knot_cut_h"] and knots:
                knots.pop(0)                          # cut the oldest Knot when it runs hot
        if self_weave and attuned and not active_now and h > p["knot_cut_h"] and knots:
            knots.pop(0)
        # Self-Organization (also while away): cheapest Form, or the bottleneck when directed
        auto_every = p["autobuy_interval"] / (1.0 if active_now else offline ** 0.5)
        if unlocked("selforg", e) and buying_allowed and t - last_auto >= auto_every:
            last_auto = t
            opts = [tr for tr in tiers if tr == "S" or unlocked(tr, e)]
            if directed_auto and unlocked("reddwarfs", e):
                opts.append("RD")
            if directed_auto and unlocked("radiators", e) and h > lines["fever"] - 0.05 \
                    and light >= cost("R"):
                light -= cost("R")                        # directed automation learns to cool
                F["R"] += 1
            for _ in range(3 if directed_auto else 1):
                if directed_auto:
                    tr = max(opts, key=lambda x: product_gain(x, e) / cost(x))
                else:
                    tr = min(opts, key=cost)
                if light < cost(tr):
                    break
                light -= cost(tr)
                F[tr] += 1
            if self_weave and unlocked("threads", e) and not active_now:
                th = best_thread(e) if attuned else None
                if attuned and has_knots and unlocked("L", e) and h < p["knot_safe_h"] \
                        and tension >= p["knot_tension"]:
                    tension -= p["knot_tension"]           # ...and knots the way you knotted
                    knots.append(1.0)
                elif th and tension >= len(th["tiers"]):
                    tension -= len(th["tiers"])        # Attunement: weaves the way you wove
                    threads.append(th)
                elif not attuned and tension >= 2:
                    tension -= 2
                    threads.append(pair_thread(e, p["self_weave_strength"]))

        # ---- dynamics -----------------------------------------------------------
        step = scale * dt
        eta = etas(e, F, threads, knots)
        over = max(0.0, (h - lines["fever"]) / (1 - lines["fever"]))
        for tr in eta:
            eta[tr] *= 1 - p["heat_penalty"] * over
        s = shares(eta, e)
        total, waste, prev = 1.0, 1 - s["S"], s["S"]
        for tier in tiers[1:]:
            if unlocked(tier, e):
                total += prev
                waste += prev - s[tier]
                prev = s[tier]
        x = waste / total + p["knot_heat"] * sum(knots)
        x += sum(th["strength"] * (th.get("leak", 0.0) + (p["accel_heat"] if th["accel"] else 0.0))
                 for th in threads)
        if e < p["unlock"]["reddwarfs"]:
            ramp = (p["unlock"]["reddwarfs"] - e) / p["unlock"]["reddwarfs"]
            x += p["dusk_heat"] * ramp * math.exp(-p["rd_cool"] * F["RD"])
        x *= math.exp(-p["radiator_k"] * F["R"])
        h += (x - h) * min(1.0, step / p["tau_h"])
        if not active_now and hot_timer <= 0:
            h = min(h, lines["scorch"] - 0.01)   # absence never lights the fuse
        h = min(h, 1.0)
        max_h = max(max_h, h)
        if is_present and h >= lines["fever"]:
            fever_seen = True

        accel = sum(th["strength"] * p["thread_accel"] for th in threads if th["accel"])
        lam = lamO_base * (1 + accel)
        d_epoch = lam * step / LN10
        logO -= d_epoch
        meaning_acc += sum(s.get(x_, 0.0) for x_ in ("L", "M", "A")) * d_epoch
        light += (p["light_base"] + sum(p["light_w"][x_] * s.get(x_, 0.0) for x_ in tiers)) \
            * (1 + p["light_per_form"] * sum(F[x_] for x_ in tiers)) * step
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

        # Scorch: the fuse is lit only while present and active; once lit it burns on
        if (active_now or hot_timer > 0) and h >= lines["scorch"] and unlocked("L", e) \
                and e > p["unlock"]["lastlight"]:
            hot_timer += dt
            if hot_timer >= p["scorch_fuse"]:
                hot_timer = -600
                for tr in ("L", "M", "A"):
                    F[tr] *= 0.6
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
    constants = p["constants_c0"] * meaning ** p["constants_exp"] * size
    return {"policy": policy, "real_min": t / 60, "meaning": meaning, "constants": constants,
            "constants_per_h": constants / (t / 3600), "max_h": max_h, "extinctions": extinctions,
            "new_scars": scar_new, "unlock_times": unlock_times, "shaped": shaped,
            "present": was_present, "fever_seen": fever_seen, "size": size,
            "forms": {k: round(v, 1) for k, v in F.items()}}


def fmt(r):
    return (f"[{r['policy']:8}] {r['real_min']:5.1f} min | Meaning {r['meaning']*100:5.1f} % | "
            f"Constants {r['constants']:5.1f} ({r['constants_per_h']:6.1f}/h) | max h {r['max_h']:.2f}"
            f" | extinctions {r['extinctions']}")


# ---------------------------------------------------------------------------------------------
# A late-game universe (all journey Invariants, week 8+) for the presence checks
LATE = {"minds": True, "knots": True, "archives": True, "directed_auto": True, "self_weave": True,
        "auto_from_start": True, "extra_tension": 1, "line_shift": 0.05, "offline_scale": 3.0,
        "time_flow": True, "start_forms": {"S": 4, "P": 2}, "k_mult": 1.4,
        "order0": 120.0 * (1 + 0.25 * 11)}


def checkin_once(minutes, start=0.0):
    return lambda t: start * 60 <= t < (start + minutes) * 60


def never(_):
    return False


def checks():
    res = {pol: simulate(pol) for pol in POLICIES if pol not in ("journey", "dodger")}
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
    tf = {pol: simulate(pol, {"time_flow": True})["constants_per_h"]
          for pol in ("active", "naive", "sloppy", "shortcut", "noweave")}
    worse = {k: tf[k] for k in ("naive", "sloppy", "shortcut", "noweave")}
    check("R1: with Time Flow, careful play earns >= 10 % more C/h than naive/sloppy/shortcut/no-weave",
          all(tf["active"] >= 1.1 * v for v in worse.values()),
          f"active {tf['active']:.0f} vs " + ", ".join(f"{k} {v:.0f}" for k, v in worse.items()))
    check("Check-in within +-20 % of active (absence neither punished nor dominant)",
          0.8 <= ch["checkin"] / ch["active"] <= 1.2, f"{ch['checkin']:.0f} vs {ch['active']:.0f} /h")
    check("Active beats rare checks by >= 25 % (Constants/h)", ch["active"] >= 1.25 * ch["idle"],
          f"{ch['active']:.0f} vs {ch['idle']:.0f}")
    gain = m["active"] / m["noweave"] - 1
    ch_gain = tf["active"] / tf["noweave"]
    q_part = (1 + gain) ** C["constants_exp"]
    check("R8: Weaving adds >= 10 % Meaning; its C/h gain comes from quality, not speed",
          gain >= 0.10 and math.log(q_part) >= 0.8 * math.log(ch_gain),
          f"Meaning +{gain*100:.0f} %, C/h x{ch_gain:.2f}, of which quality x{q_part:.2f}")
    check("Skilled weaving beats naive weaving by >= 10 % Meaning", m["active"] >= 1.1 * m["naive"],
          f"{m['active']*100:.1f} vs {m['naive']*100:.1f} %")
    sl = m["sloppy"] / m["active"]
    check("Sloppy play loses 10-35 % Meaning (graded, no collapse)", 0.65 <= sl <= 0.90,
          f"{sl*100:.0f} % of active")
    vals = [simulate("idle", {"k_mult": kb})["meaning"] for kb in (0.8, 0.9, 1.0, 1.1, 1.2)]
    jumps = [abs(vals[i + 1] - vals[i]) / max(vals[i], 1e-9) for i in range(len(vals) - 1)]
    check("No cliff: idle Meaning changes < 25 % per 10 % capture step", max(jumps) < 0.25,
          " -> ".join(f"{v*100:.0f}" for v in vals) + f" (max step {max(jumps)*100:.0f} %)")
    sc = simulate("active", {"scars": 3})
    loss = 1 - sc["meaning"] / m["active"]
    check("3 Scars cost an engaged player >= 5 % Meaning", loss >= 0.05, f"-{loss*100:.0f} %")
    fast = simulate("active", {"lam_mult": 1.5})
    check("High Lambda is not a dominant strategy (Constants/h below normal)",
          fast["constants_per_h"] < ch["active"],
          f"Meaning {fast['meaning']*100:.0f} vs {m['active']*100:.0f} %, "
          f"{fast['constants_per_h']:.0f} vs {ch['active']:.0f} /h")
    ut = sorted(a["unlock_times"].values())
    ut = [0.0] + [u for u in ut if u <= 60]
    gap = max(ut[i + 1] - ut[i] for i in range(len(ut) - 1))
    check("No unlock gap > 15 min in the first hour", gap <= 15, f"max gap {gap:.1f} min; {a['unlock_times']}")
    # heat in the ordinary arc (R3)
    check("R3: the Long Dusk runs into Fever for a player who never cools (rare checks)",
          res["idle"]["max_h"] >= 0.5,
          f"idle max h {res['idle']['max_h']:.2f}; stop20 (stops caring at 20 min) "
          f"{res['stop20']['max_h']:.2f}, extinctions {res['stop20']['extinctions']}")
    check("R3: careful play stays out of Fever", a["max_h"] < 0.5, f"max h {a['max_h']:.2f}")
    adv = {"minds": True, "knots": True}
    am = simulate("active", {"minds": True})
    kn, rk = simulate("knotter", adv), simulate("reckless", adv)
    dg = simulate("dodger", adv)
    check("Minds (universe 2+) raise the Meaning ceiling", am["meaning"] > m["active"] * 1.3,
          f"{am['meaning']*100:.0f} vs {m['active']*100:.0f} %")
    check("Managed Knots beat no Knots by >= 3 % Meaning and do not lose Constants/h",
          kn["meaning"] >= am["meaning"] * 1.03 and kn["constants_per_h"] >= am["constants_per_h"],
          f"{kn['meaning']*100:.0f} vs {am['meaning']*100:.0f} %, {kn['constants_per_h']:.0f} vs "
          f"{am['constants_per_h']:.0f} /h, max h {kn['max_h']:.2f}")
    check("Reckless Knots lose to managed Knots and cause an Extinction",
          rk["meaning"] < kn["meaning"] and len(rk["extinctions"]) >= 1,
          f"{rk['meaning']*100:.0f} %, extinctions {rk['extinctions']}")
    check("R3: looking away after the warning does not dodge the Extinction",
          len(dg["extinctions"]) >= 1, f"extinctions {dg['extinctions']}")
    da = simulate("idle", {"directed_auto": True, "self_weave": True})
    check("Automation Invariants make away play >= 25 % richer", da["meaning"] >= m["idle"] * 1.25,
          f"{da['meaning']*100:.0f} vs {m['idle']*100:.0f} %")
    sc_ = simulate("shortcut")
    check("Tier-skipping Threads heat into Haze+ and lose Constants/h",
          sc_["max_h"] >= 0.25 and sc_["constants_per_h"] < ch["active"],
          f"max h {sc_['max_h']:.2f}, {sc_['real_min']:.0f} vs {a['real_min']:.0f} min, "
          f"{sc_['constants_per_h']:.0f} vs {ch['active']:.0f} /h")
    # late game: presence must shape (R2), Time Flow keeps presence from being slower (R1/R6)
    un = simulate("journey", LATE, presence_fn=never, dt_away=5.0)
    once = simulate("journey", LATE, presence_fn=checkin_once(8, 30), dt_away=5.0)
    full = simulate("journey", LATE, presence_fn=lambda t: True)
    g = once["meaning"] / un["meaning"] - 1
    check("R2: late game, one 8-min check-in mid-universe (Attunement) adds >= 8 % Meaning", g >= 0.08,
          f"{once['meaning']*100:.0f} vs {un['meaning']*100:.0f} % (+{g*100:.0f} %)")
    check("R2: late game, automation stays <= 90 % of fully present play (Meaning)",
          un["meaning"] <= 0.9 * full["meaning"],
          f"{un['meaning']*100:.0f} vs {full['meaning']*100:.0f} %")
    check("R6: late game, present play (Time Flow) earns >= unattended play per hour",
          full["constants_per_h"] >= un["constants_per_h"],
          f"{full['constants_per_h']:.0f} vs {un['constants_per_h']:.0f} /h")
    noA = simulate("journey", dict(LATE, archives=False), presence_fn=never, dt_away=5.0)
    gA = un["meaning"] / noA["meaning"] - 1
    check("R5: the Archives tier raises late Meaning by >= 10 %", gA >= 0.10,
          f"{un['meaning']*100:.0f} vs {noA['meaning']*100:.0f} % (+{gA*100:.0f} %)")
    an = simulate("journey", dict(LATE, order0=120.0, lam_mult=C["anomaly_lam"]),
                  presence_fn=checkin_once(10), dt_away=5.0)
    an_c = an["constants"] * C["anomaly_reward"] * LATE["order0"] / 120
    check("R7: a late Daily Anomaly is worth 0.5-2 late universes",
          0.5 * un["constants"] <= an_c <= 2 * un["constants"],
          f"{an_c:.0f} vs {un['constants']:.0f} Constants ({an['real_min']:.0f} min)")
    check("No Extinction for away-heavy profiles", not res["idle"]["extinctions"] and not res["checkin"]["extinctions"],
          f"idle {res['idle']['extinctions']}, checkin {res['checkin']['extinctions']}")
    return out, res


# ---------------------------------------------------------------------------------------------
# Journey: weeks of real play with daily check-ins, Invariants, tuning and the Cosmos/Clarity track
JOURNEY_INVARIANTS = [  # (name, cost in Constants, setup effect) — bought in this order
    ("Stellar Nurseries", 60, {"start_forms": {"S": 4, "P": 2}}),
    ("Emergence", 150, {"minds": True}),
    ("Directed Self-Organization", 1500, {"directed_auto": True}),   # first paid Invariant
    ("Wider Weave", 3000, {"extra_tension": 1}),
    ("Knotwork", 6000, {"knots": True}),
    ("Self-Weaving Patterns", 10000, {"self_weave": True}),
    ("Thermal Inertia", 15000, {"line_shift": 0.05}),
    ("Deep Time", 25000, {"offline_scale": 2.5}),
    ("Braid", 70000, {"constants_mult": 1.5}),                 # stage 5 (was "Multiverse")
    ("Deep Time II", 110000, {"offline_scale": 3.0}),
    ("Archives", 170000, {"archives": True}),                  # stage 6: the fifth tier
]
FREE_INVARIANTS = 2            # free tier: Spark, The Fall, Clay through Emergence (stage-gated)
SCHEDULES = {   # daily check-ins: (hour, minutes)
    "casual": [(8, 6), (20, 6)],
    "steady": [(8, 8), (12, 8), (17, 8), (21, 8)],
    "engaged": [(h, 10) for h in range(8, 23, 2)],
}
MISS_RATE = 0.15               # R6: 15 % of check-ins missed, plus one missed day per week
SEEDS = {"casual": 11, "steady": 12, "engaged": 13}
UNSHAPED_WEIGHT = 0.25         # a universe nobody wove in moves the Cosmos only faintly
SIZE_PER_INVARIANT = 0.25      # each inscribed Invariant makes the next universe larger
COSMOS_C = 0.041               # Cosmic Epochs per shaped size-1 universe at Meaning 100 % (calibrated: steady day ~77)
INSTALL_T = 8 * 3600           # the journey starts at the first session (08:00 on day 0)


def make_presence(profile, days=120):
    rng = random.Random(SEEDS[profile])
    missed_days = {w * 7 + rng.randrange(1, 7) for w in range(days // 7 + 1)}
    missed = {(d, i) for d in range(1, days + 1) for i in range(len(SCHEDULES[profile]))
              if rng.random() < MISS_RATE}
    windows = [(h * 3600, h * 3600 + m * 60) for h, m in SCHEDULES[profile]]

    def presence(abs_t):
        d, tod = int(abs_t // 86400), abs_t % 86400
        if d in missed_days:
            return False
        return any(a <= tod < b and (d, i) not in missed for i, (a, b) in enumerate(windows))
    presence.missed_days = missed_days
    presence.windows = windows
    return presence


def journey_setup(inscribed, scars, budget, first):
    setup = {"scars": scars, "start_forms": {}, "auto_from_start": not first, "time_flow": not first}
    cmult = 1.0
    for name, _, eff in JOURNEY_INVARIANTS:
        if name in inscribed:
            for key, val in eff.items():
                if key == "start_forms":
                    for tr, v in val.items():
                        setup["start_forms"][tr] = setup["start_forms"].get(tr, 0) + v
                elif key == "constants_mult":
                    cmult = val
                else:
                    setup[key] = val
    tune = min(3.0, math.sqrt(max(budget, 0) / 200))      # tuning budget -> capture (Lambda not tunable)
    setup["k_mult"] = 1 + 0.2 * tune
    setup["order0"] = 120.0 * (1 + SIZE_PER_INVARIANT * len(inscribed))
    return setup, cmult


def simulate_journey(profile="steady", days=112, dt_away=5.0, paid=True):
    """Records per universe: dict(day, meaning, shaped, present, size, fever, constants)."""
    presence = make_presence(profile, days + 7)
    budget, inscribed, scars, T = 0.0, [], 0, float(INSTALL_T)
    records, log, anomalies = [], [], []
    next_anomaly_day = 0
    while T < INSTALL_T + days * 86400:
        setup, cmult = journey_setup(inscribed, scars, budget, not records)
        r = simulate("journey", setup, presence_fn=presence, t0=T, dt_away=dt_away)
        T += r["real_min"] * 60
        earned = r["constants"] * cmult
        budget += earned
        scars = max(0, min(3, scars + r["new_scars"] - (1 if r["shaped"] and not r["extinctions"] else 0)))
        day = (T - INSTALL_T) / 86400
        # Daily Anomaly (parallel slot): a size-1 universe at Lambda x1.5, reward scaled to the
        # current size; played during the day's check-ins
        dnow = int(T // 86400)
        if dnow >= next_anomaly_day and dnow not in presence.missed_days:
            next_anomaly_day = dnow + 1
            a_setup = dict(setup, order0=120.0, lam_mult=C["anomaly_lam"])
            a0 = dnow * 86400 + presence.windows[0][0]
            ar = simulate("journey", a_setup, presence_fn=presence, t0=a0, dt_away=dt_away)
            a_c = ar["constants"] * C["anomaly_reward"] * setup["order0"] / 120 * cmult
            budget += a_c
            anomalies.append((day, a_c))
        limit = len(JOURNEY_INVARIANTS) if paid else FREE_INVARIANTS
        for name, c, _ in JOURNEY_INVARIANTS[:limit]:
            if name not in inscribed and budget >= c:
                inscribed.append(name)
                budget -= c
                log.append((day, name))
            if name not in inscribed:
                break
        records.append({"day": day, "meaning": r["meaning"], "shaped": r["shaped"],
                        "present": r["present"], "size": r["size"], "fever": r["fever_seen"],
                        "constants": earned, "extinctions": len(r["extinctions"])})
    return records, log, anomalies


def cosmos_weights(records):
    """w = 1 for a shaped universe; on each return the best Ashfall universe since the last
    shaped one is witnessed too (its epitaph is shown), so a long absence is not worth less."""
    w = [1.0 if r["shaped"] else UNSHAPED_WEIGHT for r in records]
    pending = []
    for i, r in enumerate(records):
        if r["shaped"]:
            if pending:
                best = max(pending, key=lambda j: records[j]["meaning"])
                w[best] = 1.0
            pending = []
        else:
            pending.append(i)
    return w


def clarity_curve(records, c):
    cosmic, out = 0.0, []
    for r, w in zip(records, cosmos_weights(records)):
        cosmic = min(120.0, cosmic + c * w * r["size"] * r["meaning"])
        out.append((r["day"], cosmic / 120 * 100))
    return out


def day_reaching(curve, pct):
    for day, cl in curve:
        if cl >= pct - 1e-9:
            return day
    return None


def calibrate(records, target_day):
    lo, hi = 1e-4, 10.0
    for _ in range(60):
        mid = (lo + hi) / 2
        d = day_reaching(clarity_curve(records, mid), 100)
        if d is None or d > target_day:
            lo = mid
        else:
            hi = mid
    return hi


def _journey_job(profile):
    return profile, simulate_journey(profile, days=112)


def run_journeys():
    from multiprocessing import Pool
    with Pool(3) as pool:
        return dict(pool.map(_journey_job, ["casual", "steady", "engaged"]))


def avg_meaning(rec, d0, d1):
    xs = [r["meaning"] for r in rec if d0 <= r["day"] < d1]
    return sum(xs) / len(xs) if xs else 0.0


def journey_report(res=None):
    res = res or run_journeys()
    days100, inv, rows = {}, {}, []
    for prof, (rec, log, anom) in res.items():
        cur = clarity_curve(rec, COSMOS_C)
        inv[prof] = {n: d for d, n in log}
        d = [day_reaching(cur, x) for x in (40, 80, 100)]
        days100[prof] = d[2]
        shaped = sum(r["shaped"] for r in rec) / 112
        f = lambda v: f"{v:5.1f}" if v is not None else "  -  "
        print(f"{prof:8} shaped/day {shaped:4.1f} | Clarity 40 % day {f(d[0])} | 80 % day {f(d[1])} | "
              f"100 % day {f(d[2])} | Braid day {f(inv[prof].get('Braid'))} | "
              f"Archives day {f(inv[prof].get('Archives'))}")
        wk1_fever = sum(r["fever"] for r in rec if r["day"] < 7)
        ext = sum(r["extinctions"] for r in rec)
        m2, m10 = avg_meaning(rec, 7, 28), avg_meaning(rec, 70, 112)
        sh = [r["meaning"] for r in rec if r["day"] >= 56 and r["shaped"]]
        un = [r["meaning"] for r in rec if r["day"] >= 56 and not r["shaped"]]

        def share(d0, d1):
            ac = sum(c for dd, c in anom if d0 <= dd < d1)
            uc = sum(r["constants"] for r in rec if d0 <= r["day"] < d1)
            return ac / (ac + uc) if uc else 0.0
        rows.append((prof, wk1_fever, ext, m2, m10, share(7, 14), share(77, 84),
                     sum(sh) / max(1, len(sh)), sum(un) / max(1, len(un))))
        print(f"         Fever seen in week 1: {wk1_fever} universes | Extinctions: {ext} | "
              f"Meaning wk 2-4 {m2*100:.0f} % -> wk 11-16 {m10*100:.0f} % | shaped vs unshaped "
              f"(wk 9+) {rows[-1][7]*100:.0f} vs {rows[-1][8]*100:.0f} % | Anomaly share wk 2 "
              f"{rows[-1][5]*100:.0f} %, wk 12 {rows[-1][6]*100:.0f} %")
        first_u = [r["day"] * 24 for r in rec[:4]]
        print(f"         first universes end at h {', '.join(f'{x:.1f}' for x in first_u)}; "
              f"Invariants: " + ", ".join(f"{n} {dd:.1f}" for dd, n in log))
    late = [r for r in res["steady"][0] if r["day"] >= 98]
    upd = len(late) / 14 if late else 0
    mv = {pr: inv[pr].get("Braid") for pr in res}
    ar = {pr: inv[pr].get("Archives") for pr in res}
    print(f"steady universes/day in weeks 15-16: {upd:.1f}")
    ok_d = all(days100.values())
    out = [
        ("Steady player reaches the finale in weeks 10-12 (calibration target)",
         bool(days100["steady"]) and 70 <= days100["steady"] <= 84),
        ("Engaged < steady < casual (finale), >= 7 days apart",
         ok_d and days100["steady"] - days100["engaged"] >= 7 and days100["casual"] - days100["steady"] >= 7),
        ("Casual player finishes within 16 weeks", bool(days100["casual"]) and days100["casual"] <= 112),
        ("Braid (stage 5) in weeks 3-5 for every profile, 2-day margin",
         all(v and 16 <= v <= 33 for v in mv.values())),
        ("Archives (stage 6) in weeks 5-9 for every profile, 2-day margin",
         all(v and 37 <= v <= 61 for v in ar.values())),
        ("Late-game universes/day (steady) between 8 and 25", 8 <= upd <= 25),
        ("Engaged reaches the Braid 5-35 % sooner than casual",
         bool(mv["casual"] and mv["engaged"]) and 0.65 <= mv["engaged"] / mv["casual"] <= 0.95),
        ("R3: every profile sees Fever while present in week 1", all(r[1] >= 1 for r in rows)),
        ("R5: Meaning rises >= 10 % from weeks 2-4 to weeks 11-16 (every profile)",
         all(r[4] >= 1.1 * r[3] for r in rows)),
        ("R2: shaped universes reach >= 8 % more Meaning than unshaped (week 9+)",
         all(r[7] >= 1.08 * r[8] for r in rows)),
        ("R7: Daily Anomaly is 2-15 % of Constants in weeks 2 and 12 (every profile)",
         all(0.02 <= r[5] <= 0.15 and 0.02 <= r[6] <= 0.15 for r in rows)),
    ]
    for name, ok in out:
        print(f"{'PASS' if ok else 'FAIL'}  {name}")
    print(f"\n{sum(ok for _, ok in out)}/{len(out)} journey checks passed")
    return res


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--policy", default="all")
    ap.add_argument("--checks", action="store_true")
    ap.add_argument("--journey", action="store_true", help="weeks of play, Clarity pacing (slow)")
    a = ap.parse_args()
    if a.journey:
        journey_report()
        return
    if a.checks:
        out, _ = checks()
        for name, ok, detail in out:
            print(f"{'PASS' if ok else 'FAIL'}  {name:62} {detail}")
        print(f"\n{sum(ok for _, ok, _ in out)}/{len(out)} checks passed")
        return
    pols = [p_ for p_ in POLICIES if p_ != "journey"] if a.policy == "all" else [a.policy]
    for pol in pols:
        setup = {"minds": True, "knots": True} if pol in ("knotter", "reckless", "dodger") else None
        print(fmt(simulate(pol, setup)))
    print("unlock timeline (active, real min):", simulate("active")["unlock_times"])


if __name__ == "__main__":
    main()
