using System;
using System.Collections.Generic;
using Entropile.Core.Balance;
using Entropile.Core.Universe;
using Entropile.Core.Util;

namespace Entropile.Meta
{
    /// <summary>
    /// The rules between universes (concept 5.10–5.13): which setup a Big Bang starts with, what a
    /// Heat Death pays, how Scars heal, what a universe weighs on the Cosmos track, and inscribing.
    /// A port of journey_setup() and the bookkeeping of simulate_journey() in balance_sim.py.
    /// </summary>
    public sealed class JourneyRules
    {
        public readonly BalanceConfig Balance;
        public readonly JourneyConfig Config;
        public readonly AshfallCache Ashfall;

        public JourneyRules(BalanceConfig balance, JourneyConfig config = null, AshfallCache ashfall = null)
        {
            Balance = balance;
            Config = config ?? JourneyConfig.From(balance);
            Ashfall = ashfall ?? new AshfallCache(balance);
        }

        /// <summary>Tuning steps the budget buys: T = log2(1 + budget/100), never saturating.</summary>
        public static double TuningStrength(double budget) => PyMath.Log2(1 + Math.Max(budget, 0) / 100);

        /// <summary>Steps shown on the Big Bang screen (Q1: whole or tenths).</summary>
        public double TuningStepsFor(double budget)
        {
            double t = TuningStrength(budget);
            return Config.TuningSteps == TuningSteps.Whole ? Math.Floor(t) : PyMath.Round(t, 1);
        }

        public double CostMult(JourneyState s) => s.Cosmos == 2 ? Config.AfterlightCostMult : 1.0;

        /// <summary>The next universe's setup and its Constants multiplier (Braid).</summary>
        public UniverseSetup BuildSetup(JourneyState s, out double constantsMult)
        {
            var setup = new UniverseSetup { Scars = s.Scars, AutoFromStart = !s.First, TimeFlow = !s.First };
            constantsMult = 1.0;
            foreach (var inv in Config.Invariants)
            {
                if (!s.Inscribed.Contains(inv.Name)) continue;
                foreach (var key in inv.Effect.Keys)
                {
                    switch (key)
                    {
                        case "constants_mult": constantsMult = inv.Effect.Num(key); break;
                        case "dimensions": setup.Dim = s.Dimension; break;
                        case "memory": setup.MemoryCarry = PyMath.Round(0.05 * s.PrevMeaning, 2); break;
                        default: setup.Set(key, inv.Effect[key]); break;
                    }
                }
            }
            if (s.FirstLaw != null && s.FirstLaw.Count > 0)
                setup.MemoryCarry += FirstLawCarry(s);   // PROVISIONAL: the first law (Config.FirstLawCarry)
            double t = TuningStepsFor(s.Budget);
            setup.Alpha = setup.Grav = t / 2;            // balanced tuning (extremes lose 3-7 %)
            setup.Order0 = 120.0 * (1 + Config.SizePerInvariant * s.Inscribed.Count);
            if (s.Cosmos == 2)
            {
                setup.CapMult = Config.AfterlightCapMult;
                setup.LineShift = setup.LineShift + Config.AfterlightLineShift;
                setup.Ember = true;
            }
            return setup;
        }

        /// <summary>What the first law carries into every universe (Meaning already made at the Big Bang).</summary>
        public double FirstLawCarry(JourneyState s) =>
            s.FirstLaw == null || s.FirstLaw.Count == 0 ? 0 : PyMath.Round(Config.FirstLawCarry * s.FirstLawMeaning, 2);

        /// <summary>
        /// Books a Heat Death: Constants into the budget, Scars (new ones, or one healed per real
        /// day with a clean shaped universe), the Cosmos weight against the unattended baseline.
        /// </summary>
        public UniverseRecord HeatDeath(JourneyState s, UniverseSetup setup, double constantsMult, UniverseResult r,
                                        double nowAbs, double dtAway)
        {
            double earned = r.Constants * constantsMult;
            s.Budget += earned;
            int dnow = (int)Math.Floor(nowAbs / 86400);
            if (r.NewScars != 0)
                s.Scars = Math.Min(3, s.Scars + r.NewScars);
            else if (r.Shaped && s.Scars != 0 && dnow > s.LastHealDay)
            {
                s.Scars -= 1;
                s.LastHealDay = dnow;
            }
            double m0 = r.Shaped ? Ashfall.Get(setup, dtAway).Meaning : r.Meaning;
            double w = r.Shaped
                ? Config.UnshapedWeight + (1 - Config.UnshapedWeight) * Math.Min(1.0, Math.Max(0.0, r.Meaning / m0 - 1) / Config.ShapeRef)
                : Config.UnshapedWeight;
            var rec = new UniverseRecord
            {
                Day = (nowAbs - Config.InstallT) / 86400, Meaning = r.Meaning, Shaped = r.Shaped, W = w, M0 = m0,
                Size = r.Size, Fever = r.FeverSeen, Present = r.Present, Constants = earned,
                Extinctions = r.Extinctions.Count, Scars = s.Scars, NewScars = r.NewScars,
            };
            return rec;
        }

        /// <summary>How many Invariants the player may hold now (free tier until the unlock).</summary>
        public int InscribeLimit(JourneyState s) => s.Paid && s.OfferOk ? Config.Invariants.Count : Config.FreeInvariants;

        /// <summary>The player's command: inscribe one Invariant from the budget.</summary>
        public bool Inscribe(JourneyState s, string name)
        {
            int idx = Config.Invariants.FindIndex(i => i.Name == name);
            if (idx < 0 || idx >= InscribeLimit(s) || s.Inscribed.Contains(name)) return false;
            double cost = Config.Invariants[idx].Cost * CostMult(s);
            if (s.Budget < cost) return false;
            s.Inscribed.Add(name);
            s.Budget -= cost;
            return true;
        }

        /// <summary>The player's command: this Invariant comes next, inscribed while away once affordable.</summary>
        public bool Queue(JourneyState s, string name)
        {
            if (name != null && (Config.Invariant(name) == null || s.Inscribed.Contains(name))) return false;
            s.Queued = name;
            return true;
        }

        /// <summary>A Heat Death nobody watched: inscribe the queued Invariant if the budget covers it.</summary>
        public bool InscribeQueued(JourneyState s)
        {
            if (s.Queued == null || !Inscribe(s, s.Queued)) return false;
            s.Queued = null;
            return true;
        }

        /// <summary>
        /// Cosmos weights: shaped universes weigh by the Meaning the player added; on each return the
        /// best Ashfall universe since the last shaped one is witnessed (weight 1).
        /// </summary>
        public static double[] CosmosWeights(IReadOnlyList<UniverseRecord> recs)
        {
            var w = new double[recs.Count];
            for (int i = 0; i < recs.Count; i++) w[i] = recs[i].W;
            var pending = new List<int>();
            for (int i = 0; i < recs.Count; i++)
            {
                if (recs[i].Shaped)
                {
                    if (pending.Count > 0)
                    {
                        int best = pending[0];
                        foreach (var j in pending) if (recs[j].Meaning > recs[best].Meaning) best = j;
                        w[best] = 1.0;
                    }
                    pending.Clear();
                }
                else pending.Add(i);
            }
            return w;
        }

        /// <summary>Clarity (0–100 %) after each universe on the Cosmos track.</summary>
        public static List<(double day, double clarity)> ClarityCurve(IReadOnlyList<UniverseRecord> recs, double c)
        {
            var w = CosmosWeights(recs);
            var outp = new List<(double, double)>();
            double cosmic = 0.0;
            for (int i = 0; i < recs.Count; i++)
            {
                cosmic = Math.Min(120.0, cosmic + c * w[i] * recs[i].Size * recs[i].Meaning);
                outp.Add((recs[i].Day, cosmic / 120 * 100));
            }
            return outp;
        }

        public static double? DayReaching(List<(double day, double clarity)> curve, double pct)
        {
            foreach (var (day, cl) in curve) if (cl >= pct - 1e-9) return day;
            return null;
        }
    }
}
