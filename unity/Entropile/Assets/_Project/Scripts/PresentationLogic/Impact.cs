using System;
using System.Collections.Generic;
using Entropile.Core.Json;
using Entropile.Core.Universe;

namespace Entropile.PresentationLogic
{
    public enum ImpactKind
    {
        Bought,            // a Form the player bought by hand
        AutoBought,        // a Form Self-Organization bought
        Stirred,           // a tap released a burst of Light (Value = Light)
        Resting,           // a tap on a resting tier (Value = seconds until it is ready)
        Woven,             // a Thread by hand (Value = its length)
        Knotted,
        FormMilestone,     // a tier reached a round number of Forms (Value = the number)
        MeaningMilestone,  // Meaning passed a round share (Value = the share)
    }

    public struct ImpactEvent
    {
        public ImpactKind Kind;
        public Form Tier;
        public double Value;
        public ImpactEvent(ImpactKind kind, Form tier, double value) { Kind = kind; Tier = tier; Value = value; }
    }

    /// <summary>
    /// What the player built in this universe (the "Your universe" sheet): Forms by hand, Threads, Knots,
    /// stirs, the Meaning curve by Epoch, milestones reached. Kept in the save's Archive settings so it survives
    /// a restart; a new universe starts a new log. Presentation only: nothing here changes the universe.
    /// </summary>
    public sealed class CreationLog
    {
        public const string Key = "creation";
        public int Universe = -1;                 // the universe number this log belongs to
        public readonly int[] Bought = new int[Forms.Count];
        public int AutoBought, Woven, Knots, LongestChain, Stirs;
        public double StirLight, PeakLightRate;
        /// <summary>Meaning (share) at each whole Epoch passed, from the Big Bang on: index 0 = Epoch 119.</summary>
        public readonly List<double> MeaningByEpoch = new List<double>();
        public readonly HashSet<string> Milestones = new HashSet<string>();

        public int BoughtByHand { get { int n = 0; foreach (var b in Bought) n += b; return n; } }

        public void Reset(int universe)
        {
            Universe = universe;
            Array.Clear(Bought, 0, Bought.Length);
            AutoBought = Woven = Knots = LongestChain = Stirs = 0;
            StirLight = PeakLightRate = 0;
            MeaningByEpoch.Clear();
            Milestones.Clear();
        }

        public void WriteTo(JsonObject settings)
        {
            var o = new JsonObject();
            o["universe"] = (double)Universe;
            var b = new List<object>();
            foreach (var x in Bought) b.Add((double)x);
            o["bought"] = b;
            o["auto"] = (double)AutoBought; o["woven"] = (double)Woven; o["knots"] = (double)Knots;
            o["chain"] = (double)LongestChain; o["stirs"] = (double)Stirs;
            o["stir_light"] = StirLight; o["peak_rate"] = PeakLightRate;
            var m = new List<object>();
            foreach (var x in MeaningByEpoch) m.Add(Math.Round(x, 5));
            o["meaning"] = m;
            var ms = new List<string>(Milestones);
            ms.Sort(StringComparer.Ordinal);
            o["milestones"] = string.Join(",", ms);
            settings[Key] = o;
        }

        public static CreationLog From(JsonObject settings)
        {
            var log = new CreationLog();
            if (settings == null || !settings.Has(Key) || !(settings[Key] is JsonObject o)) return log;
            try
            {
                log.Universe = (int)o.Num("universe", -1);
                var b = o.Arr("bought");
                for (int i = 0; i < b.Count && i < log.Bought.Length; i++) log.Bought[i] = (int)Convert.ToDouble(b[i]);
                log.AutoBought = (int)o.Num("auto", 0); log.Woven = (int)o.Num("woven", 0); log.Knots = (int)o.Num("knots", 0);
                log.LongestChain = (int)o.Num("chain", 0); log.Stirs = (int)o.Num("stirs", 0);
                log.StirLight = o.Num("stir_light", 0); log.PeakLightRate = o.Num("peak_rate", 0);
                foreach (var x in o.Arr("meaning")) log.MeaningByEpoch.Add(Convert.ToDouble(x));
                if (o.Has("milestones") && o["milestones"] is string s)
                    foreach (var id in s.Split(',')) if (id.Length > 0) log.Milestones.Add(id);
            }
            catch (Exception) { log.Reset(-1); }      // an old or broken entry: start a fresh log
            return log;
        }
    }

    /// <summary>
    /// Turns what happens in the universe into feedback events for the Sky (blooms, bursts, milestones) and
    /// keeps the <see cref="CreationLog"/>. The root feeds it the player's applied commands and observes the
    /// sim once per frame. Presentation only.
    /// </summary>
    public sealed class Impact
    {
        public static readonly int[] FormMilestones = { 10, 25, 50, 100, 200 };
        public static readonly double[] MeaningMilestones = { 0.05, 0.10, 0.25, 0.50, 0.75, 1.00, 1.25, 1.50, 2.00 };

        public CreationLog Log = new CreationLog();
        readonly List<ImpactEvent> _events = new List<ImpactEvent>();
        readonly double[] _last = new double[Forms.Count];
        readonly int[] _handPending = new int[Forms.Count];
        bool _seen;

        public IReadOnlyList<ImpactEvent> Pending => _events;
        public void Clear() => _events.Clear();

        /// <summary>A new universe (or a loaded one): keeps the log if it belongs to this universe.</summary>
        public void Begin(int universe, UniverseSim sim)
        {
            bool fresh = Log.Universe != universe;
            if (fresh) Log.Reset(universe);
            _seen = false;
            Array.Clear(_handPending, 0, _handPending.Length);
            _events.Clear();
            if (sim == null) return;
            Snap(sim);
            if (fresh && sim.T >= 1) MarkReached(sim);   // a universe already under way without a log: not news
        }

        /// <summary>After an absence: what happened while away is told by the return, not as a burst of blooms.</summary>
        public void Quiet(UniverseSim sim)
        {
            _events.Clear();
            Array.Clear(_handPending, 0, _handPending.Length);
            if (sim == null) { _seen = false; return; }
            Snap(sim);
            MarkReached(sim);
        }

        void MarkReached(UniverseSim sim)
        {
            foreach (var f in new[] { Form.S, Form.P, Form.L, Form.M, Form.A })
                foreach (int m in FormMilestones)
                    if (sim.FormsOf(f) >= m - 0.05) Log.Milestones.Add("f:" + f.Key() + ":" + m);
            foreach (double m in MeaningMilestones)
                if (sim.MeaningSoFar >= m) Log.Milestones.Add("m:" + m.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }

        void Snap(UniverseSim sim)
        {
            for (int i = 0; i < Forms.Count; i++) _last[i] = sim.FormsOf((Form)i);
            _seen = true;
        }

        /// <summary>A command of the player took effect (HumanPlayer.Applied).</summary>
        public void Applied(Command c, bool ok, UniverseSim sim)
        {
            switch (c)
            {
                case Command.BuyForm b when ok:
                    Log.Bought[(int)b.Form]++;
                    _handPending[(int)b.Form]++;
                    _events.Add(new ImpactEvent(ImpactKind.Bought, b.Form, sim?.FormsOf(b.Form) ?? 0));
                    break;
                case Command.Stir s:
                    if (ok)
                    {
                        Log.Stirs++;
                        Log.StirLight += s.Gained;
                        _events.Add(new ImpactEvent(ImpactKind.Stirred, s.Tier, s.Gained));
                    }
                    else _events.Add(new ImpactEvent(ImpactKind.Resting, s.Tier, sim?.StirRest(s.Tier) ?? 0));
                    break;
                case Command.WeaveChain w when ok:
                    Log.Woven++;
                    Log.LongestChain = Math.Max(Log.LongestChain, w.Tiers.Length);
                    _events.Add(new ImpactEvent(ImpactKind.Woven, w.Tiers[0], w.Tiers.Length));
                    break;
                case Command.TieKnot _ when ok:
                    Log.Knots++;
                    _events.Add(new ImpactEvent(ImpactKind.Knotted, Form.S, 0));
                    break;
            }
        }

        /// <summary>Once per frame: Self-Organization's purchases, milestones, the Meaning curve.</summary>
        public void Observe(UniverseSim sim)
        {
            if (sim == null) return;
            if (!_seen) { Snap(sim); return; }
            for (int i = 0; i < Forms.Count; i++)
            {
                var f = (Form)i;
                double now = sim.FormsOf(f);
                // aging takes a tiny share per frame; a whole Form more is a purchase
                int jumps = (int)Math.Floor(now - _last[i] + 0.05);
                if (jumps > 0)
                {
                    int auto = Math.Max(0, jumps - _handPending[i]);
                    _handPending[i] = Math.Max(0, _handPending[i] - jumps);
                    Log.AutoBought += auto;
                    for (int k = 0; k < Math.Min(auto, 3); k++) _events.Add(new ImpactEvent(ImpactKind.AutoBought, f, now));
                    if (IsCascadeTier(f))
                        foreach (int m in FormMilestones)
                            if (_last[i] < m - 0.05 && now >= m - 0.05 && Log.Milestones.Add("f:" + f.Key() + ":" + m))
                                _events.Add(new ImpactEvent(ImpactKind.FormMilestone, f, m));
                }
                _last[i] = now;
            }
            double meaning = sim.MeaningSoFar;
            foreach (double m in MeaningMilestones)
                if (meaning >= m && Log.Milestones.Add("m:" + m.ToString(System.Globalization.CultureInfo.InvariantCulture)))
                    _events.Add(new ImpactEvent(ImpactKind.MeaningMilestone, Form.L, m));
            int passed = 120 - (int)Math.Ceiling(sim.Epoch);
            while (Log.MeaningByEpoch.Count < passed && Log.MeaningByEpoch.Count < 120) Log.MeaningByEpoch.Add(meaning);
            Log.PeakLightRate = Math.Max(Log.PeakLightRate, sim.LightRate);
        }

        static bool IsCascadeTier(Form f) => f == Form.S || f == Form.P || f == Form.L || f == Form.M || f == Form.A;

        /// <summary>How much bigger the bodies of a tier are drawn with its Forms: 1 (few) up to 1.5 (about 80).</summary>
        public static double Growth(double forms) => 1 + 0.5 * Math.Min(1.0, Math.Log(1 + Math.Max(0, forms)) / Math.Log(81));
    }
}
