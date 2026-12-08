using System;
using System.Collections.Generic;
using System.Text;
using Entropile.Core.Json;

namespace Entropile.Services.Witness
{
    public enum WitnessSetting { Off, Faint, Clear }

    public sealed class WitnessLine
    {
        public string Id, Trigger, Text, Source;
        public int Priority;
        public bool Hint;            // hints are always fully legible
    }

    /// <summary>
    /// The faint narrator (concept 5.13, implementation concept 7). Lines are data; the voice rules
    /// are code, so a writer cannot break them by accident: at most one line per ~3 min of active
    /// play, none in menus or purchases, ≤ 12 words, no numbers, no exclamation marks. Faintness is a
    /// deterministic word dropout that falls with Clarity; the first three lines are always legible.
    /// </summary>
    public sealed class WitnessDirector
    {
        public readonly List<WitnessLine> Lines = new List<WitnessLine>();
        public readonly JsonObject Epitaph;
        public string Version;
        public double CooldownActiveSeconds = 180;
        public WitnessSetting Setting = WitnessSetting.Faint;

        double _activeSinceLast = double.PositiveInfinity;
        int _spoken;
        readonly HashSet<string> _onceSpoken = new HashSet<string>();

        public WitnessDirector(string json)
        {
            var o = JsonReader.ParseObject(json);
            Version = o.Str("version");
            foreach (JsonObject l in o.Arr("lines"))
                Lines.Add(new WitnessLine
                {
                    Id = l.Str("id"), Trigger = l.Str("trigger"), Text = l.Str("text"), Source = l.Str("source"),
                    Priority = l.Int("priority"), Hint = l.Bool("hint"),
                });
            Epitaph = o.Obj("epitaph");
            if (o.Has("notifications"))
            {
                var nb = o.Obj("notifications");
                foreach (var k in nb.Keys) Notifications[k] = nb.Str(k);
            }
        }

        /// <summary>Notification texts by key (notify.*): the Witness's voice on the lock screen, same rules.</summary>
        public readonly Dictionary<string, string> Notifications = new Dictionary<string, string>();

        /// <summary>Voice-rule violations of a line (empty = fine). Also run over every line in the tests.</summary>
        public static List<string> Violations(string text)
        {
            var v = new List<string>();
            if (WordCount(text) > 12) v.Add("more than 12 words");
            if (text.IndexOf('!') >= 0) v.Add("exclamation mark");
            foreach (var c in text) if (char.IsDigit(c)) { v.Add("a number"); break; }
            if (text != text.ToLowerInvariant()) v.Add("not lowercase");
            return v;
        }

        static int WordCount(string s) => s.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length;

        /// <summary>
        /// A scripted reveal (the Braid, the Cosmos on the Sky): the line for a trigger, fully clear, with no
        /// cooldown. Null when the voice is off or there is no line. The reveals happen once per game.
        /// </summary>
        public string Reveal(string trigger)
        {
            if (Setting == WitnessSetting.Off) return null;
            WitnessLine best = null;
            foreach (var l in Lines)
                if (l.Trigger == trigger && (best == null || l.Priority > best.Priority)) best = l;
            return best?.Text;
        }

        /// <summary>Active play time passes (only while present and not in a menu).</summary>
        public void ActiveTime(double seconds) => _activeSinceLast += seconds;

        /// <summary>
        /// Something happened. Returns the text to show (already faded), or null if the voice stays
        /// quiet: off, in a menu, on cooldown, or no line for the trigger.
        /// </summary>
        public string Trigger(string trigger, bool inMenu, double clarity01, double memoryBonus01 = 0, int seed = 0)
        {
            if (Setting == WitnessSetting.Off || inMenu) return null;
            WitnessLine best = null;
            foreach (var l in Lines)
                if (l.Trigger == trigger && !_onceSpoken.Contains(l.Id) && (best == null || l.Priority > best.Priority)) best = l;
            if (best == null) return null;
            bool firstThree = _spoken < 3;
            if (!firstThree && _activeSinceLast < CooldownActiveSeconds) return null;
            _activeSinceLast = 0;
            _spoken++;
            if (best.Id.StartsWith("first_", StringComparison.Ordinal)) _onceSpoken.Add(best.Id);
            if (firstThree || best.Hint || Setting == WitnessSetting.Clear) return best.Text;
            return Fade(best.Text, Legibility(clarity01, memoryBonus01), best.Id.GetHashCode() ^ seed);
        }

        /// <summary>Share of words kept: 0.45 at Clarity 0, 1.0 at Clarity 100 %, plus Minds/Memory.</summary>
        public static double Legibility(double clarity01, double memoryBonus01) =>
            Math.Min(1.0, 0.45 + 0.55 * Math.Max(0, clarity01) + 0.1 * Math.Max(0, memoryBonus01));

        /// <summary>Deterministic word dropout: missing words become "…", the first word always stays.</summary>
        public static string Fade(string text, double legibility, int seed)
        {
            var words = text.Split(' ');
            var sb = new StringBuilder();
            bool lastDropped = false;
            for (int i = 0; i < words.Length; i++)
            {
                uint h = (uint)(seed * 31 + i * 2654435761u);
                h ^= h >> 15; h *= 2246822519u; h ^= h >> 13;
                bool keep = i == 0 || (h % 1000) / 1000.0 < legibility;
                if (keep)
                {
                    if (sb.Length > 0 && !lastDropped) sb.Append(' ');
                    sb.Append(words[i]);
                    lastDropped = false;
                }
                else if (!lastDropped)
                {
                    sb.Append('…');
                    lastDropped = true;
                }
            }
            return sb.ToString();
        }
    }

    /// <summary>What an epitaph is made of: a universe's summary, never its text.</summary>
    public sealed class EpitaphInput
    {
        public double Alpha, Grav, Meaning;
        public int ScarsCarried, Extinctions;
        public bool Witnessed;
        public int Seed;
    }

    /// <summary>
    /// Epitaphs as a pure function of (summary, fragment table, the player's repetition history), so
    /// the Observatory can regenerate any of them and the Letting Go can offer every word ever used.
    /// </summary>
    public sealed class EpitaphGenerator
    {
        readonly JsonObject _g;
        public readonly Dictionary<string, int> Used = new Dictionary<string, int>();   // repetition history

        public EpitaphGenerator(JsonObject grammar) => _g = grammar;

        public string Write(EpitaphInput x)
        {
            string lean = x.Alpha > x.Grav + 0.5 ? "alpha" : x.Grav > x.Alpha + 0.5 ? "grav" : "balanced";
            string band = x.Meaning < 0.3 ? "low" : x.Meaning < 0.8 ? "mid" : x.Meaning <= 1.2 ? "high" : "beyond";
            string scars = x.Extinctions > 0 ? "extinction" : x.ScarsCarried > 0 ? "some" : "none";
            var cons = Pick("constants." + lean, _g.Obj("constants").Arr(lean), x.Seed);
            var open = Pick("open", _g.Arr("open"), x.Seed + 1).Replace("{constants}", cons);
            var parts = new List<string>
            {
                open,
                Pick("meaning." + band, _g.Obj("meaning").Arr(band), x.Seed + 2),
                Pick("scars." + scars, _g.Obj("scars").Arr(scars), x.Seed + 3),
                Pick(x.Witnessed ? "close_witnessed" : "close", _g.Arr(x.Witnessed ? "close_witnessed" : "close"), x.Seed + 4),
            };
            parts.RemoveAll(string.IsNullOrEmpty);
            return string.Join(" ", parts);
        }

        /// <summary>The least-used fragment of a slot; ties broken by the universe's seed.</summary>
        string Pick(string slot, List<object> options, int seed)
        {
            string best = null;
            int bestUses = int.MaxValue, n = options.Count;
            int start = (int)((uint)(seed * 2654435761u) % (uint)n);
            for (int k = 0; k < n; k++)
            {
                var s = (string)options[(start + k) % n];
                Used.TryGetValue(slot + "|" + s, out int u);
                if (u < bestUses) { best = s; bestUses = u; }
            }
            Used[slot + "|" + best] = bestUses + 1;
            return best;
        }
    }
}
