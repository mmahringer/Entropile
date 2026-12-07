using System;

namespace Entropile.Core.Bots
{
    /// <summary>Presence schedules of the simulator (when a bot looks at the Sky).</summary>
    public static class Presence
    {
        public static readonly Func<double, bool> Always = _ => true;
        public static readonly Func<double, bool> Never = _ => false;

        /// <summary>One check-in of <paramref name="minutes"/> starting at minute <paramref name="start"/>.</summary>
        public static Func<double, bool> CheckinOnce(double minutes, double start = 0.0) =>
            t => start * 60 <= t && t < (start + minutes) * 60;

        /// <summary>The policies' own schedules: always, checkin (every 15 min), idle (every 2 h).</summary>
        public static Func<double, bool> Schedule(string schedule)
        {
            switch (schedule)
            {
                case "always": return Always;
                case "checkin": return t => { double m = t / 60; return m < 10 || (m % 15) < 2; };
                case "idle": return t => { double m = t / 60; return m < 10 || (m % 120) < 2; };
                default: throw new ArgumentException($"unknown schedule '{schedule}'");
            }
        }
    }
}
