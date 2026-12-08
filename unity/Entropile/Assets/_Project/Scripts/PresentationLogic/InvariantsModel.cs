using System;
using System.Collections.Generic;
using Entropile.Meta;

namespace Entropile.PresentationLogic
{
    /// <summary>Where an Invariant stands for the player right now (mockup 31: gold, outlined, faint).</summary>
    public enum InvariantStatus
    {
        Inscribed,      // gold: holds in every universe
        Affordable,     // outlined: the budget covers it now
        Ahead,          // faint: not yet affordable; can be queued to be inscribed while away
        Locked,         // beyond the free tier until the unlock (concept 9)
    }

    /// <summary>One Invariant as the Invariants view and the Big Bang screen show it.</summary>
    public sealed class InvariantEntry
    {
        public string Name, Line, Effect;
        public int Stage;
        public double Cost;
        public InvariantStatus Status;
        public bool Queued;
        public bool Echo;                         // inscribed in an earlier Cosmos: half cost now (Afterlight)
        public double X, Y;                       // constellation position, 0..1 in the view's box
    }

    /// <summary>What inscribing one Invariant changes (mockup 32: both costs side by side).</summary>
    public readonly struct InscribePreview
    {
        public readonly double Cost, StepsBefore, StepsAfter, SizeBefore, SizeAfter;
        public InscribePreview(double cost, double s0, double s1, double z0, double z1)
        { Cost = cost; StepsBefore = s0; StepsAfter = s1; SizeBefore = z0; SizeAfter = z1; }
    }

    /// <summary>
    /// The Invariants constellation (concept 7.4, mockups 31–32): status per Invariant from the journey
    /// state, a fixed sky position and the lines between them, and the preview of inscribing. Texts follow
    /// the concept (5.6, 5.7, 5.11); the effects themselves live in balance.json.
    /// </summary>
    public static class InvariantsModel
    {
        sealed class Text
        {
            public string Line, Effect;
            public int Stage;
            public double X, Y;
            public Text(int stage, double x, double y, string line, string effect) { Stage = stage; X = x; Y = y; Line = line; Effect = effect; }
        }

        // positions from mockup 31 (860 × 1864 px, constellation band y 440–1420)
        static readonly Dictionary<string, Text> Texts = new Dictionary<string, Text>
        {
            ["Stellar Nurseries"] = new Text(3, 0.14, 0.98, "Every universe is born with stars already burning.", "4 Stars and 2 Planets from the Big Bang"),
            ["Emergence"] = new Text(3, 0.33, 0.84, "Something in the cascade learns to think.", "Minds: a fourth tier"),
            ["Directed Self-Organization"] = new Text(3, 0.16, 0.69, "The fall tends itself while you look away.", "automation buys for the bottleneck, and cools while you are away"),
            ["Wider Weave"] = new Text(4, 0.47, 0.67, "Spacetime bends a little further.", "+1 Tension"),
            ["Knotwork"] = new Text(4, 0.70, 0.78, "Threads may cross.", "Knots: capture above the cap, and heat; opens the Trials"),
            ["Self-Weaving Patterns"] = new Text(4, 0.58, 0.51, "The sky remembers how you wove it.", "while you are away, your own longest chain is re-woven"),
            ["Thermal Inertia"] = new Text(4, 0.84, 0.57, "Warmth takes longer to become a fever.", "Fever Lines +0.05"),
            ["Deep Time"] = new Text(4, 0.30, 0.45, "Nights grow longer.", "away time runs ×2.5 instead of ×2"),
            ["Braid"] = new Text(5, 0.49, 0.31, "Every universe you have shaped was never alone.", "Constants ×1.5 from every Heat Death"),
            ["Deep Time II"] = new Text(6, 0.21, 0.22, "Nights grow longer still.", "away time runs ×3"),
            ["Archives"] = new Text(6, 0.74, 0.27, "What thinks may also keep.", "Archives: a fifth tier"),
            ["Dimensions"] = new Text(7, 0.60, 0.10, "Space chooses its shape.", "choose 2D, 3D or 4D at every Big Bang"),
            ["Arrow of Time"] = new Text(7, 0.33, 0.04, "Once, near the end, the fall looks back.", "a reversal window at Epochs 30–33 replays the Echo"),
            ["Conservation of Memory"] = new Text(8, 0.84, 0.04, "Nothing quite forgets.", "5 % of the last universe's Meaning carries into the next"),
        };

        /// <summary>Lines of the constellation (mockup 31), by Invariant name.</summary>
        public static readonly (string a, string b)[] Edges =
        {
            ("Stellar Nurseries", "Emergence"), ("Emergence", "Directed Self-Organization"), ("Emergence", "Wider Weave"),
            ("Wider Weave", "Knotwork"), ("Knotwork", "Thermal Inertia"), ("Wider Weave", "Self-Weaving Patterns"),
            ("Self-Weaving Patterns", "Deep Time"), ("Deep Time", "Deep Time II"), ("Self-Weaving Patterns", "Braid"),
            ("Braid", "Archives"), ("Braid", "Dimensions"), ("Dimensions", "Arrow of Time"), ("Dimensions", "Conservation of Memory"),
        };

        public static bool HasText(string name) => Texts.ContainsKey(name);

        /// <summary>Every Invariant of the balance, in inscribing order, with its status for this journey state.</summary>
        public static List<InvariantEntry> Build(JourneyRules rules, JourneyState s)
        {
            var list = new List<InvariantEntry>();
            int limit = rules.InscribeLimit(s);
            bool room = s.Inscribed.Count < limit;
            for (int i = 0; i < rules.Config.Invariants.Count; i++)
            {
                var inv = rules.Config.Invariants[i];
                Texts.TryGetValue(inv.Name, out var t);
                double cost = inv.Cost * rules.CostMult(s);
                var e = new InvariantEntry
                {
                    Name = inv.Name, Cost = cost, Queued = s.Queued == inv.Name, Echo = s.Echoes.Contains(inv.Name),
                    Line = t?.Line ?? "", Effect = t?.Effect ?? "", Stage = t?.Stage ?? 0,
                    X = t?.X ?? 0.5, Y = t?.Y ?? 0.5,
                };
                if (s.Inscribed.Contains(inv.Name)) e.Status = InvariantStatus.Inscribed;
                else if (i >= limit) e.Status = InvariantStatus.Locked;
                else if (room && s.Budget >= cost) e.Status = InvariantStatus.Affordable;
                else e.Status = InvariantStatus.Ahead;
                list.Add(e);
            }
            return list;
        }

        /// <summary>The Invariant to show first: the queued one, else the cheapest affordable, else the next ahead.</summary>
        public static InvariantEntry Focus(List<InvariantEntry> entries)
        {
            InvariantEntry best = entries.Find(e => e.Queued);
            if (best != null) return best;
            foreach (var e in entries)
                if (e.Status == InvariantStatus.Affordable && (best == null || e.Cost < best.Cost)) best = e;
            return best ?? entries.Find(e => e.Status == InvariantStatus.Ahead) ?? entries.FindLast(e => e.Status == InvariantStatus.Inscribed);
        }

        /// <summary>Inscribing costs tuning steps now and makes every later universe larger (concept 5.7, 5.11).</summary>
        public static InscribePreview Preview(JourneyRules rules, JourneyState s, InvariantEntry e)
        {
            double after = Math.Max(0, s.Budget - e.Cost);
            int n = s.Inscribed.Count;
            double per = rules.Config.SizePerInvariant;
            return new InscribePreview(e.Cost, rules.TuningStepsFor(s.Budget), rules.TuningStepsFor(after),
                                       120.0 * (1 + per * n), 120.0 * (1 + per * (n + 1)));
        }

        /// <summary>Universe size now, as the log10 of its starting Order ("Universes now begin at 10^360").</summary>
        public static double StartOrder(JourneyRules rules, JourneyState s) => 120.0 * (1 + rules.Config.SizePerInvariant * s.Inscribed.Count);
    }
}
