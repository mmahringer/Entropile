using System;
using System.Collections.Generic;

namespace Entropile.PresentationLogic
{
    /// <summary>
    /// PROVISIONAL drifting light (docs/UX_Gameplay_Improvements.md, step 2): where it crosses the Sky and which node a
    /// swipe guides it into. The rule itself (when one appears, what a guided light does) lives in the core
    /// (<c>UniverseSim.DriftOpen</c>, <c>Guide</c>); this is only its path and the gesture's target.
    /// </summary>
    public static class Drift
    {
        /// <summary>The Sky area the light crosses (unit coordinates of the Sky element).</summary>
        public const double Top = 0.40, Bottom = 0.64;
        /// <summary>A release this close to a node (in points of a 430-wide reference screen) guides the light into it.</summary>
        public const double CatchRadius = 56;

        /// <summary>
        /// The light's place at <paramref name="u"/> (0 = appears, 1 = fades) on the path of drift number
        /// <paramref name="n"/>: from one side of the Sky to the other, a gentle arc, seeded so each drift differs.
        /// </summary>
        public static (double x, double y) At(int n, double u)
        {
            var rng = new Random(unchecked(n * 104729 + 31));
            bool leftToRight = rng.NextDouble() < 0.5;
            double y0 = Top + (Bottom - Top) * rng.NextDouble();
            double y1 = Top + (Bottom - Top) * rng.NextDouble();
            double bow = (rng.NextDouble() - 0.5) * 0.16;
            u = Math.Max(0, Math.Min(1, u));
            double x = -0.06 + 1.12 * u;
            if (!leftToRight) x = 1 - x;
            double y = y0 + (y1 - y0) * u + bow * Math.Sin(Math.PI * u);
            return (x, y);
        }

        /// <summary>
        /// The live node nearest to a release point (pixels of the Sky element), if one is within
        /// <paramref name="radiusPx"/>; null otherwise. Leaving nodes do not count.
        /// </summary>
        public static SkyNode Target(double px, double py, IReadOnlyList<SkyNode> nodes, double width, double height, double radiusPx)
        {
            SkyNode best = null;
            double bestD = radiusPx * radiusPx;
            foreach (var n in nodes)
            {
                if (n.Leaving) continue;
                double dx = n.X * width - px, dy = n.Y * height - py;
                double d = dx * dx + dy * dy;
                if (d <= bestD) { bestD = d; best = n; }
            }
            return best;
        }
    }
}
