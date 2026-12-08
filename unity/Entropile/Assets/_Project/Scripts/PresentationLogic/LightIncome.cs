using System;

namespace Entropile.PresentationLogic
{
    /// <summary>
    /// The Light income as the player feels it (Light per real second), smoothed, for "in 8 s" on a buy button
    /// the Light does not cover yet (concept 7: Forms to buy with Light cost and time-to-afford). Read from the
    /// wallet frame by frame: a fall is a purchase and is not counted as negative income.
    /// </summary>
    public sealed class LightIncome
    {
        /// <summary>Smoothing time constant in seconds.</summary>
        public double Tau = 4.0;
        double _last = double.NaN, _rate;
        bool _warm;

        public double PerSecond => _rate;

        /// <summary>Forgets the history (a new universe).</summary>
        public void Reset() { _last = double.NaN; _rate = 0; _warm = false; }

        public void Sample(double light, double dt)
        {
            if (dt <= 0 || double.IsNaN(light)) return;
            if (double.IsNaN(_last)) { _last = light; return; }
            double d = light - _last;
            _last = light;
            if (d < 0) return;                       // a purchase: the income itself did not change
            double inst = d / dt;
            if (!_warm) { _rate = inst; _warm = true; return; }
            double a = 1 - Math.Exp(-dt / Tau);
            _rate += a * (inst - _rate);
        }

        /// <summary>Seconds until <paramref name="cost"/> is covered; 0 if it is, +inf if there is no income.</summary>
        public double SecondsTo(double cost, double light)
        {
            if (light >= cost) return 0;
            if (_rate <= 1e-12) return double.PositiveInfinity;
            return (cost - light) / _rate;
        }

        /// <summary>"in 8 s", "in 2 min", "" when there is nothing sensible to say (no income, or over an hour).</summary>
        public static string Label(double seconds)
        {
            if (seconds <= 0 || double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds > 3600) return "";
            if (seconds < 60) return "in " + Math.Max(1, (int)Math.Ceiling(seconds)) + " s";
            return "in " + (int)Math.Ceiling(seconds / 60) + " min";
        }
    }
}
