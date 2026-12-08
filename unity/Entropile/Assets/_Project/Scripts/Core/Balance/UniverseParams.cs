using System;
using System.Collections.Generic;
using Entropile.Core.Json;
using Entropile.Core.Universe;

namespace Entropile.Core.Balance
{
    /// <summary>
    /// The "universe" block of balance/balance.json (the C dict of balance_sim.py). Field names
    /// follow the JSON keys; see balance/README.md for what each number does.
    /// </summary>
    public sealed class UniverseParams
    {
        public double LamO;
        /// <summary>Unlock Epochs in the JSON's order (event order depends on it).</summary>
        public List<KeyValuePair<string, double>> Unlock = new List<KeyValuePair<string, double>>();
        public double[] K = new double[Forms.Count];          // capture rate per tier (S..A)
        public double Cap, ScarCap, Dilution, Slope, Aging, FeverAgingMult;
        public double[] Cost0 = new double[Forms.Count];
        public double CostR, LightBase;
        public double[] LightW = new double[Forms.Count];
        public double LightPerForm;
        public double[] StartForms = new double[Forms.Count];
        public double UnlockForms;
        public double Haze, Fever, Scorch;
        public double HeatPenalty, TauH, RadiatorK, ScorchFuse;
        public int TensionCap;
        public double TensionRegenS, ThreadBonus, ThreadHalfLife, ThreadAccel, AccelHeat, Resonance;
        public double SelfWeaveStrength, DuskHeat, DuskRamp, RdCool, OfflineScale, AutobuyInterval;
        public double ConstantsC0;
        public bool AutoCoolBasic, DirectedCoolPresent;
        public double AlphaScar, AlphaKnotHeat, AutoSeed, ConstantsExp, IdleAfter;
        public int KnotTension;
        public double KnotBonus, KnotHeat, KnotHalfLife, KnotSafeH, KnotCutH, SkipLeak;
        public double AnomalyLam, AnomalyReward, AttuneFirst, AttuneStep;
        public double FlareEvery, FlareLen, FlareStrength;
        public double AlphaK, AlphaHeat, GravK, GravAging;
        public double ArrowFrom, ArrowTo;
        public double EmberGain, EmberPeak, EmberWidth;
        /// <summary>PROVISIONAL rules for Supernovae, Vents, the comet and Black Holes (design gap Q3).</summary>
        public bool Beats;
        public double SnAgingMult, VentCool, CometEpochs, BhK, Hawking;
        /// <summary>PROVISIONAL tap boost (Martin 2026-12-08): stirring a tier releases a burst of Light, then it rests.</summary>
        public double StirLight, StirCooldown;
        /// <summary>PROVISIONAL drifting light (docs/UX_Gameplay_Improvements.md step 2): guide it into a node, the tier glows.</summary>
        public double DriftEvery, DriftLife, DriftBonus, DriftHold;
        /// <summary>PROVISIONAL era crossroads (docs/UX_Gameplay_Improvements.md step 3).</summary>
        public double CrossroadsWindow;
        public List<CrossroadsDef> Crossroads = new List<CrossroadsDef>();

        /// <summary>Unlock Epoch of a named beat (tiers, threads, selforg, reddwarfs, ...).</summary>
        public double UnlockAt(string name)
        {
            foreach (var kv in Unlock)
                if (kv.Key == name) return kv.Value;
            throw new KeyNotFoundException($"unlock '{name}'");
        }

        public UniverseParams Clone()
        {
            var c = (UniverseParams)MemberwiseClone();
            c.Unlock = new List<KeyValuePair<string, double>>(Unlock);
            c.K = (double[])K.Clone();
            c.Cost0 = (double[])Cost0.Clone();
            c.LightW = (double[])LightW.Clone();
            c.StartForms = (double[])StartForms.Clone();
            return c;
        }

        public static UniverseParams FromJson(JsonObject u)
        {
            var p = new UniverseParams
            {
                LamO = u.Num("lamO"),
                Cap = u.Num("cap"), ScarCap = u.Num("scar_cap"), Dilution = u.Num("dilution"),
                Slope = u.Num("slope"), Aging = u.Num("aging"), FeverAgingMult = u.Num("fever_aging_mult"),
                CostR = u.Num("cost_r"), LightBase = u.Num("light_base"), LightPerForm = u.Num("light_per_form"),
                UnlockForms = u.Num("unlock_forms"),
                HeatPenalty = u.Num("heat_penalty"), TauH = u.Num("tau_h"), RadiatorK = u.Num("radiator_k"),
                ScorchFuse = u.Num("scorch_fuse"), TensionCap = u.Int("tension_cap"),
                TensionRegenS = u.Num("tension_regen_s"), ThreadBonus = u.Num("thread_bonus"),
                ThreadHalfLife = u.Num("thread_half_life"), ThreadAccel = u.Num("thread_accel"),
                AccelHeat = u.Num("accel_heat"), Resonance = u.Num("resonance"),
                SelfWeaveStrength = u.Num("self_weave_strength"), DuskHeat = u.Num("dusk_heat"),
                DuskRamp = u.Num("dusk_ramp"), RdCool = u.Num("rd_cool"), OfflineScale = u.Num("offline_scale"),
                AutobuyInterval = u.Num("autobuy_interval"), ConstantsC0 = u.Num("constants_c0"),
                AutoCoolBasic = u.Bool("auto_cool_basic"), DirectedCoolPresent = u.Bool("directed_cool_present"),
                AlphaScar = u.Num("alpha_scar"), AlphaKnotHeat = u.Num("alpha_knot_heat"),
                AutoSeed = u.Num("auto_seed"), ConstantsExp = u.Num("constants_exp"), IdleAfter = u.Num("idle_after"),
                KnotTension = u.Int("knot_tension"), KnotBonus = u.Num("knot_bonus"), KnotHeat = u.Num("knot_heat"),
                KnotHalfLife = u.Num("knot_half_life"), KnotSafeH = u.Num("knot_safe_h"), KnotCutH = u.Num("knot_cut_h"),
                SkipLeak = u.Num("skip_leak"), AnomalyLam = u.Num("anomaly_lam"), AnomalyReward = u.Num("anomaly_reward"),
                AttuneFirst = u.Num("attune_first"), AttuneStep = u.Num("attune_step"),
                FlareEvery = u.Num("flare_every"), FlareLen = u.Num("flare_len"), FlareStrength = u.Num("flare_strength"),
                AlphaK = u.Num("alpha_k"), AlphaHeat = u.Num("alpha_heat"), GravK = u.Num("grav_k"),
                GravAging = u.Num("grav_aging"),
                EmberGain = u.Num("ember_gain"), EmberPeak = u.Num("ember_peak"), EmberWidth = u.Num("ember_width"),
                Beats = u.Bool("beats"), SnAgingMult = u.Num("sn_aging_mult", 1.0), VentCool = u.Num("vent_cool", 0.0),
                CometEpochs = u.Num("comet_epochs", 0.0), BhK = u.Num("bh_k", 0.0), Hawking = u.Num("hawking", 0.0),
                StirLight = u.Num("stir_light", 0.0), StirCooldown = u.Num("stir_cooldown", 20.0),
                DriftEvery = u.Num("drift_every", 90.0), DriftLife = u.Num("drift_life", 40.0),
                DriftBonus = u.Num("drift_bonus", 0.0), DriftHold = u.Num("drift_hold", 0.0),
                CrossroadsWindow = u.Num("crossroads_window", 4.0),
            };
            if (u.Has("crossroads"))
                foreach (var x in u.Arr("crossroads")) p.Crossroads.Add(CrossroadsDef.FromJson((JsonObject)x));
            var unlock = u.Obj("unlock");
            foreach (var k in unlock.Keys) p.Unlock.Add(new KeyValuePair<string, double>(k, unlock.Num(k)));
            FormTable(u.Obj("k"), p.K);
            FormTable(u.Obj("cost0"), p.Cost0);
            FormTable(u.Obj("light_w"), p.LightW);
            FormTable(u.Obj("start_forms"), p.StartForms);
            var lines = u.Obj("lines");
            p.Haze = lines.Num("haze"); p.Fever = lines.Num("fever"); p.Scorch = lines.Num("scorch");
            var arrow = u.Arr("arrow_window");
            p.ArrowFrom = Convert.ToDouble(arrow[0]); p.ArrowTo = Convert.ToDouble(arrow[1]);
            return p;
        }

        /// <summary>Applies a Python-style parameter override (the ±20 % sweep uses these keys).</summary>
        public UniverseParams With(string key, double value)
        {
            var c = Clone();
            switch (key)
            {
                case "constants_exp": c.ConstantsExp = value; break;
                case "dilution": c.Dilution = value; break;
                case "dusk_heat": c.DuskHeat = value; break;
                case "aging": c.Aging = value; break;
                case "knot_heat": c.KnotHeat = value; break;
                case "accel_heat": c.AccelHeat = value; break;
                case "thread_bonus": c.ThreadBonus = value; break;
                case "radiator_k": c.RadiatorK = value; break;
                case "skip_leak": c.SkipLeak = value; break;
                case "attune_first": c.AttuneFirst = value; break;
                default: throw new ArgumentException($"override '{key}' not supported");
            }
            return c;
        }

        static void FormTable(JsonObject o, double[] into)
        {
            foreach (var k in o.Keys) into[(int)Forms.Parse(k)] = o.Num(k);
        }
    }

    /// <summary>PROVISIONAL: one era crossroads, two laws to choose from (balance.json "crossroads").</summary>
    public sealed class CrossroadsDef
    {
        public double At;
        public string Name;
        public List<LawDef> Options = new List<LawDef>();

        public static CrossroadsDef FromJson(JsonObject o)
        {
            var c = new CrossroadsDef { At = o.Num("at"), Name = o.Str("name") };
            foreach (var x in o.Arr("options")) c.Options.Add(LawDef.FromJson((JsonObject)x));
            return c;
        }
    }

    /// <summary>PROVISIONAL: a law's effect for the rest of the universe (multipliers, capture above the cap, heat).</summary>
    public sealed class LawDef
    {
        public string Id, Name, Line;
        public List<KeyValuePair<Form, double>> K = new List<KeyValuePair<Form, double>>(), Bonus = new List<KeyValuePair<Form, double>>();
        public double Thread = 1.0, Light = 1.0, Aging = 1.0, Dusk = 1.0, Heat;

        public static LawDef FromJson(JsonObject o)
        {
            var l = new LawDef { Id = o.Str("id"), Name = o.Str("name"), Line = o.Has("line") ? o.Str("line") : "" };
            var fx = o.Obj("effect");
            foreach (var key in fx.Keys)
                switch (key)
                {
                    case "k": foreach (var t in fx.Obj("k").Keys) l.K.Add(new KeyValuePair<Form, double>(Forms.Parse(t), fx.Obj("k").Num(t))); break;
                    case "bonus": foreach (var t in fx.Obj("bonus").Keys) l.Bonus.Add(new KeyValuePair<Form, double>(Forms.Parse(t), fx.Obj("bonus").Num(t))); break;
                    case "thread": l.Thread = fx.Num(key); break;
                    case "light": l.Light = fx.Num(key); break;
                    case "aging": l.Aging = fx.Num(key); break;
                    case "dusk": l.Dusk = fx.Num(key); break;
                    case "heat": l.Heat = fx.Num(key); break;
                    default: throw new FormatException($"law '{l.Id}': unknown effect '{key}'");
                }
            return l;
        }
    }
}
