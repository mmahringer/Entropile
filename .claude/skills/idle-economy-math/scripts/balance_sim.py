#!/usr/bin/env python3
"""Entropile balance simulator — concept v0.8.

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
    player wove by hand in this universe (Attunement, v0.7 continuous): the first hand act sets
    attunement 0.9, each further act +0.05 (cap 1); automation then weaves the player's longest
    chain at that strength, and knots only if the player knotted. Tension is restored on return.
    Accelerating Threads dilute capture like Lambda. A universe the player wove in is "shaped".
  * Flares (v0.7): present-only windows (60 s of every 150 s) in which Threads are 1.6x as strong.
  * Time Flow (v0.6, universe 2+): a present player may run time at the away speed.
  * Tuning (v0.7): T = log2(1 + budget/100), split between alpha (L/M/A capture, more Dusk heat)
    and gravity (S/P capture). Late Invariants: Dimensions (2D: no Knots, resonance x2, Dusk x0.7;
    4D: Knot tension 2, half-life x0.5), Arrow of Time (reversal window, Epoch 30-33),
    Conservation of Memory (5 % of the last Meaning carries over).
  * Afterlight Cosmos II "Ember" (v0.7): cap x0.97, Fever lines -0.05, heat feeds Light (bell
    curve at h 0.35), Echoes of Invariants at half cost, its own Clarity rate.
  * v0.8 (open-question review): basic Self-Organization seeds every unlocked tier to 8 Forms
    before buying the cheapest; Directed Self-Organization cools only while away; each Scar cuts
    alpha's Life gain by a quarter and alpha adds Knot heat; Brief Universes never on install day;
    the unlock is offered only after 60 attended minutes or a present Heat Death; journey checks
    run over JOURNEY_SEEDS attendance seeds drawn for a fixed horizon.
  * Journey (v0.7): Cosmos weight per universe w = 0.25 + 0.75*min(1, (M/M0 - 1)/0.25) against the
    unattended baseline M0; Brief Universes weight 0; attended-hours ledger.
  * Meaning = Epoch-average share of flux reaching Life (+ Minds + Archives);
    Constants = C0 * Meaning^1.5 * size (quality beats speed).

Usage:
  python3 balance_sim.py                 # all policies + unlock timeline
  python3 balance_sim.py --checks        # pass/fail against the design targets
  python3 balance_sim.py --journey       # 16 weeks x 3 profiles x 5 seeds + Cosmos II (~25 min on 4 cores)
  python3 balance_sim.py --journey --seeds 1   # one seed (~7 min)
"""
import argparse
import json
import math
import os
import random
import sys

LN10 = math.log(10)

# All numbers live in balance/balance.json at the repo root, shared with the game's C# core
# (Entropile.Core). Edit numbers there, not here. ENTROPILE_BALANCE overrides the path.
BALANCE_PATH = os.environ.get("ENTROPILE_BALANCE") or os.path.join(
    os.path.dirname(os.path.abspath(__file__)), "..", "..", "..", "..", "balance", "balance.json")
with open(BALANCE_PATH, encoding="utf-8") as _f:
    BALANCE = json.load(_f)

C = BALANCE["universe"]                 # one universe: decay, capture, Forms, Light, heat, Weaving
C["arrow_window"] = tuple(C["arrow_window"])
# vents, comet, supernovae and blackholes are timeline-only here (content beats; mechanics not modelled
# yet, see docs/Implementation_Concept.md Q3)

# name: (present schedule, act interval s, weave mode, extra)
POLICIES = {name: (v["schedule"], v["act_every"], v["weave"],
                   {k: x for k, x in v.items() if k not in ("schedule", "act_every", "weave")})
            for name, v in BALANCE["policies"].items()}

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


def simulate(policy="active", setup=None, params=None, presence_fn=None, t0=0.0, dt_away=1.0, trace=None):
    """One universe. `setup` carries meta state: lam_mult, k_mult, scars, line_shift,
    offline_scale, extra_tension, start_forms, minds, knots, archives, directed_auto, self_weave,
    auto_from_start, time_flow, order0. `presence_fn(abs_t)` overrides the policy's presence
    schedule (journey mode); while away the step is `dt_away` real seconds.
    `trace`: optional dict; receives per-Epoch rows and events for the C# parity test
    (tools/parity). Tracing only reads state, it never changes the run."""
    p = dict(C)
    p["cost0"] = dict(C["cost0"])
    if params:
        p.update(params)
    setup = setup or {}
    alpha, grav = setup.get("alpha", 0.0), setup.get("grav", 0.0)
    dim = setup.get("dim", 3)
    if dim == 2:                       # Dimensions: Threads cannot cross (no Knots), cool, resonant
        p["resonance"] *= 2.0
        p["dusk_heat"] *= 0.7
    elif dim == 4:                     # Threads pass through each other: cheap, short-lived Knots
        p["knot_tension"] = 2
        p["knot_half_life"] *= 0.5
    if setup.get("cold_dusk"):         # variant law: a cooler Dusk, dearer Red Dwarfs
        p["dusk_heat"] *= 0.6
        p["cost0"]["RD"] *= 1.5
    p["cap"] *= setup.get("cap_mult", 1.0)
    p["dusk_heat"] *= 1 + p["alpha_heat"] * alpha
    p["knot_heat"] *= 1 + p["alpha_knot_heat"] * alpha       # rich chemistry also runs Knots hot
    p["aging"] *= 1 + p["grav_aging"] * grav
    a_k = p["alpha_k"] * max(0.0, 1 - p["alpha_scar"] * setup.get("scars", 0))   # scarred life is simpler
    kt = {x: p["k"][x] * (1 + (a_k * alpha if x in ("L", "M", "A") else p["grav_k"] * grav))
          for x in p["k"]}
    ember, arrow = setup.get("ember", False), setup.get("arrow", False)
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
    has_knots = setup.get("knots", False) and dim != 2
    directed_auto = setup.get("directed_auto", False)
    self_weave = setup.get("self_weave", False)
    knot_mode = extra.get("knots")              # None / "managed" / "reckless"

    F = {"S": 0.0, "P": 0.0, "L": 0.0, "M": 0.0, "A": 0.0, "R": 0.0, "RD": 0.0, "SN": 0.0, "BH": 0.0}
    # PROVISIONAL (not in concept v0.8, proposed for Martin, design gap Q3): Supernovae, Vent
    # Threads, the comet and Black Holes. Off unless params/balance "beats" is true.
    beats = bool(p.get("beats", False))
    comet_done = False
    for t_, v in p["start_forms"].items():
        F[t_] += v
    for t_, v in setup.get("start_forms", {}).items():
        F[t_] += v
    order0 = setup.get("order0", 120.0)          # universe size: 10^order0 Order
    logO, light, h = order0, 0.0, 0.0
    tension = float(tension_cap)
    threads, knots = [], []
    meaning_acc = setup.get("memory_carry", 0.0) * order0     # Conservation of Memory
    t = 0.0
    last_act = last_auto = -1e9
    hot_timer = 0.0
    granted, unlock_times = set(), {}
    extinctions, max_h, scar_new = [], 0.0, 0
    stop_min = extra.get("stop_buying_min")
    shaped, was_present, fever_seen = False, False, False
    attune, max_chain, knotted = 0.0, 2, False    # Attunement level, longest hand chain, knotted?
    prev_present = False
    hand_acts = 0
    last_stir = {}                                # PROVISIONAL tap boost: universe second each tier was stirred
    drift_until, drift_next = None, 0.0           # PROVISIONAL drifting light: open until, next one from
    glow = {}                                     # PROVISIONAL: tier -> universe second its guided glow ends
    # PROVISIONAL era crossroads: the laws chosen so far multiply these (1 / 0 = no law)
    law = {"k": {x_: 1.0 for x_ in ORDER}, "bonus": {x_: 0.0 for x_ in ORDER}, "thread": 1.0, "light": 1.0, "aging": 1.0, "dusk": 1.0, "heat": 0.0}
    law_choice = {}                               # crossroads index -> option index chosen

    def open_crossroads(e_):
        for i_, cr in enumerate(p["crossroads"]):
            if i_ not in law_choice and cr["at"] - p["crossroads_window"] < e_ <= cr["at"]:
                return i_
        return None

    def choose_law(i_, o_):
        law_choice[i_] = o_
        fx = p["crossroads"][i_]["options"][o_]["effect"]
        for tr_, v_ in fx.get("k", {}).items():
            law["k"][tr_] *= v_
        for tr_, v_ in fx.get("bonus", {}).items():
            law["bonus"][tr_] += v_
        for key_ in ("thread", "light", "aging", "dusk"):
            law[key_] *= fx.get(key_, 1.0)
        law["heat"] += fx.get("heat", 0.0)
    if trace is not None:
        trace["rows"], trace["events"] = [], []
    last_epoch, in_fever = math.floor(120.0), False

    def event(name, e_):
        if trace is not None:
            trace["events"].append([t, e_, name])

    def attune_up():
        nonlocal attune, hand_acts
        hand_acts += 1
        attune = p["attune_first"] if attune == 0 else min(1.0, attune + p["attune_step"])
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
        return th["strength"] * p["thread_bonus"] * th.get("res", 1.0) * law["thread"]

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
            if beats and tier == "P" and e <= p["unlock"]["supernovae"]:
                f += Fx["SN"]                     # provisional: Supernovae seed Systems, ignoring difficulty
            cap = cap0 - (p["scar_cap"] * scars if tier in ("L", "M", "A") else 0.0)
            base = cap * (1 - math.exp(-kt[tier] * kmult * law["k"][tier] * f))
            base += sum(thread_gain(th) for th in thr if tier in th["tiers"])
            glow_b = p["drift_bonus"] if t < glow.get(tier, -1.0) else 0.0   # PROVISIONAL: a guided light
            out[tier] = min(0.995, min(cap, base) + knot_b + glow_b + law["bonus"][tier])          # Knots break the ceiling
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
        if beats and unlocked("supernovae", e):
            opts.append("SN")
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

    def best_thread(e, max_len=99):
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
                if len(chain) > min(tension_cap, max_len):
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
                event("unlock:" + name, e)
        if beats and not comet_done and unlocked("comet", e):
            comet_done = True                      # provisional: a one-time burst of Order to shape
            logO += p["comet_epochs"] * order0 / 120.0
            e = 120.0 * logO / order0
        for tier in ("P", "L", "M", "A"):
            if tier in tiers and tier not in granted and unlocked(tier, e):
                granted.add(tier)
                F[tier] += p["unlock_forms"]

        is_present = presence_fn(t0 + t) if presence_fn else present(schedule, t)
        if extra.get("dodge") and hot_timer > 0:
            is_present = False                   # puts the phone down when the fuse is lit
        was_present = was_present or is_present
        if is_present and not prev_present:
            tension = float(tension_cap)          # v0.7: returning restores Tension (S2)
        prev_present = is_present
        acting = is_present and t - last_act >= act_every
        if acting:
            last_act = t
        active_now = is_present and (t - last_act) < p["idle_after"]
        dt = 1.0 if (active_now or is_present or not presence_fn or hot_timer > 0) else dt_away
        scale = present_scale if active_now else offline
        buying_allowed = not (stop_min and t / 60 >= stop_min)

        # PROVISIONAL drifting light: present-only, one at a time, from the first Thread on
        if drift_until is not None and t >= drift_until:
            drift_until, drift_next = None, t + p["drift_every"]      # faded, unguided
        if drift_until is None and active_now and unlocked("threads", e) and t >= drift_next:
            drift_until = t + p["drift_life"]

        # ---- player actions --------------------------------------------------
        if acting and extra.get("stir"):
            for tr in live_tiers(e):                  # PROVISIONAL: tap every rested tier (a Light burst)
                if t - last_stir.get(tr, -1e9) >= p["stir_cooldown"]:
                    last_stir[tr] = t
                    light += p["stir_light"] * p["light_w"][tr] \
                        * (1 + p["light_per_form"] * sum(F[x_] for x_ in tiers))
        if acting and "law" in extra:
            i_cr = open_crossroads(e)              # PROVISIONAL: always takes the same side of a crossroads
            if i_cr is not None:
                choose_law(i_cr, extra["law"])
        if acting and extra.get("drift") and drift_until is not None:
            target = None                             # PROVISIONAL: guide it into the weakest live tier
            for tr in live_tiers(e):
                if target is None or eta.get(tr, 0.0) < eta.get(target, 0.0):
                    target = tr
            glow[target] = t + p["drift_hold"]
            drift_until, drift_next = None, t + p["drift_every"]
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
                if beats and unlocked("blackholes", e) and h > lines["haze"] and light >= cost("BH"):
                    best = "BH"                           # provisional: Black Holes cool the Dusk
                if best is None:
                    break
                light -= cost(best)
                F[best] += 1
        if acting and weave and unlocked("threads", e):
            if weave == "naive" and tension >= 1:
                tension -= 1
                threads.append(make_thread(("S",)))
                shaped = True
                attune_up()
            elif weave == "shortcut" and tension >= 2:
                tension -= 2                              # Nebula -> Biosphere, skipping tiers
                th = make_thread(("S", "L") if unlocked("L", e) else ("S", "P"))
                th["res"] = 1.0
                th["leak"] = p["skip_leak"] if unlocked("L", e) else 0.0
                threads.append(th)
                shaped = True
                attune_up()
            elif weave == "smart" and beats and unlocked("vents", e) and h > lines["haze"] and tension >= 1:
                tension -= 1                              # provisional: a Vent Thread carries heat away
                threads.append({"tiers": (), "strength": 1.0, "accel": False, "res": 1.0, "vent": True})
                shaped = True
                attune_up()
            elif weave == "smart":
                want_knot = (has_knots and knot_mode and unlocked("L", e)
                             and (knot_mode == "reckless" or h < p["knot_safe_h"]))
                if want_knot and tension >= p["knot_tension"]:
                    tension -= p["knot_tension"]
                    knots.append(1.0)
                    shaped = knotted = True
                    attune_up()
                elif knot_mode != "reckless" and not (want_knot and not knots):
                    th = best_thread(e)
                    if th and tension >= len(th["tiers"]):
                        tension -= len(th["tiers"])
                        if (t % p["flare_every"]) < p["flare_len"]:
                            th["strength"] = p["flare_strength"]   # woven into an open Flare
                        threads.append(th)
                        shaped = True
                        max_chain = max(max_chain, len(th["tiers"]))
                        attune_up()
            if knot_mode == "managed" and h > p["knot_cut_h"] and knots:
                knots.pop(0)                          # cut the oldest Knot when it runs hot
        if self_weave and attune and not active_now and h > p["knot_cut_h"] and knots:
            knots.pop(0)
        # Self-Organization (also while away): cheapest Form, or the bottleneck when directed
        auto_every = p["autobuy_interval"] / (1.0 if active_now else offline ** 0.5)
        if unlocked("selforg", e) and buying_allowed and t - last_auto >= auto_every:
            last_auto = t
            opts = [tr for tr in tiers if tr == "S" or unlocked(tr, e)]
            if directed_auto and unlocked("reddwarfs", e):
                opts.append("RD")
            if (directed_auto or p["auto_cool_basic"]) and unlocked("radiators", e) \
                    and (p["directed_cool_present"] or not active_now) and h > lines["fever"] - 0.05 \
                    and light >= cost("R"):
                light -= cost("R")                        # directed automation learns to cool
                F["R"] += 1
            for _ in range(3 if directed_auto else 1):
                if directed_auto:
                    tr = max(opts, key=lambda x: product_gain(x, e) / cost(x))
                else:
                    seed = [x for x in opts if F[x] < p["auto_seed"]]   # never leave a tier empty
                    tr = min(seed or opts, key=cost)
                if light < cost(tr):
                    break
                light -= cost(tr)
                F[tr] += 1
            if self_weave and unlocked("threads", e) and not active_now:
                th = best_thread(e, max_chain) if attune else None
                if th:
                    th["strength"] = attune                # as good as the player's attention
                if knotted and has_knots and unlocked("L", e) and h < p["knot_safe_h"] \
                        and tension >= p["knot_tension"]:
                    tension -= p["knot_tension"]           # ...and knots the way you knotted
                    knots.append(1.0)
                elif th and tension >= len(th["tiers"]):
                    tension -= len(th["tiers"])        # Attunement: weaves the way you wove
                    threads.append(th)
                elif not attune and tension >= 2:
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
        x += law["heat"]
        if beats:
            x = max(0.0, x - p["vent_cool"] * sum(th["strength"] for th in threads if th.get("vent")))
        if e < p["unlock"]["reddwarfs"]:
            ramp = min(1.0, (p["unlock"]["reddwarfs"] - e) / p["dusk_ramp"])
            x += p["dusk_heat"] * ramp * math.exp(-p["rd_cool"] * F["RD"]) * law["dusk"]
        x *= math.exp(-p["radiator_k"] * F["R"])
        if beats:
            x *= math.exp(-p["bh_k"] * F["BH"])
        h += (x - h) * min(1.0, step / p["tau_h"])
        if not active_now and hot_timer <= 0:
            h = min(h, lines["scorch"] - 0.01)   # absence never lights the fuse
        h = min(h, 1.0)
        max_h = max(max_h, h)
        if is_present and h >= lines["fever"]:
            fever_seen = True
        if (h >= lines["fever"]) != in_fever:
            in_fever = not in_fever
            event("fever_enter" if in_fever else "fever_exit", e)

        accel = sum(th["strength"] * p["thread_accel"] for th in threads if th["accel"])
        lam = lamO_base * (1 + accel)
        d_epoch = lam * step / LN10
        logO -= d_epoch
        echo = sum(s.get(x_, 0.0) for x_ in ("L", "M", "A")) * d_epoch
        meaning_acc += echo
        if arrow and p["arrow_window"][0] <= e <= p["arrow_window"][1]:
            meaning_acc += echo * (1.0 if active_now else 0.5 * attune)   # the rewound Epochs
        gain = (p["light_base"] + sum(p["light_w"][x_] * s.get(x_, 0.0) for x_ in tiers)) \
            * (1 + p["light_per_form"] * sum(F[x_] for x_ in tiers)) * step * law["light"]
        if ember:                      # heat feeds Light, best near Haze, poor at the away clamp
            gain *= 1 + p["ember_gain"] * math.exp(-((h - p["ember_peak"]) / p["ember_width"]) ** 2)
        if beats:
            gain += p["hawking"] * F["BH"] * step  # provisional: Hawking flux returns as Light
        light += gain
        aging = p["aging"] * (p["fever_aging_mult"] if h >= lines["fever"] else 1.0) * law["aging"]
        for tr in F:
            F[tr] *= math.exp(-aging * (p["sn_aging_mult"] if beats and tr == "SN" else 1.0) * d_epoch)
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
            if hot_timer <= 0 < hot_timer + dt:
                event("fuse_lit", e)
            hot_timer += dt
            if hot_timer >= p["scorch_fuse"]:
                hot_timer = -600
                for tr in ("L", "M", "A"):
                    F[tr] *= 0.6
                threads = [th for th in threads if "L" not in th["tiers"]]
                knots = []
                extinctions.append(round(e, 1))
                event("extinction", e)
                scar_new += 1
        elif hot_timer > 0:
            hot_timer = 0
        elif hot_timer < 0:
            hot_timer += dt
        t += dt
        if trace is not None and logO > 0 and math.floor(120.0 * logO / order0) < last_epoch:
            last_epoch = math.floor(120.0 * logO / order0)
            trace["rows"].append({
                "epoch": last_epoch, "t": t, "logO": logO, "light": light, "h": h, "tension": tension,
                "meaning_acc": meaning_acc, "hot_timer": hot_timer, "attune": attune,
                "hand_acts": hand_acts, "threads": len(threads), "knots": len(knots),
                "thread_strength": sum(th["strength"] for th in threads), "knot_strength": sum(knots),
                "forms": dict(F), "eta": dict(eta)})

    meaning = meaning_acc / order0
    size = order0 / 120.0
    event("heat_death", 0.0)
    constants = p["constants_c0"] * meaning ** p["constants_exp"] * size
    return {"policy": policy, "real_min": t / 60, "meaning": meaning, "constants": constants,
            "constants_per_h": constants / (t / 3600), "max_h": max_h, "extinctions": extinctions,
            "new_scars": scar_new, "unlock_times": unlock_times, "shaped": shaped, "attune": attune,
            "hand_acts": hand_acts,
            "present": was_present, "fever_seen": fever_seen, "size": size,
            "forms": {k: round(v, 1) for k, v in F.items()}}


def fmt(r):
    return (f"[{r['policy']:8}] {r['real_min']:5.1f} min | Meaning {r['meaning']*100:5.1f} % | "
            f"Constants {r['constants']:5.1f} ({r['constants_per_h']:6.1f}/h) | max h {r['max_h']:.2f}"
            f" | extinctions {r['extinctions']}")


# ---------------------------------------------------------------------------------------------
# A late-game universe (all journey Invariants, week 8+) for the presence checks
LATE = BALANCE["presets"]["LATE"]


def checkin_once(minutes, start=0.0):
    return lambda t: start * 60 <= t < (start + minutes) * 60


def never(_):
    return False


def checks(sweep=True):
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
    tf["checkin"] = simulate("checkin", {"time_flow": True})["constants_per_h"]
    check("S5: with Time Flow, check-in <= active (U1 at x1: shown for information)",
          tf["checkin"] <= tf["active"],
          f"{tf['checkin']:.0f} vs {tf['active']:.0f} /h (U1 without Time Flow: {ch['checkin']:.0f} vs "
          f"{ch['active']:.0f}; Constants/h is hidden in U1)")
    check("Active beats rare checks by >= 25 % (Constants/h)", ch["active"] >= 1.25 * ch["idle"],
          f"{ch['active']:.0f} vs {ch['idle']:.0f}")
    gain = m["active"] / m["noweave"] - 1
    ch_gain = tf["active"] / tf["noweave"]
    q_part = (1 + gain) ** C["constants_exp"]
    check("R8: Weaving adds >= 10 % Meaning; its C/h gain comes from quality, not speed",
          gain >= 0.10 and math.log(q_part) >= 0.8 * math.log(ch_gain),
          f"Meaning +{gain*100:.0f} %, C/h x{ch_gain:.2f}, of which quality x{q_part:.2f}")
    dr = m["drifter"] / m["active"] - 1
    check("Drifting light (PROVISIONAL) rewards guiding it: +2..+8 % Meaning, weaving stays bigger",
          0.02 <= dr <= 0.08 and dr < gain,
          f"drifter {m['drifter']*100:.1f} vs active {m['active']*100:.1f} % (+{dr*100:.1f} %)")
    la, lb = m["law_a"] / m["active"] - 1, m["law_b"] / m["active"] - 1
    check("Era crossroads (PROVISIONAL): both sides matter, neither dominates (each within -4..+8 % Meaning, gap < 6 pts)",
          -0.04 <= la <= 0.08 and -0.04 <= lb <= 0.08 and abs(la - lb) < 0.06,
          f"law_a {la*100:+.1f} %, law_b {lb*100:+.1f} % vs active {m['active']*100:.1f} %; "
          f"C/h {res['law_a']['constants_per_h']:.0f} / {res['law_b']['constants_per_h']:.0f} vs {res['active']['constants_per_h']:.0f}")
    tap = m["tapper"] / m["active"] - 1
    check("Tap boost (PROVISIONAL) is feel, not power: < +5 % Meaning, weaving stays bigger",
          0 <= tap < 0.05 and tap < gain,
          f"tapper {m['tapper']*100:.1f} vs active {m['active']*100:.1f} % (+{tap*100:.1f} %), "
          f"{res['tapper']['real_min']:.1f} min")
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
    lens = (1, 2, 3, 4, 5, 8, 12, 16, 20)
    curve = [simulate("journey", LATE, presence_fn=checkin_once(m_, 30), dt_away=5.0)["meaning"] for m_ in lens]
    g3 = curve[2] / un["meaning"] - 1
    steps = [(curve[i + 1] - curve[i]) * 100 / (lens[i + 1] - lens[i]) for i in range(len(lens) - 1)]
    jumps_ = [(curve[i + 1] - curve[i]) * 100 for i in range(len(lens) - 1)]
    check("S2: a 3-min check-in shapes (>= +5 % Meaning); longer pays smoothly (no step > 5 pt, no drop)",
          g3 >= 0.05 and max(jumps_) <= 5 and min(jumps_) >= -0.5,
          " / ".join(f"{m_}m {c_*100:.0f}" for m_, c_ in zip(lens, curve)))
    check("R2: late game, automation stays <= 90 % of fully present play (Meaning)",
          un["meaning"] <= 0.9 * full["meaning"],
          f"{un['meaning']*100:.0f} vs {full['meaning']*100:.0f} %")
    check("R6: late game, present play (Time Flow) earns >= unattended play per hour",
          full["constants_per_h"] >= un["constants_per_h"],
          f"{full['constants_per_h']:.0f} vs {un['constants_per_h']:.0f} /h")
    # S1: tuning is an allocation, not a free max; Dimensions is a real choice
    T = LATE["alpha"] * 2
    tun = {k_: simulate("journey", dict(LATE, alpha=a_, grav=g_), presence_fn=never, dt_away=5.0)["meaning"]
           for k_, (a_, g_) in (("alpha", (T, 0)), ("bal", (T / 2, T / 2)), ("grav", (0, T)))}
    check("S1: leaning tuning to one extreme costs >= 3 % Meaning (late, unattended)",
          max(tun["alpha"], tun["grav"]) <= 0.97 * tun["bal"],
          " / ".join(f"{k_} {v_*100:.0f}" for k_, v_ in tun.items()))
    def best_alpha(cfg, pres):
        ms = [(simulate("journey", dict(LATE, alpha=a_, grav=T - a_, **cfg),
                        presence_fn=(lambda t: True) if pres else never, dt_away=5.0)["meaning"], a_)
              for a_ in range(0, 13)]
        return max(ms)[1]
    ba = {(k_, pr): best_alpha(cfg, pr) for k_, cfg in (("clean 2D", {"dim": 2}), ("3 Scars 4D", {"dim": 4, "scars": 3}))
          for pr in (False, True)}
    check("O1: the best alpha/G split moves with Scars and Dimensions (unattended >= 2 steps, present >= 1)",
          abs(ba[("clean 2D", False)] - ba[("3 Scars 4D", False)]) >= 2
          and abs(ba[("clean 2D", True)] - ba[("3 Scars 4D", True)]) >= 1,
          "best alpha of 12: " + ", ".join(f"{k_} {'present' if pr else 'unattended'} {v_}" for (k_, pr), v_ in ba.items()))
    d2 = simulate("journey", dict(LATE, dim=2), presence_fn=lambda t: True)
    d4 = simulate("journey", dict(LATE, dim=4), presence_fn=lambda t: True)
    check("S1: Dimensions 2D (cool) vs 4D (knotted) within +-10 % Constants/h, 2D cooler",
          abs(d2["constants_per_h"] / d4["constants_per_h"] - 1) <= 0.10 and d2["max_h"] < d4["max_h"],
          f"{d2['constants_per_h']:.0f} vs {d4['constants_per_h']:.0f} /h, max h {d2['max_h']:.2f} vs {d4['max_h']:.2f}")
    # S3: Afterlight rules must not reward absence
    em = dict(LATE, ember=True, cap_mult=AFTERLIGHT["cap_mult"], line_shift=0.0)
    em_un = simulate("journey", em, presence_fn=never, dt_away=5.0)
    em_ci = simulate("journey", em, presence_fn=checkin_once(8, 30), dt_away=5.0)
    check("S3: Ember (heat feeds Light): a check-in beats absence (the away clamp is not the optimum)",
          em_ci["constants"] > 1.1 * em_un["constants"],
          f"{em_ci['meaning']*100:.0f} vs {em_un['meaning']*100:.0f} % (Cosmos I unattended {un['meaning']*100:.0f} %)")
    gl_un = simulate("journey", dict(LATE, self_weave=False, cap_mult=AFTERLIGHT["cap_mult"]),
                     presence_fn=never, dt_away=5.0)
    check("S3: Glass (no Self-Weaving, Directed buying kept): unattended >= 85 % of Cosmos I",
          gl_un["meaning"] >= 0.85 * un["meaning"], f"{gl_un['meaning']*100:.0f} vs {un['meaning']*100:.0f} %")
    noA = simulate("journey", dict(LATE, archives=False), presence_fn=never, dt_away=5.0)
    gA = un["meaning"] / noA["meaning"] - 1
    check("R5: the Archives tier raises late Meaning by >= 10 %", gA >= 0.10,
          f"{un['meaning']*100:.0f} vs {noA['meaning']*100:.0f} % (+{gA*100:.0f} %)")
    an = simulate("journey", dict(LATE, order0=120.0, lam_mult=C["anomaly_lam"]),
                  presence_fn=checkin_once(10), dt_away=5.0)
    an_c = an["constants"] * LATE["order0"] / 120
    check("R7: a late Brief Universe is worth 0.3-2 late universes and fits a check-in (<= 15 min)",
          0.3 * un["constants"] <= an_c <= 2 * un["constants"] and an["real_min"] <= 15,
          f"{an_c:.0f} vs {un['constants']:.0f} Constants ({an['real_min']:.0f} min)")
    check("No Extinction for away-heavy profiles", not res["idle"]["extinctions"] and not res["checkin"]["extinctions"],
          f"idle {res['idle']['extinctions']}, checkin {res['checkin']['extinctions']}")
    if sweep:
        fails = robustness_sweep()
        check("S5: core pillars hold under +-20 % of 10 parameters", not fails,
              "all hold" if not fails else "; ".join(fails[:6]))
    return out, res


SWEEP_PARAMS = ("constants_exp", "dilution", "dusk_heat", "aging", "knot_heat", "accel_heat",
                "thread_bonus", "radiator_k", "skip_leak", "attune_first")


def _pillars(params):
    """The core pillars, on the conditions where Constants/h is shown (Time Flow)."""
    tf = {pol: simulate(pol, {"time_flow": True}, params=params)
          for pol in ("active", "naive", "sloppy", "shortcut", "noweave", "checkin")}
    fails = []
    a = tf["active"]["constants_per_h"]
    for k_ in ("naive", "sloppy", "shortcut", "noweave", "checkin"):
        if tf[k_]["constants_per_h"] > a:
            fails.append(f"{k_} > active")
    if not simulate("stop20", params=params)["extinctions"]:
        fails.append("stop20 no Extinction")
    if not simulate("reckless", {"minds": True, "knots": True}, params=params)["extinctions"]:
        fails.append("reckless no Extinction")
    return fails


def _sweep_job(arg):
    name, f = arg
    val = C[name] * f
    return [f"{name} x{f}: {x}" for x in _pillars({name: val})]


def robustness_sweep():
    from multiprocessing import Pool
    jobs = [(n_, f_) for n_ in SWEEP_PARAMS for f_ in (0.8, 1.2)]
    with Pool(min(4, (__import__("os").cpu_count() or 2))) as pool:
        return [x for r in pool.map(_sweep_job, jobs) for x in r]


# ---------------------------------------------------------------------------------------------
# Journey: weeks of real play with daily check-ins, Invariants, tuning and the Cosmos/Clarity track
_J = BALANCE["journey"]
JOURNEY_INVARIANTS = [(x["name"], x["cost"], x["effect"]) for x in _J["invariants"]]  # bought in this order
FREE_INVARIANTS = _J["free_invariants"]       # free tier: Spark, The Fall, Clay through Emergence (stage-gated)
SCHEDULES = {k: [tuple(x) for x in v] for k, v in _J["schedules"].items()}   # daily check-ins: (hour, minutes)
DIMENSION_CHOICE = _J["dimension_choice"]     # cool & calm / classic / hot & knotted
MISS_RATE = _J["miss_rate"]                   # share of check-ins missed, plus one missed day per week
SEEDS = _J["seeds"]
ATTEND_HORIZON = _J["attend_horizon"]         # O8: attendance is drawn for a fixed horizon
JOURNEY_SEEDS = _J["journey_seeds"]           # O8: journey checks run over this many attendance seeds
OFFER_MIN_ATTENDED = _J["offer_min_attended"]  # O5: unlock offered after these attended minutes or a present Heat Death
INSTALL_MIN = _J["install_min"]               # length of the install session in minutes (None: the profile's check-in)
BRIEF_UNLOCK = _J["brief_unlock"]             # Invariant that opens the side slot (None: open from install)
BRIEF_WEEKDAYS = tuple(_J["brief_weekdays"])  # v0.7 (S7, S9): a Brief Universe takes the first check-in on these days
UNSHAPED_WEIGHT = _J["unshaped_weight"]       # Cosmos weight of a universe nobody shaped
SHAPE_REF = _J["shape_ref"]                   # v0.7 (S2): full Cosmos weight at this Meaning gain over the baseline
SIZE_PER_INVARIANT = _J["size_per_invariant"]  # each inscribed Invariant makes the next universe larger
COSMOS_C = _J["cosmos_c"]                     # Cosmic Epochs per size-1 universe at Meaning 100 %, weight 1
COSMOS_C2 = _J["cosmos_c2"]                   # Cosmos II (Afterlight "Ember"): its own, shorter track
INSTALL_T = _J["install_t"]
# Implementation questions Q1/Q2 (docs/Implementation_Concept.md 13), switchable for comparison:
#   tuning_steps "tenths": T rounded to 0.1 (v0.8); "whole": whole steps, a new step only at a budget
#     doubling, so Auto Big Bang setups repeat and the Ashfall cache hits (Q1 proposal)
#   inscribe "auto": inscribes at every Heat Death, also while away (v0.8 journey);
#     "next_checkin": only if the player opened the game during that universe (Q2 proposal);
#     "present_big_bang": only at a Heat Death the player watches;
#     "queued": the game's rule (Martin, 2026-12-07): at a check-in the player inscribes what they
#     can afford and queues the next Invariant; while away only the queued one is inscribed, once
#     the budget covers it
TUNING_STEPS = _J.get("tuning_steps", "tenths")
INSCRIBE = _J.get("inscribe", "auto")                   # the journey starts at the first session (08:00 on day 0)
AFTERLIGHT = _J["afterlight"]


def make_presence(profile, days=ATTEND_HORIZON, brief=True, seed_k=0):
    days = ATTEND_HORIZON                     # O8: one attendance stream, whatever the journey length
    rng = random.Random(SEEDS[profile] + 1000 * seed_k)
    missed_days = {w * 7 + rng.randrange(1, 7) for w in range(days // 7 + 1)}
    missed = {(d, i) for d in range(1, days + 1) for i in range(len(SCHEDULES[profile]))
              if rng.random() < MISS_RATE}
    windows = [(h * 3600, h * 3600 + m * 60) for h, m in SCHEDULES[profile]]
    brief_days = {d for d in range(1, days + 1) if brief and d % 7 in BRIEF_WEEKDAYS   # O4: not on install day
                  and d not in missed_days and (d, 0) not in missed}

    def attended(d, i):
        return d not in missed_days and (d, i) not in missed

    state = {"brief_open": True}              # the side slot may open later (BRIEF_UNLOCK)

    def presence(abs_t):                      # the main chain
        d, tod = int(abs_t // 86400), abs_t % 86400
        return any(a <= tod < (max(b, a + INSTALL_MIN * 60) if INSTALL_MIN and d == 0 and i == 0 else b)
                   and attended(d, i) and not (i == 0 and d in brief_days and state["brief_open"])
                   for i, (a, b) in enumerate(windows))

    def brief_presence(abs_t):                # the Brief Universe slot: first check-in only
        d, tod = int(abs_t // 86400), abs_t % 86400
        a, b = windows[0]
        return d in brief_days and state["brief_open"] and a <= tod < b

    def attended_until(abs_t):                # attended minutes before an absolute time
        tot = 0.0
        for d in range(int(abs_t // 86400) + 1):
            for i, (a, b) in enumerate(windows):
                if attended(d, i) and not (i == 0 and d in brief_days and state["brief_open"]):
                    lo, hi = d * 86400 + a, d * 86400 + b
                    tot += max(0.0, min(hi, abs_t) - lo)
        return tot / 60

    def attended_minutes(day_limit):
        return sum((b - a) / 60 for d in range(int(day_limit) + 1) for i, (a, b) in enumerate(windows)
                   if attended(d, i))
    presence.missed_days, presence.windows, presence.brief_days = missed_days, windows, brief_days
    presence.brief_presence, presence.attended_minutes = brief_presence, attended_minutes
    presence.state = state
    presence.attended_until = attended_until
    return presence


def tuning_strength(budget):
    """v0.7 (S1): the tuning budget never saturates — each doubling buys one more step."""
    return math.log2(1 + max(budget, 0) / 100)


def journey_setup(inscribed, scars, budget, first, profile="steady", prev_meaning=0.0, cosmos=1):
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
                elif key == "dimensions":
                    setup["dim"] = DIMENSION_CHOICE[profile]
                elif key == "memory":
                    setup["memory_carry"] = round(0.05 * prev_meaning, 2)
                else:
                    setup[key] = val
    T = tuning_strength(budget)
    T = math.floor(T) if TUNING_STEPS == "whole" else round(T, 1)
    setup["alpha"] = setup["grav"] = T / 2               # balanced tuning (extremes lose 3-7 %)
    setup["order0"] = 120.0 * (1 + SIZE_PER_INVARIANT * len(inscribed))
    if cosmos == 2:
        setup["cap_mult"] = AFTERLIGHT["cap_mult"]
        setup["line_shift"] = setup.get("line_shift", 0.0) + AFTERLIGHT["line_shift"]
        setup["ember"] = True
    return setup, cmult


_BASELINE = {}


def unattended_meaning(setup, dt_away):
    """Cached outcome of the same universe with nobody present (also the Ashfall cache, R13)."""
    key = tuple(sorted((k, str(v)) for k, v in setup.items()))
    if key not in _BASELINE:
        _BASELINE[key] = simulate("journey", setup, presence_fn=never, dt_away=dt_away)["meaning"]
    return _BASELINE[key]


def simulate_journey(profile="steady", days=112, dt_away=5.0, paid=True, cosmos=1, seed_k=0):
    """Records per universe: dict(day, meaning, shaped, w, m0, size, fever, constants, ...)."""
    presence = make_presence(profile, seed_k=seed_k)
    offer_ok = cosmos == 2                    # O5: in Afterlight the unlock is long owned
    offer = None
    presence.state["brief_open"] = BRIEF_UNLOCK is None
    budget, inscribed, scars, T = 0.0, [], 0, float(INSTALL_T)
    queued = None                             # Q2 "queued": the Invariant the player picked to come next
    records, log, briefs = [], [], []
    last_heal_day, prev_meaning, done_brief = -1, 0.0, set()
    cost_mult = AFTERLIGHT["cost_mult"] if cosmos == 2 else 1.0
    while T < INSTALL_T + days * 86400:
        setup, cmult = journey_setup(inscribed, scars, budget, not records, profile, prev_meaning, cosmos)
        r = simulate("journey", setup, presence_fn=presence, t0=T, dt_away=dt_away)
        T += r["real_min"] * 60
        earned = r["constants"] * cmult
        budget += earned
        day = (T - INSTALL_T) / 86400
        dnow = int(T // 86400)
        # Scars heal one per real day that holds a clean shaped universe (S4)
        if r["new_scars"]:
            scars = min(3, scars + r["new_scars"])
        elif r["shaped"] and scars and dnow > last_heal_day:
            scars, last_heal_day = scars - 1, dnow
        # Cosmos weight from the Meaning the player's acts added (S2)
        if not offer_ok and (presence(T - 30) or presence.attended_until(T) >= OFFER_MIN_ATTENDED):
            offer_ok = True                   # a present Heat Death, or an hour of attention
        m0 = unattended_meaning(setup, dt_away) if r["shaped"] else r["meaning"]
        if r["shaped"]:
            w = UNSHAPED_WEIGHT + (1 - UNSHAPED_WEIGHT) * min(1.0, max(0.0, r["meaning"] / m0 - 1) / SHAPE_REF)
        else:
            w = UNSHAPED_WEIGHT
        # Brief Universe (side slot, on demand): its own check-in, Cosmos weight 0 (S7, S9)
        saw_app = r["present"]                # Q2: the player opened the game during this universe
        for bd in sorted(d for d in presence.brief_days if d <= dnow and d not in done_brief):
            done_brief.add(bd)
            if not presence.state["brief_open"]:
                continue
            saw_app = True
            b_setup = dict(setup, order0=120.0, lam_mult=C["anomaly_lam"])
            b0 = bd * 86400 + presence.windows[0][0]
            br = simulate("journey", b_setup, presence_fn=presence.brief_presence, t0=b0, dt_away=dt_away)
            b_c = br["constants"] * setup["order0"] / 120 * cmult
            budget += b_c
            briefs.append((bd, b_c, br["meaning"]))
        limit = len(JOURNEY_INVARIANTS) if paid and offer_ok else FREE_INVARIANTS
        if offer is None and len(inscribed) >= FREE_INVARIANTS and offer_ok \
                and budget >= JOURNEY_INVARIANTS[FREE_INVARIANTS][1] * cost_mult:
            offer = (day, presence.attended_until(T))      # the day the unlock is offered
        may_inscribe = (INSCRIBE == "auto" or (INSCRIBE in ("next_checkin", "queued") and saw_app)
                        or (INSCRIBE == "present_big_bang" and presence(T - 30)))
        if INSCRIBE == "queued" and not saw_app and queued is not None:
            qi = next(i for i, inv in enumerate(JOURNEY_INVARIANTS) if inv[0] == queued)
            qc = JOURNEY_INVARIANTS[qi][1] * cost_mult
            if qi < limit and budget >= qc:
                inscribed.append(queued)
                budget -= qc
                log.append((day, queued))
                queued = None
        for name, c, _ in JOURNEY_INVARIANTS[:limit] if may_inscribe else ():
            if name not in inscribed and budget >= c * cost_mult:
                inscribed.append(name)
                budget -= c * cost_mult
                log.append((day, name))
            if name not in inscribed:
                break
        if INSCRIBE == "queued" and saw_app:     # the player queues the next one at every check-in
            queued = next((n for n, _, _ in JOURNEY_INVARIANTS if n not in inscribed), None)
        if BRIEF_UNLOCK is not None and BRIEF_UNLOCK in inscribed:
            presence.state["brief_open"] = True
        prev_meaning = r["meaning"]
        records.append({"day": day, "meaning": r["meaning"], "shaped": r["shaped"], "w": w, "m0": m0,
                        "size": r["size"], "fever": r["fever_seen"], "present": r["present"],
                        "constants": earned, "extinctions": len(r["extinctions"]), "scars": scars})
    return records, log, briefs, offer


def cosmos_weights(records, shape_ref=None, unshaped=None):
    """Shaped universes weigh by the Meaning the player added; on each return the best Ashfall
    universe since the last shaped one is witnessed (weight 1)."""
    if shape_ref is None and unshaped is None:
        w = [r["w"] for r in records]
    else:                                     # recompute (lever probes, O6)
        sr = SHAPE_REF if shape_ref is None else shape_ref
        uw = UNSHAPED_WEIGHT if unshaped is None else unshaped
        w = [uw + (1 - uw) * min(1.0, max(0.0, r["meaning"] / r["m0"] - 1) / sr) if r["shaped"] else uw
             for r in records]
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


def clarity_curve(records, c, **kw):
    cosmic, out = 0.0, []
    for r, w in zip(records, cosmos_weights(records, **kw)):
        cosmic = min(120.0, cosmic + c * w * r["size"] * r["meaning"])
        out.append((r["day"], cosmic / 120 * 100))
    return out


def day_reaching(curve, pct):
    for day, cl in curve:
        if cl >= pct - 1e-9:
            return day
    return None


def clarity_on(curve, day):
    last = 0.0
    for d, cl in curve:
        if d > day:
            break
        last = cl
    return last


def calibrate(records, target_day, **kw):
    lo, hi = 1e-4, 10.0
    for _ in range(60):
        mid = (lo + hi) / 2
        d = day_reaching(clarity_curve(records, mid, **kw), 100)
        if d is None or d > target_day:
            lo = mid
        else:
            hi = mid
    return hi


def _journey_job(args):
    profile, cosmos, k = args
    days = 112 if cosmos == 1 else 84
    return (profile, cosmos, k), simulate_journey(profile, days=days, cosmos=cosmos, seed_k=k)


def run_journeys(seeds=None):
    """Cosmos I over `seeds` attendance seeds (O8), Cosmos II on seed 0."""
    from multiprocessing import Pool
    seeds = JOURNEY_SEEDS if seeds is None else seeds
    jobs = [(p_, 1, k) for k in range(seeds) for p_ in ("casual", "steady", "engaged")]
    jobs += [(p_, 2, 0) for p_ in ("casual", "steady", "engaged")]
    with Pool(min(6, max(2, (__import__("os").cpu_count() or 2)))) as pool:
        return dict(pool.map(_journey_job, jobs))


def avg_meaning(rec, d0, d1):
    xs = [r["meaning"] for r in rec if d0 <= r["day"] < d1]
    return sum(xs) / len(xs) if xs else 0.0


PROFILES = ("casual", "steady", "engaged")


def journey_metrics(rec, log, briefs, offer, c=None):
    """Per profile and seed: everything the journey checks need."""
    c = COSMOS_C if c is None else c
    cur = clarity_curve(rec, c)
    inv = {n: d for d, n in log}
    fin = day_reaching(cur, 100)
    wk1 = [r for r in rec if r["day"] < 7 and r["present"]]
    beats = sorted([dd for dd, n in log if dd >= 37] + [fin or 112])
    gaps = [b2 - b1 for b1, b2 in zip([inv.get("Archives", 39)] + beats, beats)]
    sh = [r["meaning"] for r in rec if r["day"] >= 56 and r["shaped"]]
    un = [r["meaning"] for r in rec if r["day"] >= 56 and not r["shaped"]]
    tot_c = sum(r["constants"] for r in rec) + sum(b_ for _, b_, _ in briefs)
    return {"fin": fin, "c40": day_reaching(cur, 40), "c80": day_reaching(cur, 80), "inv": inv,
            "braid": inv.get("Braid"), "arch": inv.get("Archives"),
            "dso": inv.get("Directed Self-Organization"),
            "offer_day": offer[0] if offer else None, "offer_min": offer[1] if offer else None,
            "fever_n": sum(r["fever"] for r in wk1), "fever_share": sum(r["fever"] for r in wk1) / max(1, len(wk1)),
            "ext": sum(r["extinctions"] for r in rec), "m2": avg_meaning(rec, 7, 28),
            "m10": avg_meaning(rec, 70, 112), "sh": sum(sh) / max(1, len(sh)), "un": sum(un) / max(1, len(un)),
            "late_c": sum(r["constants"] for r in rec if 77 <= r["day"] < 84) / 7,
            "max_gap": max(gaps) if gaps else 99, "cl21": clarity_on(cur, 21), "cl30": clarity_on(cur, 30),
            "brief_share": sum(b_ for _, b_, _ in briefs) / max(1, tot_c),
            "shaped_day": sum(r["shaped"] for r in rec) / 112,
            "upd": len([r for r in rec if r["day"] >= 98]) / 14}


def journey_report(res=None):
    res = res or run_journeys()
    seeds = sorted({k[2] for k in res if k[1] == 1})
    M = {(pr, k): journey_metrics(*res[(pr, 1, k)]) for pr in PROFILES for k in seeds}
    f = lambda v: f"{v:5.1f}" if v is not None else "  -  "
    fin2 = {}
    for prof in PROFILES:                          # seed 0 in detail
        x = M[(prof, 0)]
        rec, log, briefs, offer = res[(prof, 1, 0)]
        print(f"{prof:8} shaped/day {x['shaped_day']:4.1f} | Clarity 40 % day {f(x['c40'])} | 80 % day "
              f"{f(x['c80'])} | 100 % day {f(x['fin'])} | Braid day {f(x['braid'])} | Archives day {f(x['arch'])}")
        print(f"         unlock offered day {f(x['offer_day'])} after {x['offer_min'] or 0:.0f} attended min | "
              f"week-1 Fever {x['fever_n']} universes ({x['fever_share']*100:.0f} % of present) | Extinctions {x['ext']} | "
              f"Meaning wk 2-4 {x['m2']*100:.0f} % -> wk 11-16 {x['m10']*100:.0f} % | shaped vs unshaped (wk 9+) "
              f"{x['sh']*100:.0f} vs {x['un']*100:.0f} % | Clarity day 21 / 30: {x['cl21']:.1f} / {x['cl30']:.1f} % | "
              f"Brief share {x['brief_share']*100:.0f} % | attended h to finale {presence_hours(prof, x['fin']):.1f} | "
              f"largest gap between late beats {x['max_gap']:.1f} d")
        print(f"         Invariants: " + ", ".join(f"{n} {dd:.1f}" for dd, n in log))
        rec2, log2, _, _ = res[(prof, 2, 0)]
        fin2[prof] = day_reaching(clarity_curve(rec2, COSMOS_C2), 100)
        print(f"         Cosmos II (Ember): finale day {f(fin2[prof])}, Meaning wk 2-6 "
              f"{avg_meaning(rec2, 7, 42)*100:.0f} %, Echoes: " + ", ".join(f"{n} {dd:.1f}" for dd, n in log2[-3:]))

    def spread(key, prof, fmt="{:.1f}"):
        vs = sorted(M[(prof, k)][key] for k in seeds if M[(prof, k)][key] is not None)
        if not vs:
            return "-"
        return f"median {fmt.format(vs[len(vs) // 2])} [{fmt.format(vs[0])}-{fmt.format(vs[-1])}]"
    print(f"\nacross {len(seeds)} attendance seeds (median [min-max]):")
    for prof in PROFILES:
        print(f"  {prof:8} finale {spread('fin', prof)} | offer day {spread('offer_day', prof)} after "
              f"{spread('offer_min', prof, '{:.0f}')} min | Braid {spread('braid', prof)} | "
              f"wk-1 Fever universes {spread('fever_n', prof, '{:.0f}')} | Clarity day 21 {spread('cl21', prof)} %")
    # Q7 lever probe (O6): recalibrate to steady day 77, read casual Clarity on day 30
    st0, ca0 = res[("steady", 1, 0)][0], res[("casual", 1, 0)][0]
    levers = []
    for name, kw in (("as is", {}), ("SHAPE_REF 0.20", {"shape_ref": 0.20}), ("unshaped weight 0.30", {"unshaped": 0.30})):
        c_ = calibrate(st0, 77, **kw)
        cur = clarity_curve(ca0, c_, **kw)
        levers.append(f"{name}: casual day 30 {clarity_on(cur, 30):.1f} %, finale {f(day_reaching(cur, 100))}")
    print("  Q7 levers (recalibrated to steady day 77): " + " | ".join(levers))

    def every(fn):
        return all(fn(k) for k in seeds)

    def median(key, prof):
        vs = sorted(M[(prof, k)][key] for k in seeds if M[(prof, k)][key] is not None)
        return vs[len(vs) // 2] if vs else None
    m = lambda pr, k: M[(pr, k)]
    out = [
        ("Steady player reaches the finale in weeks 10-12 (calibration target), every seed",
         every(lambda k: m("steady", k)["fin"] and 70 <= m("steady", k)["fin"] <= 84)),
        ("Engaged < steady < casual (finale), >= 7 days apart, every seed",
         every(lambda k: all(m(p_, k)["fin"] for p_ in PROFILES)
               and m("steady", k)["fin"] - m("engaged", k)["fin"] >= 7
               and m("casual", k)["fin"] - m("steady", k)["fin"] >= 7)),
        ("Casual player finishes within 16 weeks, every seed",
         every(lambda k: m("casual", k)["fin"] and m("casual", k)["fin"] <= 112)),
        ("Braid (stage 5) in weeks 3-5 for every profile and seed, 2-day margin",
         every(lambda k: all(m(p_, k)["braid"] and 16 <= m(p_, k)["braid"] <= 33 for p_ in PROFILES))),
        ("Archives (stage 6) in weeks 5-9 for every profile and seed, 2-day margin",
         every(lambda k: all(m(p_, k)["arch"] and 37 <= m(p_, k)["arch"] <= 61 for p_ in PROFILES))),
        ("Late-game universes/day (steady) between 8 and 25", every(lambda k: 8 <= m("steady", k)["upd"] <= 25)),
        ("O7: Clarity on day 21, engaged >= 1.3x casual (presence measured in acts), every seed",
         every(lambda k: m("engaged", k)["cl21"] >= 1.3 * m("casual", k)["cl21"])),
        ("O5: unlock offered after >= 60 attended min or a present Heat Death: median day 1-5, every seed <= day 10",
         all(median("offer_day", p_) and 1 <= median("offer_day", p_) <= 5 for p_ in PROFILES)
         and every(lambda k: all(m(p_, k)["offer_day"] and m(p_, k)["offer_day"] <= 10 for p_ in PROFILES))),
        ("S4: >= 5 % of present week-1 universes see Fever (median over seeds, every profile)",
         all(median("fever_share", p_) >= 0.05 for p_ in PROFILES)),
        ("O2: >= 2 present universes in Fever in week 1 (median over seeds, every profile)",
         all(median("fever_n", p_) >= 2 for p_ in PROFILES)),
        ("R5: Meaning rises >= 10 % from weeks 2-4 to weeks 11-16 (every profile and seed)",
         every(lambda k: all(m(p_, k)["m10"] >= 1.1 * m(p_, k)["m2"] for p_ in PROFILES))),
        ("R2: shaped universes reach >= 8 % more Meaning than unshaped (week 9+, every seed)",
         every(lambda k: all(m(p_, k)["sh"] >= 1.08 * m(p_, k)["un"] for p_ in PROFILES))),
        ("S1: a new Invariant at least every 16 days from the Archives to the finale (every profile and seed)",
         every(lambda k: all(m(p_, k)["max_gap"] <= 16 for p_ in PROFILES))),
        ("S7/S9: Brief Universes stay <= 5 % of Constants (Cosmos weight 0)",
         every(lambda k: all(m(p_, k)["brief_share"] <= 0.05 for p_ in PROFILES))),
        ("S3: Cosmos II (Ember) finale in days 35-50 (steady), every profile within 12 weeks",
         bool(fin2["steady"]) and 35 <= fin2["steady"] <= 50 and all(v and v <= 84 for v in fin2.values())),
    ]
    for name, ok in out:
        print(f"{'PASS' if ok else 'FAIL'}  {name}")
    print(f"\n{sum(ok for _, ok in out)}/{len(out)} journey checks passed")
    journey_report.failed = sum(not ok for _, ok in out)
    return res


def presence_hours(profile, until_day, seed_k=0):
    """S6: attended active hours to a given day, with the same missed check-ins as the journey."""
    pres = make_presence(profile, seed_k=seed_k)
    return pres.attended_minutes(until_day or 112) / 60


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--policy", default="all")
    ap.add_argument("--checks", action="store_true")
    ap.add_argument("--journey", action="store_true", help="weeks of play, Clarity pacing (slow)")
    ap.add_argument("--seeds", type=int, default=JOURNEY_SEEDS, help="attendance seeds for --journey")
    ap.add_argument("--beats", action="store_true",
                    help="PROVISIONAL rules for Supernovae, Vents, the comet and Black Holes (Q3)")
    ap.add_argument("--tuning-steps", choices=("tenths", "whole"), help="Q1 option (default: balance.json)")
    ap.add_argument("--inscribe", choices=("auto", "next_checkin", "present_big_bang", "queued"),
                    help="Q2 option (default: balance.json)")
    a = ap.parse_args()
    global TUNING_STEPS, INSCRIBE
    TUNING_STEPS = a.tuning_steps or TUNING_STEPS
    INSCRIBE = a.inscribe or INSCRIBE
    if a.beats:
        C["beats"] = True
    if a.journey:
        print(f"journey options: tuning_steps={TUNING_STEPS}, inscribe={INSCRIBE}")
    if a.journey:
        journey_report(run_journeys(a.seeds))
        sys.exit(1 if journey_report.failed else 0)
    if a.checks:
        out, _ = checks()
        for name, ok, detail in out:
            print(f"{'PASS' if ok else 'FAIL'}  {name:62} {detail}")
        print(f"\n{sum(ok for _, ok, _ in out)}/{len(out)} checks passed")
        sys.exit(0 if all(ok for _, ok, _ in out) else 1)
    pols = [p_ for p_ in POLICIES if p_ != "journey"] if a.policy == "all" else [a.policy]
    for pol in pols:
        setup = {"minds": True, "knots": True} if pol in ("knotter", "reckless", "dodger") else None
        print(fmt(simulate(pol, setup)))
    print("unlock timeline (active, real min):", simulate("active")["unlock_times"])


if __name__ == "__main__":
    main()
