using System;
using System.Collections.Generic;
using System.Linq;
using Entropile.Core.Universe;
using Entropile.Meta;

namespace Entropile.PresentationLogic
{
    /// <summary>
    /// Weave Patterns (concept 5.8, mockup 11): save the Threads and Knots on the Sky, re-apply them in one
    /// gesture. Applying is the same as weaving by hand: it costs the Tension of the Threads, and a Thread
    /// over a tier that is not alive in this universe is left out.
    /// </summary>
    public static class PatternBook
    {
        public const int Capacity = 6;

        /// <summary>The current weave as a pattern; null when there is nothing on the Sky to keep.</summary>
        public static WeavePattern Capture(IReadOnlyList<WovenThread> threads, int knots, IReadOnlyList<WeavePattern> existing)
        {
            var chains = threads.Where(t => !t.Vent && t.Tiers.Length >= 2).Select(t => (Form[])t.Tiers.Clone()).ToList();
            if (chains.Count == 0 && knots == 0) return null;
            var p = new WeavePattern { Chains = chains, Knots = knots };
            p.Name = UniqueName(NameFor(p), existing);
            return p;
        }

        /// <summary>The commands that re-weave a pattern now, in order, as far as Tension and live tiers allow.</summary>
        public static List<Command> Plan(WeavePattern p, IReadOnlyCollection<Form> liveTiers, double tension, int knotTension, bool knotsAllowed,
                                         out bool partial)
        {
            var cmds = new List<Command>();
            partial = false;
            double left = Math.Floor(tension);
            foreach (var ch in p.Chains)
            {
                if (ch.Any(f => !liveTiers.Contains(f))) { partial = true; continue; }
                if (ch.Length > left) { partial = true; continue; }
                left -= ch.Length;
                cmds.Add(new Command.WeaveChain { Tiers = (Form[])ch.Clone(), SkipsTiers = Skips(ch) });
            }
            for (int k = 0; k < p.Knots; k++)
            {
                if (!knotsAllowed || knotTension > left) { partial = true; break; }
                left -= knotTension;
                cmds.Add(new Command.TieKnot());
            }
            return cmds;
        }

        /// <summary>Tension the whole pattern costs (one per node, Knots at their own price).</summary>
        public static int TensionCost(WeavePattern p, int knotTension) => p.Chains.Sum(c => c.Length) + p.Knots * knotTension;

        public static bool Skips(Form[] chain)
        {
            for (int i = 1; i < chain.Length; i++) if ((int)chain[i] - (int)chain[i - 1] > 1) return true;
            return false;
        }

        static bool Resonant(Form[] chain) => chain.Length >= 3 && !Skips(chain);

        /// <summary>"Stars → Planets → Life" for one Thread, "3 Threads" for more.</summary>
        public static string Describe(WeavePattern p)
        {
            string threads = p.Chains.Count == 1 ? string.Join(" → ", p.Chains[0].Select(Eras.TierName))
                           : p.Chains.Count == 0 ? "" : $"{p.Chains.Count} Threads";
            string knots = p.Knots == 0 ? "" : p.Knots == 1 ? "a Knot" : $"{p.Knots} Knots";
            return threads.Length > 0 && knots.Length > 0 ? threads + " and " + knots : threads + knots;
        }

        /// <summary>The pattern's character, as the mockup tags it: resonant, hot (Knots, skips, Nebula starts) or plain.</summary>
        public static string Character(WeavePattern p)
        {
            if (p.Knots > 0 || p.Chains.Any(Skips)) return "hot";
            if (p.Chains.Any(Resonant)) return "resonant";
            if (p.Chains.Any(c => c[0] == Form.S)) return "fast";
            return "plain";
        }

        /// <summary>A name from the shape: "long spine", "spine and pair", "knot pair".</summary>
        public static string NameFor(WeavePattern p)
        {
            string Shape(Form[] c) => c.Length >= 4 ? "long spine" : c.Length == 3 ? (Skips(c) ? "leap" : "spine") : "pair";
            string body;
            if (p.Chains.Count == 0) body = "knot";
            else if (p.Chains.Count <= 2) body = string.Join(" and ", p.Chains.Select(Shape));
            else body = p.Chains.Count == 3 ? "three threads" : "many threads";
            if (p.Knots > 0 && p.Chains.Count > 0) body = "knot " + body;
            return char.ToUpperInvariant(body[0]) + body.Substring(1);
        }

        public static string UniqueName(string name, IReadOnlyList<WeavePattern> existing)
        {
            string[] suffix = { "", " II", " III", " IV", " V", " VI", " VII" };
            foreach (var s in suffix)
                if (existing.All(p => p.Name != name + s)) return name + s;
            return name + " " + (existing.Count + 1);
        }
    }
}
