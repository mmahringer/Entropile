using System;
using System.Collections.Generic;
using Entropile.Core.Universe;

namespace Entropile.PresentationLogic
{
    /// <summary>What a finished gesture means (implementation concept 5.4).</summary>
    public enum GestureKind { None, Inspect, Pan, Weave, Knot, Cut }

    public sealed class GestureResult
    {
        public GestureKind Kind;
        public List<SkyNode> Nodes = new List<SkyNode>();
        public Form[] Tiers;
        public bool SkipsTiers;
        public bool ValidOrder = true;     // cascade order (a Thread follows the decay downhill)
        public int CutThreadIndex = -1;
        public string Reason;              // why a gesture did nothing (shown softly, never as an error)
    }

    /// <summary>
    /// Turns touch samples into Weaving: press on a node and drag through nodes = a Thread; press on
    /// empty sky = pan; a tap = inspect (never progress); a long press on a Thread then drag off = cut;
    /// a drawn path that crosses an existing Thread = a Knot (when Knots exist), never a cut. Pure
    /// geometry in sky coordinates (0..1), so it is unit-tested without a device.
    /// </summary>
    public sealed class WeaveGesture
    {
        public double SnapRadius = 0.06;          // ≥ 44 pt on a phone
        public double TapMaxMove = 0.015, TapMaxSeconds = 0.3, LongPressSeconds = 0.4;

        readonly NodeLayout _layout;
        readonly List<(double x, double y, double t)> _path = new List<(double, double, double)>();
        readonly List<SkyNode> _chain = new List<SkyNode>();
        readonly List<SkyNode> _sequence = new List<SkyNode>();
        bool _onNode, _active;

        /// <summary>
        /// Accessibility (concept 5.8, settings): a tap on a node adds it to a chain instead of inspecting;
        /// tapping the last node again weaves the chain, a tap on empty sky lets it go. Same effect as drawing.
        /// </summary>
        public bool Sequential;

        public WeaveGesture(NodeLayout layout) => _layout = layout;

        public IReadOnlyList<SkyNode> Preview => _chain;
        /// <summary>The chain tapped so far in sequential mode.</summary>
        public IReadOnlyList<SkyNode> Sequence => _sequence;
        public void ClearSequence() => _sequence.Clear();

        public void Down(double x, double y, double t)
        {
            _path.Clear(); _chain.Clear();
            _path.Add((x, y, t));
            var n = _layout.Hit(x, y, SnapRadius);
            _onNode = n != null;
            if (n != null) _chain.Add(n);
            _active = true;
        }

        public void Move(double x, double y, double t)
        {
            if (!_active) return;
            _path.Add((x, y, t));
            if (!_onNode) return;
            var n = _layout.Hit(x, y, SnapRadius);
            if (n != null && _chain[_chain.Count - 1] != n && !_chain.Contains(n)) _chain.Add(n);
        }

        /// <param name="threadSegments">Polylines of the Threads on screen, to detect Knots and cuts.</param>
        public GestureResult Up(double x, double y, double t, IReadOnlyList<IReadOnlyList<(double x, double y)>> threadSegments, bool knotsAvailable)
        {
            _active = false;
            _path.Add((x, y, t));
            var r = new GestureResult();
            var (x0, y0, t0) = _path[0];
            double moved = Math.Sqrt((x - x0) * (x - x0) + (y - y0) * (y - y0));
            double dur = t - t0;
            if (moved <= TapMaxMove && dur <= TapMaxSeconds && Sequential)
                return SequentialTap(_chain.Count > 0 ? _chain[0] : null);
            if (moved <= TapMaxMove && dur <= TapMaxSeconds)
            {
                r.Kind = GestureKind.Inspect;
                r.Nodes.AddRange(_chain);
                return r;
            }
            if (!_onNode)
            {
                int hit = HitThread(x0, y0, threadSegments);
                if (hit >= 0 && HeldStill(LongPressSeconds) && moved > SnapRadius)
                {
                    r.Kind = GestureKind.Cut;
                    r.CutThreadIndex = hit;
                    return r;
                }
                r.Kind = GestureKind.Pan;
                return r;
            }
            r.Nodes.AddRange(_chain);
            if (_chain.Count < 2) { r.Kind = GestureKind.None; r.Reason = "a thread needs two lights"; return r; }
            if (knotsAvailable && CrossesAny(threadSegments)) { r.Kind = GestureKind.Knot; return r; }
            return FromChain(_chain, r);
        }

        GestureResult SequentialTap(SkyNode n)
        {
            var r = new GestureResult { Kind = GestureKind.None };
            if (n == null) { _sequence.Clear(); return r; }
            bool finish = _sequence.Count > 0 && _sequence[_sequence.Count - 1] == n;
            if (!finish)
            {
                if (!_sequence.Contains(n)) _sequence.Add(n);
                return r;
            }
            var chain = new List<SkyNode>(_sequence);
            _sequence.Clear();
            r.Nodes.AddRange(chain);
            if (chain.Count < 2) { r.Reason = "a thread needs two lights"; return r; }
            return FromChain(chain, r);
        }

        /// <summary>A chain of nodes as a Thread: tiers in order, downhill only.</summary>
        static GestureResult FromChain(List<SkyNode> chain, GestureResult r)
        {
            // tiers in drawn order, consecutive duplicates collapsed
            var tiers = new List<Form>();
            foreach (var n in chain) if (tiers.Count == 0 || tiers[tiers.Count - 1] != n.Tier) tiers.Add(n.Tier);
            for (int i = 1; i < tiers.Count; i++)
            {
                if (tiers[i] <= tiers[i - 1]) { r.ValidOrder = false; r.Kind = GestureKind.None; r.Reason = "the light only falls one way"; return r; }
                if ((int)tiers[i] - (int)tiers[i - 1] > 1) r.SkipsTiers = true;
            }
            if (tiers.Count < 2) { r.Kind = GestureKind.None; r.Reason = "a thread needs two kinds of light"; return r; }
            r.Kind = GestureKind.Weave;
            r.Tiers = tiers.ToArray();
            return r;
        }

        bool HeldStill(double seconds)
        {
            var (x0, y0, t0) = _path[0];
            foreach (var (x, y, t) in _path)
            {
                if (t - t0 >= seconds) return true;
                if (Math.Abs(x - x0) + Math.Abs(y - y0) > TapMaxMove) return false;
            }
            return false;
        }

        int HitThread(double x, double y, IReadOnlyList<IReadOnlyList<(double x, double y)>> threads)
        {
            for (int i = 0; i < threads.Count; i++)
                for (int k = 1; k < threads[i].Count; k++)
                    if (DistToSegment(x, y, threads[i][k - 1], threads[i][k]) <= SnapRadius * 0.5) return i;
            return -1;
        }

        bool CrossesAny(IReadOnlyList<IReadOnlyList<(double x, double y)>> threads)
        {
            for (int p = 1; p < _path.Count; p++)
                foreach (var th in threads)
                    for (int k = 1; k < th.Count; k++)
                        if (Intersects((_path[p - 1].x, _path[p - 1].y), (_path[p].x, _path[p].y), th[k - 1], th[k])) return true;
            return false;
        }

        static double DistToSegment(double px, double py, (double x, double y) a, (double x, double y) b)
        {
            double dx = b.x - a.x, dy = b.y - a.y, l2 = dx * dx + dy * dy;
            double u = l2 == 0 ? 0 : Math.Max(0, Math.Min(1, ((px - a.x) * dx + (py - a.y) * dy) / l2));
            double cx = a.x + u * dx - px, cy = a.y + u * dy - py;
            return Math.Sqrt(cx * cx + cy * cy);
        }

        static bool Intersects((double x, double y) p1, (double x, double y) p2, (double x, double y) q1, (double x, double y) q2)
        {
            double d1 = Cross(q1, q2, p1), d2 = Cross(q1, q2, p2), d3 = Cross(p1, p2, q1), d4 = Cross(p1, p2, q2);
            return ((d1 > 0 && d2 < 0) || (d1 < 0 && d2 > 0)) && ((d3 > 0 && d4 < 0) || (d3 < 0 && d4 > 0));
        }

        static double Cross((double x, double y) a, (double x, double y) b, (double x, double y) c) =>
            (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);

        /// <summary>The command a gesture turns into (null if it is not a universe change).</summary>
        public static Command ToCommand(GestureResult r, IReadOnlyList<WovenThread> threads)
        {
            switch (r.Kind)
            {
                case GestureKind.Weave: return new Command.WeaveChain { Tiers = r.Tiers, SkipsTiers = r.SkipsTiers };
                case GestureKind.Knot: return new Command.TieKnot();
                case GestureKind.Cut when r.CutThreadIndex >= 0 && r.CutThreadIndex < threads.Count:
                    return new Command.Cut { Thread = threads[r.CutThreadIndex] };
                default: return null;
            }
        }
    }
}
