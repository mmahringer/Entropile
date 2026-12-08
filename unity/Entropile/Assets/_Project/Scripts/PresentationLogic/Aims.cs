using System;
using System.Collections.Generic;
using Entropile.Core.Json;
using Entropile.Core.Universe;

namespace Entropile.PresentationLogic
{
    /// <summary>One aim of the pool: its id, the words the player sees, and what it needs to be offered.</summary>
    public sealed class AimDef
    {
        public string Id, Name, Hint;
        public bool NeedsMinds, NeedsKnots, NeedsBest;
    }

    /// <summary>What the aims read from the running universe (one frame).</summary>
    public struct AimView
    {
        public double Epoch;
        public bool Ended;
        public double Meaning;
        /// <summary>Share of the flux reaching Life, and Minds.</summary>
        public double LifeShare, MindShare;
        /// <summary>The longest Thread that follows the cascade order (tiers in a row).</summary>
        public int LongestResonant;
        /// <summary>A Thread was woven in this frame while a Flare was open.</summary>
        public bool WovenInFlare;
        /// <summary>A Knot was tied in this frame while the Temperature was under the Haze line.</summary>
        public bool KnotTiedCool;
        /// <summary>The fewest Forms in any live cascade tier, and how many tiers are live.</summary>
        public double MinFormsLive;
        public int LiveTiers;
        public bool Fever;
        /// <summary>A tier glows from a guided drifting light (PROVISIONAL, step 2).</summary>
        public bool Glowing;
    }

    /// <summary>
    /// PROVISIONAL (docs/UX_Gameplay_Improvements.md, step 1): three small aims per universe. They are short-term
    /// goals and something to be proud of; they pay nothing, never expire on a clock and never reach the core, so
    /// balance and parity are untouched. Picked by the universe's number from the aims this universe can offer.
    /// Saved in the Archive settings (key "aims") so a restart keeps what was met.
    /// </summary>
    public sealed class Aims
    {
        public const string Key = "aims";
        public const int PerUniverse = 3;
        public const double EarlyLifeEpoch = 96, FullFlowShare = 0.9, MindShareAim = 0.05, WideForms = 25, DuskEpoch = 40;

        public static readonly AimDef[] Pool =
        {
            new AimDef { Id = "full_flow", Name = "nine tenths to life", Hint = "90 % of the flux reaches Life" },
            new AimDef { Id = "resonant", Name = "a resonant chain", Hint = "a Thread through three tiers in a row" },
            new AimDef { Id = "flare", Name = "caught a flare", Hint = "weave while a node flares" },
            new AimDef { Id = "wide", Name = "no tier starving", Hint = "25 Forms in every live tier" },
            new AimDef { Id = "cool_dusk", Name = "a cool dusk", Hint = "no Fever in the Long Dusk" },
            new AimDef { Id = "early_life", Name = "life early", Hint = "half the flux reaches Life before Epoch 96" },
            new AimDef { Id = "drift", Name = "a guided light", Hint = "drag a drifting light into a node" },
            new AimDef { Id = "best", Name = "beyond your best", Hint = "more Meaning than any universe before", NeedsBest = true },
            new AimDef { Id = "minds", Name = "a thinking sky", Hint = "Minds hold 5 % of the flux", NeedsMinds = true },
            new AimDef { Id = "over", Name = "more than it held", Hint = "Meaning above 100 %", NeedsMinds = true },
            new AimDef { Id = "cool_knot", Name = "a cool knot", Hint = "tie a Knot under the Haze line", NeedsKnots = true },
        };

        public static AimDef Def(string id)
        {
            foreach (var d in Pool) if (d.Id == id) return d;
            return null;
        }

        public int Universe { get; private set; } = -1;
        public double Best { get; private set; } = double.NaN;
        readonly List<string> _picked = new List<string>();
        readonly HashSet<string> _met = new HashSet<string>();
        bool _duskFever;

        public IReadOnlyList<string> Picked => _picked;
        public bool IsMet(string id) => _met.Contains(id);
        public int MetCount { get { int n = 0; foreach (var id in _picked) if (_met.Contains(id)) n++; return n; } }

        /// <summary>
        /// Picks the aims for universe <paramref name="universe"/> (deterministic), unless they are already picked for
        /// it. <paramref name="best"/> is the best Meaning of earlier universes (NaN if none).
        /// </summary>
        public bool Begin(int universe, bool minds, bool knots, double best)
        {
            if (universe == Universe && _picked.Count > 0) return false;
            Universe = universe;
            Best = best;
            _picked.Clear();
            _met.Clear();
            _duskFever = false;
            var open = new List<AimDef>();
            foreach (var d in Pool)
                if ((!d.NeedsMinds || minds) && (!d.NeedsKnots || knots) && (!d.NeedsBest || !double.IsNaN(best))) open.Add(d);
            // a new feature's aim first: the first universe that has it offers it
            var rng = new Random(unchecked(universe * 7919 + 17));
            for (int i = open.Count - 1; i > 0; i--) { int j = rng.Next(i + 1); var t = open[i]; open[i] = open[j]; open[j] = t; }
            open.Sort((a, b) => Rank(b, minds, knots).CompareTo(Rank(a, minds, knots)));
            for (int i = 0; i < open.Count && _picked.Count < PerUniverse; i++) _picked.Add(open[i].Id);
            return true;
        }

        /// <summary>Tests and debug tools: these aims for this universe, nothing met yet.</summary>
        public void Force(int universe, double best, params string[] ids)
        {
            Universe = universe;
            Best = best;
            _picked.Clear();
            _met.Clear();
            _duskFever = false;
            foreach (var id in ids) if (Def(id) != null) _picked.Add(id);
        }

        static int Rank(AimDef d, bool minds, bool knots) => (d.NeedsMinds && minds) || (d.NeedsKnots && knots) ? 1 : 0;

        /// <summary>Reads one frame; returns the aims met in it (in pick order).</summary>
        public List<string> Update(AimView v)
        {
            var now = new List<string>();
            if (v.Epoch <= DuskEpoch && v.Fever) _duskFever = true;
            foreach (var id in _picked)
            {
                if (_met.Contains(id) || !Check(id, v)) continue;
                _met.Add(id);
                now.Add(id);
            }
            return now;
        }

        bool Check(string id, AimView v)
        {
            switch (id)
            {
                case "full_flow": return v.LifeShare >= FullFlowShare;
                case "resonant": return v.LongestResonant >= 3;
                case "flare": return v.WovenInFlare;
                case "wide": return v.LiveTiers >= 2 && v.MinFormsLive >= WideForms;
                case "cool_dusk": return v.Ended && !_duskFever;
                case "early_life": return v.Epoch >= EarlyLifeEpoch && v.LifeShare >= 0.5;
                case "best": return !double.IsNaN(Best) && v.Meaning > Best;
                case "minds": return v.MindShare >= MindShareAim;
                case "over": return v.Meaning > 1.0;
                case "cool_knot": return v.KnotTiedCool;
                case "drift": return v.Glowing;
                default: return false;
            }
        }

        /// <summary>The aims view of a running universe; the caller tracks the frame-to-frame events.</summary>
        public static AimView View(UniverseSim sim, bool wovenInFlare, bool knotTiedCool)
        {
            var live = sim.LiveTiers();
            double min = double.PositiveInfinity;
            foreach (var t in live) min = Math.Min(min, sim.FormsOf(t));
            var tiers = sim.Tiers;
            bool glowing = false;
            foreach (var t in live) if (sim.GlowLeft(t) > 0) glowing = true;
            int longest = 0;
            foreach (var th in sim.Threads)
                if (!th.Vent && InOrder(th.Tiers, tiers)) longest = Math.Max(longest, th.Tiers.Length);
            return new AimView
            {
                Epoch = sim.Epoch,
                Ended = sim.Ended,
                Meaning = sim.MeaningSoFar,
                LifeShare = sim.ShareOf(Form.L),
                MindShare = sim.ShareOf(Form.M),
                LongestResonant = longest,
                WovenInFlare = wovenInFlare,
                KnotTiedCool = knotTiedCool,
                MinFormsLive = live.Count == 0 ? 0 : min,
                LiveTiers = live.Count,
                Fever = sim.Heat >= sim.FeverLine,
                Glowing = glowing,
            };
        }

        /// <summary>A chain that follows the cascade order with no tier skipped.</summary>
        public static bool InOrder(Form[] chain, IReadOnlyList<Form> tiers)
        {
            if (chain == null || chain.Length < 2) return false;
            int at = -1;
            for (int i = 0; i < tiers.Count; i++) if (tiers[i] == chain[0]) { at = i; break; }
            if (at < 0) return false;
            for (int k = 1; k < chain.Length; k++)
                if (at + k >= tiers.Count || tiers[at + k] != chain[k]) return false;
            return true;
        }

        /// <summary>"2 of 3 aims · a resonant chain, a cool dusk".</summary>
        public string Summary()
        {
            if (_picked.Count == 0) return "";
            var names = new List<string>();
            foreach (var id in _picked) if (_met.Contains(id)) names.Add(Def(id)?.Name ?? id);
            string head = $"{names.Count} of {_picked.Count} aims";
            return names.Count == 0 ? head : head + " · " + string.Join(", ", names);
        }

        // ---- save (Archive settings) ---------------------------------------------------------------
        public void WriteTo(JsonObject settings)
        {
            var o = new JsonObject();
            o["universe"] = (double)Universe;
            o["best"] = double.IsNaN(Best) ? -1.0 : Best;
            var picked = new List<object>();
            foreach (var id in _picked) picked.Add(id);
            var met = new List<object>();
            foreach (var id in _picked) if (_met.Contains(id)) met.Add(id);
            o["picked"] = picked;
            o["met"] = met;
            o["dusk_fever"] = _duskFever;
            settings[Key] = o;
        }

        public static Aims From(JsonObject settings)
        {
            var a = new Aims();
            if (settings == null || !settings.Has(Key) || !(settings[Key] is JsonObject o)) return a;
            try
            {
                a.Universe = (int)o.Num("universe");
                double best = o.Num("best");
                a.Best = best < 0 ? double.NaN : best;
                foreach (var x in o.Arr("picked")) if (x is string s && Def(s) != null) a._picked.Add(s);
                foreach (var x in o.Arr("met")) if (x is string s) a._met.Add(s);
                a._duskFever = o.Bool("dusk_fever");
            }
            catch (Exception) { return new Aims(); }   // an old or damaged entry: new aims at the next universe
            return a;
        }
    }
}
