using System;
using System.Collections.Generic;
using Entropile.Core.Universe;

namespace Entropile.PresentationLogic
{
    public sealed class SkyNode
    {
        public int Id;
        public Form Tier;
        public double X, Y;          // 0..1 in the sky area (upper 60 % of the screen)
        public double Fade = 1;      // 1 = fully there, falls to 0 while leaving
        public bool Leaving;
    }

    /// <summary>
    /// Turns tier shares into 12–24 nodes (implementation concept 5.1). Counts follow each tier's
    /// share; nodes appear and leave with hysteresis; positions come from a seeded Poisson-disc
    /// sampler, so the same universe always draws the same sky. Node ids survive, so Threads can
    /// stay attached; a Thread through a leaving node re-anchors to the nearest node of its tier
    /// (rule [G], to confirm in the paper prototype).
    /// </summary>
    public sealed class NodeLayout
    {
        public int MaxNodes = 24, MinNodes = 12;
        public double Hysteresis = 0.6;           // a count changes once the target is this far away
        public double MinDistance = 0.12;
        public double FadeSeconds = 2.0;

        Random _rng;
        readonly List<SkyNode> _nodes = new List<SkyNode>();
        int _nextId = 1;

        public NodeLayout(int seed) => _rng = new Random(seed);

        /// <summary>A new universe: a new sky (the old nodes are gone with the Heat Death).</summary>
        public void Reseed(int seed)
        {
            _rng = new Random(seed);
            _nodes.Clear();
        }
        public IReadOnlyList<SkyNode> Nodes => _nodes;

        /// <summary>Target node count per tier from the shares reaching each tier.</summary>
        public Dictionary<Form, double> Targets(IReadOnlyList<Form> liveTiers, Func<Form, double> share)
        {
            double sum = 0;
            foreach (var t in liveTiers) sum += Math.Max(0, share(t));
            var outp = new Dictionary<Form, double>();
            int total = Math.Max(MinNodes, Math.Min(MaxNodes, MinNodes + liveTiers.Count * 2));
            foreach (var t in liveTiers)
                outp[t] = Math.Max(1, sum > 0 ? Math.Max(0, share(t)) / sum * total : total / (double)liveTiers.Count);
            return outp;
        }

        public void Update(IReadOnlyList<Form> liveTiers, Func<Form, double> share, double dt)
        {
            var targets = Targets(liveTiers, share);
            foreach (var t in liveTiers)
            {
                int have = Count(t);
                double want = targets[t];
                if (want - have >= Hysteresis && Alive() < MaxNodes) Add(t);
                else if (have - want >= Hysteresis && have > 1) Remove(t);
            }
            foreach (var n in _nodes)
                if (!IsLive(liveTiers, n.Tier) && !n.Leaving) n.Leaving = true;
            foreach (var n in _nodes) if (n.Leaving) n.Fade -= dt / FadeSeconds;
            _nodes.RemoveAll(n => n.Fade <= 0);
        }

        static bool IsLive(IReadOnlyList<Form> live, Form t) { foreach (var x in live) if (x == t) return true; return false; }
        int Count(Form t) { int c = 0; foreach (var n in _nodes) if (n.Tier == t && !n.Leaving) c++; return c; }
        int Alive() { int c = 0; foreach (var n in _nodes) if (!n.Leaving) c++; return c; }

        void Add(Form t)
        {
            // Poisson-disc by rejection: best of 30 candidates, farthest from every living node
            double bx = 0.5, by = 0.5, bestD = -1;
            for (int k = 0; k < 30; k++)
            {
                double x = 0.08 + _rng.NextDouble() * 0.84, y = 0.08 + _rng.NextDouble() * 0.84;
                double d = double.MaxValue;
                foreach (var n in _nodes) if (!n.Leaving) d = Math.Min(d, Math.Sqrt((n.X - x) * (n.X - x) + (n.Y - y) * (n.Y - y)));
                if (d > bestD) { bestD = d; bx = x; by = y; }
                if (d >= MinDistance * 1.5) break;
            }
            _nodes.Add(new SkyNode { Id = _nextId++, Tier = t, X = bx, Y = by });
        }

        void Remove(Form t)
        {
            for (int i = _nodes.Count - 1; i >= 0; i--)
                if (_nodes[i].Tier == t && !_nodes[i].Leaving) { _nodes[i].Leaving = true; return; }
        }

        /// <summary>Where a Thread anchored at a leaving node moves: the nearest living node of the same tier.</summary>
        public SkyNode Reanchor(SkyNode leaving)
        {
            SkyNode best = null;
            double bd = double.MaxValue;
            foreach (var n in _nodes)
            {
                if (n.Leaving || n.Tier != leaving.Tier) continue;
                double d = (n.X - leaving.X) * (n.X - leaving.X) + (n.Y - leaving.Y) * (n.Y - leaving.Y);
                if (d < bd) { bd = d; best = n; }
            }
            return best;
        }

        public SkyNode Hit(double x, double y, double radius)
        {
            SkyNode best = null;
            double bd = radius * radius;
            foreach (var n in _nodes)
            {
                if (n.Leaving) continue;
                double d = (n.X - x) * (n.X - x) + (n.Y - y) * (n.Y - y);
                if (d <= bd) { bd = d; best = n; }
            }
            return best;
        }
    }
}
