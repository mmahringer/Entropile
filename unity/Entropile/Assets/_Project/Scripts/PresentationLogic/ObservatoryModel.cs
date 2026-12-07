using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Entropile.Meta;

namespace Entropile.PresentationLogic
{
    public enum ObservatoryFilter { All, Shaped, Ashfall, Brief, Scars }

    /// <summary>One line of the Observatory: a universe, or a run of Ashfall universes told as one.</summary>
    public sealed class ObservatoryItem
    {
        public UniverseRecord Universe;                 // a single universe (shaped, or a lone Ashfall one)
        public List<UniverseRecord> Ashfall;            // a group of unattended universes, newest last
        public UniverseRecord Witnessed;                // the group's best: its epitaph is the one shown
        public double AverageMeaning;
        public bool IsGroup => Ashfall != null;
    }

    /// <summary>A day of the Observatory with its heading ("TODAY", "NIGHT OF 6 DECEMBER · ASHFALL").</summary>
    public sealed class ObservatorySection
    {
        public string Heading;
        public List<ObservatoryItem> Items = new List<ObservatoryItem>();
    }

    /// <summary>
    /// The Observatory (concept 7.5, mockups 33–34): every universe ever, newest first; shaped ones in
    /// full, Ashfall grouped by the absence it ran in, each group with its witnessed epitaph. Dates come
    /// from the game clock (seconds since 00:00 of the install day, local time).
    /// </summary>
    public static class ObservatoryModel
    {
        /// <param name="installDay">Local calendar date of the install day.</param>
        /// <param name="todayIndex">Days since install of "now" (for "today" and "yesterday").</param>
        public static List<ObservatorySection> Build(IReadOnlyList<UniverseRecord> all, ObservatoryFilter filter,
                                                     DateTime installDay, int todayIndex, double installT)
        {
            var sections = new List<ObservatorySection>();
            var items = new List<(int day, bool night, ObservatoryItem item)>();
            for (int i = all.Count - 1; i >= 0; i--)
            {
                var r = all[i];
                if (!Keeps(r, filter)) continue;
                double absT = r.Day * 86400 + installT;
                int day = (int)Math.Floor(absT / 86400);
                double hour = (absT - day * 86400) / 3600;
                if (!r.Shaped && r.Kind == null && filter != ObservatoryFilter.Scars)
                {
                    // an absence: unattended universes in a row, newest first
                    var group = new List<UniverseRecord> { r };
                    while (i - 1 >= 0 && !all[i - 1].Shaped && all[i - 1].Kind == null && Keeps(all[i - 1], filter)) group.Add(all[--i]);
                    group.Reverse();
                    if (group.Count > 1)
                    {
                        var best = group.OrderByDescending(g => g.Meaning).First();
                        // a night belongs to the evening it began in
                        double startT = group[0].Day * 86400 + installT;
                        int startDay = (int)Math.Floor(startT / 86400);
                        double startHour = (startT - startDay * 86400) / 3600;
                        bool night = startHour < 9 || startHour >= 21;
                        if (night && startHour < 9) startDay--;
                        items.Add((night ? startDay : day, night, new ObservatoryItem
                        {
                            Ashfall = group, Witnessed = best, AverageMeaning = group.Average(g => g.Meaning),
                        }));
                        continue;
                    }
                }
                items.Add((day, false, new ObservatoryItem { Universe = r }));
            }
            ObservatorySection cur = null;
            int curDay = int.MinValue;
            bool curNight = false;
            foreach (var (day, night, item) in items)
            {
                if (cur == null || day != curDay || night != curNight)
                {
                    cur = new ObservatorySection { Heading = Heading(day, night, todayIndex, installDay) };
                    sections.Add(cur);
                    curDay = day;
                    curNight = night;
                }
                cur.Items.Add(item);
            }
            return sections;
        }

        static bool Keeps(UniverseRecord r, ObservatoryFilter f)
        {
            switch (f)
            {
                case ObservatoryFilter.Shaped: return r.Shaped && r.Kind == null;
                case ObservatoryFilter.Ashfall: return !r.Shaped && r.Kind == null;
                case ObservatoryFilter.Brief: return r.Kind != null;
                case ObservatoryFilter.Scars: return r.NewScars > 0 || r.Extinctions > 0;
                default: return true;
            }
        }

        public static string Heading(int day, bool night, int todayIndex, DateTime installDay)
        {
            string date = day == todayIndex ? "today" : day == todayIndex - 1 ? "yesterday"
                        : installDay.AddDays(day).ToString("d MMMM", CultureInfo.InvariantCulture);
            if (night) return (day >= todayIndex - 1 ? "last night" : "night of " + installDay.AddDays(day).ToString("d MMMM", CultureInfo.InvariantCulture)) + " · ashfall";
            return date;
        }

        /// <summary>"Universe 212 · shaped" / "Universe 88 · ashfall".</summary>
        public static string Title(UniverseRecord r) =>
            r.Kind == "brief" ? $"Brief Universe · {r.Number}" : r.Kind == "trial" ? $"Trial · {r.Number}"
            : $"Universe {r.Number} · {(r.Shaped ? "shaped" : "ashfall")}";

        public static string GroupTitle(ObservatoryItem g) =>
            $"{g.Ashfall.Count} universes passed while you were away";
    }
}
