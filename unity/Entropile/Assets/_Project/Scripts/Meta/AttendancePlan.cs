using System;
using System.Collections.Generic;
using Entropile.Core.Util;

namespace Entropile.Meta
{
    /// <summary>
    /// A bot player's daily check-ins (make_presence() in balance_sim.py): fixed windows per
    /// profile, 15 % of check-ins missed, one missed day a week, Brief Universes taking the first
    /// check-in on three weekdays. Drawn with Python's generator so the journey matches the simulator.
    /// </summary>
    public sealed class AttendancePlan
    {
        readonly JourneyConfig _c;
        readonly (double a, double b)[] _windows;
        public readonly HashSet<int> MissedDays = new HashSet<int>();
        readonly HashSet<(int, int)> _missed = new HashSet<(int, int)>();
        public readonly SortedSet<int> BriefDays = new SortedSet<int>();
        public bool BriefOpen;

        public IReadOnlyList<(double a, double b)> Windows => _windows;

        public AttendancePlan(JourneyConfig c, string profile, int seedK = 0, bool brief = true)
        {
            _c = c;
            int days = c.AttendHorizon;                 // O8: one attendance stream, whatever the journey length
            var rng = new PyRandom(c.Seeds[profile] + 1000L * seedK);
            for (int w = 0; w < days / 7 + 1; w++) MissedDays.Add(w * 7 + rng.RandRange(1, 7));
            var sched = c.Schedules[profile];
            for (int d = 1; d <= days; d++)
                for (int i = 0; i < sched.Length; i++)
                    if (rng.Random() < c.MissRate) _missed.Add((d, i));
            _windows = new (double, double)[sched.Length];
            for (int i = 0; i < sched.Length; i++)
                _windows[i] = (sched[i].hour * 3600, sched[i].hour * 3600 + sched[i].minutes * 60);
            for (int d = 1; d <= days; d++)
                if (brief && Array.IndexOf(c.BriefWeekdays, d % 7) >= 0 && !MissedDays.Contains(d) && !_missed.Contains((d, 0)))
                    BriefDays.Add(d);
            BriefOpen = c.BriefUnlock == null;
        }

        public bool Attended(int d, int i) => !MissedDays.Contains(d) && !_missed.Contains((d, i));

        /// <summary>Is the player in the main chain at absolute time t (seconds since day 0, 00:00)?</summary>
        public bool Present(double absT)
        {
            int d = (int)Math.Floor(absT / 86400);
            double tod = absT % 86400;
            for (int i = 0; i < _windows.Length; i++)
            {
                var (a, b) = _windows[i];
                double end = _c.InstallMin.HasValue && _c.InstallMin.Value != 0 && d == 0 && i == 0 ? Math.Max(b, a + _c.InstallMin.Value * 60) : b;
                if (a <= tod && tod < end && Attended(d, i) && !(i == 0 && BriefDays.Contains(d) && BriefOpen)) return true;
            }
            return false;
        }

        /// <summary>The Brief Universe slot: the first check-in on a brief day.</summary>
        public bool BriefPresent(double absT)
        {
            int d = (int)Math.Floor(absT / 86400);
            double tod = absT % 86400;
            var (a, b) = _windows[0];
            return BriefDays.Contains(d) && BriefOpen && a <= tod && tod < b;
        }

        /// <summary>Attended minutes in the main chain before absolute time t.</summary>
        public double AttendedUntil(double absT)
        {
            double tot = 0.0;
            int dEnd = (int)Math.Floor(absT / 86400);
            for (int d = 0; d <= dEnd; d++)
                for (int i = 0; i < _windows.Length; i++)
                    if (Attended(d, i) && !(i == 0 && BriefDays.Contains(d) && BriefOpen))
                    {
                        double lo = d * 86400 + _windows[i].a, hi = d * 86400 + _windows[i].b;
                        tot += Math.Max(0.0, Math.Min(hi, absT) - lo);
                    }
            return tot / 60;
        }
    }
}
