using System;
using System.Collections.Generic;
using Entropile.Core.Universe;

namespace Entropile.PresentationLogic
{
    /// <summary>
    /// What the Cascade sheet tells about a buy (docs/UX_Gameplay_Improvements.md, step 1): the weakest link (the
    /// tier whose capture limits the flow, concept 5.3) and how much more of the flux one more Form would carry to the
    /// end of the cascade now (<see cref="UniverseSim.ProductGain"/>). Information only: it never buys or decides.
    /// </summary>
    public static class CascadeAdvice
    {
        /// <summary>The weakest tier must trail the strongest by this much capture to be called out.</summary>
        public const double WeakMargin = 0.03;
        /// <summary>Below this gain (share of the flux) one more Form does nothing visible: the tier is "full".</summary>
        public const double FullBelow = 0.0005;

        /// <summary>The live cascade tier with the lowest capture, if it clearly trails; null otherwise.</summary>
        public static Form? Weakest(IReadOnlyList<Form> live, Func<Form, double> capture)
        {
            if (live == null || live.Count < 2) return null;
            Form? lo = null;
            double min = double.PositiveInfinity, max = double.NegativeInfinity;
            foreach (var t in live)
            {
                double c = capture(t);
                if (c < min) { min = c; lo = t; }
                if (c > max) max = c;
            }
            return max - min >= WeakMargin ? lo : null;
        }

        public static Form? Weakest(UniverseSim sim)
        {
            var live = sim.LiveTiers();
            return Weakest(live, sim.CaptureOf);
        }

        /// <summary>"+2.1 %", "+0.4 %", "full" for a tier one more Form no longer helps.</summary>
        public static string GainLabel(double gain)
        {
            if (double.IsNaN(gain) || gain < FullBelow) return "full";
            double pct = gain * 100;
            return "+" + (pct >= 10 ? Math.Round(pct).ToString("0", System.Globalization.CultureInfo.InvariantCulture)
                                    : pct.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)) + " %";
        }

        /// <summary>The Constants the universe has made so far (the Heat Death formula on Meaning so far, times the Braid).</summary>
        public static double ConstantsSoFar(UniverseSim sim, double constantsMult)
        {
            var p = sim.Params;
            double meaning = Math.Max(0, sim.MeaningSoFar);
            return p.ConstantsC0 * Math.Pow(meaning, p.ConstantsExp) * (sim.Setup.Order0 / 120.0) * constantsMult;
        }
    }
}
