using System;
using System.Collections.Generic;
using Entropile.Core.Outgrow;
using Entropile.Presentation.Ui;
using UnityEngine;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Outgrow
{
    /// <summary>
    /// The Outgrow sky: draws the universe (Painter2D, as the prototype's canvas) and turns fingers into
    /// the five verbs. Hold gas to ignite it; touch a dying star to set it off; drag a young star and let
    /// go to throw it; drag a world next to a star to put it in orbit; flick a comet at a world.
    /// The sim's 400 × 640 sky is scaled uniformly into the element and centred.
    /// </summary>
    public sealed class OutgrowSky : VisualElement
    {
        OutgrowSim _sim;
        readonly VisualElement _back, _bodies, _labels;
        SkyArt.Era _era = SkyArt.Era.Blue;
        float _drawnW, _drawnH;
        float _k = 1, _ox, _oy, _shake;
        double _clock;
        readonly System.Random _rng = new System.Random(3);

        /// <summary>A finger did something the guide teaches ("throw").</summary>
        public Action<string> Did;
        /// <summary>Any touch on the sky.</summary>
        public Action Touched;
        /// <summary>A tap on a star too young to go off (feedback sound).</summary>
        public Action TooYoung;

        public OutgrowSky()
        {
            AddToClassList("og-sky");
            pickingMode = PickingMode.Position;
            _back = Layer(DrawBack);
            _bodies = Layer(Draw);
            _labels = new VisualElement();
            _labels.AddToClassList("og-labels");
            _labels.pickingMode = PickingMode.Ignore;
            Add(_labels);
            RegisterCallback<PointerDownEvent>(OnDown);
            RegisterCallback<PointerMoveEvent>(OnMove);
            RegisterCallback<PointerUpEvent>(OnUp);
            RegisterCallback<WheelEvent>(OnWheel);
        }

        VisualElement Layer(Action<MeshGenerationContext> draw)
        {
            var v = new VisualElement();
            v.AddToClassList("og-layer");
            v.pickingMode = PickingMode.Ignore;
            v.generateVisualContent += draw;
            Add(v);
            return v;
        }

        public OutgrowSim Sim
        {
            get => _sim;
            set
            {
                bool other = value != _sim;
                _sim = value; _finger = null; _pinch = false; _particles.Clear(); foreach (var f in _floats) f.Life = 0;
                if (other && value != null) { _camX = value.FocusX; _camY = value.FocusY; _panVx = _panVy = 0; _flyFor = 0; }      // a new universe starts at its Big Bang, a loaded one where the player looked
            }
        }

        // ---- the camera: sky units and pixels ---------------------------------------------------------
        // The sky has no edges (it goes on forever, new regions are made as the player looks at them); the screen is
        // a window onto it that the player pans and zooms.
        // At zoom 1 the screen is 400 sky units wide (one of the 2 × 2 screens of the universe).

        public const float ScreenUnits = 400, MinZoom = 0.5f, MaxZoom = 1.4f;
        double _camX = 400, _camY = 640, _panVx, _panVy, _flyX, _flyY, _flyFor;
        float _zoom = 1;

        void Fit()
        {
            float w = contentRect.width, h = contentRect.height;
            if (w <= 0 || h <= 0) return;
            _k = w / ScreenUnits * _zoom;
            _ox = w / 2; _oy = h / 2;
        }

        double Wx(double d) => _sim == null ? d : _sim.DX(0, d);
        Vector2 Px(double x, double y) => new Vector2(_ox + (float)(_sim == null ? x - _camX : _sim.DX(_camX, x)) * _k, _oy + (float)(_sim == null ? y - _camY : _sim.DY(_camY, y)) * _k);
        double UnitX(Vector2 p) => Wrapped(_camX + (p.x - _ox) / _k, true);
        double UnitY(Vector2 p) => Wrapped(_camY + (p.y - _oy) / _k, false);
        double Wrapped(double v, bool x) => _sim == null || !_sim.Wraps ? v : Wrap(v, x ? _sim.P.Width : _sim.P.Height);
        static double Wrap(double v, double size) { v %= size; return v < 0 ? v + size : v; }

        /// <summary>A body's place on screen, for overlays (labels, toasts).</summary>
        public Vector2 ScreenOf(double x, double y) => Px(x, y);

        bool OnScreen(Vector2 q, float margin) => q.x > -margin && q.y > -margin && q.x < contentRect.width + margin && q.y < contentRect.height + margin;

        /// <summary>Glides the camera to a place on the sky (a tapped edge arrow).</summary>
        public void FlyTo(double x, double y) { _flyX = x; _flyY = y; _flyFor = 0.45; _panVx = _panVy = 0; }

        void MoveCamera(double dx, double dy)
        {
            if (_sim == null) return;
            _camX = Wrapped(_camX + dx, true);
            _camY = Wrapped(_camY + dy, false);
        }

        // ---- fingers --------------------------------------------------------------------------------

        enum Grip { Gas, Star, World, Comet, Bang, Well, Sky }

        sealed class Finger
        {
            public Grip Kind;
            public Body Body;
            public double X0, Y0, X, Y, Vx, Vy, LastT, DownT;
            public Vector2 Screen0, Screen;
            public bool Drag, Hastening, Panning;
            public int Id;
        }

        Finger _finger;
        // two fingers: pinch to zoom
        readonly Dictionary<int, Vector2> _touches = new Dictionary<int, Vector2>();
        bool _pinch;
        float _pinchD0, _pinchZ0;

        T Pick<T>(List<T> list, double x, double y, double r) where T : Body
        {
            T best = null; double bd = r * r / (_zoom * _zoom);        // a finger is the same size at every zoom
            foreach (var o in list)
            {
                double dx = _sim.DX(x, o.X), dy = _sim.DY(y, o.Y), d = dx * dx + dy * dy;
                if (d < bd) { bd = d; best = o; }
            }
            return best;
        }

        void OnDown(PointerDownEvent e)
        {
            Touched?.Invoke();
            _touches[e.pointerId] = e.localPosition;
            if (_sim == null) return;
            Fit();
            if (_touches.Count == 2 && _sim.Banged)
            {
                // a second finger: whatever the first held is let go, and the two pinch the zoom
                Drop();
                _pinch = true;
                _pinchD0 = Mathf.Max(10, Spread());
                _pinchZ0 = _zoom;
                foreach (var id in _touches.Keys) this.CapturePointer(id);
                return;
            }
            if (_sim.Ended || _finger != null || _pinch) return;
            foreach (var m in _markers)
                if ((m.At - (Vector2)e.localPosition).magnitude < 30) { FlyTo(m.X, m.Y); return; }
            double x = UnitX(e.localPosition), y = UnitY(e.localPosition);
            Finger f = null;
            if (!_sim.Banged)
            {
                _sim.BeginBang();
                Start(new Finger { Kind = Grip.Bang }, x, y, e);
                return;
            }
            var cm = Pick(_sim.Comets, x, y, 44);
            var st = Pick(_sim.Stars, x, y, 40);
            if (cm != null) { _sim.Grab(cm); f = new Finger { Kind = Grip.Comet, Body = cm, Drag = true }; }
            else if (st != null && st.Dying(_sim.P)) { _sim.TapStar(st); return; }
            else
            {
                var w = Pick(_sim.Worlds, x, y, 40);
                var n = Pick(_sim.Nebulae, x, y, 48);
                if (w != null) { _sim.Grab(w); f = new Finger { Kind = Grip.World, Body = w, Drag = true }; }
                else if (n != null) { _sim.BeginHold(n); f = new Finger { Kind = Grip.Gas, Body = n }; }
                else if (st != null && !st.Remnant) { st.Pulse = 1; f = new Finger { Kind = Grip.Star, Body = st }; }
                // empty sky: a drag looks around; a finger held still becomes a gravity well
                else f = new Finger { Kind = Grip.Sky };
            }
            if (f != null) Start(f, x, y, e);
        }

        float Spread()
        {
            Vector2 a = default, b = default; int i = 0;
            foreach (var v in _touches.Values) { if (i == 0) a = v; else b = v; i++; }
            return (a - b).magnitude;
        }

        void Start(Finger f, double x, double y, PointerDownEvent e)
        {
            f.X0 = f.X = x; f.Y0 = f.Y = y; f.LastT = f.DownT = _clock; f.Id = e.pointerId;
            f.Screen0 = f.Screen = e.localPosition;
            _finger = f;
            _panVx = _panVy = 0; _flyFor = 0;
            this.CapturePointer(e.pointerId);
        }

        /// <summary>A finger held still on a young star: its time starts to run fast. On empty sky: a gravity well.</summary>
        const double HastenAfter = 0.3, WellAfter = 0.3;
        const float PanSlop = 10;

        void OnMove(PointerMoveEvent e)
        {
            if (_touches.ContainsKey(e.pointerId)) _touches[e.pointerId] = e.localPosition;
            if (_pinch)
            {
                if (_touches.Count >= 2) _zoom = Mathf.Clamp(_pinchZ0 * Spread() / _pinchD0, MinZoom, MaxZoom);
                Fit();
                return;
            }
            var f = _finger;
            if (f == null || _sim == null || e.pointerId != f.Id) return;
            Vector2 sp = e.localPosition;
            if (f.Kind == Grip.Sky)
            {
                if (!f.Panning && (sp - f.Screen0).magnitude > PanSlop) { f.Panning = true; Did?.Invoke("look"); }
                if (f.Panning)
                {
                    double dt0 = Math.Max(1.0 / 120, _clock - f.LastT);
                    double mx = -(sp.x - f.Screen.x) / _k, my = -(sp.y - f.Screen.y) / _k;
                    MoveCamera(mx, my);
                    _panVx = _panVx * 0.3 + 0.7 * mx / dt0; _panVy = _panVy * 0.3 + 0.7 * my / dt0;
                    f.Screen = sp; f.LastT = _clock;
                    return;
                }
            }
            double x = UnitX(sp), y = UnitY(sp);
            double dt = Math.Max(1.0 / 120, _clock - f.LastT);
            f.Vx = f.Vx * 0.4 + 0.6 * _sim.DX(f.X, x) / dt;
            f.Vy = f.Vy * 0.4 + 0.6 * _sim.DY(f.Y, y) / dt;
            f.X = x; f.Y = y; f.LastT = _clock; f.Screen = sp;
            if (f.Kind == Grip.Star && !f.Drag && !f.Hastening && (sp - f.Screen0).magnitude > 12)
            {
                f.Drag = true;
                _sim.Grab(f.Body);
            }
            if (f.Kind == Grip.Well) _sim.Well(x, y);
            if (f.Drag) _sim.MoveHeld(f.Body, x, y);
            if (f.Kind == Grip.Gas)
            {
                double gx = _sim.DX(x, f.Body.X), gy = _sim.DY(y, f.Body.Y);
                if (gx * gx + gy * gy > 70 * 70) { _sim.CancelHold(); Let(f); }
            }
        }

        void OnUp(PointerUpEvent e)
        {
            _touches.Remove(e.pointerId);
            this.ReleasePointer(e.pointerId);
            if (_pinch) { if (_touches.Count < 2) { _pinch = false; Did?.Invoke("look"); } return; }
            var f = _finger;
            if (f == null || _sim == null || e.pointerId != f.Id) return;
            Let(f);
            bool stale = _clock - f.LastT > 0.09;          // the finger stopped before it lifted: no throw
            double vx = stale ? 0 : f.Vx, vy = stale ? 0 : f.Vy;
            switch (f.Kind)
            {
                case Grip.Gas: _sim.EndHold(); break;
                case Grip.Bang: _sim.ReleaseBang(); break;
                case Grip.Well: _sim.EndWell(); Did?.Invoke("well"); break;
                case Grip.Sky:
                    if (!f.Panning || stale) { _panVx = _panVy = 0; }
                    break;
                case Grip.Star:
                    if (f.Hastening) { _sim.EndHasten(); Did?.Invoke("hasten"); }
                    else if (f.Drag) { _sim.Release(f.Body, vx, vy); Did?.Invoke("throw"); }
                    else { Float(f.Body.X, f.Body.Y - 14, "hold to hurry its time · drag to throw", Dim, 0); TooYoung?.Invoke(); }
                    break;
                case Grip.World: _sim.Release(f.Body, vx, vy); break;
                case Grip.Comet:
                    var c = f.Body;
                    if (Math.Sqrt(vx * vx + vy * vy) > 60) _sim.Release(c, vx, vy);
                    else _sim.Release(c, c.Vx, c.Vy);
                    break;
            }
        }

        void Let(Finger f)
        {
            _finger = null;
            this.ReleasePointer(f.Id);
        }

        /// <summary>The universe ended or the app paused: let go of whatever the finger held.</summary>
        public void Drop()
        {
            var f = _finger;
            if (f == null) return;
            Let(f);
            if (_sim == null) return;
            if (f.Kind == Grip.Gas) _sim.CancelHold();
            else if (f.Kind == Grip.Well) _sim.EndWell();
            else if (f.Kind == Grip.Bang) _sim.ReleaseBang();
            else if (f.Kind == Grip.Star && f.Hastening) _sim.EndHasten();
            else if (f.Body != null && f.Body.Held) _sim.Release(f.Body, 0, 0);
        }

        void OnWheel(WheelEvent e)
        {
            _zoom = Mathf.Clamp(_zoom * (e.delta.y > 0 ? 0.9f : 1.1f), MinZoom, MaxZoom);
            Did?.Invoke("look");
        }

        // ---- edge arrows: what wants you off screen ------------------------------------------------

        struct Marker { public Vector2 At; public double X, Y; public Color Col; public float Angle; }
        readonly List<Marker> _markers = new List<Marker>();

        void Markers()
        {
            _markers.Clear();
            if (_sim == null || !_sim.Banged) return;
            foreach (var s in _sim.Stars)
            {
                if (s.Dying(_sim.P)) Mark(s.X, s.Y, new Color(1f, 0.47f, 0.31f, 1));
                else if (s.Kind == StarKind.BlackHole) Mark(s.X, s.Y, new Color(1f, 0.65f, 0.3f, 1));
            }
            foreach (var c in _sim.Comets) Mark(c.X, c.Y, LifeCol);
        }

        void Mark(double x, double y, Color col)
        {
            var q = Px(x, y);
            if (OnScreen(q, -8)) return;
            float w = contentRect.width, h = contentRect.height, cx = w / 2, cy = h / 2;
            var d = q - new Vector2(cx, cy);
            float sx = Math.Abs(d.x) > 1e-3f ? (cx - 22) / Math.Abs(d.x) : 1e9f, sy = Math.Abs(d.y) > 1e-3f ? (cy - 70) / Math.Abs(d.y) : 1e9f;
            float t = Mathf.Min(sx, sy);
            var at = new Vector2(cx, cy) + d * t;
            foreach (var m in _markers) if ((m.At - at).magnitude < 26) return;      // one arrow per place on the edge
            _markers.Add(new Marker { At = at, X = x, Y = y, Col = col, Angle = (float)Math.Atan2(d.y, d.x) });
        }

        void DrawMarkers(Painter2D p, float t)
        {
            foreach (var m in _markers)
            {
                float a = 0.65f + 0.35f * Mathf.Sin(t * 5), cs = Mathf.Cos(m.Angle), sn = Mathf.Sin(m.Angle);
                Vector2 tip = m.At + new Vector2(cs, sn) * 9, l = m.At + new Vector2(-cs * 6 - sn * 7, -sn * 6 + cs * 7), r = m.At + new Vector2(-cs * 6 + sn * 7, -sn * 6 - cs * 7);
                SkyArt.Glow(p, m.At, 16, m.Col, 0.35f * a);
                p.fillColor = new Color(m.Col.r, m.Col.g, m.Col.b, a);
                p.BeginPath(); p.MoveTo(tip); p.LineTo(l); p.LineTo(r); p.ClosePath(); p.Fill();
            }
        }

        // the far stars live on the sky itself, so panning shows the universe moving
        readonly List<(double x, double y, float r, float a)> _dust = new List<(double, double, float, float)>();

        void DrawDust(Painter2D p)
        {
            if (_sim == null) return;
            const double Tile = 900, Depth = 0.6;       // far stars: a repeating field that moves slower than the sky (depth)
            if (_dust.Count == 0)
            {
                var r = new System.Random(17);
                for (int i = 0; i < 300; i++)
                    _dust.Add((r.NextDouble() * Tile, r.NextDouble() * Tile, 0.5f + (float)r.NextDouble() * 1.1f, 0.25f + 0.5f * (float)r.NextDouble()));
            }
            float fade = (float)Math.Max(0.2, _sim.Fuel / _sim.P.Fuel);
            float w = contentRect.width, h = contentRect.height, kd = _k * (float)Depth + (1 - (float)Depth) * w / ScreenUnits;
            double cx = _camX * Depth, cy = _camY * Depth;
            foreach (var d in _dust)
            {
                double dx = Wrap(d.x - cx + Tile / 2, Tile) - Tile / 2, dy = Wrap(d.y - cy + Tile / 2, Tile) - Tile / 2;
                for (int ix = -1; ix <= 1; ix++)
                    for (int iy = -1; iy <= 1; iy++)
                    {
                        var q = new Vector2(_ox + (float)(dx + ix * Tile) * kd, _oy + (float)(dy + iy * Tile) * kd);
                        if (!OnScreen(q, 4)) continue;
                        SkyArt.Disc(p, q, d.r * Mathf.Max(0.7f, _zoom), new Color(0.86f, 0.84f, 1f, d.a * fade));
                    }
            }
        }

        // ---- effects --------------------------------------------------------------------------------

        struct Spark { public double X, Y, Vx, Vy, T, Life; public Color Col; }
        readonly List<Spark> _particles = new List<Spark>();

        sealed class FloatText { public Label L; public double X, Y, T, Life; }
        readonly List<FloatText> _floats = new List<FloatText>();
        readonly List<Label> _pop = new List<Label>();

        static readonly Color Gold = SkyArt.Hex(0xffd27a), LifeCol = SkyArt.Hex(0x7fe0b4), Mind = SkyArt.Hex(0xc3a3ff), Dim = SkyArt.Hex(0x9a96a8), Ice = SkyArt.Hex(0xbcd2ff);
        public static Color GoldColor => Gold;
        public static Color LifeColor => LifeCol;
        public static Color MindColor => Mind;

        public void Burst(double x, double y, Color col, int n)
        {
            for (int i = 0; i < n && _particles.Count < 400; i++)
            {
                double a = _rng.NextDouble() * Math.PI * 2, v = 20 + _rng.NextDouble() * 140;
                _particles.Add(new Spark { X = x, Y = y, Vx = Math.Cos(a) * v, Vy = Math.Sin(a) * v, Life = 0.5 + _rng.NextDouble() * 0.7, Col = col });
            }
        }

        /// <summary>A word that rises from a place on the sky and fades. Size 0 small, 1 medium, 2 big.</summary>
        public void Float(double x, double y, string text, Color col, int size)
        {
            FloatText f = null;
            foreach (var q in _floats) if (q.Life <= q.T) { f = q; break; }
            if (f == null)
            {
                if (_floats.Count >= 14) return;
                f = new FloatText { L = new Label() };
                f.L.AddToClassList("og-float");
                f.L.pickingMode = PickingMode.Ignore;
                _labels.Add(f.L);
                _floats.Add(f);
            }
            f.X = x; f.Y = y; f.T = 0; f.Life = 1.4;
            f.L.text = text;
            f.L.style.color = col;
            f.L.EnableInClassList("og-float--md", size == 1);
            f.L.EnableInClassList("og-float--lg", size >= 2);
            f.L.style.display = DisplayStyle.Flex;
        }

        public void Shake(float amount) => _shake = Mathf.Max(_shake, amount);

        float _flash;
        double _bangAt = -99;

        /// <summary>What a sim event looks like on the sky.</summary>
        public void Show(OutgrowEvent e)
        {
            switch (e.Kind)
            {
                case OutgrowEventKind.Ignite: Burst(e.X, e.Y, Gold, 14); break;
                case OutgrowEventKind.BigBang: _flash = 1; _bangAt = _clock; Shake(16); Burst(e.X, e.Y, SkyArt.Hex(0xfff4e0), 80); break;
                case OutgrowEventKind.GasMerged: Burst(e.X, e.Y, SkyArt.Hex(0xb8a8ff), 5); break;
                case OutgrowEventKind.Nova:
                    int chain = (int)e.Value;
                    Burst(e.X, e.Y, SkyArt.Hex(0xffb070), 24 + chain * 6);
                    Shake(Mathf.Min(14, 3 + chain * 2));
                    if (double.TryParse(e.Text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var gain))
                        Float(e.X, e.Y - 10, "+" + OutgrowHud.Short(gain), Gold, chain > 2 ? 2 : 1);
                    if (chain >= 2) Float(e.X, e.Y - 34, "chain ×" + chain, Gold, 2);
                    break;
                case OutgrowEventKind.Merge: Burst(e.X, e.Y, SkyArt.Hex(0xfff0d0), 18); Float(e.X, e.Y - 16, "merge", Dim, 0); Shake(3); break;
                case OutgrowEventKind.Fed: Burst(e.X, e.Y, SkyArt.Hex(0xb8a8ff), 6); break;
                case OutgrowEventKind.Orbit: Burst(e.X, e.Y, Ice, 10); break;
                case OutgrowEventKind.Capture: Float(e.X, e.Y - 16, "captured", Ice, 0); break;
                case OutgrowEventKind.Life: Burst(e.X, e.Y, LifeCol, 26); Float(e.X, e.Y - 22, "life: the " + e.Text, LifeCol, 1); break;
                case OutgrowEventKind.Mind: Burst(e.X, e.Y, Mind, 30); break;
                case OutgrowEventKind.Binary: Float(e.X, e.Y - 28, "binary star", Ice, 1); break;
                case OutgrowEventKind.ThreeBody: Float(e.X, e.Y - 28, "three-body tangle", Ice, 1); break;
                case OutgrowEventKind.Ejected: Burst(e.X, e.Y, Ice, 12); Float(e.X, e.Y - 18, "ejected", Ice, 1); break;
                case OutgrowEventKind.StarDied: Burst(e.X, e.Y, SkyArt.Hex(0x8a5040), 8); break;
                case OutgrowEventKind.Planets: Burst(e.X, e.Y, Ice, 12); Float(e.X, e.Y - 24, e.Value > 1 ? "planets form" : "a planet forms", Ice, 1); break;
                case OutgrowEventKind.Giant: Float(e.X, e.Y - 26, "red giant", SkyArt.Hex(0xff7a55), 0); break;
                case OutgrowEventKind.WhiteDwarf: Burst(e.X, e.Y, SkyArt.Hex(0xffb090), 22); Float(e.X, e.Y - 20, "white dwarf", Ice, 0); break;
                case OutgrowEventKind.BlackHole: Float(e.X, e.Y - 40, "black hole", SkyArt.Hex(0xffa060), 2); Shake(10); break;
                case OutgrowEventKind.Swallowed:
                    Burst(e.X, e.Y, SkyArt.Hex(0xffa060), e.Value > 0.5 ? 16 : 5);
                    if (e.Value > 0.5 && double.TryParse(e.Text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var eaten))
                        Float(e.X, e.Y - 14, "+" + OutgrowHud.Short(eaten), SkyArt.Hex(0xffa060), 1);
                    break;
                case OutgrowEventKind.Evaporated: Burst(e.X, e.Y, Color.white, 40); Float(e.X, e.Y - 20, "evaporated", Ice, 1); Shake(6); break;
            }
        }

        /// <summary>Per frame: effects age, the sky redraws.</summary>
        public void Tick(double dt)
        {
            _clock += dt;
            _flash = Mathf.Max(0, _flash - (float)dt * 1.2f);
            var hf = _finger;
            if (hf != null && hf.Kind == Grip.Sky && !hf.Panning && _clock - hf.DownT > WellAfter && _sim != null && !_sim.Ended)
            {
                hf.Kind = Grip.Well;
                _sim.Well(hf.X, hf.Y);
            }
            if (_flyFor > 0 && _sim != null)
            {
                double k = Math.Min(1, dt / _flyFor);
                MoveCamera(_sim.DX(_camX, _flyX) * k, _sim.DY(_camY, _flyY) * k);
                _flyFor -= dt;
            }
            else if (_finger == null && (_panVx != 0 || _panVy != 0))
            {
                MoveCamera(_panVx * dt, _panVy * dt);
                double damp = Math.Exp(-dt * 3);
                _panVx *= damp; _panVy *= damp;
                if (Math.Abs(_panVx) + Math.Abs(_panVy) < 2) _panVx = _panVy = 0;
            }
            _sim?.Look(_camX, _camY);
            Markers();
            if (hf != null && hf.Kind == Grip.Star && !hf.Drag && !hf.Hastening && _clock - hf.DownT > HastenAfter && _sim != null && _sim.Stars.Contains((Star)hf.Body))
            {
                hf.Hastening = true;
                _sim.Hasten((Star)hf.Body);
                Float(hf.Body.X, hf.Body.Y - 18, "time ×" + _sim.P.HastenRate.ToString("0"), Ice, 1);
            }
            if (hf != null && hf.Kind == Grip.Star && hf.Hastening && _sim != null && _sim.Hastened == null) { hf.Hastening = false; Let(hf); }
            _shake = Mathf.Max(0, _shake - (float)dt * 30);
            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                var p = _particles[i];
                p.T += dt;
                if (p.T >= p.Life) { _particles.RemoveAt(i); continue; }
                double k = Math.Exp(-dt * 2);
                p.Vx *= k; p.Vy *= k; p.X += p.Vx * dt; p.Y += p.Vy * dt;
                _particles[i] = p;
            }
            Fit();
            foreach (var f in _floats)
            {
                if (f.Life <= f.T) { f.L.style.display = DisplayStyle.None; continue; }
                f.T += dt;
                var at = Px(f.X, f.Y - f.T * 40);
                f.L.style.left = at.x; f.L.style.top = at.y;
                f.L.style.opacity = Mathf.Clamp01((float)(2.5 * (f.Life - f.T)));
            }
            Populations();
            if (_sim != null)
            {
                var era = SkyArt.EraOf(1 - _sim.Fuel / _sim.P.Fuel);
                if (era != _era) { _era = era; _back.MarkDirtyRepaint(); }
            }
            if (contentRect.width != _drawnW || contentRect.height != _drawnH) _back.MarkDirtyRepaint();
            _bodies.MarkDirtyRepaint();
        }

        /// <summary>The people on each living world in orbit, under it (as the prototype).</summary>
        void Populations()
        {
            int n = 0;
            if (_sim != null)
                foreach (var w in _sim.Worlds)
                {
                    if (w.Life == null || w.Host == null || n >= 16) continue;
                    if (n == _pop.Count)
                    {
                        var l = new Label();
                        l.AddToClassList("og-pop");
                        l.pickingMode = PickingMode.Ignore;
                        _labels.Add(l);
                        _pop.Add(l);
                    }
                    var lab = _pop[n++];
                    var at = Px(w.X, w.Y + 14);
                    lab.style.display = DisplayStyle.Flex;
                    lab.style.left = at.x; lab.style.top = at.y;
                    lab.text = Entropile.Services.Format.NumberFormatter.Huge(w.Life.Lp);
                    lab.EnableInClassList("og-pop--mind", w.Life.Mind);
                }
            for (int i = n; i < _pop.Count; i++) _pop[i].style.display = DisplayStyle.None;
        }

        // ---- drawing --------------------------------------------------------------------------------

        void DrawBack(MeshGenerationContext ctx)
        {
            float w = contentRect.width, h = contentRect.height;
            _drawnW = w; _drawnH = h;
            if (w <= 0 || h <= 0) return;
            var p = ctx.painter2D;
            SkyArt.Backdrop(p, w, h, _era);
            SkyArt.StarTile(p, w, h, w / 430f, _era, 7, false, 1);
        }

        static Color A(Color c, float a) { c.a = a; return c; }

        static Color StarColor(Star s)
        {
            double k = Math.Min(1, s.AgeFraction);
            if (k < 0.5) return new Color(1f, 236 / 255f, 190 / 255f, 1);
            float m = (float)((k - 0.5) / 0.5);
            return new Color(1f, (236 - 150 * m) / 255f, (190 - 160 * m) / 255f, 1);
        }

        void Ring(Painter2D p, Vector2 c, float r, Color col, float width, float from = 0, float to = 360)
        {
            if (r < 0.5f) return;
            p.strokeColor = col; p.lineWidth = width;
            p.BeginPath(); p.Arc(c, r, Angle.Degrees(from), Angle.Degrees(to)); p.Stroke();
        }

        /// <summary>Each phase of a star's life looks like itself (docs/Outgrow_Ideas_v2.md §3).</summary>
        void DrawStar(Painter2D p, Star s, float t, float k, float fade)
        {
            var P = _sim.P;
            var c = Px(s.X, s.Y);
            float pulse = 1 + (float)s.Pulse * 0.6f;
            switch (s.Kind)
            {
                case StarKind.Proto:
                {
                    // a young red star in its dusty disk
                    float R = (float)s.Size(P) * pulse * k;
                    p.strokeColor = new Color(1f, 0.6f, 0.4f, 0.35f * fade); p.lineWidth = 2;
                    SkyArt.Ellipse(p, c, R * 3.2f, R * 1.1f, (float)s.Id * 0.7f); p.Stroke();
                    SkyArt.Glow(p, c, R * 3, new Color(1f, 0.45f, 0.3f, 1), 0.3f * fade);
                    SkyArt.Glow(p, c, R * 1.3f, new Color(1f, 0.85f, 0.7f, 1), fade);
                    break;
                }
                case StarKind.WhiteDwarf:
                {
                    float R = (float)s.Size(P) * k, a = fade * Mathf.Clamp01(1 - (float)(s.PhaseT / P.RemnantLife) * 0.7f);
                    SkyArt.Glow(p, c, R * 4, new Color(0.7f, 0.8f, 1f, 1), 0.25f * a);
                    SkyArt.Disc(p, c, Mathf.Max(1.5f, R), new Color(0.9f, 0.95f, 1f, a));
                    break;
                }
                case StarKind.Neutron:
                {
                    // a pulsar: a tiny hard core and two sweeping beams
                    float R = (float)s.Size(P) * k, a = fade * Mathf.Clamp01(1 - (float)(s.PhaseT / P.RemnantLife) * 0.7f), ang = t * 5 + s.Id;
                    var d = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (36 * k);
                    p.strokeColor = new Color(0.7f, 0.85f, 1f, 0.45f * a); p.lineWidth = 1.5f;
                    p.BeginPath(); p.MoveTo(c - d); p.LineTo(c + d); p.Stroke();
                    SkyArt.Glow(p, c, R * 3, new Color(0.6f, 0.75f, 1f, 1), 0.4f * a);
                    SkyArt.Disc(p, c, Mathf.Max(1.5f, R), new Color(0.95f, 0.97f, 1f, a));
                    break;
                }
                case StarKind.BlackHole:
                {
                    // a black disc inside a spinning ring of hot matter
                    float h = (float)(P.HoleHorizon * System.Math.Sqrt(s.Mass)) * k, life = Mathf.Clamp01(1 - (float)(s.PhaseT / P.HoleLife));
                    SkyArt.Glow(p, c, h * 5, new Color(1f, 0.55f, 0.25f, 1), (0.25f + 0.3f * (float)s.Pulse) * fade);
                    for (int i = 0; i < 3; i++)
                        Ring(p, c, h * (1.7f + 0.35f * i), new Color(1f, 0.75f - 0.15f * i, 0.4f, (0.7f - 0.2f * i) * fade), 2.5f - 0.6f * i,
                            t * (90 - 20 * i) + i * 40, t * (90 - 20 * i) + i * 40 + 250);
                    SkyArt.Disc(p, c, h * 1.4f, new Color(0, 0, 0, 1));
                    Ring(p, c, h * 1.4f, new Color(1f, 0.9f, 0.7f, 0.5f * life * fade), 1);
                    break;
                }
                default:
                {
                    var col = StarColor(s);
                    bool dying = s.Dying(P), giant = s.Kind == StarKind.Giant;
                    if (giant) col = new Color(1f, 0.35f, 0.2f, 1);
                    float R = (float)s.Size(P) * pulse * (dying ? 1 + (giant ? 0.1f : 0.25f) * Mathf.Sin(t * 8) : 1) * k;
                    SkyArt.Glow(p, c, R * (giant ? 2.4f : 4), col, (giant ? 0.45f : 0.32f) * fade);
                    SkyArt.Glow(p, c, R * (giant ? 0.9f : 1.6f), giant ? new Color(1f, 0.7f, 0.5f, 1) : new Color(1f, 0.98f, 0.92f, 1), fade);
                    if (dying) Ring(p, c, R * (giant ? 1.4f : 2.2f), new Color(1f, 0.47f, 0.31f, 0.3f + 0.3f * Mathf.Sin(t * 6)), 1.5f);
                    break;
                }
            }
        }

        void Draw(MeshGenerationContext ctx)
        {
            if (_sim == null) return;
            Fit();
            var p = ctx.painter2D;
            float sx = (float)(_rng.NextDouble() - 0.5) * _shake, sy = (float)(_rng.NextDouble() - 0.5) * _shake;
            _ox += sx; _oy += sy;
            float t = (float)_clock, k = _k;
            float fade = _sim.Ended ? Mathf.Max(0, 1 - (float)_sim.EndedFor / 3) : 1;
            var P = _sim.P;

            DrawDust(p);

            // before the bang: one point of light, brighter while a finger holds it
            if (!_sim.Banged)
            {
                float ch = Mathf.Min(1, (float)(_sim.BangCharge / P.BangFull));
                var c = Px(_sim.CenterX, _sim.CenterY);
                SkyArt.Glow(p, c, (18 + 50 * ch + 4 * Mathf.Sin(t * 3)) * k, new Color(1f, 0.95f, 0.85f, 1), 0.5f + 0.4f * ch);
                SkyArt.Disc(p, c, (3 + 3 * ch) * k, Color.white);
                if (ch > 0) Ring(p, c, 40 * k, new Color(1f, 0.86f, 0.6f, 0.8f), 2, -90, -90 + 360 * ch);
            }

            // gas: drifting coloured puffs that shrink and brighten while a finger charges them
            foreach (var n in _sim.Nebulae)
            {
                float a = Mathf.Min(1, (float)(_sim.T - n.Born) * 2), ch = Mathf.Min(1.25f, (float)n.Charge), r = (float)n.Radius;
                for (int q = 0; q < 4; q++)
                {
                    float ox = Mathf.Cos((float)n.Seed + q * 1.7f + t * 0.3f) * r * 0.4f, oy = Mathf.Sin((float)n.Seed + q * 2.3f + t * 0.25f) * r * 0.35f;
                    // primordial gas is violet and pink; gas rich in metals (from dead stars) turns gold
                    var col = n.Z == 0
                        ? (q % 2 == 1 ? new Color(120 / 255f, 110 / 255f, 1f, 1) : new Color(1f, 140 / 255f, 200 / 255f, 1))
                        : (q % 2 == 1 ? new Color(1f, 0.78f, 0.45f, 1) : new Color(1f, 0.6f, 0.5f, 1));
                    SkyArt.Glow(p, Px(n.X + ox, n.Y + oy), r * (1 - ch * 0.45f) * k, col, a * (q % 2 == 1 ? 0.35f : 0.25f));
                }
                if (ch > 0)
                {
                    SkyArt.Glow(p, Px(n.X, n.Y), (10 + ch * 16) * k, new Color(1f, 0.9f, 0.67f, 1), ch * 0.8f);
                    Ring(p, Px(n.X, n.Y), (r + 6) * k, new Color(1f, 0.86f, 0.6f, 0.8f), 2, -90, -90 + 360 * Mathf.Min(1, ch / 1.25f));
                }
            }

            // orbits under the worlds
            foreach (var w in _sim.Worlds)
            {
                if (w.Host == null) continue;
                float d = (float)_sim.Distance(w, w.Host);
                Ring(p, Px(w.Host.X, w.Host.Y), d * k, w.Life != null ? A(LifeCol, 0.22f * fade) : new Color(0.7f, 0.75f, 1f, 0.09f * fade), 1);
            }

            // stars: a warm halo and a white core; a dying star swells, reddens and pulses
            foreach (var s in _sim.Stars) DrawStar(p, s, t, k, fade);

            // shockwaves
            foreach (var sh in _sim.Shocks)
            {
                float a = Mathf.Clamp01(1 - (float)(sh.R / sh.Max));
                if (sh.R < 1) continue;
                Ring(p, Px(sh.X, sh.Y), (float)sh.R * k, new Color(1f, 0.78f, 0.5f, a), 3 + sh.Chain);
                SkyArt.Disc(p, Px(sh.X, sh.Y), (float)sh.R * k, new Color(1f, 0.67f, 0.35f, 0.07f * a));
            }

            // worlds: a small disc with a shadow; life glows green, a mind violet
            foreach (var w in _sim.Worlds)
            {
                var L = w.Life;
                float wa = fade * (w.Free > 14 ? Mathf.Max(0, (float)(20 - w.Free) / 6) : 1);
                if (L != null) SkyArt.Glow(p, Px(w.X, w.Y), (16 + Mathf.Min(20, (float)L.Lp)) * k, L.Mind ? Mind : LifeCol, 0.5f * fade);
                SkyArt.Disc(p, Px(w.X, w.Y), 7 * k, A(L == null ? SkyArt.Hex(0x8f9bbf) : L.Mind ? Mind : LifeCol, wa));
                SkyArt.Disc(p, Px(w.X + 2.5, w.Y + 1.5), 6 * k, new Color(0, 0, 0, 0.35f * wa));
            }

            // comets: a green tail and a bright head
            foreach (var c in _sim.Comets)
            {
                for (int i = 0; i < c.Tail.Count; i++)
                    SkyArt.Disc(p, Px(c.Tail[i].x, c.Tail[i].y), (3 + i * 0.5f) * k * 0.6f, new Color(0.55f, 1f, 0.82f, 0.5f * i / c.Tail.Count));
                SkyArt.Glow(p, Px(c.X, c.Y), 14 * k, new Color(0.78f, 1f, 0.92f, 1), 1);
            }

            // the bang's light front
            float since = (float)(_clock - _bangAt);
            if (since < 2.5f)
            {
                float a = 1 - since / 2.5f;
                Ring(p, Px(_sim.CenterX, _sim.CenterY), since * 420 * k, new Color(1f, 0.93f, 0.8f, a), 6 * a + 1);
            }

            // god's finger: a well of falling rings; a hurried star wears a clock ring
            if (_sim.WellOn)
            {
                var c = Px(_sim.WellX, _sim.WellY);
                for (int i = 0; i < 3; i++)
                {
                    float ph = ((t * 0.8f + i / 3f) % 1f);
                    Ring(p, c, (float)P.WellRange * (1 - ph) * k, new Color(0.75f, 0.7f, 1f, 0.25f * ph), 1.5f);
                }
                SkyArt.Glow(p, c, 26 * k, new Color(0.7f, 0.65f, 1f, 1), 0.35f);
            }
            if (_sim.Hastened != null)
            {
                var h = _sim.Hastened;
                Ring(p, Px(h.X, h.Y), (float)(h.Size(P) * 2.6) * k, new Color(0.75f, 0.85f, 1f, 0.85f), 2, -90, -90 + 360 * Mathf.Clamp01((float)h.AgeFraction));
            }

            foreach (var q in _particles)
                SkyArt.Disc(p, Px(q.X, q.Y), 1.6f * k, A(q.Col, 1 - (float)(q.T / q.Life)));

            // what the finger is doing: the throw it would make, the orbit a world would take
            var f = _finger;
            if (f != null && f.Drag && f.Body != null)
            {
                var from = Px(f.Body.X, f.Body.Y);
                p.strokeColor = new Color(0.75f, 0.8f, 1f, 0.5f); p.lineWidth = 1;
                p.BeginPath(); p.MoveTo(from); p.LineTo(Px(f.Body.X + f.Vx * 0.15, f.Body.Y + f.Vy * 0.15)); p.Stroke();
                if (f.Kind == Grip.World)
                {
                    Star best = null; double bd = 90;
                    foreach (var s in _sim.Stars)
                    {
                        double d = _sim.Distance(s, f.Body);
                        if (d < bd) { bd = d; best = s; }
                    }
                    if (best != null) SkyArt.DashedRing(p, Px(best.X, best.Y), (float)Math.Max(26, bd) * k, new Color(0.75f, 0.8f, 1f, 0.7f));
                }
            }
            if (_flash > 0)
            {
                p.fillColor = new Color(1f, 0.97f, 0.9f, 0.85f * _flash * _flash);
                float w = contentRect.width, hh = contentRect.height;
                p.BeginPath(); p.MoveTo(new Vector2(0, 0)); p.LineTo(new Vector2(w, 0)); p.LineTo(new Vector2(w, hh)); p.LineTo(new Vector2(0, hh)); p.ClosePath(); p.Fill();
            }
            _ox -= sx; _oy -= sy;
            DrawMarkers(p, t);
        }
    }
}
