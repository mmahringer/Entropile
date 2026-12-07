using System;
using Entropile.Core.Json;

namespace Entropile.Core.Universe
{
    /// <summary>
    /// What a universe starts with: the meta state from Invariants, tuning, Scars, size and the
    /// chosen Dimension (the <c>setup</c> dict of balance_sim.simulate). Built by Entropile.Meta at
    /// the Big Bang; immutable during the universe.
    /// </summary>
    public sealed class UniverseSetup
    {
        public double LamMult = 1.0;        // Lambda (Brief Universes: anomaly_lam)
        public double KMult = 1.0;          // capture multiplier (sensitivity sweeps)
        public int Scars;                   // Heat Scars carried in (0-3)
        public double LineShift;            // Thermal Inertia (+) / Afterlight (-) shift of the heat lines
        public double? OfflineScale;        // Deep Time; null = balance default
        public int ExtraTension;            // Wider Weave
        public double[] StartForms = new double[Forms.Count];   // Stellar Nurseries
        public bool Minds, Knots, Archives;
        public bool DirectedAuto, SelfWeave, AutoFromStart, TimeFlow;
        public double Order0 = 120.0;       // universe size: 10^Order0 Order
        public double Alpha, Grav;          // tuning steps (concept 5.10)
        public int Dim = 3;                 // Dimensions: 2, 3 or 4
        public bool ColdDusk;               // variant law
        public double CapMult = 1.0;        // Afterlight
        public bool Ember;                  // Cosmos II "Ember": heat feeds Light
        public bool Arrow;                  // Arrow of Time reversal window
        public double MemoryCarry;          // Conservation of Memory

        /// <summary>Reads a setup dict as balance_sim.py writes it. Unknown keys are an error.</summary>
        public static UniverseSetup FromJson(JsonObject o)
        {
            var s = new UniverseSetup();
            if (o == null) return s;
            foreach (var key in o.Keys)
            {
                switch (key)
                {
                    case "lam_mult": s.LamMult = o.Num(key); break;
                    case "k_mult": s.KMult = o.Num(key); break;
                    case "scars": s.Scars = o.Int(key); break;
                    case "line_shift": s.LineShift = o.Num(key); break;
                    case "offline_scale": s.OfflineScale = o.Num(key); break;
                    case "extra_tension": s.ExtraTension = o.Int(key); break;
                    case "start_forms":
                        var sf = o.Obj(key);
                        foreach (var f in sf.Keys) s.StartForms[(int)Forms.Parse(f)] += sf.Num(f);
                        break;
                    case "minds": s.Minds = o.Bool(key); break;
                    case "knots": s.Knots = o.Bool(key); break;
                    case "archives": s.Archives = o.Bool(key); break;
                    case "directed_auto": s.DirectedAuto = o.Bool(key); break;
                    case "self_weave": s.SelfWeave = o.Bool(key); break;
                    case "auto_from_start": s.AutoFromStart = o.Bool(key); break;
                    case "time_flow": s.TimeFlow = o.Bool(key); break;
                    case "order0": s.Order0 = o.Num(key); break;
                    case "alpha": s.Alpha = o.Num(key); break;
                    case "grav": s.Grav = o.Num(key); break;
                    case "dim": s.Dim = o.Int(key); break;
                    case "cold_dusk": s.ColdDusk = o.Bool(key); break;
                    case "cap_mult": s.CapMult = o.Num(key); break;
                    case "ember": s.Ember = o.Bool(key); break;
                    case "arrow": s.Arrow = o.Bool(key); break;
                    case "memory_carry": s.MemoryCarry = o.Num(key); break;
                    default: throw new FormatException($"unknown setup key '{key}'");
                }
            }
            return s;
        }
    }
}
