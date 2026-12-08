using System.Collections.Generic;
using Entropile.Core.Universe;
using Entropile.PresentationLogic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// The Sky (implementation concept 5.1): nodes and Threads drawn with Painter2D, Weaving gestures in,
    /// commands out. No tapping mechanic: a tap only inspects. The heat tints the whole field.
    /// </summary>
    public sealed class SkyElement : VisualElement
    {
        readonly NodeLayout _layout;
        readonly WeaveGesture _gesture;
        readonly List<IReadOnlyList<(double x, double y)>> _threadLines = new List<IReadOnlyList<(double x, double y)>>();
        UniverseSim _sim;
        Vector2 _finger;
        bool _down;
        double _clock;

        /// <summary>A gesture became a universe command (the root queues it on the HumanPlayer).</summary>
        public System.Action<Command> Commanded;
        /// <summary>Any touch: presence.</summary>
        public System.Action Touched;
        /// <summary>A tap on a node: the root shows the tier in the Cascade sheet.</summary>
        public System.Action<Form> Inspected;
        /// <summary>A gesture that did nothing, with a soft reason ("the light only falls one way").</summary>
        public System.Action<string> Declined;

        readonly List<Label> _memoryLabels = new List<Label>();
        IReadOnlyList<(string text, bool hot)> _memories;

        /// <summary>
        /// The final universe (concept 5.14): its nodes are past universes, labelled with their epitaphs;
        /// Scars return as hot nodes. Null for an ordinary universe.
        /// </summary>
        public void SetMemories(IReadOnlyList<(string text, bool hot)> memories)
        {
            _memories = memories;
            foreach (var l in _memoryLabels) Remove(l);
            _memoryLabels.Clear();
            if (memories == null) return;
            foreach (var (text, hot) in memories)
            {
                var l = new Label(text);
                l.AddToClassList("memory");
                l.EnableInClassList("memory--hot", hot);
                l.pickingMode = PickingMode.Ignore;
                l.style.position = Position.Absolute;
                _memoryLabels.Add(l);
                Add(l);
            }
        }

        void PlaceMemories()
        {
            if (_memories == null) return;
            var nodes = _layout.Nodes;
            for (int i = 0; i < _memoryLabels.Count; i++)
            {
                var l = _memoryLabels[i];
                if (i >= nodes.Count || nodes[i].Leaving) { l.style.display = DisplayStyle.None; continue; }
                l.style.display = DisplayStyle.Flex;
                l.style.left = (float)(nodes[i].X * contentRect.width) + 8f;
                l.style.top = (float)(nodes[i].Y * contentRect.height) - 6f;
            }
        }

        bool MemoryHot(int i) => _memories != null && i < _memories.Count && _memories[i].hot;

        readonly VisualElement _backdrop, _bodies;
        int _seed;
        SkyArt.Era _era = SkyArt.Era.Blue;
        float _w, _h;

        /// <summary>A full-size drawing layer under the memory labels; it never takes a touch (the Sky does).</summary>
        VisualElement Layer(System.Action<MeshGenerationContext> draw)
        {
            var v = new VisualElement();
            v.AddToClassList("sky-layer");
            v.pickingMode = PickingMode.Ignore;
            v.generateVisualContent += draw;
            Add(v);
            return v;
        }

        public SkyElement(int seed)
        {
            _seed = seed;
            _layout = new NodeLayout(seed);
            _gesture = new WeaveGesture(_layout);
            AddToClassList("sky");
            pickingMode = PickingMode.Position;
            _backdrop = Layer(DrawBackdrop);
            _bodies = Layer(Draw);
            RegisterCallback<PointerDownEvent>(OnDown);
            RegisterCallback<PointerMoveEvent>(OnMove);
            RegisterCallback<PointerUpEvent>(OnUp);
        }

        /// <summary>
        /// The guided first Thread (mockup 04): a ghost path from the first light of one tier to the first of
        /// the next, drawn until the player weaves. Null hides it.
        /// </summary>
        public Form[] Ghost;

        readonly List<(Form? tier, Color color, double at)> _ripples = new List<(Form?, Color, double)>();
        double _glowAt = double.NaN;
        const double RippleSeconds = 2.4, GlowSeconds = 2.5;

        /// <summary>A first-time moment: rings spread from the first light of a tier, or from the middle (null).</summary>
        public void Ripple(Form? tier, Color color, double now) => _ripples.Add((tier, color, now));

        /// <summary>A first-time moment: the Threads brighten and settle.</summary>
        public void GlowThreads(double now) => _glowAt = now;

        public void NewUniverse(int seed)
        {
            _gesture.ClearSequence();
            _layout.Reseed(seed);
            _seed = seed;
            _era = SkyArt.Era.Blue;
            _backdrop.MarkDirtyRepaint();       // a new universe, a new star field
        }

        /// <summary>Accessibility setting: weave by tapping nodes in turn.</summary>
        public bool Sequential { get => _gesture.Sequential; set => _gesture.Sequential = value; }

        /// <summary>Per frame: follow the running universe (node counts follow tier shares).</summary>
        public void Tick(UniverseSim sim, double dt, double clock)
        {
            _sim = sim;
            _clock = clock;
            if (sim != null) _layout.Update(sim.LiveTiers(), sim.ShareOf, dt);
            RebuildThreadLines();
            PlaceMemories();
            var era = SkyArt.EraOf(sim == null ? 0 : Eras.PaletteT(sim.Epoch));
            if (era != _era || contentRect.width != _w || contentRect.height != _h)
            {
                _era = era;
                _w = contentRect.width;
                _h = contentRect.height;
                _backdrop.MarkDirtyRepaint();   // the backdrop is redrawn only when the era or the size changes
            }
            _bodies.MarkDirtyRepaint();
        }

        void DrawBackdrop(MeshGenerationContext ctx)
        {
            float w = contentRect.width, h = contentRect.height;
            if (w <= 0 || h <= 0) return;
            SkyArt.Backdrop(ctx.painter2D, w, h, _era, _seed);
        }

        readonly Vector2[] _pts = new Vector2[16];

        int Points(IReadOnlyList<(double x, double y)> line)
        {
            int n = System.Math.Min(line.Count, _pts.Length);
            for (int k = 0; k < n; k++) _pts[k] = ToPx(line[k].x, line[k].y);
            return n;
        }

        (double x, double y) ToUnit(Vector2 p) =>
            (contentRect.width > 0 ? p.x / contentRect.width : 0, contentRect.height > 0 ? p.y / contentRect.height : 0);

        Vector2 ToPx(double x, double y) => new Vector2((float)(x * contentRect.width), (float)(y * contentRect.height));

        void OnDown(PointerDownEvent e)
        {
            Touched?.Invoke();
            var (x, y) = ToUnit(e.localPosition);
            _gesture.Down(x, y, _clock);
            _finger = e.localPosition;
            _down = true;
            this.CapturePointer(e.pointerId);
        }

        void OnMove(PointerMoveEvent e)
        {
            if (!_down) return;
            var (x, y) = ToUnit(e.localPosition);
            _gesture.Move(x, y, _clock);
            _finger = e.localPosition;
        }

        void OnUp(PointerUpEvent e)
        {
            if (!_down) return;
            _down = false;
            this.ReleasePointer(e.pointerId);
            Touched?.Invoke();
            var (x, y) = ToUnit(e.localPosition);
            var r = _gesture.Up(x, y, _clock, _threadLines, _sim != null && _sim.HasKnots);
            if (r.Kind == GestureKind.Inspect && r.Nodes.Count > 0) { Inspected?.Invoke(r.Nodes[0].Tier); return; }
            if (r.Reason != null) { Declined?.Invoke(r.Reason); return; }
            if (_sim == null) return;
            var cmd = WeaveGesture.ToCommand(r, _sim.Threads);
            if (cmd != null) Commanded?.Invoke(cmd);
        }

        /// <summary>A Thread is drawn through the first live node of each of its tiers.</summary>
        void RebuildThreadLines()
        {
            _threadLines.Clear();
            if (_sim == null) return;
            foreach (var th in _sim.Threads)
            {
                var pts = new List<(double x, double y)>();
                if (th.Tiers != null)
                    foreach (var tier in th.Tiers)
                    {
                        var n = FirstNode(tier);
                        if (n != null) pts.Add((n.X, n.Y));
                    }
                _threadLines.Add(pts);
            }
        }

        SkyNode FirstNode(Form tier)
        {
            foreach (var n in _layout.Nodes) if (n.Tier == tier && !n.Leaving) return n;
            return null;
        }

        float Glow()
        {
            if (double.IsNaN(_glowAt)) return 0;
            double u = (_clock - _glowAt) / GlowSeconds;
            if (u >= 1 || u < 0) { _glowAt = double.NaN; return 0; }
            return (float)(u < 0.15 ? u / 0.15 : System.Math.Pow(1 - (u - 0.15) / 0.85, 2));
        }

        void DrawRipples(Painter2D p)
        {
            float rmax = Mathf.Max(contentRect.width, contentRect.height) * 0.5f;
            for (int i = _ripples.Count - 1; i >= 0; i--)
            {
                var (tier, color, at) = _ripples[i];
                double u = (_clock - at) / RippleSeconds;
                if (u >= 1 || u < 0) { _ripples.RemoveAt(i); continue; }
                Vector2 c;
                if (tier == null) c = new Vector2(contentRect.width * 0.5f, contentRect.height * 0.3f);
                else
                {
                    var n = FirstNode(tier.Value);
                    if (n == null) continue;               // the tier's first light has not appeared yet
                    c = ToPx(n.X, n.Y);
                }
                for (int k = 0; k < 3; k++)                // three rings, one after the other
                {
                    float uk = (float)u * 1.4f - k * 0.2f;
                    if (uk <= 0 || uk >= 1) continue;
                    float ease = 1 - (1 - uk) * (1 - uk);
                    p.strokeColor = Palette.WithAlpha(color, 0.7f * (1 - uk));
                    p.lineWidth = 2.5f * (1 - uk) + 0.5f;
                    p.BeginPath(); p.Arc(c, 6f + ease * rmax * (tier == null ? 1f : 0.35f), Angle.Degrees(0f), Angle.Degrees(360f)); p.Stroke();
                }
            }
        }

        void DrawGhost(Painter2D p)
        {
            if (Ghost == null || Ghost.Length < 2 || _down) return;
            var a = FirstNode(Ghost[0]);
            var b = FirstNode(Ghost[1]);
            if (a == null || b == null) return;
            Vector2 pa = ToPx(a.X, a.Y), pb = ToPx(b.X, b.Y);
            float cycle = (float)(_clock % 2.4 / 2.4);            // press, drag, release, rest
            float u = Mathf.Clamp01((cycle - 0.15f) / 0.6f);
            float alpha = cycle < 0.85f ? 0.85f : (1 - cycle) / 0.15f * 0.85f;
            float rr = Mathf.Min(contentRect.width, contentRect.height) * 0.05f;

            // dashed path
            p.strokeColor = Palette.WithAlpha(Palette.Gold, 0.35f);
            p.lineWidth = 2f;
            const int dashes = 14;
            for (int i = 0; i < dashes; i += 2)
            {
                p.BeginPath();
                p.MoveTo(Vector2.Lerp(pa, pb, i / (float)dashes));
                p.LineTo(Vector2.Lerp(pa, pb, (i + 1) / (float)dashes));
                p.Stroke();
            }
            // rings on both ends, the finger travelling between them
            p.strokeColor = Palette.WithAlpha(Palette.Gold, 0.5f * alpha);
            p.BeginPath(); p.Arc(pa, rr, Angle.Degrees(0f), Angle.Degrees(360f)); p.Stroke();
            p.BeginPath(); p.Arc(pb, rr, Angle.Degrees(0f), Angle.Degrees(360f)); p.Stroke();
            var finger = Vector2.Lerp(pa, pb, u * u * (3 - 2 * u));
            p.fillColor = Palette.WithAlpha(Palette.Ink, 0.55f * alpha);
            p.BeginPath(); p.Arc(finger, rr * 0.45f, Angle.Degrees(0f), Angle.Degrees(360f)); p.Fill();
        }

        void Draw(MeshGenerationContext ctx)
        {
            var p = ctx.painter2D;
            float w = contentRect.width, h = contentRect.height;
            if (w <= 0 || h <= 0) return;
            float s = Mathf.Min(w / 430f, h / 932f * 1.15f);      // the mockups' points at a 430 pt wide screen
            float heatT = _sim == null ? 0 : Mathf.Clamp01((float)(_sim.Heat / System.Math.Max(1e-9, _sim.ScorchLine)));
            var era = Palette.EraTint(_sim == null ? 1 : Eras.PaletteT(_sim.Epoch));
            var tint = Color.Lerp(era, Palette.Red, heatT);
            float tintShare = 0.15f + 0.35f * heatT;

            // the heat lies over the whole field (concept 5.6): a warm veil that thickens towards Scorch
            if (heatT > 0.05f)
            {
                p.fillColor = Palette.WithAlpha(Palette.Red, 0.10f * heatT);
                p.BeginPath();
                p.MoveTo(new Vector2(0, 0)); p.LineTo(new Vector2(w, 0)); p.LineTo(new Vector2(w, h)); p.LineTo(new Vector2(0, h));
                p.ClosePath(); p.Fill();
            }

            // Threads: gold curves with a soft glow, amber when they hurry the fall
            float glow = Glow();
            for (int i = 0; i < _threadLines.Count; i++)
            {
                var line = _threadLines[i];
                if (line.Count < 2) continue;
                var th = _sim.Threads[i];
                var col = th.Accel ? Palette.Amber : Color.Lerp(Palette.Gold, Palette.Ink, glow * 0.6f);
                float width = (1.4f + (float)System.Math.Min(2.5, th.Strength)) * s + 3f * glow;
                SkyArt.Thread(p, _pts, Points(line), col, width, th.Accel ? 0.85f : 0.6f + 0.3f * (float)System.Math.Min(1, th.Strength));
            }

            // the chain being woven: dashed rings round its nodes, a thread to the finger (mockup 08)
            var chain = _gesture.Preview;
            if (_down && chain.Count > 0)
            {
                foreach (var n in chain) SkyArt.DashedRing(p, ToPx(n.X, n.Y), 28 * s, Palette.WithAlpha(Palette.Gold, 0.8f));
                int k = 0;
                foreach (var n in chain) { if (k >= _pts.Length - 1) break; _pts[k++] = ToPx(n.X, n.Y); }
                _pts[k++] = _finger;
                SkyArt.Thread(p, _pts, k, Palette.Ink, 1.6f * s, 0.7f);
                SkyArt.Disc(p, _finger, 17 * s, Palette.WithAlpha(Palette.Ink, 0.15f));
            }

            // the chain tapped so far (sequential selection)
            var seq = _gesture.Sequence;
            if (seq.Count > 0)
            {
                int k = 0;
                foreach (var n in seq) { if (k >= _pts.Length) break; _pts[k++] = ToPx(n.X, n.Y); SkyArt.DashedRing(p, ToPx(n.X, n.Y), 28 * s, Palette.WithAlpha(Palette.Gold, 0.7f)); }
                SkyArt.Thread(p, _pts, k, Palette.Gold, 1.6f * s, 0.6f);
            }

            DrawGhost(p);
            DrawRipples(p);

            // the bodies
            for (int ni = 0; ni < _layout.Nodes.Count; ni++)
            {
                var n = _layout.Nodes[ni];
                var at = ToPx(n.X, n.Y);
                float a = (float)n.Fade;
                if (_memories != null)
                {
                    bool hot = MemoryHot(ni);
                    SkyArt.Memory(p, at, s, hot ? Palette.Amber : Color.Lerp(Palette.Tier(n.Tier), tint, tintShare), hot, a);
                    continue;
                }
                SkyArt.Body(p, n.Tier, at, s, n.Id * 7919 + _seed, tint, tintShare, a, _clock);
            }
        }
    }
}
