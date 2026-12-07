using System;
using System.Collections.Generic;
using Entropile.Core.Universe;
using Entropile.Meta;

namespace Entropile.Services.Notifications
{
    public sealed class PlannedNotification
    {
        public double At;          // game clock (seconds since 00:00 of install day)
        public string Kind;        // first_life, fever_approaching, heat_death_soon
        public string TextKey;     // localization key; the Witness's voice, never an order
        public override string ToString() => $"{Kind} at {At:0}";
    }

    /// <summary>
    /// Local notifications scheduled when the app pauses, from a prediction of the running
    /// universe under away rules (implementation concept 9.4, concept 10): "First life emerged",
    /// "Fever approaching", "Heat death in ~1 h". At most two per day, none in quiet hours, none in
    /// the first hour away, and never "you missed" or "a universe ends unshaped".
    /// </summary>
    public sealed class NotificationPlanner
    {
        public int MaxPerDay = 2;
        public double QuietFromHour = 22, QuietToHour = 8;
        public double MinDelaySeconds = 3600;
        public double HeatDeathLeadSeconds = 3600;

        /// <param name="localOffsetSeconds">The player's UTC offset, so quiet hours are local.</param>
        public List<PlannedNotification> Plan(GameSession session, double horizonSeconds, double localOffsetSeconds = 0)
        {
            var outp = new List<PlannedNotification>();
            var cur = session.Current;
            if (cur == null || cur.Ended) return outp;
            double now = session.Clock;
            bool firstUniverse = session.State.Universes.Count == 0;
            var sim = UniverseSim.Restore(session.Balance.Universe, cur.Snapshot(), new Nobody());
            int seen = sim.Events.Count;
            var candidates = new List<PlannedNotification>();
            while (!sim.Ended && sim.StartTime + sim.T < now + horizonSeconds)
            {
                sim.Step();
                for (; seen < sim.Events.Count; seen++)
                {
                    var ev = sim.Events[seen];
                    double at = sim.StartTime + ev.T;
                    if (ev.Kind == "unlock:L" && firstUniverse)
                        candidates.Add(new PlannedNotification { At = at, Kind = "first_life", TextKey = "notify.first_life" });
                    else if (ev.Kind == "fever_enter")
                        candidates.Add(new PlannedNotification { At = at - 300, Kind = "fever_approaching", TextKey = "notify.fever_approaching" });
                }
            }
            if (sim.Ended && cur.Shaped)            // never announce the end of a universe nobody shaped
            {
                double end = sim.StartTime + sim.T;
                candidates.Add(new PlannedNotification { At = end - HeatDeathLeadSeconds, Kind = "heat_death_soon", TextKey = "notify.heat_death_soon" });
            }
            candidates.Sort((a, b) => a.At.CompareTo(b.At));
            var perDay = new Dictionary<int, int>();
            foreach (var c in candidates)
            {
                if (c.At < now + MinDelaySeconds || c.At > now + horizonSeconds) continue;
                double local = c.At + localOffsetSeconds;
                double hour = (local % 86400 + 86400) % 86400 / 3600;
                bool quiet = QuietFromHour > QuietToHour ? hour >= QuietFromHour || hour < QuietToHour
                                                         : hour >= QuietFromHour && hour < QuietToHour;
                if (quiet) continue;
                int day = (int)Math.Floor(local / 86400);
                perDay.TryGetValue(day, out int n);
                if (n >= MaxPerDay) continue;
                perDay[day] = n + 1;
                outp.Add(c);
            }
            return outp;
        }

        sealed class Nobody : IUniversePlayer
        {
            public bool IsPresent(double absT) => false;
            public double ActEvery => double.PositiveInfinity;
            public bool LooksAwayWhenFuseLit => false;
            public bool AllowsBuying(double t) => true;
            public void Act(UniverseSim sim, bool buyingAllowed) { }
        }
    }
}
