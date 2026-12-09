using System;
using System.Collections.Generic;
using Entropile.Core.Util;

namespace Entropile.Core.Outgrow
{
    /// <summary>
    /// One Outgrow universe (docs/Fun_Redesign.md option B): the Order is a fuse that burns down
    /// in ~8 minutes; the player ignites stars, sets off supernova chains, puts worlds in orbit and
    /// seeds life, and the lives lived compound into ridiculous numbers before the Heat Death.
    ///
    /// Physics: stars attract each other with softened (Plummer) Newtonian gravity, so pairs become
    /// binaries and three or more become a chaotic three-body system that slingshots and ejects
    /// stars. Worlds orbit under a stronger "gameplay" gravity with a gentle tidal pull toward a
    /// circular orbit; gas drifts toward stars and feeds them; comets bend around stars; shockwaves
    /// push everything. Deterministic for a seed and a sequence of calls; presentation-free.
    /// </summary>
    public sealed partial class OutgrowSim
    {
        public readonly OutgrowParams P;
        public readonly Law Law;
        public readonly double Bonus;
        /// <summary>The seed this universe began with (a restored universe reseeds from it and its clock).</summary>
        public readonly long Seed;
        PyRandom _rng;
        int _nextId = 1;

        public readonly List<Nebula> Nebulae = new List<Nebula>();
        public readonly List<Star> Stars = new List<Star>();
        public readonly List<World> Worlds = new List<World>();
        public readonly List<Comet> Comets = new List<Comet>();
        public readonly List<Shock> Shocks = new List<Shock>();
        public readonly List<Civ> Civs = new List<Civ>();
        readonly List<OutgrowEvent> _events = new List<OutgrowEvent>();
        readonly List<(double at, Star star, int chain)> _pendingNovae = new List<(double, Star, int)>();

        public double T, Fuel, Light, LightRate, Burn = 1, LogLives = double.NegativeInfinity;
        public readonly int[] Levels = new int[4];
        public int Ignited, Novae, BestChain, WorldsMade, Minds, Merges, Ejections;
        public bool LifeOn, Ended, LastLightShown;
        public double EndedFor;
        double _nebT, _cometT, _watchT;
        bool _binarySeen, _threeSeen;
        double _lastEject = double.NegativeInfinity;

        /// <summary>The nebula a finger is holding (charging).</summary>
        public Nebula Holding;

        /// <summary>
        /// A new universe. With <paramref name="waitForBang"/> it is a dark singularity until a finger holds and
        /// releases it (<see cref="BeginBang"/>, <see cref="ReleaseBang"/>); otherwise it bangs at once at the
        /// default strength (bots, tests).
        /// </summary>
        public OutgrowSim(OutgrowParams p, long seed, Law law = null, double bonus = 1, bool waitForBang = false)
        {
            P = p; Law = law; Bonus = bonus; Seed = seed;
            _rng = new PyRandom(seed);
            Fuel = p.Fuel;
            FocusX = CenterX; FocusY = CenterY;
            if (!waitForBang) Bang(p.BangDefault);
        }

        // ---------------- the Big Bang ----------------

        /// <summary>The universe has begun (before that it is one point of light and the fuse does not burn).</summary>
        public bool Banged;
        /// <summary>A finger holds the singularity; <see cref="BangCharge"/> grows while it does (seconds).</summary>
        public bool BangHeld;
        public double BangCharge, BangStrength;
        public double CenterX => P.Width / 2;
        public double CenterY => P.Height / 2;

        // ---------------- the endless sky ----------------

        /// <summary>The sky has no edges at all (P.Endless): new regions are made as the player looks at them.</summary>
        public bool Endless => P.Endless > 0;
        /// <summary>Where the player looks (the camera's centre). Gas gathers and comets come where they look.</summary>
        public double FocusX, FocusY;
        /// <summary>The regions made so far (region coordinates).</summary>
        public readonly HashSet<(int x, int y)> Regions = new HashSet<(int x, int y)>();

        public void Look(double x, double y)
        {
            if (!Endless) return;
            FocusX = x; FocusY = y;
            if (Banged) Explore();
        }

        public (int x, int y) RegionOf(double x, double y) => ((int)Math.Floor(x / P.RegionW), (int)Math.Floor(y / P.RegionH));

        /// <summary>Makes every region next to the one in view that was never seen.</summary>
        void Explore()
        {
            var (cx, cy) = RegionOf(FocusX, FocusY);
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                    if (Regions.Add((cx + dx, cy + dy))) MakeRegion(cx + dx, cy + dy);
        }

        /// <summary>
        /// A new region of the sky, the same for a seed whenever it is found: a few clouds (richer in metals the
        /// farther it is from the Big Bang), sometimes an old star close to its death, sometimes a comet.
        /// </summary>
        void MakeRegion(int rx, int ry)
        {
            var r = new PyRandom(Seed * 1_000_003 + rx * 7919L + ry * 104_729L + 17);
            double R(double a, double b) => a + r.Random() * (b - a);
            double x0 = rx * P.RegionW, y0 = ry * P.RegionH;
            var (bx, by) = RegionOf(CenterX, CenterY);
            int far = Math.Max(Math.Abs(rx - bx), Math.Abs(ry - by));
            int z = (int)Math.Min(P.RegionRichMax, Math.Floor(far / Math.Max(1, P.RegionRichEvery)));
            int n = (int)Math.Round(R(P.RegionGasMin, P.RegionGasMax));
            for (int i = 0; i < n; i++)
                Nebulae.Add(new Nebula
                {
                    Id = _nextId++, X = x0 + R(40, P.RegionW - 40), Y = y0 + R(40, P.RegionH - 40),
                    Vx = R(-6, 6), Vy = R(-4, 4), Radius = R(26, 36), Seed = r.Random() * 99, Born = T, Z = z,
                });
            if (r.Random() < P.RegionOldStar)
            {
                var s = NewStar(x0 + R(80, P.RegionW - 80), y0 + R(80, P.RegionH - 80), R(0.9, 1.6), R(-5, 5), R(-5, 5));
                s.Kind = StarKind.Main; s.Z = z;
                s.Age = s.Life * R(0.6, 0.85);
                Stars.Add(s);
            }
            if (r.Random() < P.RegionComet)
                Comets.Add(new Comet { Id = _nextId++, X = x0 + R(0, P.RegionW), Y = y0 + R(0, P.RegionH), Vx = R(-50, 50), Vy = R(-50, 50) });
        }

        public void BeginBang() { if (!Banged) BangHeld = true; }

        /// <summary>The finger lets go: the bang, as strong as the hold was long.</summary>
        public void ReleaseBang()
        {
            if (Banged) return;
            BangHeld = false;
            Bang(Math.Min(1, BangCharge / P.BangFull));
        }

        /// <summary>
        /// The Big Bang at strength 0..1: primordial gas flies out of the centre. Soft: few clouds, close together.
        /// Strong: more clouds, flung far apart.
        /// </summary>
        public void Bang(double strength)
        {
            if (Banged) return;
            Banged = true; BangHeld = false;
            BangStrength = Clamp(strength, 0, 1);
            int n = (int)Math.Round(P.BangGasMin + (P.BangGasMax - P.BangGasMin) * BangStrength);
            double a0 = _rng.Random() * 2 * Math.PI;
            for (int i = 0; i < n; i++)
            {
                double a = a0 + i * 2 * Math.PI / n + Rnd(-0.3, 0.3);
                double v = (P.BangSpeedMin + (P.BangSpeedMax - P.BangSpeedMin) * BangStrength) * Rnd(0.7, 1.15);
                Nebulae.Add(new Nebula
                {
                    Id = _nextId++, X = CenterX + Math.Cos(a) * 6, Y = CenterY + Math.Sin(a) * 6,
                    Vx = Math.Cos(a) * v, Vy = Math.Sin(a) * v, Radius = Rnd(26, 36), Seed = _rng.Random() * 99, Born = T,
                });
            }
            if (Endless)
            {
                // the Big Bang fills the first sky; everything around it is made when the player looks there (Look)
                var (ax, ay) = RegionOf(0, 0); var (bx, by) = RegionOf(P.Width - 1e-6, P.Height - 1e-6);
                for (int ry = ay; ry <= by; ry++) for (int rx = ax; rx <= bx; rx++) Regions.Add((rx, ry));
            }
            Emit(OutgrowEventKind.BigBang, CenterX, CenterY, BangStrength);
        }

        // ---------------- god's finger ----------------

        /// <summary>A finger holds empty sky: everything near it falls toward it.</summary>
        public bool WellOn;
        public double WellX, WellY;
        /// <summary>The star whose time a finger is hurrying (it ages HastenRate times faster).</summary>
        public Star Hastened;

        public void Well(double x, double y) { if (Ended || !Banged) return; WellOn = true; WellX = x; WellY = y; }
        public void EndWell() => WellOn = false;
        public void Hasten(Star s) { if (!Ended && Stars.Contains(s)) Hastened = s; }
        public void EndHasten() => Hastened = null;

        bool Has(string id) => Law != null && Law.Id == id;
        double Rnd(double a, double b) => a + _rng.Random() * (b - a);
        void Emit(OutgrowEventKind k, double x, double y, double v = 0, string text = null) => _events.Add(new OutgrowEvent(k, x, y, v, text));

        /// <summary>Events since the last call (presentation reads them once per frame).</summary>
        public List<OutgrowEvent> TakeEvents()
        {
            var e = new List<OutgrowEvent>(_events);
            _events.Clear();
            return e;
        }

        // ---------------- economy ----------------

        public double Cost(int i) => P.UpBase[i] * Math.Pow(P.UpGrowth[i], Levels[i]);
        public bool Unlocked(int i) => i switch { 0 => Ignited >= 2, 1 => Ignited >= 3, 2 => Novae >= 1, _ => LifeOn };
        public double StarMult => Math.Pow(P.Brighter, Levels[1]) * Math.Pow(P.BrighterMilestone, Levels[1] / 10) * Bonus * Burn;
        public double ShockRadius => Math.Min(P.Width, P.Height) * P.ShockRadius * Math.Min(P.ShockMax, 1 + P.ShockPerLevel * Levels[2]) * (Has("wide") ? 1.6 : 1);
        public double Growth => P.Growth * (1 + P.GrowthPerLevel * Levels[3]) * (Has("warm") ? 1.5 : 1) * Math.Pow(P.MindGrowth, Minds);
        double NebMax => Math.Min(P.NebMaxCap, P.NebMax + Levels[0]);
        double NebEvery => Math.Max(P.NebEveryMin, P.NebEvery / (1 + P.NebEveryPerLevel * Levels[0]));
        double GStar => P.GStar * (Has("grav") ? 2 : 1);

        public bool Buy(int i)
        {
            if (Ended || !Unlocked(i) || Light < Cost(i)) return false;
            Light -= Cost(i);
            Levels[i]++;
            if (i == 0) SpawnNebula(true);
            if (i == 1) foreach (var s in Stars) s.Pulse = 1;
            Emit(OutgrowEventKind.Buy, P.Width / 2, P.Height / 2, Levels[i], i.ToString());
            if (i == 1 && Levels[1] % 10 == 0) Emit(OutgrowEventKind.Milestone, P.Width / 2, P.Height / 2, Levels[1]);
            return true;
        }

        // ---------------- creation ----------------

        void SpawnNebula(bool force)
        {
            if (!force && (Fuel < P.LastLight || NebulaeInView() >= NebMax)) return;
            double ox = Endless ? FocusX - P.Width / 2 : 0, oy = Endless ? FocusY - P.Height / 2 : 0;
            Nebulae.Add(new Nebula
            {
                Id = _nextId++, X = ox + Rnd(40, P.Width - 40), Y = oy + Rnd(20, P.Height - 20),
                Vx = Rnd(-6, 6), Vy = Rnd(-4, 4), Radius = Rnd(26, 36), Seed = _rng.Random() * 99, Born = T,
            });
        }

        /// <summary>Gas near where the player looks (on an endless sky only that counts toward the cap).</summary>
        int NebulaeInView()
        {
            if (!Endless) return Nebulae.Count;
            int k = 0;
            foreach (var n in Nebulae) if (Math.Abs(n.X - FocusX) < P.Width / 2 && Math.Abs(n.Y - FocusY) < P.Height / 2) k++;
            return k;
        }

        Star NewStar(double x, double y, double mass, double vx, double vy)
        {
            var s = new Star
            {
                Id = _nextId++, X = x, Y = y, Vx = vx, Vy = vy, Mass = mass, Pulse = 1, Kind = StarKind.Proto, Z = _bornZ,
                Life = Rnd(P.StarLifeMin, P.StarLifeMax) * (Has("fast") ? 0.5 : 1) * (1 + 0.4 * (mass - 1)),
            };
            Stars.Add(s);
            Ignited++;
            if (s.Z > Generation - 1) { Generation = s.Z + 1; if (Generation >= 2) Emit(OutgrowEventKind.Generation, x, y, Generation); }
            return s;
        }

        /// <summary>Plummer-softened acceleration of star mass m at distance (dx, dy).</summary>
        double PlummerA(double m, double r2, double soft) { double q = r2 + soft * soft; return GStar * m / (q * Math.Sqrt(q)); }

        int _bornZ;
        /// <summary>The youngest generation of stars so far (1 = primordial).</summary>
        public int Generation = 1;

        public Star Ignite(Nebula n)
        {
            if (!Nebulae.Remove(n)) return null;
            _bornZ = n.Z;
            if (Holding == n) Holding = null;
            double mass = Math.Min(P.StarMaxMass, n.Mass * (1 + Math.Min(1, n.Charge)));
            Star s;
            if (Has("twin"))
            {
                const double d = 36;
                double a = PlummerA(mass, d * d, P.StarSoft) * d, v = Math.Sqrt(a * d / 2);
                s = NewStar(n.X - d / 2, n.Y, mass, n.Vx, n.Vy - v);
                NewStar(n.X + d / 2, n.Y, mass, n.Vx, n.Vy + v);
            }
            else
            {
                // gas clouds turn: a star born near a heavier one starts out orbiting it
                Star anchor = null; double best = 0;
                foreach (var o in Stars)
                {
                    double dx = DX(n.X, o.X), dy = DY(n.Y, o.Y), r2 = dx * dx + dy * dy;
                    if (r2 > P.BirthSpinRange * P.BirthSpinRange) continue;
                    double pull = o.Mass / (r2 + 1);
                    if (pull > best) { best = pull; anchor = o; }
                }
                double vx = n.Vx * 0.5, vy = n.Vy * 0.5;
                if (anchor != null)
                {
                    double dx = DX(anchor.X, n.X), dy = DY(anchor.Y, n.Y), r = Math.Sqrt(dx * dx + dy * dy) + 1e-9;
                    if (r < P.BirthMinGap) { dx = dx / r * P.BirthMinGap; dy = dy / r * P.BirthMinGap; n.X = anchor.X + dx; n.Y = anchor.Y + dy; r = P.BirthMinGap; }
                    double v = r * Math.Sqrt(PlummerA(anchor.Mass + mass, r * r, P.StarSoft)) * P.BirthSpin * Rnd(0.92, 1.08);
                    double dir = _rng.Random() < 0.5 ? -1 : 1;
                    double rx = -dy / r * v * dir, ry = dx / r * v * dir, share = mass / (anchor.Mass + mass);
                    vx = anchor.Vx + rx * (1 - share); vy = anchor.Vy + ry * (1 - share);
                    anchor.Vx -= rx * share; anchor.Vy -= ry * share;
                }
                s = NewStar(n.X, n.Y, mass, vx, vy);
            }
            Emit(OutgrowEventKind.Ignite, n.X, n.Y, mass);
            return s;
        }

        /// <summary>A finger touches a star: a dying one goes supernova. Returns false for a young star.</summary>
        public bool TapStar(Star s)
        {
            if (Ended || !Stars.Contains(s) || !s.Dying(P)) return false;
            Nova(s, 1);
            return true;
        }

        void Nova(Star s, int chain)
        {
            if (!Stars.Remove(s)) return;
            Novae++;
            BestChain = Math.Max(BestChain, chain);
            double gain = P.NovaLight * StarMult * chain * chain * s.Mass;
            Light += gain;
            Emit(OutgrowEventKind.Nova, s.X, s.Y, chain, gain.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
            var sh = new Shock { X = s.X, Y = s.Y, Max = ShockRadius * (0.8 + 0.2 * s.Mass), Chain = chain };
            Shocks.Add(sh);
            int holes = 0;
            foreach (var o in Stars) if (o.Kind == StarKind.BlackHole) holes++;
            bool hole = s.Mass >= P.BlackHoleMass && holes < P.MaxBlackHoles;
            var rem = Remnant(s, hole ? StarKind.BlackHole : StarKind.Neutron, hole ? s.Mass : P.NeutronMass);
            foreach (var w in Worlds) if (w.Host == s) w.Host = rem;
            sh.Hit.Add(rem);
            if (_rng.Random() < P.RemnantGasChance) sh.Hit.Add(Cloud(s, 22));
            if (hole) Emit(OutgrowEventKind.BlackHole, s.X, s.Y, s.Mass);
        }

        /// <summary>What a star leaves behind: a white dwarf, a neutron star or a black hole, in its place and motion.</summary>
        Star Remnant(Star s, StarKind kind, double mass)
        {
            var r = new Star { Id = _nextId++, X = s.X, Y = s.Y, Vx = s.Vx, Vy = s.Vy, Mass = mass, Kind = kind, Z = s.Z, Life = double.PositiveInfinity, Pulse = 1 };
            Stars.Add(r);
            return r;
        }

        /// <summary>The gas a dying star gives back, one generation richer in metals.</summary>
        Nebula Cloud(Star s, double dist)
        {
            double a = _rng.Random() * 2 * Math.PI;
            var n = new Nebula
            {
                Id = _nextId++, X = s.X + Math.Cos(a) * dist, Y = s.Y + Math.Sin(a) * dist,
                Vx = s.Vx + Math.Cos(a) * P.RemnantGasSpeed, Vy = s.Vy + Math.Sin(a) * P.RemnantGasSpeed,
                Radius = Rnd(24, 32), Seed = _rng.Random() * 99, Born = T, Z = s.Z + 1,
            };
            Nebulae.Add(n);
            return n;
        }

        /// <summary>A young star from metal-rich gas grows planets from its disk: they start in orbit.</summary>
        void Disk(Star s)
        {
            if (s.Z < 1) return;
            int n = s.Z >= 3 ? 2 : 1;
            for (int k = 0; k < n; k++)
            {
                double a = _rng.Random() * 2 * Math.PI, r = Math.Max(30, s.Size(P) * 1.8 + 6) + 16 * k + Rnd(0, 10);
                var w = new World { Id = _nextId++, X = s.X + Math.Cos(a) * r, Y = s.Y + Math.Sin(a) * r, Seed = _rng.Random(), Kept = true };
                Orbit(w, s, _rng.Random() < 0.5 ? -1 : 1);
                Worlds.Add(w);
                WorldsMade++;
            }
            Emit(OutgrowEventKind.Planets, s.X, s.Y, n);
            if (!LifeOn && Comets.Count == 0) _cometT = 1e9;
        }

        void SeedLife(World w)
        {
            if (w.Life != null) return;
            w.Life = new Civ { Name = Names.Civ(_rng), Lp = P.LifeStart, Peak = P.LifeStart };
            Civs.Add(w.Life);
            LifeOn = true;
            Emit(OutgrowEventKind.Life, w.X, w.Y, Civs.Count, w.Life.Name);
        }

        // ---------------- fingers ----------------

        public void Grab(Body b) { b.Held = true; if (b is World w) w.Host = null; }

        public void MoveHeld(Body b, double x, double y)
        {
            if (!b.Held) return;
            if (Wraps) { b.X = Mod(x, P.Width); b.Y = Mod(y, P.Height); }
            else if (Endless) { b.X = x; b.Y = y; }
            else { b.X = Clamp(x, 0, P.Width); b.Y = Clamp(y, 0, P.Height); }
        }

        /// <summary>Let go with the finger's velocity. A world let go next to a star snaps into orbit.</summary>
        public void Release(Body b, double vx, double vy)
        {
            b.Held = false;
            double sp = Math.Sqrt(vx * vx + vy * vy), max = b is Comet ? 700 : 520, k = sp > max ? max / sp : 1;
            b.Vx = vx * k; b.Vy = vy * k;
            if (b is World w)
            {
                Star best = null; double bd = 90;
                foreach (var s in Stars) { double d = Dist(s, w); if (d < bd) { bd = d; best = s; } }
                if (best != null && (bd < 70 || Math.Sqrt(Sq(w.Vx - best.Vx) + Sq(w.Vy - best.Vy)) < 260))
                {
                    double rc = Math.Max(26, best.Size(P) * 1.4) + 4;
                    if (bd < rc) { w.X = best.X + DX(best.X, w.X) / (bd + 1e-9) * rc; w.Y = best.Y + DY(best.Y, w.Y) / (bd + 1e-9) * rc; }
                    Orbit(w, best, Cross(w, best) < 0 ? -1 : 1);
                    w.Kept = true;
                    Emit(OutgrowEventKind.Orbit, w.X, w.Y);
                    if (!LifeOn && Comets.Count == 0) _cometT = 1e9;
                }
            }
        }

        public void BeginHold(Nebula n) { if (!Ended && Nebulae.Contains(n)) { Holding = n; n.Held = true; } }

        /// <summary>The finger lifts: a cloud held long enough ignites.</summary>
        public Star EndHold()
        {
            var n = Holding;
            if (n == null) return null;
            Holding = null; n.Held = false;
            if (n.Charge >= P.HoldIgnite) return Ignite(n);
            n.Charge = 0;
            return null;
        }

        public void CancelHold() { if (Holding != null) { Holding.Charge = 0; Holding.Held = false; Holding = null; } }

        /// <summary>Gives a world a circular orbit around a star (dir ±1 picks the sense).</summary>
        public void Orbit(World w, Star s, int dir = 1)
        {
            double dx = DX(s.X, w.X), dy = DY(s.Y, w.Y), r = Math.Max(20, Math.Sqrt(dx * dx + dy * dy));
            double v = Math.Sqrt(P.GWorld * s.Mass / r);
            w.Vx = s.Vx - dy / r * v * dir; w.Vy = s.Vy + dx / r * v * dir;
            w.Host = s; w.LastCapture = s;
        }

        static double Sq(double x) => x * x;
        static double Clamp(double x, double a, double b) => x < a ? a : x > b ? b : x;
        double Dist(Body a, Body b) => Math.Sqrt(Sq(DX(a.X, b.X)) + Sq(DY(a.Y, b.Y)));
        /// <summary>Distance between two bodies, the short way round a sky without edges.</summary>
        public double Distance(Body a, Body b) => Dist(a, b);
        double Cross(World w, Star s) => DX(s.X, w.X) * (w.Vy - s.Vy) - DY(s.Y, w.Y) * (w.Vx - s.Vx);

        /// <summary>The sky has no edges (P.Wrap): it wraps around like a torus, and every distance is the shortest one.</summary>
        public bool Wraps => P.Wrap > 0;
        /// <summary>to − from along x, the short way round.</summary>
        public double DX(double from, double to) => Short(to - from, P.Width);
        public double DY(double from, double to) => Short(to - from, P.Height);
        double Short(double d, double size)
        {
            if (!Wraps) return d;
            double h = size / 2;
            while (d > h) d -= size;          // positions stay inside the sky, so this runs at most once or twice
            while (d < -h) d += size;
            return d;
        }
        static double Mod(double x, double m) { x %= m; return x < 0 ? x + m : x; }

        // ---------------- time ----------------

        /// <summary>Advances the universe by dt seconds in fixed physics steps of at most 1/120 s.</summary>
        public void Step(double dt, double maxStep = 1.0 / 120)
        {
            int n = Math.Max(1, (int)Math.Ceiling(dt / maxStep - 1e-9));
            double h = dt / n;
            for (int i = 0; i < n; i++) Tick(h);
        }

        void Tick(double dt)
        {
            if (!Banged)
            {
                if (BangHeld) { BangCharge += dt; if (BangCharge >= P.BangFull) ReleaseBang(); }
                return;
            }
            T += dt;
            int burning = 0;
            foreach (var st in Stars) if (!st.Remnant) burning++;
            Burn = 1 + Math.Min(P.BurnMax, burning * P.BurnPerStar);
            if (!Ended)
            {
                Fuel -= dt * (P.Fuel / P.FuelSeconds) * Burn * (Fuel < 20 ? P.LastLightRate : 1);
                if (Fuel < P.LastLight && !LastLightShown) { LastLightShown = true; Emit(OutgrowEventKind.LastLight, P.Width / 2, P.Height / 2); }
                if (Fuel <= 0) { Fuel = 0; Ended = true; CancelHold(); WellOn = false; Hastened = null; Emit(OutgrowEventKind.HeatDeath, P.Width / 2, P.Height / 2); }
            }
            else EndedFor += dt;

            _nebT += dt;
            if (_nebT > NebEvery) { _nebT = 0; SpawnNebula(false); }
            if (Holding != null)
            {
                Holding.Charge += dt * P.HoldRate;
                if (Holding.Charge >= P.HoldFull) { var h = Holding; Holding = null; h.Held = false; Ignite(h); }
            }

            if (Hastened != null && !Stars.Contains(Hastened)) Hastened = null;
            Physics(dt);
            Watch(dt);
            Lives(dt);
            Economy(dt);
            Shockwaves(dt);
            CometsAndFade(dt);
        }

        void Physics(double dt)
        {
            // stars: N-body, softened, nearly frictionless
            int ns = Stars.Count;
            var ax = new double[ns]; var ay = new double[ns];
            var lone = new bool[ns];
            double fr2 = P.FrictionRange * P.FrictionRange;
            for (int i = 0; i < ns; i++) lone[i] = true;
            for (int i = 0; i < ns; i++)
                for (int j = i + 1; j < ns; j++)
                {
                    Star a = Stars[i], b = Stars[j];
                    double dx = DX(a.X, b.X), dy = DY(a.Y, b.Y), r2 = dx * dx + dy * dy;
                    double q = r2 + P.StarSoft * P.StarSoft, f = GStar / (q * Math.Sqrt(q));
                    ax[i] += f * b.Mass * dx; ay[i] += f * b.Mass * dy;
                    ax[j] -= f * a.Mass * dx; ay[j] -= f * a.Mass * dy;
                    if (r2 < fr2) { lone[i] = false; lone[j] = false; }
                }
            // space dust slows a lone star drifting off; stars in a binary or a tangle keep their dance
            double fr = Math.Exp(-dt * P.StarFriction);
            for (int i = 0; i < ns; i++)
            {
                var s = Stars[i];
                if (s.Held) continue;
                double k = lone[i] ? fr : 1;
                s.Vx = (s.Vx + ax[i] * dt) * k; s.Vy = (s.Vy + ay[i] * dt) * k;
                s.X += s.Vx * dt; s.Y += s.Vy * dt;
                Wall(s, 16);
            }
            Collide();
            if (WellOn)
            {
                foreach (var s in Stars) Fall(s, dt);
                foreach (var w in Worlds) Fall(w, dt);
                foreach (var n in Nebulae) Fall(n, dt);
                foreach (var c in Comets) Fall(c, dt);
            }

            // worlds: gameplay gravity, tidal circularization around their host, capture on a close pass
            foreach (var w in Worlds)
            {
                if (w.Held) continue;
                Pull(w, P.GWorld, P.WorldSoft, out var wx, out var wy, double.MaxValue);
                w.Vx += wx * dt; w.Vy += wy * dt;
                double sp = w.Speed;
                if (sp > P.MaxWorldSpeed) { w.Vx *= P.MaxWorldSpeed / sp; w.Vy *= P.MaxWorldSpeed / sp; }
                var h = w.Host;
                if (h != null && Stars.Contains(h))
                {
                    double dx = DX(h.X, w.X), dy = DY(h.Y, w.Y), r = Math.Sqrt(dx * dx + dy * dy) + 1e-9, nx = dx / r, ny = dy / r;
                    double rvx = w.Vx - h.Vx, rvy = w.Vy - h.Vy, vr = rvx * nx + rvy * ny, vt = -rvx * ny + rvy * nx;
                    double vt0 = (vt >= 0 ? 1 : -1) * Math.Sqrt(P.GWorld * h.Mass / Math.Max(r, 24));
                    double nvr = vr * Math.Exp(-dt * P.CircularizeRadial), nvt = vt + (vt0 - vt) * (1 - Math.Exp(-dt * P.CircularizeTangent));
                    w.Vx = h.Vx + nvr * nx - nvt * ny; w.Vy = h.Vy + nvr * ny + nvt * nx;
                }
                w.X += w.Vx * dt; w.Y += w.Vy * dt;
                Wall(w, 12);
                foreach (var s in Stars)
                {
                    double d = Dist(w, s), rc = Math.Max(26, s.Size(P) * 1.8);
                    if (d >= rc) continue;
                    w.X = s.X + DX(s.X, w.X) / (d + 1e-9) * rc; w.Y = s.Y + DY(s.Y, w.Y) / (d + 1e-9) * rc;
                    if (w.Host != s)
                    {
                        Orbit(w, s, Cross(w, s) < 0 ? -1 : 1);
                        if (w.Life != null && w.LastCapture != s) Emit(OutgrowEventKind.Capture, w.X, w.Y);
                    }
                    break;
                }
                w.Host = HostOf(w);
            }

            // gas drifts toward nearby stars and feeds them
            for (int i = Nebulae.Count - 1; i >= 0; i--)
            {
                var n = Nebulae[i];
                if (n.Held) continue;
                Pull(n, P.GWorld * P.GasPull, 30, out var gx, out var gy, P.GasRange);
                double k = Math.Exp(-dt * P.GasDrag);
                n.Vx = (n.Vx + gx * dt) * k; n.Vy = (n.Vy + gy * dt) * k;
                n.X += n.Vx * dt; n.Y += n.Vy * dt;
                Wall(n, 30);
                foreach (var s in Stars)
                {
                    if (s.Kind == StarKind.BlackHole)
                    {
                        if (Dist(n, s) >= Horizon(s)) continue;
                        Nebulae.RemoveAt(i);
                        Swallow(s, 0.4, n.X, n.Y);
                        break;
                    }
                    if (s.Remnant || Dist(n, s) >= s.Size(P) * 1.6) continue;
                    Nebulae.RemoveAt(i);
                    s.Mass = Math.Min(P.StarMaxMass, s.Mass + 0.2); s.Life += 4; s.Pulse = 1;
                    Emit(OutgrowEventKind.Fed, s.X, s.Y);
                    break;
                }
            }

            // clouds that run into each other become one heavier cloud
            for (int i = 0; i < Nebulae.Count; i++)
                for (int j = Nebulae.Count - 1; j > i; j--)
                {
                    Nebula a = Nebulae[i], b = Nebulae[j];
                    if (a.Mass + b.Mass > P.GasMaxMass + 1e-9 || Dist(a, b) > (a.Radius + b.Radius) * P.GasMerge) continue;
                    double m = a.Mass + b.Mass;
                    a.X += DX(a.X, b.X) * b.Mass / m; a.Y += DY(a.Y, b.Y) * b.Mass / m;
                    a.Vx = (a.Vx * a.Mass + b.Vx * b.Mass) / m; a.Vy = (a.Vy * a.Mass + b.Vy * b.Mass) / m;
                    a.Radius = Math.Min(60, Math.Sqrt(a.Radius * a.Radius + b.Radius * b.Radius));
                    a.Mass = m; a.Charge = Math.Max(a.Charge, b.Charge); a.Held |= b.Held;
                    if (Holding == b) Holding = a;
                    Nebulae.RemoveAt(j);
                    Emit(OutgrowEventKind.GasMerged, a.X, a.Y, m);
                }

            // comets bend around stars
            foreach (var c in Comets)
            {
                if (c.Held) continue;
                Pull(c, P.GWorld * P.CometPull, 40, out var cx, out var cy, double.MaxValue);
                c.Vx += cx * dt; c.Vy += cy * dt;
                double sp = c.Speed;
                if (sp > 700) { c.Vx *= 700 / sp; c.Vy *= 700 / sp; }
                c.X += c.Vx * dt; c.Y += c.Vy * dt;
                c.Age += dt;
                if (Wraps) { c.X = Mod(c.X, P.Width); c.Y = Mod(c.Y, P.Height); }
            }
        }

        void Pull(Body o, double g, double soft, out double ax, out double ay, double range)
        {
            ax = 0; ay = 0;
            foreach (var s in Stars)
            {
                double dx = DX(o.X, s.X), dy = DY(o.Y, s.Y), r2 = dx * dx + dy * dy;
                if (r2 > range * range) continue;
                double r = Math.Sqrt(r2) + 1e-9, a = g * s.Mass / (r2 + soft * soft);
                ax += a * dx / r; ay += a * dy / r;
            }
        }

        /// <summary>The finger's gravity well: a pull toward the finger that falls off as 1/r, with a calm core so things gather.</summary>
        void Fall(Body o, double dt)
        {
            if (o.Held) return;
            double dx = DX(o.X, WellX), dy = DY(o.Y, WellY), r2 = dx * dx + dy * dy;
            if (r2 > P.WellRange * P.WellRange) return;
            double r = Math.Sqrt(r2) + 1e-9, a = P.WellG * r / (r2 + P.WellSoft * P.WellSoft);     // ~1/r: it reaches far, and gently
            o.Vx += a * dx / r * dt; o.Vy += a * dy / r * dt;
            if (r < P.WellCore) { double k = Math.Exp(-dt * P.WellDamp); o.Vx *= k; o.Vy *= k; }
        }

        Star HostOf(World w)
        {
            Star best = null; double ba = 0;
            foreach (var s in Stars)
            {
                double dx = DX(s.X, w.X), dy = DY(s.Y, w.Y), r2 = dx * dx + dy * dy;
                if (r2 > P.CaptureRange * P.CaptureRange) continue;
                double ve2 = Sq(w.Vx - s.Vx) + Sq(w.Vy - s.Vy);
                if (ve2 / 2 - P.GWorld * s.Mass / Math.Sqrt(r2 + P.WorldSoft * P.WorldSoft) >= 0) continue;
                double a = s.Mass / (r2 + P.WorldSoft * P.WorldSoft);
                if (a > ba) { ba = a; best = s; }
            }
            return best;
        }

        void Wall(Body o, double m)
        {
            if (Wraps) { o.X = Mod(o.X, P.Width); o.Y = Mod(o.Y, P.Height); return; }
            if (Endless) return;
            double e = P.Restitution;
            if (o.X < m) { o.X = m; o.Vx = Math.Abs(o.Vx) * e; }
            if (o.X > P.Width - m) { o.X = P.Width - m; o.Vx = -Math.Abs(o.Vx) * e; }
            if (o.Y < m) { o.Y = m; o.Vy = Math.Abs(o.Vy) * e; }
            if (o.Y > P.Height - m) { o.Y = P.Height - m; o.Vy = -Math.Abs(o.Vy) * e; }
        }

        /// <summary>Stars that touch merge (momentum kept) unless the result would be too heavy; then they bounce.</summary>
        void Collide()
        {
            for (int i = 0; i < Stars.Count; i++)
                for (int j = i + 1; j < Stars.Count; j++)
                {
                    Star a = Stars[i], b = Stars[j];
                    double d = Dist(a, b);
                    if (a.Kind == StarKind.BlackHole || b.Kind == StarKind.BlackHole)
                    {
                        Star bh = a.Kind == StarKind.BlackHole && (b.Kind != StarKind.BlackHole || a.Mass >= b.Mass) ? a : b, prey = bh == a ? b : a;
                        if (d >= Horizon(bh)) continue;
                        bh.Vx = (bh.Vx * bh.Mass + prey.Vx * prey.Mass) / (bh.Mass + prey.Mass); bh.Vy = (bh.Vy * bh.Mass + prey.Vy * prey.Mass) / (bh.Mass + prey.Mass);
                        Stars.Remove(prey);
                        foreach (var w in Worlds) if (w.Host == prey) w.Host = bh;
                        Swallow(bh, prey.Mass, prey.X, prey.Y);
                        i = -1; break;
                    }
                    double rr = (a.Size(P) + b.Size(P)) * P.MergeFactor;
                    if (d >= rr) continue;
                    double m = a.Mass + b.Mass;
                    if (m > P.StarMaxMass + 1e-9 || a.Remnant || b.Remnant)
                    {
                        double nx = DX(a.X, b.X) / (d + 1e-9), ny = DY(a.Y, b.Y) / (d + 1e-9), o = (rr - d) / 2;
                        a.X -= nx * o; a.Y -= ny * o; b.X += nx * o; b.Y += ny * o;
                        double va = a.Vx * nx + a.Vy * ny, vb = b.Vx * nx + b.Vy * ny;
                        if (va - vb > 0)
                        {
                            double vc = (va * a.Mass + vb * b.Mass) / m;
                            a.Vx += (vc - va) * nx * 1.6; a.Vy += (vc - va) * ny * 1.6;
                            b.Vx += (vc - vb) * nx * 1.6; b.Vy += (vc - vb) * ny * 1.6;
                        }
                        continue;
                    }
                    Star keep = a.Mass >= b.Mass ? a : b, lose = keep == a ? b : a;
                    double frac = Math.Max(a.AgeFraction, b.AgeFraction);
                    keep.Vx = (a.Vx * a.Mass + b.Vx * b.Mass) / m; keep.Vy = (a.Vy * a.Mass + b.Vy * b.Mass) / m;
                    keep.X = a.X + DX(a.X, b.X) * b.Mass / m; keep.Y = a.Y + DY(a.Y, b.Y) * b.Mass / m;
                    keep.Mass = m; keep.Life = Math.Max(a.Life, b.Life) + 3; keep.Age = frac * keep.Life; keep.Pulse = 1;
                    Stars.Remove(lose);
                    foreach (var w in Worlds) if (w.Host == lose) w.Host = keep;
                    Merges++;
                    Emit(OutgrowEventKind.Merge, keep.X, keep.Y, keep.Mass);
                    i = -1; break;
                }
        }

        double Horizon(Star bh) => P.HoleHorizon * Math.Sqrt(bh.Mass);

        /// <summary>A black hole eats: it grows, and the matter falling in flares as light.</summary>
        void Swallow(Star bh, double mass, double x, double y)
        {
            bh.Mass = Math.Min(P.HoleMaxMass, bh.Mass + mass * P.HoleGrowth);
            bh.Pulse = 1;
            double gain = P.HoleEatLight * StarMult * mass;
            Light += gain;
            Emit(OutgrowEventKind.Swallowed, x, y, mass, gain.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
        }

        /// <summary>Notices binaries, three-body tangles and ejections, every quarter second.</summary>
        void Watch(double dt)
        {
            _watchT += dt;
            if (_watchT < 0.25) return;
            double w = _watchT; _watchT = 0;
            foreach (var s in Stars)
            {
                int near = 0; Star mate = null;
                foreach (var o in Stars)
                {
                    if (o == s) continue;
                    double d = Dist(s, o);
                    if (d > 110) continue;
                    near++;
                    double e = (Sq(s.Vx - o.Vx) + Sq(s.Vy - o.Vy)) / 2 - GStar * (s.Mass + o.Mass) / Math.Sqrt(d * d + P.StarSoft * P.StarSoft);
                    if (e < 0) mate = o;
                }
                s.Paired = mate != null && near == 1 ? s.Paired + w : 0;
                s.Crowded = near >= 2 ? s.Crowded + w : Math.Max(0, s.Crowded - w * 0.5);
                if (s.Paired > 3 && !_binarySeen) { _binarySeen = true; Emit(OutgrowEventKind.Binary, s.X, s.Y); }
                if (s.Crowded > 3 && !_threeSeen) { _threeSeen = true; Emit(OutgrowEventKind.ThreeBody, s.X, s.Y); }
                if (near == 0 && s.Crowded > 1 && s.Speed > P.EjectSpeed)
                {
                    s.Crowded = 0; Ejections++;
                    if (T - _lastEject > P.EjectQuiet) { _lastEject = T; Emit(OutgrowEventKind.Ejected, s.X, s.Y, s.Speed); }
                }
            }
        }

        void Lives(double dt)
        {
            double g = Growth;
            foreach (var w in Worlds)
            {
                var c = w.Life;
                if (c == null) continue;
                c.Lp += g * dt * (w.Host != null ? 1 : P.AdriftGrowth);
                if (c.Lp > c.Peak) c.Peak = c.Lp;
                if (!c.Mind && c.Lp > P.MindAt + P.MindStep * Minds)
                {
                    c.Mind = true; Minds++;
                    Emit(OutgrowEventKind.Mind, w.X, w.Y, Minds, c.Name);
                }
            }
            double l = double.NegativeInfinity;
            foreach (var c in Civs) l = LogSum(l, c.Peak);
            LogLives = l;
        }

        /// <summary>log10(10^a + 10^b).</summary>
        public static double LogSum(double a, double b)
        {
            if (double.IsNegativeInfinity(a)) return b;
            if (double.IsNegativeInfinity(b)) return a;
            return Math.Max(a, b) + Math.Log10(1 + Math.Pow(10, -Math.Abs(a - b)));
        }

        void Economy(double dt)
        {
            double rate = 0, sm = StarMult;
            _ending.Clear();
            _orbiting.Clear();
            foreach (var w in Worlds) if (w.Host != null) _orbiting[w.Host] = _orbiting.TryGetValue(w.Host, out int c) ? c + 1 : 1;
            for (int i = Stars.Count - 1; i >= 0; i--)
            {
                var s = Stars[i];
                double hurry = Ended ? 6 : s == Hastened ? P.HastenRate : 1;
                s.Age += dt * hurry;
                s.PhaseT += dt * hurry;
                s.Pulse = Math.Max(0, s.Pulse - dt * 2);
                _orbiting.TryGetValue(s, out int orb);
                rate += P.LightPerStar * sm * s.Mass * (1 + P.LightPerOrbit * orb) * KindLight(s.Kind);
                switch (s.Kind)
                {
                    case StarKind.Proto:
                        if (s.PhaseT >= P.ProtoSeconds) { s.Kind = StarKind.Main; s.PhaseT = 0; Disk(s); }
                        break;
                    case StarKind.Main:
                        if (s.Age < s.Life) break;
                        if (s.Mass >= P.NovaMass) _ending.Add(s);                 // a heavy star goes supernova by itself
                        else { s.Kind = StarKind.Giant; s.PhaseT = 0; s.Pulse = 1; Emit(OutgrowEventKind.Giant, s.X, s.Y); }
                        break;
                    case StarKind.Giant:
                        if (s.PhaseT < P.GiantSeconds) break;
                        // the giant puffs off its envelope (enriched gas) and leaves a white dwarf
                        s.Kind = StarKind.WhiteDwarf; s.PhaseT = 0; s.Mass *= 0.6; s.Age = 0; s.Life = double.PositiveInfinity;
                        if (_rng.Random() < P.RemnantGasChance) Cloud(s, 18);
                        Emit(OutgrowEventKind.WhiteDwarf, s.X, s.Y);
                        break;
                    case StarKind.BlackHole:
                        if (s.PhaseT < P.HoleLife) break;
                        // Hawking radiation: the hole evaporates in a last flash of light
                        Stars.RemoveAt(i);
                        foreach (var w in Worlds) if (w.Host == s) w.Host = null;
                        Light += P.HoleEatLight * StarMult * s.Mass;
                        Emit(OutgrowEventKind.Evaporated, s.X, s.Y, s.Mass);
                        break;
                    case StarKind.WhiteDwarf:
                    case StarKind.Neutron:
                        if (s.PhaseT < P.RemnantLife) break;
                        Stars.RemoveAt(i);
                        foreach (var w in Worlds) if (w.Host == s) w.Host = null;
                        Emit(OutgrowEventKind.StarDied, s.X, s.Y);
                        break;
                }
            }
            foreach (var s in _ending) Nova(s, 1);
            LightRate = rate;
            Light += rate * dt;
            for (int i = _pendingNovae.Count - 1; i >= 0; i--)
                if (_pendingNovae[i].at <= T) { var (_, s, c) = _pendingNovae[i]; _pendingNovae.RemoveAt(i); Nova(s, c); }
        }

        readonly List<Star> _ending = new List<Star>();
        readonly Dictionary<Star, int> _orbiting = new Dictionary<Star, int>();

        double KindLight(StarKind k) => k switch
        {
            StarKind.Proto => P.ProtoLight, StarKind.Giant => P.GiantLight, StarKind.WhiteDwarf => P.DwarfLight,
            StarKind.Neutron => P.NeutronLight, StarKind.BlackHole => 0, _ => 1,
        };

        void Shockwaves(double dt)
        {
            for (int k = Shocks.Count - 1; k >= 0; k--)
            {
                var sh = Shocks[k];
                sh.R += dt * sh.Max * P.ShockSpeed;
                double r2 = sh.R * sh.R, push = 1 + P.ShockChainPush * sh.Chain;
                foreach (var w in Worlds) PushIfHit(sh, w, r2, P.ShockPushWorld * push);
                foreach (var c in Comets) PushIfHit(sh, c, r2, P.ShockPushWorld * push);
                foreach (var s in Stars) if (!sh.Hit.Contains(s) && Sq(DX(sh.X, s.X)) + Sq(DY(sh.Y, s.Y)) < r2)
                    {
                        PushIfHit(sh, s, r2, P.ShockPushStar * push);
                        if (s.Age > s.Life * P.ChainAt && !_pendingNovae.Exists(q => q.star == s))
                            _pendingNovae.Add((T + 0.09, s, sh.Chain + 1));
                        else s.Pulse = 1;
                    }
                for (int i = Nebulae.Count - 1; i >= 0; i--)
                {
                    var n = Nebulae[i];
                    if (sh.Hit.Contains(n) || n.Z > 0 && T - n.Born < P.RemnantGasCalm || Sq(DX(sh.X, n.X)) + Sq(DY(sh.Y, n.Y)) >= r2) continue;
                    double dx = DX(sh.X, n.X), dy = DY(sh.Y, n.Y), r = Math.Sqrt(dx * dx + dy * dy) + 1e-9;
                    n.Vx += dx / r * P.ShockPushGas; n.Vy += dy / r * P.ShockPushGas;
                    Ignite(n);
                    Light += P.ChainShockLight * StarMult * sh.Chain;
                }
                if (Has("dust")) foreach (var w in Worlds) if (w.Life == null && Sq(DX(sh.X, w.X)) + Sq(DY(sh.Y, w.Y)) < r2) SeedLife(w);
                if (sh.R > sh.Max) Shocks.RemoveAt(k);
            }
        }

        void PushIfHit(Shock sh, Body o, double r2, double k)
        {
            if (sh.Hit.Contains(o) || o.Held) return;
            double dx = DX(sh.X, o.X), dy = DY(sh.Y, o.Y), d2 = dx * dx + dy * dy;
            if (d2 >= r2) return;
            sh.Hit.Add(o);
            double r = Math.Sqrt(d2) + 1e-9, f = k * Math.Max(0, 1 - r / sh.Max);
            o.Vx += dx / r * f; o.Vy += dy / r * f;
        }

        void CometsAndFade(double dt)
        {
            bool bound = false;
            foreach (var w in Worlds) if (w.Host != null) { bound = true; break; }
            if (bound && Fuel > P.LastLight && !Ended)
            {
                _cometT += dt;
                double every = LifeOn ? P.CometEvery : P.CometFirst;
                if (_cometT > every && Comets.Count < 2)
                {
                    _cometT = 0;
                    bool left = _rng.Random() < 0.5;
                    var c = new Comet
                    {
                        Id = _nextId++, X = left ? (Wraps ? Rnd(0, P.Width) : -20) : (Wraps ? Rnd(0, P.Width) : P.Width + 20), Y = Rnd(40, P.Height - 100),
                        Vx = (left ? 1 : -1) * Rnd(40, 60), Vy = Rnd(-10, 10),
                    };
                    if (Endless) { c.X += FocusX - P.Width / 2; c.Y += FocusY - P.Height / 2; }      // it comes where the player looks
                    Comets.Add(c);
                    Emit(OutgrowEventKind.CometArrives, c.X, c.Y);
                }
            }
            for (int i = Comets.Count - 1; i >= 0; i--)
            {
                var c = Comets[i];
                c.Tail.Add((c.X, c.Y));
                if (c.Tail.Count > 18) c.Tail.RemoveAt(0);
                World hit = null;
                foreach (var w in Worlds) if (w.Life == null && Sq(DX(c.X, w.X)) + Sq(DY(c.Y, w.Y)) < 26 * 26) { hit = w; break; }
                if (hit != null && !(c.Held && hit.Host == null)) { SeedLife(hit); Comets.RemoveAt(i); continue; }
                bool gone = Wraps || Endless ? c.Age > P.CometLife : c.X < -60 || c.X > P.Width + 60 || c.Y < -60 || c.Y > P.Height + 60;
                if (!c.Held && gone) Comets.RemoveAt(i);
            }
            for (int i = Worlds.Count - 1; i >= 0; i--)
            {
                var w = Worlds[i];
                w.Free = w.Life != null || (w.Kept && w.Host != null) ? 0 : w.Free + dt * (w.Host != null ? 0.6 : 1);
                if (w.Free >= P.WorldFade && !w.Held) Worlds.RemoveAt(i);
            }
            for (int i = 0; i < Worlds.Count && Worlds.Count > P.MaxWorlds; i++)
                if (Worlds[i].Life == null && !Worlds[i].Held) { Worlds.RemoveAt(i); i--; }
        }

        // ---------------- the end ----------------

        public long Constants => Math.Max(1, (long)Math.Floor(Math.Pow(Math.Max(0, LogLives), P.ConstantsExp) / P.ConstantsDiv + BestChain));

        public OutgrowResult Result()
        {
            var r = new OutgrowResult
            {
                Ignited = Ignited, Novae = Novae, BestChain = BestChain, WorldsMade = WorldsMade, Minds = Minds,
                Merges = Merges, Ejections = Ejections, LogLives = LogLives, Constants = Constants, LawId = Law?.Id,
            };
            r.Civs.AddRange(Civs);
            r.Civs.Sort((a, b) => b.Peak.CompareTo(a.Peak));
            return r;
        }

        /// <summary>The light bonus a pile of Constants gives every later universe.</summary>
        public static double BonusFor(OutgrowParams p, double constants) => 1 + p.ConstantsBonus * Math.Sqrt(Math.Max(0, constants));
    }
}
