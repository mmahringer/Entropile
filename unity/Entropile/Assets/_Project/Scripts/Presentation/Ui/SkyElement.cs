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

        public SkyElement(int seed)
        {
            _layout = new NodeLayout(seed);
            _gesture = new WeaveGesture(_layout);
            AddToClassList("sky");
            pickingMode = PickingMode.Position;
            generateVisualContent += Draw;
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

        public void NewUniverse(int seed) { _gesture.ClearSequence(); _layout.Reseed(seed); }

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
            MarkDirtyRepaint();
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
            double heatT = _sim == null ? 0 : Mathf.Clamp01((float)(_sim.Heat / System.Math.Max(1e-9, _sim.ScorchLine)));
            var tint = Palette.EraTint(_sim == null ? 1 : Eras.PaletteT(_sim.Epoch));

            // Threads
            for (int i = 0; i < _threadLines.Count; i++)
            {
                var line = _threadLines[i];
                if (line.Count < 2) continue;
                var th = _sim.Threads[i];
                p.strokeColor = th.Accel ? Palette.WithAlpha(Palette.Amber, 0.8f) : Palette.WithAlpha(Palette.Gold, 0.55f + 0.3f * (float)System.Math.Min(1, th.Strength));
                p.lineWidth = 1.5f + (float)System.Math.Min(3, th.Strength);
                float glow = Glow();
                if (glow > 0)
                {
                    p.strokeColor = Color.Lerp(p.strokeColor, Palette.Ink, glow * 0.6f);
                    p.lineWidth += 4f * glow;
                }
                p.BeginPath();
                p.MoveTo(ToPx(line[0].x, line[0].y));
                for (int k = 1; k < line.Count; k++) p.LineTo(ToPx(line[k].x, line[k].y));
                p.Stroke();
            }

            // the chain being woven
            var chain = _gesture.Preview;
            if (_down && chain.Count > 0)
            {
                p.strokeColor = Palette.WithAlpha(Palette.Ink, 0.7f);
                p.lineWidth = 2f;
                p.BeginPath();
                p.MoveTo(ToPx(chain[0].X, chain[0].Y));
                for (int k = 1; k < chain.Count; k++) p.LineTo(ToPx(chain[k].X, chain[k].Y));
                p.LineTo(_finger);
                p.Stroke();
            }

            // the chain tapped so far (sequential selection)
            var seq = _gesture.Sequence;
            if (seq.Count > 0)
            {
                p.strokeColor = Palette.WithAlpha(Palette.Gold, 0.6f);
                p.lineWidth = 2f;
                p.BeginPath();
                p.MoveTo(ToPx(seq[0].X, seq[0].Y));
                for (int k = 1; k < seq.Count; k++) p.LineTo(ToPx(seq[k].X, seq[k].Y));
                if (seq.Count == 1) p.LineTo(ToPx(seq[0].X + 0.004, seq[0].Y));
                p.Stroke();
            }

            DrawGhost(p);
            DrawRipples(p);

            // nodes
            float r0 = Mathf.Min(w, h) * 0.018f;
            for (int ni = 0; ni < _layout.Nodes.Count; ni++)
            {
                var n = _layout.Nodes[ni];
                var c = Color.Lerp(Palette.Tier(n.Tier), tint, 0.35f);
                if (MemoryHot(ni)) c = Palette.Red;
                c = Color.Lerp(c, Palette.Red, (float)heatT * 0.4f);
                var at = ToPx(n.X, n.Y);
                p.fillColor = Palette.WithAlpha(c, 0.12f * (float)n.Fade);
                p.BeginPath(); p.Arc(at, r0 * 2.6f, Angle.Degrees(0f), Angle.Degrees(360f)); p.Fill();
                p.fillColor = Palette.WithAlpha(c, (float)n.Fade);
                p.BeginPath(); p.Arc(at, r0, Angle.Degrees(0f), Angle.Degrees(360f)); p.Fill();
            }
        }
    }
}
