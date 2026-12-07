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

        /// <summary>Sets one key of a setup dict (an Invariant's effect, a preset, a test case).</summary>
        public void Set(string key, object value)
        {
            double Num() => Convert.ToDouble(value, System.Globalization.CultureInfo.InvariantCulture);
            bool Flag() => value is bool b ? b : throw new FormatException($"setup key '{key}' wants true/false");
            int Int() => checked((int)Num());
            switch (key)
            {
                case "lam_mult": LamMult = Num(); break;
                case "k_mult": KMult = Num(); break;
                case "scars": Scars = Int(); break;
                case "line_shift": LineShift = Num(); break;
                case "offline_scale": OfflineScale = Num(); break;
                case "extra_tension": ExtraTension = Int(); break;
                case "start_forms":
                    var sf = (JsonObject)value;
                    foreach (var f in sf.Keys) StartForms[(int)Forms.Parse(f)] += sf.Num(f);
                    break;
                case "minds": Minds = Flag(); break;
                case "knots": Knots = Flag(); break;
                case "archives": Archives = Flag(); break;
                case "directed_auto": DirectedAuto = Flag(); break;
                case "self_weave": SelfWeave = Flag(); break;
                case "auto_from_start": AutoFromStart = Flag(); break;
                case "time_flow": TimeFlow = Flag(); break;
                case "order0": Order0 = Num(); break;
                case "alpha": Alpha = Num(); break;
                case "grav": Grav = Num(); break;
                case "dim": Dim = Int(); break;
                case "cold_dusk": ColdDusk = Flag(); break;
                case "cap_mult": CapMult = Num(); break;
                case "ember": Ember = Flag(); break;
                case "arrow": Arrow = Flag(); break;
                case "memory_carry": MemoryCarry = Num(); break;
                default: throw new FormatException($"unknown setup key '{key}'");
            }
        }

        public UniverseSetup Clone()
        {
            var c = (UniverseSetup)MemberwiseClone();
            c.StartForms = (double[])StartForms.Clone();
            return c;
        }

        /// <summary>
        /// Canonical text of everything that decides an unattended universe's outcome: the Ashfall
        /// cache key (with the balance version). Two setups with the same key end the same way.
        /// </summary>
        public string Key()
        {
            string R(double x) => x.ToString("R", System.Globalization.CultureInfo.InvariantCulture);
            var sb = new System.Text.StringBuilder();
            sb.Append(R(LamMult)).Append('|').Append(R(KMult)).Append('|').Append(Scars).Append('|')
              .Append(R(LineShift)).Append('|').Append(OfflineScale.HasValue ? R(OfflineScale.Value) : "-").Append('|')
              .Append(ExtraTension).Append('|');
            foreach (var f in StartForms) sb.Append(R(f)).Append(',');
            sb.Append('|').Append(Minds ? 1 : 0).Append(Knots ? 1 : 0).Append(Archives ? 1 : 0)
              .Append(DirectedAuto ? 1 : 0).Append(SelfWeave ? 1 : 0).Append(AutoFromStart ? 1 : 0)
              .Append(TimeFlow ? 1 : 0).Append(ColdDusk ? 1 : 0).Append(Ember ? 1 : 0).Append(Arrow ? 1 : 0)
              .Append('|').Append(R(Order0)).Append('|').Append(R(Alpha)).Append('|').Append(R(Grav))
              .Append('|').Append(Dim).Append('|').Append(R(CapMult)).Append('|').Append(R(MemoryCarry));
            return sb.ToString();
        }

        /// <summary>Writes every field as a setup dict (save files, Observatory entries).</summary>
        public JsonObject ToJson()
        {
            var o = new JsonObject();
            o["lam_mult"] = LamMult; o["k_mult"] = KMult; o["scars"] = Scars; o["line_shift"] = LineShift;
            if (OfflineScale.HasValue) o["offline_scale"] = OfflineScale.Value;
            o["extra_tension"] = ExtraTension;
            var sf = new JsonObject();
            for (int i = 0; i < StartForms.Length; i++) if (StartForms[i] != 0) sf[Forms.Keys[i]] = StartForms[i];
            o["start_forms"] = sf;
            o["minds"] = Minds; o["knots"] = Knots; o["archives"] = Archives; o["directed_auto"] = DirectedAuto;
            o["self_weave"] = SelfWeave; o["auto_from_start"] = AutoFromStart; o["time_flow"] = TimeFlow;
            o["order0"] = Order0; o["alpha"] = Alpha; o["grav"] = Grav; o["dim"] = Dim; o["cold_dusk"] = ColdDusk;
            o["cap_mult"] = CapMult; o["ember"] = Ember; o["arrow"] = Arrow; o["memory_carry"] = MemoryCarry;
            return o;
        }

        /// <summary>Reads a setup dict as balance_sim.py writes it. Unknown keys are an error.</summary>
        public static UniverseSetup FromJson(JsonObject o)
        {
            var s = new UniverseSetup();
            if (o == null) return s;
            foreach (var key in o.Keys) s.Set(key, o[key]);
            return s;
        }
    }
}
