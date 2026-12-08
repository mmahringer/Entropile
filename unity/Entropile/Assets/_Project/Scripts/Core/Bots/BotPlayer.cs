using System;
using Entropile.Core.Balance;
using Entropile.Core.Universe;

namespace Entropile.Core.Bots
{
    /// <summary>
    /// The simulator's scripted players (POLICIES in balance_sim.py) as players that issue the
    /// same commands a human would: buy the Form with the best gain per Light, keep radiators up in
    /// Haze, weave (smart / naive / shortcut), tie and cut Knots. Used for balance bot runs and the
    /// parity test; the game's gesture layer will be another <see cref="IUniversePlayer"/>.
    /// </summary>
    public sealed class BotPlayer : IUniversePlayer
    {
        readonly BotPolicyDef _def;
        readonly Func<double, bool> _presence;

        /// <param name="presence">Overrides the policy's schedule (journey mode); absolute seconds.</param>
        public BotPlayer(BotPolicyDef def, Func<double, bool> presence = null)
        {
            _def = def;
            _presence = presence ?? Presence.Schedule(def.Schedule);
        }

        public BotPolicyDef Policy => _def;
        public double ActEvery => _def.ActEvery;
        public bool LooksAwayWhenFuseLit => _def.Dodge;
        public bool IsPresent(double absT) => _presence(absT);
        public bool AllowsBuying(double t) => !(_def.StopBuyingMin.HasValue && _def.StopBuyingMin.Value != 0 && t / 60 >= _def.StopBuyingMin.Value);

        public void Act(UniverseSim sim, bool buyingAllowed)
        {
            double e = sim.Epoch;
            if (_def.Stir)
                foreach (var tr in sim.LiveTiers()) sim.Stir(tr);   // PROVISIONAL tap boost: every rested tier
            if (_def.Law.HasValue)
            {
                int cr = sim.OpenCrossroads();                       // PROVISIONAL: always the same side
                if (cr >= 0) sim.ChooseLaw(cr, _def.Law.Value);
            }
            if (_def.Drift && sim.DriftOpen)
            {
                Form? target = null;                                  // PROVISIONAL: the weakest live tier
                foreach (var tr in sim.LiveTiers())
                    if (target == null || sim.CaptureOf(tr) < sim.CaptureOf(target.Value)) target = tr;
                if (target.HasValue) sim.Guide(target.Value);
            }
            if (buyingAllowed) BuyGreedy(sim, e);
            if (_def.Weave != null && sim.Unlocked("threads", e)) WeaveAct(sim, e);
        }

        static void BuyGreedy(UniverseSim sim, double e)
        {
            for (int n = 0; n < 50; n++)
            {
                Form? best = null;
                double bestVal = 0.0;
                foreach (var tr in sim.BuyOptions())
                {
                    if (sim.Light >= sim.Cost(tr))
                    {
                        double g = sim.ProductGain(tr) / sim.Cost(tr);
                        if (g > bestVal) { best = tr; bestVal = g; }
                    }
                }
                if (sim.Unlocked("radiators", e) && sim.Heat > sim.HazeLine && sim.Light >= sim.Cost(Form.R))
                    best = Form.R;
                if (sim.Params.Beats && sim.Unlocked("blackholes", e) && sim.Heat > sim.HazeLine && sim.Light >= sim.Cost(Form.BH))
                    best = Form.BH;                               // PROVISIONAL (Q3)
                if (best == null) break;
                sim.Buy(best.Value);
            }
        }

        void WeaveAct(UniverseSim sim, double e)
        {
            string knotMode = _def.Knots;
            switch (_def.Weave)
            {
                case "naive":
                    if (sim.Tension >= 1) sim.Weave(sim.MakeThread(new[] { Form.S }));
                    break;
                case "shortcut":                                  // Nebula -> Biosphere, skipping tiers
                    if (sim.Tension >= 2)
                    {
                        bool life = sim.Unlocked("L", e);
                        var th = sim.MakeThread(life ? new[] { Form.S, Form.L } : new[] { Form.S, Form.P });
                        th.Res = 1.0;
                        th.Leak = life ? sim.Params.SkipLeak : 0.0;
                        sim.Weave(th);
                    }
                    break;
                case "smart" when sim.Params.Beats && sim.Unlocked("vents", e) && sim.Heat > sim.HazeLine && sim.Tension >= 1:
                    sim.WeaveVent();                              // PROVISIONAL (Q3): vent the heat first
                    break;
                case "smart":
                    bool wantKnot = sim.HasKnots && knotMode != null && sim.Unlocked("L", e)
                                    && (knotMode == "reckless" || sim.Heat < sim.Params.KnotSafeH);
                    if (wantKnot && sim.Tension >= sim.Params.KnotTension)
                        sim.TieKnot();
                    else if (knotMode != "reckless" && !(wantKnot && sim.KnotCount == 0))
                    {
                        var th = sim.BestThread();
                        if (th != null && sim.Tension >= th.Length)
                        {
                            if (sim.FlareOpen) th.Strength = sim.Params.FlareStrength;   // woven into an open Flare
                            sim.Weave(th);
                        }
                    }
                    break;
                default:
                    throw new InvalidOperationException($"unknown weave mode '{_def.Weave}'");
            }
            if (knotMode == "managed" && sim.Heat > sim.Params.KnotCutH && sim.KnotCount > 0)
                sim.CutOldestKnot();                              // cut the oldest Knot when it runs hot
        }
    }
}
