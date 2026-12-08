using System.Collections.Generic;
using Entropile.Core.Universe;
using Entropile.PresentationLogic;
using Entropile.Services.Format;
using UnityEngine;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// The Sky (implementation concept 5.1): nodes and Threads drawn with Painter2D, Weaving gestures in,
    /// commands out. A tap on a node stirs its tier (PROVISIONAL tap boost) where <see cref="Tapped"/> is set,
    /// otherwise it inspects. The heat tints the whole field. Every act answers on the Sky: blooms, bursts of
    /// Light flowing to the counter, pulses along new Threads, bodies that grow with their tier's Forms.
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
        /// <summary>A tap on a node: the root shows the tier in the Cascade sheet (where <see cref="Tapped"/> is not set).</summary>
        public System.Action<Form> Inspected;
        /// <summary>A tap on a node: the main Sky stirs its tier (PROVISIONAL tap boost).</summary>
        public System.Action<SkyNode> Tapped;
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
                l.style.left = (float)(nodes[i].X * contentRect.width) + 8f + _sway.x;
                l.style.top = (float)(nodes[i].Y * contentRect.height) - 6f + _sway.y;
            }
        }

        bool MemoryHot(int i) => _memories != null && i < _memories.Count && _memories[i].hot;

        readonly VisualElement _backdrop, _far, _near, _bodies;
        int _seed;

        /// <summary>
        /// Where the player looks into the endless Sky: turning the phone or dragging empty sky moves the two
        /// star layers (they wrap, so the Sky never ends); the bodies only sway. The root shares one look
        /// between the main Sky and the side slot's.
        /// </summary>
        public SkyLook Look = new SkyLook();
        /// <summary>A drag on empty sky pans the stars (on unless the root turns it off).</summary>
        public bool DragToLook = true;
        // tile sizes in Sky widths and heights: different, so the two layers never repeat together
        const float FarTileW = 1.25f, FarTileH = 1.1f, NearTileW = 1.7f, NearTileH = 1.45f, FarDepth = 0.55f;
        Vector2 _sway;
        bool _panCandidate, _panning;
        double _downAt;
        Vector2 _panFrom;

        /// <summary>How far the bodies hang off their places just now (pixels), for overlays that point at nodes.</summary>
        public Vector2 Sway => _sway;
        SkyArt.Era _era = SkyArt.Era.Blue;
        float _w, _h;

        /// <summary>A full-size drawing layer under the memory labels; it never takes a touch (the Sky does).</summary>
        VisualElement Layer(System.Action<MeshGenerationContext> draw, string cls = "sky-layer")
        {
            var v = new VisualElement();
            v.AddToClassList(cls);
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
            _far = Layer(ctx => DrawStars(ctx, false), "sky-tile");
            _near = Layer(ctx => DrawStars(ctx, true), "sky-tile");
            _bodies = Layer(Draw);
            RegisterCallback<PointerDownEvent>(OnDown);
            RegisterCallback<PointerMoveEvent>(OnMove);
            RegisterCallback<PointerUpEvent>(OnUp);
        }

        /// <summary>
        /// The guided first Thread (mockup 04): a ghost path from the first light of one tier to the first of
        /// the next, drawn until the player weaves. One tier only: a finger taps its first light (the Path's
        /// "tap a light" goal). Null hides it.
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
            _far.MarkDirtyRepaint();
            _near.MarkDirtyRepaint();
            _motes.Clear(); _rings.Clear(); _bumps.Clear(); _born.Clear(); _pulses.Clear();
            foreach (var f in _floaters) f.Until = 0;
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
            Ambient(dt);
            UpdateReady();
            PlaceFloaters();
            var era = SkyArt.EraOf(sim == null ? 0 : Eras.PaletteT(sim.Epoch));
            if (era != _era || contentRect.width != _w || contentRect.height != _h)
            {
                _era = era;
                _w = contentRect.width;
                _h = contentRect.height;
                _backdrop.MarkDirtyRepaint();   // the backdrop is redrawn only when the era or the size changes
                SizeTile(_far, FarTileW, FarTileH);
                SizeTile(_near, NearTileW, NearTileH);
            }
            Follow();
            _bodies.MarkDirtyRepaint();
        }

        void SizeTile(VisualElement layer, float tw, float th)
        {
            layer.style.width = 2 * tw * _w;      // two tiles across and down: moved by less than a tile, it always covers the screen
            layer.style.height = 2 * th * _h;
            layer.MarkDirtyRepaint();
        }

        /// <summary>Per frame: the star layers move with the look (a transform, no redraw); the bodies sway.</summary>
        void Follow()
        {
            float w = contentRect.width, h = contentRect.height;
            if (w <= 0 || h <= 0) return;
            var (fx, fy) = Look.TileOffset(w, FarTileW * w, FarTileH * h, FarDepth);
            _far.style.translate = new StyleTranslate(new Translate(-(float)fx, -(float)fy));
            var (nx, ny) = Look.TileOffset(w, NearTileW * w, NearTileH * h);
            _near.style.translate = new StyleTranslate(new Translate(-(float)nx, -(float)ny));
            var (sx, sy) = Look.Sway(w);
            _sway = new Vector2((float)sx, (float)sy);
            _bodies.style.translate = new StyleTranslate(new Translate(_sway.x, _sway.y));
        }

        void DrawStars(MeshGenerationContext ctx, bool near)
        {
            float w = contentRect.width, h = contentRect.height;
            if (w <= 0 || h <= 0) return;
            float tw = near ? NearTileW : FarTileW, th = near ? NearTileH : FarTileH;
            SkyArt.StarTile(ctx.painter2D, tw * w, th * h, w / 430f, _era, _seed, near, tw * th);
        }

        void DrawBackdrop(MeshGenerationContext ctx)
        {
            float w = contentRect.width, h = contentRect.height;
            if (w <= 0 || h <= 0) return;
            SkyArt.Backdrop(ctx.painter2D, w, h, _era);
        }

        readonly Vector2[] _pts = new Vector2[16];

        int Points(IReadOnlyList<(double x, double y)> line)
        {
            int n = System.Math.Min(line.Count, _pts.Length);
            for (int k = 0; k < n; k++) _pts[k] = ToPx(line[k].x, line[k].y);
            return n;
        }

        /// <summary>A touch in this element to Sky units: the bodies' sway is taken off, so a finger finds the node it sees.</summary>
        (double x, double y) ToUnit(Vector2 p) =>
            (contentRect.width > 0 ? (p.x - _sway.x) / contentRect.width : 0, contentRect.height > 0 ? (p.y - _sway.y) / contentRect.height : 0);

        Vector2 ToPx(double x, double y) => new Vector2((float)(x * contentRect.width), (float)(y * contentRect.height));

        void OnDown(PointerDownEvent e)
        {
            Touched?.Invoke();
            var (x, y) = ToUnit(e.localPosition);
            _gesture.Down(x, y, _clock);
            _finger = (Vector2)e.localPosition - _sway;
            _down = true;
            this.CapturePointer(e.pointerId);
            // empty sky under the finger: a quick drag looks around (a still press first may be a cut instead)
            _panCandidate = DragToLook && _gesture.Preview.Count == 0 && !_gesture.Sequential;
            _panning = false;
            _downAt = _clock;
            _panFrom = e.localPosition;
        }

        void Pan(Vector2 at)
        {
            float w = contentRect.width;
            if (!_panCandidate || w <= 0) return;
            if (!_panning)
            {
                if ((at - _panFrom).magnitude < _gesture.TapMaxMove * w) return;
                if (_clock - _downAt > _gesture.LongPressSeconds) { _panCandidate = false; return; }   // held still: a cut, not a look
                _panning = true;
                Look.DragStart(_clock);
            }
            Look.DragBy((at.x - _panFrom.x) / w, (at.y - _panFrom.y) / w, _clock);
            _panFrom = at;
        }

        void OnMove(PointerMoveEvent e)
        {
            if (!_down) return;
            var (x, y) = ToUnit(e.localPosition);
            _gesture.Move(x, y, _clock);
            _finger = (Vector2)e.localPosition - _sway;
            Pan(e.localPosition);
        }

        void OnUp(PointerUpEvent e)
        {
            if (!_down) return;
            _down = false;
            this.ReleasePointer(e.pointerId);
            Touched?.Invoke();
            if (_panning) { Pan(e.localPosition); Look.DragEnd(_clock); }
            _panning = _panCandidate = false;
            var (x, y) = ToUnit(e.localPosition);
            var r = _gesture.Up(x, y, _clock, _threadLines, _sim != null && _sim.HasKnots);
            if (r.Kind == GestureKind.Inspect && r.Nodes.Count > 0)
            {
                if (Tapped != null) Tapped(r.Nodes[0]);
                else Inspected?.Invoke(r.Nodes[0].Tier);
                return;
            }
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
            if (Ghost == null || Ghost.Length < 1 || _down) return;
            if (Ghost.Length == 1) { DrawTapGhost(p, Ghost[0]); return; }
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

        void DrawTapGhost(Painter2D p, Form tier)
        {
            var n = FirstNode(tier);
            if (n == null) return;
            Vector2 c = ToPx(n.X, n.Y);
            float cycle = (float)(_clock % 1.6 / 1.6);
            float rr = Mathf.Min(contentRect.width, contentRect.height) * 0.05f;
            // a ring that tightens onto the light, then a soft press
            p.strokeColor = Palette.WithAlpha(Palette.Gold, 0.7f * (1 - cycle));
            p.lineWidth = 2f;
            p.BeginPath(); p.Arc(c, rr * (1.9f - cycle), Angle.Degrees(0f), Angle.Degrees(360f)); p.Stroke();
            float press = cycle > 0.55f && cycle < 0.8f ? 0.55f : 0.25f;
            p.fillColor = Palette.WithAlpha(Palette.Ink, press);
            p.BeginPath(); p.Arc(c + new Vector2(rr * 0.35f, rr * 0.35f), rr * 0.45f, Angle.Degrees(0f), Angle.Degrees(360f)); p.Fill();
        }

        // ---- impact: every act answers on the Sky -------------------------------------------------------

        /// <summary>Show which tiers are rested and give Light when tapped (the main Sky).</summary>
        public bool ShowStir;
        /// <summary>Where the Light and Meaning numbers sit, in the Sky's coordinates (the root asks the HUD).</summary>
        public System.Func<Vector2> LightAnchor, MeaningAnchor;

        struct Mote { public Vector2 A, B; public double At, Dur; public Color Col; public float Size, Bend; }
        sealed class Float { public Label L; public Vector2 At; public double Born, Until; public float Rise; }

        readonly List<Mote> _motes = new List<Mote>();
        readonly List<(Vector2 c, double at, double dur, Color col, float r)> _rings = new List<(Vector2, double, double, Color, float)>();
        readonly Dictionary<int, double> _bumps = new Dictionary<int, double>();
        readonly Dictionary<int, double> _born = new Dictionary<int, double>();
        readonly List<(int thread, double at)> _pulses = new List<(int, double)>();
        readonly List<Float> _floaters = new List<Float>();
        readonly System.Random _fx = new System.Random(7);
        double _ambient;
        const int MaxMotes = 160;
        const double BumpSeconds = 0.7, BirthSeconds = 0.9, PulseSeconds = 1.4;

        Vector2 Anchor(System.Func<Vector2> f, float fx)
        {
            var fallback = new Vector2(contentRect.width * fx, contentRect.height * 0.2f);
            if (f == null) return fallback;
            var v = f();                                          // NaN until the HUD has been laid out
            return float.IsNaN(v.x) || float.IsNaN(v.y) ? fallback : v - _sway;   // the motes fly inside the swaying layer
        }

        readonly bool[] _ready = new bool[Forms.Count];

        void UpdateReady()
        {
            for (int i = 0; i < _ready.Length; i++) _ready[i] = false;
            if (!ShowStir || _sim == null || _sim.Ended) return;
            foreach (var t in _sim.LiveTiers()) _ready[(int)t] = _sim.CanStir(t);
        }

        float Unit => Mathf.Min(contentRect.width / 430f, contentRect.height / 932f * 1.15f);

        /// <summary>The nodes on the Sky (unit coordinates of this element), for overlays such as the drifting light.</summary>
        public IReadOnlyList<SkyNode> Nodes => _layout.Nodes;

        /// <summary>A living node of the tier: the newest, or any (random), or null if the tier has none yet.</summary>
        public SkyNode Pick(Form tier, bool newest = false)
        {
            SkyNode best = null;
            int seen = 0;
            foreach (var n in _layout.Nodes)
            {
                if (n.Tier != tier || n.Leaving) continue;
                seen++;
                if (newest) { if (best == null || n.Id > best.Id) best = n; }
                else if (_fx.Next(seen) == 0) best = n;      // reservoir: each node equally likely
            }
            return best;
        }

        float Scale(SkyNode n)
        {
            float g = _sim == null ? 1f : (float)Impact.Growth(_sim.FormsOf(n.Tier));
            if (!_born.TryGetValue(n.Id, out var born))
            {
                born = _born[n.Id] = _clock;                     // a new body grows in with a ring
                if (!n.Leaving) Ring(ToPx(n.X, n.Y), Palette.Tier(n.Tier), 34 * Unit, 1.2);
            }
            double ub = (_clock - born) / BirthSeconds;
            if (ub < 1) g *= (float)(0.2 + 0.8 * EaseOutBack(System.Math.Max(0, ub)));
            if (_bumps.TryGetValue(n.Id, out var at))
            {
                double u = (_clock - at) / BumpSeconds;
                if (u >= 1 || u < 0) _bumps.Remove(n.Id);
                else g *= 1 + 0.55f * Mathf.Sin((float)(u * System.Math.PI)) * (float)(1 - u * 0.5);
            }
            return g;
        }

        static double EaseOutBack(double u)
        {
            const double c1 = 1.70158, c3 = c1 + 1;
            return 1 + c3 * System.Math.Pow(u - 1, 3) + c1 * System.Math.Pow(u - 1, 2);
        }

        void Ring(Vector2 c, Color col, float r, double dur) => _rings.Add((c, _clock, dur, col, r));

        void Motes(Vector2 a, Vector2 b, int count, Color col, float size, double dur, double spread = 0.25)
        {
            for (int i = 0; i < count && _motes.Count < MaxMotes; i++)
                _motes.Add(new Mote
                {
                    A = a, B = b, At = _clock + i * spread * dur / System.Math.Max(1, count), Dur = dur * (0.85 + 0.3 * _fx.NextDouble()),
                    Col = col, Size = size * (0.7f + 0.6f * (float)_fx.NextDouble()), Bend = (float)(_fx.NextDouble() - 0.5) * 0.6f,
                });
        }

        /// <summary>The player bought a Form: Light flows from the counter into a body of the tier, which blooms.</summary>
        public void Bought(Form tier)
        {
            var n = Pick(tier, true);
            var col = Palette.Tier(tier);
            if (n == null) { Floater("+1 " + Singular(tier), new Vector2(contentRect.width * 0.5f, contentRect.height * 0.45f), "floater--tier", col); return; }
            var at = ToPx(n.X, n.Y);
            _bumps[n.Id] = _clock + 0.45;                         // it swells when the Light arrives
            Motes(Anchor(LightAnchor, 0.38f), at, 7, Palette.Gold, 3.2f * Unit, 0.55, 0.5);
            _rings.Add((at, _clock + 0.45, 1.1, col, 44 * Unit));
            Floater("+1 " + Singular(tier), at + new Vector2(0, -30 * Unit), "floater--tier", col, 0.45);
        }

        /// <summary>Self-Organization bought a Form: a small, quiet ring at one body.</summary>
        public void AutoBought(Form tier)
        {
            var n = Pick(tier);
            if (n == null) return;
            _bumps[n.Id] = _clock;
            Ring(ToPx(n.X, n.Y), Palette.WithAlpha(Palette.Tier(tier), 0.5f), 26 * Unit, 0.9);
        }

        /// <summary>A tap stirred a tier: the body flares and its Light flies up to the counter.</summary>
        public void Stirred(SkyNode n, double light)
        {
            if (n == null) return;
            var at = ToPx(n.X, n.Y);
            _bumps[n.Id] = _clock;
            Ring(at, Palette.Gold, 52 * Unit, 0.9);
            Ring(at, Palette.Tier(n.Tier), 30 * Unit, 0.6);
            Motes(at, Anchor(LightAnchor, 0.38f), 10, Palette.Gold, 3.6f * Unit, 0.75, 0.6);
            Floater("+" + NumberFormatter.Fine(light) + " Light", at + new Vector2(0, -34 * Unit), "floater--gold", Palette.Gold);
        }

        /// <summary>A tap on a tier that is still resting: a faint ring and how long it rests.</summary>
        public void Resting(SkyNode n, double seconds)
        {
            if (n == null) return;
            var at = ToPx(n.X, n.Y);
            Ring(at, Palette.WithAlpha(Palette.Mute, 0.6f), 24 * Unit, 0.5);
            Floater(Eras.TierName(n.Tier).ToLowerInvariant() + " rest " + System.Math.Ceiling(seconds).ToString("0") + " s", at + new Vector2(0, -30 * Unit), "floater--mute", Palette.Mute);
        }

        /// <summary>A Thread was woven: a bright pulse runs along it and its bodies swell.</summary>
        public void Woven(int threadIndex, int length)
        {
            _pulses.Add((threadIndex, _clock));
            _glowAt = _clock;
            if (threadIndex < 0 || threadIndex >= _threadLines.Count) return;
            var line = _threadLines[threadIndex];
            for (int k = 0; k < line.Count; k++)
            {
                var n = Hit(line[k]);
                if (n != null) _bumps[n.Id] = _clock + k * 0.2;
                _rings.Add((ToPx(line[k].x, line[k].y), _clock + k * 0.2, 0.9, Palette.Gold, 36 * Unit));
            }
            if (length >= 3 && line.Count > 0)
                Floater("resonance ×" + (1 + _sim.Params.Resonance * (length - 2)).ToString("0.0#", System.Globalization.CultureInfo.InvariantCulture),
                        ToPx(line[line.Count - 1].x, line[line.Count - 1].y) + new Vector2(0, -34 * Unit), "floater--gold", Palette.Gold, 0.4);
        }

        SkyNode Hit((double x, double y) p)
        {
            foreach (var n in _layout.Nodes) if (!n.Leaving && System.Math.Abs(n.X - p.x) < 1e-9 && System.Math.Abs(n.Y - p.y) < 1e-9) return n;
            return null;
        }

        /// <summary>A milestone (50 Stars, Meaning 25 %): rings over the tier and a large line in the middle of the Sky.</summary>
        public void Milestone(Form? tier, string text, Color col)
        {
            Ripple(tier, col, _clock);
            if (tier != null)
                foreach (var n in _layout.Nodes) if (n.Tier == tier && !n.Leaving) _bumps[n.Id] = _clock + _fx.NextDouble() * 0.4;
            Floater(text, new Vector2(contentRect.width * 0.5f, contentRect.height * 0.44f), "floater--big", col, 0, 2.8f, 30);
        }

        /// <summary>The universe at work: Light drifts from the bodies to the counter, Meaning from Life to its number.</summary>
        void Ambient(double dt)
        {
            if (_sim == null || _memories != null || contentRect.width <= 0) return;
            double rate = Mathf.Clamp(0.6f + 0.5f * (float)System.Math.Log10(1 + _sim.LightRate), 0.6f, 3f);
            _ambient += System.Math.Min(dt, 0.5) * rate;
            while (_ambient >= 1)
            {
                _ambient -= 1;
                var live = _sim.LiveTiers();
                if (live.Count == 0) break;
                var tier = live[_fx.Next(live.Count)];
                var n = Pick(tier);
                if (n == null) continue;
                bool meaning = tier.IsLifeOrAbove() && _fx.NextDouble() < 0.6;
                if (meaning) Motes(ToPx(n.X, n.Y), Anchor(MeaningAnchor, 0.62f), 1, Palette.Life, 2.2f * Unit, 2.2);
                else Motes(ToPx(n.X, n.Y), Anchor(LightAnchor, 0.38f), 1, Palette.WithAlpha(Palette.Gold, 0.7f), 2f * Unit, 2.4);
            }
        }

        void DrawMotes(Painter2D p)
        {
            for (int i = _motes.Count - 1; i >= 0; i--)
            {
                var m = _motes[i];
                double u = (_clock - m.At) / m.Dur;
                if (u >= 1) { _motes.RemoveAt(i); continue; }
                if (u < 0) continue;
                float e = (float)(u * u * (3 - 2 * u));
                var d = m.B - m.A;
                var mid = new Vector2(m.A.x + d.x * 0.5f - d.y * m.Bend, m.A.y + d.y * 0.5f + d.x * m.Bend);
                float w0 = (1 - e) * (1 - e), w1 = 2 * (1 - e) * e, w2 = e * e;
                var at = new Vector2(w0 * m.A.x + w1 * mid.x + w2 * m.B.x, w0 * m.A.y + w1 * mid.y + w2 * m.B.y);
                float a = m.Col.a * (u < 0.15 ? (float)u / 0.15f : u > 0.85 ? (float)(1 - u) / 0.15f : 1f);
                SkyArt.Glow(p, at, m.Size * 3.5f, m.Col, 0.35f * a);
                SkyArt.Disc(p, at, m.Size * 0.6f, Palette.WithAlpha(Color.Lerp(m.Col, Palette.Ink, 0.6f), a));
            }
        }

        void DrawRings(Painter2D p)
        {
            for (int i = _rings.Count - 1; i >= 0; i--)
            {
                var (c, at, dur, col, r) = _rings[i];
                double u = (_clock - at) / dur;
                if (u >= 1) { _rings.RemoveAt(i); continue; }
                if (u < 0) continue;
                float e = 1 - (1 - (float)u) * (1 - (float)u);
                p.strokeColor = Palette.WithAlpha(col, col.a * 0.85f * (1 - (float)u));
                p.lineWidth = 3f * (1 - (float)u) + 0.6f;
                p.BeginPath(); p.Arc(c, 4f + e * r, Angle.Degrees(0f), Angle.Degrees(360f)); p.Stroke();
            }
        }

        /// <summary>Captured flux travels along every Thread (a few bright beads), and a new Thread carries one big pulse.</summary>
        void ThreadFlow(Painter2D p, int index, int count, Color col, float s, float strength)
        {
            if (count < 2) return;
            float speed = 0.22f + 0.18f * Mathf.Min(2f, strength);
            for (int k = 0; k < 3; k++)
            {
                float t = (float)((_clock * speed + k / 3.0 + index * 0.137) % 1.0);
                var at = SkyArt.CurvePoint(_pts, count, t);
                float a = Mathf.Sin(t * Mathf.PI) * 0.8f;
                SkyArt.Glow(p, at, 7 * s, col, 0.35f * a);
                SkyArt.Disc(p, at, 1.6f * s, Palette.WithAlpha(Palette.Ink, a));
            }
            for (int i = _pulses.Count - 1; i >= 0; i--)
            {
                var (thread, at0) = _pulses[i];
                double u = (_clock - at0) / PulseSeconds;
                if (u >= 1) { _pulses.RemoveAt(i); continue; }
                if (thread != index || u < 0) continue;
                var at = SkyArt.CurvePoint(_pts, count, (float)u);
                SkyArt.Glow(p, at, 26 * s, Palette.Gold, 0.7f * (1 - (float)u * 0.5f));
                SkyArt.Disc(p, at, 4 * s, Palette.Ink);
            }
        }

        void ReadyGlint(Painter2D p, SkyNode n, Vector2 at, float size)
        {
            float tw = 0.5f + 0.5f * Mathf.Sin((float)(_clock * 2.2 + n.Id * 1.7));
            var off = new Vector2(16 * size, -14 * size);
            SkyArt.Glint(p, at + off, (3f + 2.5f * tw) * Unit, Palette.WithAlpha(Palette.Gold, 0.35f + 0.45f * tw));
        }

        void Floater(string text, Vector2 at, string style, Color col, double delay = 0, float seconds = 1.6f, float rise = 38)
        {
            Float f = null;
            foreach (var x in _floaters) if (x.Until <= _clock) { f = x; break; }
            if (f == null)
            {
                if (_floaters.Count >= 14) { f = _floaters[0]; foreach (var x in _floaters) if (x.Until < f.Until) f = x; }
                else
                {
                    f = new Float { L = new Label() };
                    f.L.AddToClassList("floater");
                    f.L.pickingMode = PickingMode.Ignore;
                    f.L.style.position = Position.Absolute;
                    _floaters.Add(f);
                    Add(f.L);
                }
            }
            f.L.text = text;
            foreach (var c in new[] { "floater--gold", "floater--tier", "floater--mute", "floater--big" }) f.L.EnableInClassList(c, c == style);
            f.L.style.color = col;
            f.At = at;
            f.Born = _clock + delay;
            f.Until = f.Born + seconds;
            f.Rise = rise * Unit;
            f.L.style.opacity = 0;
        }

        void PlaceFloaters()
        {
            foreach (var f in _floaters)
            {
                if (f.Until <= _clock) { f.L.style.opacity = 0; continue; }
                double u = (_clock - f.Born) / (f.Until - f.Born);
                if (u < 0) { f.L.style.opacity = 0; continue; }
                float e = 1 - (1 - (float)u) * (1 - (float)u);
                f.L.style.left = f.At.x + _sway.x;
                f.L.style.top = f.At.y - e * f.Rise + _sway.y;
                f.L.style.opacity = u < 0.12 ? (float)(u / 0.12) : u > 0.7 ? (float)((1 - u) / 0.3) : 1f;
            }
        }

        static string Singular(Form f)
        {
            switch (f)
            {
                case Form.S: return "Star";
                case Form.P: return "Planet";
                case Form.L: return "Life";
                case Form.M: return "Mind";
                case Form.A: return "Archive";
                case Form.R: return "Radiator";
                case Form.RD: return "Red Dwarf";
                case Form.SN: return "Supernova";
                default: return "Black Hole";
            }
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
                int count = Points(line);
                SkyArt.Thread(p, _pts, count, col, width, th.Accel ? 0.85f : 0.6f + 0.3f * (float)System.Math.Min(1, th.Strength));
                ThreadFlow(p, i, count, col, s, (float)th.Strength);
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
                float size = s * Scale(n);
                SkyArt.Body(p, n.Tier, at, size, n.Id * 7919 + _seed, tint, tintShare, a, _clock);
                if (!n.Leaving && _ready[(int)n.Tier]) ReadyGlint(p, n, at, size);
            }
            DrawRings(p);
            DrawMotes(p);
        }
    }
}
