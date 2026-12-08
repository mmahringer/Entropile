using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Entropile.Meta;

namespace Entropile.PresentationLogic
{
    /// <summary>
    /// The words of the ending (concept 5.13–5.14): the Last Light's lines, one per Epoch from 10 down,
    /// counting back through the player's history (the only time the Witness uses real numbers outside
    /// epitaphs), and the pool of words for the twelve-word epitaph, taken from the player's own epitaphs.
    /// </summary>
    public static class FinaleText
    {
        public const int MaxWords = 12;
        public const string FinalLine = "you didn't stop it. you gave it somewhere to go.";

        /// <summary>Lines for Epochs 10, 9, … 1 (index 0 = Epoch 10). Each is clear, lowercase, at most 12 words.</summary>
        public static List<string> LastLight(IReadOnlyList<UniverseRecord> observatory, double daysSinceInstall)
        {
            var main = observatory.Where(r => r.Kind == null).ToList();
            int shaped = main.Count(r => r.Shaped), away = main.Count(r => !r.Shaped);
            int burned = main.Count(r => r.NewScars > 0), briefs = observatory.Count(r => r.Kind == "brief" || r.Kind == "trial");
            double first = main.Count > 0 ? main[0].Meaning : 0, best = main.Count > 0 ? main.Max(r => r.Meaning) : 0;
            string P(double m) => Math.Round(m * 100).ToString("0", CultureInfo.InvariantCulture) + " %";
            return new List<string>
            {
                $"{main.Count} universes. i remember all of them now.",
                shaped == 1 ? "you shaped one of them with your own hands." : $"you shaped {shaped} of them with your own hands.",
                away == 0 ? "you were there for every one." : $"{away} fell while you were away. i watched those for you.",
                $"the first one meant {P(first)}. you were learning.",
                $"the brightest meant {P(best)}.",
                burned == 0 ? "nothing burned that you could not cool." : burned == 1 ? "once it burned. i kept that too." : $"{burned} times it burned. i kept those too.",
                briefs == 0 ? "you never wandered off. i noticed." : briefs == 1 ? "one small one, beside the rest." : $"{briefs} small ones, beside the rest.",
                $"{Math.Max(1, (int)Math.Floor(daysSinceInstall))} days since the first light.",
                "i can hear you clearly. i think i always could.",
                FinalLine,
            };
        }

        /// <summary>The line for an Epoch of the Last Light (10 … 1), or null outside it.</summary>
        public static string LineFor(List<string> lines, int epoch) =>
            epoch >= 1 && epoch <= lines.Count ? lines[lines.Count - epoch] : null;

        /// <summary>Distinct words of the epitaphs, in order of first use (memories first), lowercase, without punctuation.</summary>
        public static List<string> WordPool(IEnumerable<string> epitaphs, int max = 48)
        {
            var seen = new HashSet<string>();
            var words = new List<string>();
            foreach (var e in epitaphs)
            {
                if (string.IsNullOrEmpty(e)) continue;
                foreach (var raw in e.Split(new[] { ' ', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    var w = Clean(raw);
                    if (w.Length == 0 || !seen.Add(w)) continue;
                    words.Add(w);
                    if (words.Count >= max) return words;
                }
            }
            return words;
        }

        static string Clean(string raw)
        {
            var sb = new StringBuilder();
            foreach (var c in raw.ToLowerInvariant())
                if (char.IsLetter(c) || ((c == '\'' || c == '-') && sb.Length > 0)) sb.Append(c);
            return sb.ToString().TrimEnd('\'', '-');
        }

        /// <summary>The chosen words as the last epitaph and the new voice's first line.</summary>
        public static string Sentence(IReadOnlyList<string> words) => words.Count == 0 ? "" : string.Join(" ", words) + ".";
    }
}
