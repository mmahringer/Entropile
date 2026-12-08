using System;
using System.Collections.Generic;
using Entropile.Core.Json;
using Entropile.Meta;

namespace Entropile.PresentationLogic
{
    /// <summary>
    /// The two reveals of the long journey (concept 5.14, Final_Goal_and_Stages §2):
    /// stage 5, the Braid (mockup 39): once the Braid is inscribed the many universes appear braided, the
    /// Witness quotes the player's first epitaph verbatim and Clarity gets its label;
    /// stage 4, the Cosmos on the Sky (mockup 40): at 40 % Clarity the Cosmos moves onto the Sky as a second,
    /// slow exponent and the Witness's voice changes. Each plays once per game (Archive settings), so a
    /// re-inscribed Braid in Afterlight does not reveal again. Purely presentation.
    /// </summary>
    public static class Revelations
    {
        public const string BraidKey = "revealed_braid", CosmosKey = "revealed_cosmos";
        public const string BraidInvariant = "Braid";
        /// <summary>The reveal point (not a cap): at this Clarity the Cosmos moves onto the Sky.</summary>
        public const double CosmosOnSkyAt = 0.40;

        /// <summary>The Braid is inscribed and its reveal has not played yet.</summary>
        public static bool BraidDue(JourneyState s, JsonObject settings) =>
            s != null && s.Inscribed.Contains(BraidInvariant) && !Seen(settings, BraidKey);

        /// <summary>The Cosmos is on the Sky from 40 % Clarity on (and once the Braid named Clarity, in any case).</summary>
        public static bool CosmosOnSky(double clarity01) => clarity01 >= CosmosOnSkyAt - 1e-9;

        /// <summary>The first time the Cosmos comes onto the Sky: the Witness's line plays once.</summary>
        public static bool CosmosDue(double clarity01, JsonObject settings) => CosmosOnSky(clarity01) && !Seen(settings, CosmosKey);

        /// <summary>The Cosmos's own Order as a log10 exponent: 120 at Clarity 0, 0 at rest (concept 5.14).</summary>
        public static double CosmosLog10(double clarity01) => 120.0 * (1 - Math.Max(0, Math.Min(1, clarity01)));

        /// <summary>The player's first epitaph, verbatim: the first main-chain universe that has one (null if none).</summary>
        public static string FirstEpitaph(IEnumerable<UniverseRecord> observatory)
        {
            UniverseRecord first = null;
            foreach (var r in observatory)
                if (r.Kind == null && !string.IsNullOrEmpty(r.Epitaph) && (first == null || r.Number < first.Number)) first = r;
            return first?.Epitaph;
        }

        /// <summary>The strands of the Braid: one per past main-chain universe, at most <paramref name="max"/>, evenly picked.</summary>
        public static List<UniverseRecord> Strands(IReadOnlyList<UniverseRecord> observatory, int max = 7)
        {
            var main = new List<UniverseRecord>();
            foreach (var r in observatory) if (r.Kind == null) main.Add(r);
            if (main.Count <= max) return main;
            var pick = new List<UniverseRecord>();
            for (int i = 0; i < max; i++) pick.Add(main[(int)Math.Round(i * (main.Count - 1) / (double)(max - 1))]);
            return pick;
        }

        public static bool Seen(JsonObject settings, string key) => settings != null && settings.Bool(key);
        public static void MarkSeen(JsonObject settings, string key) { if (settings != null) settings[key] = true; }
    }
}
