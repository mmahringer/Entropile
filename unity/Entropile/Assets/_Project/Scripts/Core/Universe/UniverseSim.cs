using System;
using System.Collections.Generic;
using Entropile.Core.Balance;
using Entropile.Core.Json;
using Entropile.Core.Util;

namespace Entropile.Core.Universe
{
    /// <summary>
    /// One universe, from the Big Bang (10^Order0 Order) to Heat Death. A port of
    /// <c>simulate()</c> in balance_sim.py (concept v0.8), kept step for step in the same order so
    /// that tools/parity can compare the two per Epoch. Python leads: change the simulator first,
    /// then this file, then regenerate the fixtures.
    ///
    /// Each <see cref="Step"/> runs the systems of the implementation concept (3.2) in order:
    /// Unlocks → Presence/Time → player act (commands) → Self-Organization and Self-Weaving →
    /// Dynamics (capture, heat, decay, Echo, Light, aging, fraying, Tension) → Scorch.
    ///
    /// Not modelled (design gap Q3 in docs/Implementation_Concept.md): the comet, Supernovae,
    /// Vents and Black Holes are unlock beats only. Their events fire, but they change nothing
    /// until the concept gives them rules and balance_sim.py models them.
    /// </summary>
    public sealed class UniverseSim
    {
        // ---- configuration (fixed for the universe) ------------------------------------------
        readonly UniverseParams _p;
        readonly UniverseSetup _setup;
        readonly IUniversePlayer _player;
        readonly double _t0, _dtAway;
        readonly double[] _kt = new double[Forms.Count];
        readonly double _lamMult, _lamOBase, _kMult, _offline, _presentScale;
        readonly int _scars, _tensionCap;
        readonly double _haze, _fever, _scorch;
        readonly bool _hasMinds, _hasArchives, _hasKnots;
        readonly Form[] _tiers;
        readonly double _uSupernovae, _uThreads, _uRedDwarfs, _uLastLight, _uRadiators, _uSelfOrg, _uL, _uP;

        // ---- state ------------------------------------------------------------------------------
        readonly double[] _f = new double[Forms.Count];
        readonly List<WovenThread> _threads = new List<WovenThread>();
        readonly List<double> _knots = new List<double>();
        readonly HashSet<string> _unlockSeen = new HashSet<string>();
        readonly bool[] _granted = new bool[Forms.Count];
        double _logO, _light, _h, _tension, _meaningAcc, _t;
        double _lastAct = -1e9, _lastAuto = -1e9, _hotTimer, _maxH;
        bool _shaped, _wasPresent, _feverSeen, _knotted, _prevPresent, _inFever, _cometDone;
        double _attune;
        int _maxChain = 2, _handActs, _scarNew, _lastEpoch;
        readonly List<double> _extinctions = new List<double>();
        readonly Dictionary<string, double> _unlockTimes = new Dictionary<string, double>();
        readonly double[] _lastStir = NewStirClock();
        // PROVISIONAL drifting light (docs/UX_Gameplay_Improvements.md, step 2)
        double _driftUntil = double.NaN, _driftNext;
        readonly double[] _glow = NewGlowClock();
        // PROVISIONAL era crossroads (docs/UX_Gameplay_Improvements.md, step 3): the chosen laws, folded in
        readonly double[] _lawK = Ones(), _lawBonus = new double[Forms.Count];
        double _lawThread = 1.0, _lawLight = 1.0, _lawAging = 1.0, _lawDusk = 1.0, _lawHeat;
        readonly List<int[]> _lawChoice = new List<int[]>();         // [crossroads, option] in the order chosen

        static double[] Ones()
        {
            var a = new double[Forms.Count];
            for (int i = 0; i < a.Length; i++) a[i] = 1.0;
            return a;
        }

        static double[] NewGlowClock()
        {
            var a = new double[Forms.Count];
            for (int i = 0; i < a.Length; i++) a[i] = -1.0;
            return a;
        }

        static double[] NewStirClock()
        {
            var a = new double[Forms.Count];
            for (int i = 0; i < a.Length; i++) a[i] = -1e9;
            return a;
        }

        // per-step values the player can read while acting
        double _e;
        bool _activeNow;

        public readonly List<UniverseEvent> Events = new List<UniverseEvent>();
        /// <summary>Per-Epoch rows; null unless tracing was requested.</summary>
        public readonly List<EpochRow> Trace;

        public UniverseSim(UniverseParams balance, UniverseSetup setup, IUniversePlayer player,
                           double t0 = 0.0, double dtAway = 1.0, bool trace = false)
        {
            var p = balance.Clone();
            _setup = setup ?? new UniverseSetup();
            _player = player;
            _t0 = t0;
            _dtAway = dtAway;
            var s = _setup;
            double alpha = s.Alpha, grav = s.Grav;
            if (s.Dim == 2)                 // Dimensions: Threads cannot cross (no Knots), cool, resonant
            {
                p.Resonance *= 2.0;
                p.DuskHeat *= 0.7;
            }
            else if (s.Dim == 4)            // Threads pass through each other: cheap, short-lived Knots
            {
                p.KnotTension = 2;
                p.KnotHalfLife *= 0.5;
            }
            if (s.ColdDusk)                 // variant law: a cooler Dusk, dearer Red Dwarfs
            {
                p.DuskHeat *= 0.6;
                p.Cost0[(int)Form.RD] *= 1.5;
            }
            p.Cap *= s.CapMult;
            p.DuskHeat *= 1 + p.AlphaHeat * alpha;
            p.KnotHeat *= 1 + p.AlphaKnotHeat * alpha;       // rich chemistry also runs Knots hot
            p.Aging *= 1 + p.GravAging * grav;
            double aK = p.AlphaK * Math.Max(0.0, 1 - p.AlphaScar * s.Scars);   // scarred life is simpler
            foreach (var x in Forms.Cascade)
                _kt[(int)x] = p.K[(int)x] * (1 + (x.IsLifeOrAbove() ? aK * alpha : p.GravK * grav));
            _p = p;

            _lamMult = s.LamMult;
            _lamOBase = p.LamO * _lamMult;
            _kMult = s.KMult;
            _scars = s.Scars;
            _offline = s.OfflineScale ?? p.OfflineScale;
            _presentScale = s.TimeFlow ? _offline : 1.0;
            _tensionCap = p.TensionCap + s.ExtraTension;
            _haze = p.Haze + s.LineShift;
            _fever = p.Fever + s.LineShift;
            _scorch = p.Scorch + s.LineShift;
            _hasMinds = s.Minds;
            _hasArchives = s.Archives && _hasMinds;
            _hasKnots = s.Knots && s.Dim != 2;

            var tiers = new List<Form> { Form.S, Form.P, Form.L };
            if (_hasMinds) tiers.Add(Form.M);
            if (_hasArchives) tiers.Add(Form.A);
            _tiers = tiers.ToArray();

            _uThreads = p.UnlockAt("threads");
            _uSupernovae = p.UnlockAt("supernovae");
            _uRedDwarfs = p.UnlockAt("reddwarfs");
            _uLastLight = p.UnlockAt("lastlight");
            _uRadiators = p.UnlockAt("radiators");
            _uSelfOrg = p.UnlockAt("selforg");
            _uL = p.UnlockAt("L");
            _uP = p.UnlockAt("P");

            for (int i = 0; i < Forms.Count; i++) _f[i] += p.StartForms[i];
            for (int i = 0; i < Forms.Count; i++) _f[i] += s.StartForms[i];
            _logO = s.Order0;
            _tension = _tensionCap;
            _meaningAcc = s.MemoryCarry * s.Order0;           // Conservation of Memory
            _lastEpoch = (int)Math.Floor(120.0);
            if (trace) Trace = new List<EpochRow>();
        }

        // ---- read-only views ----------------------------------------------------------------------
        public UniverseParams Params => _p;
        public bool Ended => !(_logO > 0);
        public double T => _t;
        /// <summary>Epoch at the start of the current step: 120 at the Big Bang, 0 at Heat Death.</summary>
        public double Epoch => _e;
        public double LogOrder => _logO;
        public double Light => _light;
        public double Heat => _h;
        public double Tension => _tension;
        public int TensionCap => _tensionCap;
        public double HazeLine => _haze;
        public double FeverLine => _fever;
        public double ScorchLine => _scorch;
        public double FuseTimer => _hotTimer;
        public bool HasKnots => _hasKnots;
        public int KnotCount => _knots.Count;
        public IReadOnlyList<WovenThread> Threads => _threads;
        public IReadOnlyList<Form> Tiers => _tiers;
        public double FormsOf(Form f) => _f[(int)f];
        public bool Shaped => _shaped;
        public double Attunement => _attune;
        public double MeaningSoFar => _meaningAcc / _setup.Order0;
        public bool FlareOpen => (_t % _p.FlareEvery) < _p.FlareLen;

        // ---- unlocks ------------------------------------------------------------------------------
        public bool Unlocked(string name, double e)
        {
            if (name == "selforg" && _setup.AutoFromStart) return true;
            if (name == "M") return _hasMinds && e <= _p.UnlockAt("M");
            if (name == "A") return _hasArchives && e <= _p.UnlockAt("A");
            return e <= _p.UnlockAt(name);
        }

        bool TierUnlocked(Form tier, double e)
        {
            switch (tier)
            {
                case Form.S: return true;                  // Nebulae exist from the Big Bang
                case Form.P: return e <= _uP;
                case Form.L: return e <= _uL;
                default: return Unlocked(tier.Key(), e);
            }
        }

        bool IsTier(Form f)
        {
            foreach (var t in _tiers) if (t == f) return true;
            return false;
        }

        // ---- capture model (concept 5.3) ----------------------------------------------------------
        /// <summary>η per tier for given Forms, Threads and Knots, before the heat penalty.</summary>
        double[] Etas(double e, double[] fx, IReadOnlyList<WovenThread> thr, List<double> kn)
        {
            double d = 1 + (120 - e) * _p.Slope;
            var outp = new double[Forms.Count];
            var kSum = new PyMath.Sum();
            foreach (var k in kn) kSum.Add(k);
            double knotB = kSum.Value * _p.KnotBonus;
            var accSum = new PyMath.Sum();
            foreach (var th in thr) if (th.Accel) accSum.Add(th.Strength * _p.ThreadAccel);
            double acc = 1 + accSum.Value;
            double cap0 = Math.Min(0.99, _p.Cap * Math.Pow(_lamMult * acc, -_p.Dilution));   // speed dilutes
            foreach (var tier in _tiers)
            {
                double f = fx[(int)tier] / d;
                if (tier == Form.S && e <= _uRedDwarfs) f += fx[(int)Form.RD];   // Red Dwarfs ignore difficulty
                if (_p.Beats && tier == Form.P && e <= _uSupernovae) f += fx[(int)Form.SN];   // PROVISIONAL (Q3)
                double cap = cap0 - (tier.IsLifeOrAbove() ? _p.ScarCap * _scars : 0.0);
                double bse = cap * (1 - Math.Exp(-_kt[(int)tier] * _kMult * _lawK[(int)tier] * f));
                var tg = new PyMath.Sum();
                foreach (var th in thr) if (th.Links(tier)) tg.Add(ThreadGain(th));
                bse += tg.Value;
                double glowB = _t < _glow[(int)tier] ? _p.DriftBonus : 0.0;      // PROVISIONAL: a guided light
                outp[(int)tier] = Math.Min(0.995, Math.Min(cap, bse) + knotB + glowB + _lawBonus[(int)tier]);   // Knots break the ceiling
            }
            return outp;
        }

        double ThreadGain(WovenThread th) => th.Strength * _p.ThreadBonus * th.Res * _lawThread;

        /// <summary>Share of the Order flux reaching each tier (the cascade).</summary>
        double[] Shares(double[] eta, double e)
        {
            var s = new double[Forms.Count];
            s[(int)Form.S] = eta[(int)Form.S];
            double prev = s[(int)Form.S];
            for (int i = 1; i < _tiers.Length; i++)
            {
                var tier = _tiers[i];
                prev = TierUnlocked(tier, e) ? prev * eta[(int)tier] : 0.0;
                s[(int)tier] = prev;
            }
            return s;
        }

        double Value(double[] fx, double e, IReadOnlyList<WovenThread> thr = null)
        {
            var s = Shares(Etas(e, fx, thr ?? _threads, _knots), e);
            if (Unlocked("L", e)) return s[(int)Form.L] + s[(int)Form.M] + s[(int)Form.A];
            return Unlocked("P", e) ? s[(int)Form.P] : s[(int)Form.S];
        }

        /// <summary>How much one more Form of this kind would raise the value (Life share).</summary>
        public double ProductGain(Form tier)
        {
            var f2 = (double[])_f.Clone();
            f2[(int)tier] += 1;
            return Value(f2, _e) - Value(_f, _e);
        }

        public double Cost(Form tier) => _p.Cost0[(int)tier] * Math.Pow(_p.CostR, _f[(int)tier]);

        /// <summary>Forms the player can buy now: live tiers, plus Red Dwarfs once unlocked.</summary>
        public List<Form> BuyOptions()
        {
            var opts = LiveTiers();
            if (Unlocked("reddwarfs", _e)) opts.Add(Form.RD);
            if (_p.Beats && Unlocked("supernovae", _e)) opts.Add(Form.SN);
            return opts;
        }

        public List<Form> LiveTiers()
        {
            var l = new List<Form>();
            foreach (var tr in _tiers) if (tr == Form.S || TierUnlocked(tr, _e)) l.Add(tr);
            return l;
        }

        // ---- Threads (concept 5.8) ----------------------------------------------------------------
        public WovenThread MakeThread(Form[] chain, double strength = 1.0)
        {
            double res = 1 + _p.Resonance * Math.Max(0, chain.Length - 2);
            return new WovenThread { Tiers = chain, Strength = strength, Accel = chain[0] == Form.S, Res = res };
        }

        /// <summary>The simple automation heuristic: the weakest adjacent pair.</summary>
        WovenThread PairThread(double strength)
        {
            var et = Etas(_e, _f, _threads, _knots);
            var lt = LiveTiers();
            Form[] best = null;
            double bestKey = 0;
            if (lt.Count < 2)
                best = new[] { Form.S };
            else
                for (int i = 0; i < lt.Count - 1; i++)
                {
                    double key = et[(int)lt[i]] * et[(int)lt[i + 1]];
                    if (best == null || key < bestKey) { best = new[] { lt[i], lt[i + 1] }; bestKey = key; }
                }
            return MakeThread(best, strength);
        }

        /// <summary>
        /// Skilled weaving: every cascade-order chain, scored by gain per Tension. Avoids
        /// accelerating (hot) Threads once in Haze. Used by the smart bot and by Attunement.
        /// </summary>
        public WovenThread BestThread(int maxLen = 99)
        {
            var lt = LiveTiers();
            double bse = Value(_f, _e);
            WovenThread best = null;
            double bestScore = 0.0;
            var with = new List<WovenThread>(_threads.Count + 1);
            for (int i = 0; i < lt.Count; i++)
                for (int j = i + 1; j < lt.Count; j++)
                {
                    int len = j - i + 1;
                    if (lt[i] == Form.S && _h > _haze) continue;
                    if (len > Math.Min(_tensionCap, maxLen)) continue;
                    var chain = lt.GetRange(i, len).ToArray();
                    var th = MakeThread(chain);
                    with.Clear();
                    with.AddRange(_threads);
                    with.Add(th);
                    double score = (Value(_f, _e, with) - bse) / len;
                    if (score > bestScore) { best = th; bestScore = score; }
                }
            return best;
        }

        // ---- commands (the only way a player changes the universe) --------------------------------
        /// <summary>Buys one Form if Light allows. Returns false if too expensive.</summary>
        public bool Buy(Form f)
        {
            double c = Cost(f);
            if (_light < c) return false;
            _light -= c;
            _f[(int)f] += 1;
            return true;
        }

        /// <summary>Weaves a Thread by hand; costs one Tension per node.</summary>
        public bool Weave(WovenThread th)
        {
            if (!Unlocked("threads", _e) || _tension < th.Length) return false;
            _tension -= th.Length;
            _threads.Add(th);
            _shaped = true;
            _maxChain = Math.Max(_maxChain, th.Length);
            AttuneUp();
            return true;
        }

        /// <summary>Ties a Knot (crossing Threads): capture burst on all tiers, plus heat.</summary>
        public bool TieKnot()
        {
            if (!_hasKnots || _tension < _p.KnotTension) return false;
            _tension -= _p.KnotTension;
            _knots.Add(1.0);
            _shaped = _knotted = true;
            AttuneUp();
            return true;
        }

        /// <summary>PROVISIONAL (Q3): weaves a Vent Thread (1 Tension) that carries heat away.</summary>
        public bool WeaveVent()
        {
            if (!_p.Beats || !Unlocked("vents", _e) || _tension < 1) return false;
            _tension -= 1;
            _threads.Add(new WovenThread { Tiers = new Form[0], Strength = 1.0, Vent = true });
            _shaped = true;
            AttuneUp();
            return true;
        }

        // ---- the tap boost (PROVISIONAL, Martin 2026-12-08; bends "no tapping for progress") ---------
        /// <summary>Is this tier live and rested, so a tap on one of its nodes would stir it?</summary>
        public bool CanStir(Form tier) => IsLiveTier(tier) && _t - _lastStir[(int)tier] >= _p.StirCooldown;

        /// <summary>Universe seconds until the tier can be stirred again (0 = ready).</summary>
        public double StirRest(Form tier) => Math.Max(0.0, _p.StirCooldown - (_t - _lastStir[(int)tier]));

        /// <summary>The Light a stir of this tier would release now: stir_light x light_w x (1 + light_per_form x Forms).</summary>
        public double StirGain(Form tier)
        {
            var fs = new PyMath.Sum();
            foreach (var tr in _tiers) fs.Add(_f[(int)tr]);
            return _p.StirLight * _p.LightW[(int)tier] * (1 + _p.LightPerForm * fs.Value);
        }

        /// <summary>A tap on a node: a burst of Light from its tier, then the tier rests. Returns the Light gained (0 if resting).</summary>
        public double Stir(Form tier)
        {
            if (!CanStir(tier)) return 0.0;
            _lastStir[(int)tier] = _t;
            double g = StirGain(tier);
            _light += g;
            return g;
        }

        // ---- drifting light (PROVISIONAL, docs/UX_Gameplay_Improvements.md step 2) -----------------
        /// <summary>A drifting light crosses the Sky now (present only); it can be guided into a node.</summary>
        public bool DriftOpen => !double.IsNaN(_driftUntil);

        /// <summary>Universe seconds until the drifting light fades (0 if there is none).</summary>
        public double DriftLeft => DriftOpen ? Math.Max(0.0, _driftUntil - _t) : 0.0;

        /// <summary>Universe seconds the open drift has been crossing (for its path on the Sky).</summary>
        public double DriftAge => DriftOpen ? _p.DriftLife - DriftLeft : 0.0;

        /// <summary>Guides the drifting light into a live tier: the tier glows (+drift_bonus capture above the cap) for drift_hold.</summary>
        public bool Guide(Form tier)
        {
            if (!DriftOpen || !IsLiveTier(tier)) return false;
            _glow[(int)tier] = _t + _p.DriftHold;
            _driftUntil = double.NaN;
            _driftNext = _t + _p.DriftEvery;
            return true;
        }

        // ---- era crossroads (PROVISIONAL, docs/UX_Gameplay_Improvements.md step 3) ------------------
        /// <summary>The crossroads open now (index into Params.Crossroads), or -1. Open for crossroads_window Epochs from its Epoch.</summary>
        public int OpenCrossroads()
        {
            for (int i = 0; i < _p.Crossroads.Count; i++)
            {
                var cr = _p.Crossroads[i];
                if (!Decided(i) && cr.At - _p.CrossroadsWindow < _e && _e <= cr.At) return i;
            }
            return -1;
        }

        /// <summary>Epochs left to choose at crossroads <paramref name="i"/> (0 when closed).</summary>
        public double CrossroadsLeft(int i) => i < 0 ? 0 : Math.Max(0, _e - (_p.Crossroads[i].At - _p.CrossroadsWindow));

        public bool Decided(int i)
        {
            foreach (var c in _lawChoice) if (c[0] == i) return true;
            return false;
        }

        /// <summary>The option chosen at crossroads i, or -1.</summary>
        public int ChosenAt(int i)
        {
            foreach (var c in _lawChoice) if (c[0] == i) return c[1];
            return -1;
        }

        /// <summary>Takes one side of the open crossroads: its law holds for the rest of the universe.</summary>
        public bool ChooseLaw(int i, int option)
        {
            if (i < 0 || i != OpenCrossroads() || option < 0 || option >= _p.Crossroads[i].Options.Count) return false;
            ApplyLaw(i, option);
            return true;
        }

        void ApplyLaw(int i, int option)
        {
            _lawChoice.Add(new[] { i, option });
            var fx = _p.Crossroads[i].Options[option];
            foreach (var kv in fx.K) _lawK[(int)kv.Key] *= kv.Value;
            foreach (var kv in fx.Bonus) _lawBonus[(int)kv.Key] += kv.Value;
            _lawThread *= fx.Thread;
            _lawLight *= fx.Light;
            _lawAging *= fx.Aging;
            _lawDusk *= fx.Dusk;
            _lawHeat += fx.Heat;
        }

        /// <summary>Universe seconds the tier still glows from a guided light (0 = not glowing).</summary>
        public double GlowLeft(Form tier) => Math.Max(0.0, _glow[(int)tier] - _t);

        bool IsLiveTier(Form tier)
        {
            foreach (var tr in LiveTiers()) if (tr == tier) return true;
            return false;
        }

        /// <summary>Cuts a Thread (long-press and drag off). Nothing is refunded.</summary>
        public bool CutThread(WovenThread th) => _threads.Remove(th);

        /// <summary>Cuts the oldest Knot (when it runs hot).</summary>
        public bool CutOldestKnot()
        {
            if (_knots.Count == 0) return false;
            _knots.RemoveAt(0);
            return true;
        }

        void AttuneUp()
        {
            _handActs += 1;
            _attune = _attune == 0 ? _p.AttuneFirst : Math.Min(1.0, _attune + _p.AttuneStep);
        }

        void Emit(string kind, double e) => Events.Add(new UniverseEvent(_t, e, kind));

        // ---- the step -----------------------------------------------------------------------------
        public UniverseResult Run()
        {
            while (!Ended) Step();
            return Result();
        }

        public void Step()
        {
            if (Ended) return;
            double e = _e = 120.0 * _logO / _setup.Order0;

            // Unlocks (5.6): beats and the free Forms of a new tier
            foreach (var kv in _p.Unlock)
            {
                string name = kv.Key;
                if (_unlockSeen.Contains(name) || !Unlocked(name, e)) continue;
                if ((name == "M" && !_hasMinds) || (name == "A" && !_hasArchives)) continue;
                _unlockSeen.Add(name);
                _unlockTimes[name] = _t;
                Emit("unlock:" + name, e);
            }
            if (_p.Beats && !_cometDone && Unlocked("comet", e))
            {
                _cometDone = true;                     // PROVISIONAL (Q3): a one-time burst of Order to shape
                _logO += _p.CometEpochs * _setup.Order0 / 120.0;
                e = _e = 120.0 * _logO / _setup.Order0;
            }
            foreach (var tier in new[] { Form.P, Form.L, Form.M, Form.A })
                if (IsTier(tier) && !_granted[(int)tier] && TierUnlocked(tier, e))
                {
                    _granted[(int)tier] = true;
                    _f[(int)tier] += _p.UnlockForms;
                }

            // Presence and time (5.7)
            bool isPresent = _player.IsPresent(_t0 + _t);
            if (_player.LooksAwayWhenFuseLit && _hotTimer > 0) isPresent = false;
            _wasPresent |= isPresent;
            if (isPresent && !_prevPresent) _tension = _tensionCap;     // returning restores Tension
            _prevPresent = isPresent;
            bool acting = isPresent && _t - _lastAct >= _player.ActEvery;
            if (acting) _lastAct = _t;
            bool activeNow = _activeNow = isPresent && (_t - _lastAct) < _p.IdleAfter;
            double dt = (activeNow || isPresent || _hotTimer > 0) ? 1.0 : _dtAway;
            double scale = activeNow ? _presentScale : _offline;
            bool buyingAllowed = _player.AllowsBuying(_t);

            // PROVISIONAL drifting light: present-only, one at a time, from the first Thread on
            if (!double.IsNaN(_driftUntil) && _t >= _driftUntil)
            {
                _driftUntil = double.NaN;                  // faded, unguided
                _driftNext = _t + _p.DriftEvery;
            }
            if (double.IsNaN(_driftUntil) && activeNow && Unlocked("threads", e) && _t >= _driftNext)
                _driftUntil = _t + _p.DriftLife;

            // The player's act: commands only
            if (acting) _player.Act(this, buyingAllowed);
            if (_setup.SelfWeave && _attune != 0 && !activeNow && _h > _p.KnotCutH && _knots.Count > 0)
                _knots.RemoveAt(0);

            SelfOrganization(e, activeNow, buyingAllowed);
            Dynamics(e, dt, scale, activeNow, isPresent);
            Scorch(e, dt, activeNow);
            _t += dt;

            if (Trace != null && _logO > 0 && Math.Floor(120.0 * _logO / _setup.Order0) < _lastEpoch)
            {
                _lastEpoch = (int)Math.Floor(120.0 * _logO / _setup.Order0);
                Trace.Add(Row());
            }
            if (Ended) Emit("heat_death", 0.0);
        }

        /// <summary>Self-Organization (5.4) and Self-Weaving/Attunement; runs while away too.</summary>
        void SelfOrganization(double e, bool activeNow, bool buyingAllowed)
        {
            double autoEvery = _p.AutobuyInterval / (activeNow ? 1.0 : Math.Pow(_offline, 0.5));
            if (!(Unlocked("selforg", e) && buyingAllowed && _t - _lastAuto >= autoEvery)) return;
            _lastAuto = _t;
            bool directed = _setup.DirectedAuto;
            var opts = LiveTiers();
            if (directed && Unlocked("reddwarfs", e)) opts.Add(Form.RD);
            if ((directed || _p.AutoCoolBasic) && Unlocked("radiators", e)
                && (_p.DirectedCoolPresent || !activeNow) && _h > _fever - 0.05 && _light >= Cost(Form.R))
            {
                _light -= Cost(Form.R);                    // directed automation learns to cool
                _f[(int)Form.R] += 1;
            }
            for (int n = 0; n < (directed ? 3 : 1); n++)
            {
                Form tr;
                if (directed)
                {
                    tr = opts[0];
                    double bestV = double.NegativeInfinity;
                    foreach (var x in opts)
                    {
                        double v = ProductGain(x) / Cost(x);
                        if (v > bestV) { bestV = v; tr = x; }
                    }
                }
                else
                {
                    var seed = opts.FindAll(x => _f[(int)x] < _p.AutoSeed);   // never leave a tier empty
                    var pool = seed.Count > 0 ? seed : opts;
                    tr = pool[0];
                    double bestC = Cost(tr);
                    foreach (var x in pool)
                        if (Cost(x) < bestC) { bestC = Cost(x); tr = x; }
                }
                if (_light < Cost(tr)) break;
                _light -= Cost(tr);
                _f[(int)tr] += 1;
            }
            if (_setup.SelfWeave && Unlocked("threads", e) && !activeNow)
            {
                var th = _attune != 0 ? BestThread(_maxChain) : null;
                if (th != null) th.Strength = _attune;             // as good as the player's attention
                if (_knotted && _hasKnots && Unlocked("L", e) && _h < _p.KnotSafeH && _tension >= _p.KnotTension)
                {
                    _tension -= _p.KnotTension;                    // ...and knots the way you knotted
                    _knots.Add(1.0);
                }
                else if (th != null && _tension >= th.Length)
                {
                    _tension -= th.Length;                         // Attunement: weaves the way you wove
                    _threads.Add(th);
                }
                else if (_attune == 0 && _tension >= 2)
                {
                    _tension -= 2;
                    _threads.Add(PairThread(_p.SelfWeaveStrength));
                }
            }
        }

        double[] _lastEta = new double[Forms.Count];
        double[] _lastShares = new double[Forms.Count];

        /// <summary>Capture η of a tier in the last step, after the heat penalty (the Cascade sheet's %).</summary>
        public double CaptureOf(Form tier) => _lastEta[(int)tier];

        /// <summary>
        /// Light per universe second at the last step's shares (no Ember, no Hawking): what the HUD shows as "+x/s".
        /// Read-only: it changes nothing in the run.
        /// </summary>
        public double LightRate
        {
            get
            {
                double lw = 0, fs = 0;
                foreach (var tr in _tiers) { lw += _p.LightW[(int)tr] * _lastShares[(int)tr]; fs += _f[(int)tr]; }
                return (_p.LightBase + lw) * (1 + _p.LightPerForm * fs);
            }
        }

        /// <summary>Share of the Order flux that reached a tier in the last step.</summary>
        public double ShareOf(Form tier) => _lastShares[(int)tier];

        /// <summary>Capture, heat (5.9), decay (5.1), Echo (5.5), Light, aging, fraying, Tension.</summary>
        void Dynamics(double e, double dt, double scale, bool activeNow, bool isPresent)
        {
            double step = scale * dt;
            var eta = Etas(e, _f, _threads, _knots);
            double over = Math.Max(0.0, (_h - _fever) / (1 - _fever));
            foreach (var tr in _tiers) eta[(int)tr] *= 1 - _p.HeatPenalty * over;
            _lastEta = eta;
            var s = Shares(eta, e);
            _lastShares = s;
            double total = 1.0, waste = 1 - s[(int)Form.S], prev = s[(int)Form.S];
            for (int i = 1; i < _tiers.Length; i++)
            {
                var tier = _tiers[i];
                if (!TierUnlocked(tier, e)) continue;
                total += prev;
                waste += prev - s[(int)tier];
                prev = s[(int)tier];
            }
            var kSum = new PyMath.Sum();
            foreach (var k in _knots) kSum.Add(k);
            double x = waste / total + _p.KnotHeat * kSum.Value;
            var thHeat = new PyMath.Sum();
            foreach (var th in _threads) thHeat.Add(th.Strength * (th.Leak + (th.Accel ? _p.AccelHeat : 0.0)));
            x += thHeat.Value;
            x += _lawHeat;                                 // PROVISIONAL era crossroads
            if (_p.Beats)
            {
                var vs = new PyMath.Sum();
                foreach (var th in _threads) if (th.Vent) vs.Add(th.Strength);
                x = Math.Max(0.0, x - _p.VentCool * vs.Value);
            }
            if (e < _uRedDwarfs)
            {
                double ramp = Math.Min(1.0, (_uRedDwarfs - e) / _p.DuskRamp);
                x += _p.DuskHeat * ramp * Math.Exp(-_p.RdCool * _f[(int)Form.RD]) * _lawDusk;
            }
            x *= Math.Exp(-_p.RadiatorK * _f[(int)Form.R]);
            if (_p.Beats) x *= Math.Exp(-_p.BhK * _f[(int)Form.BH]);
            _h += (x - _h) * Math.Min(1.0, step / _p.TauH);
            if (!activeNow && _hotTimer <= 0) _h = Math.Min(_h, _scorch - 0.01);   // absence never lights the fuse
            _h = Math.Min(_h, 1.0);
            _maxH = Math.Max(_maxH, _h);
            if (isPresent && _h >= _fever) _feverSeen = true;
            if ((_h >= _fever) != _inFever)
            {
                _inFever = !_inFever;
                Emit(_inFever ? "fever_enter" : "fever_exit", e);
            }

            var accSum = new PyMath.Sum();
            foreach (var th in _threads) if (th.Accel) accSum.Add(th.Strength * _p.ThreadAccel);
            double lam = _lamOBase * (1 + accSum.Value);
            double dEpoch = lam * step / PyMath.Ln10;
            _logO -= dEpoch;
            var echoSum = new PyMath.Sum();
            echoSum.Add(s[(int)Form.L]); echoSum.Add(s[(int)Form.M]); echoSum.Add(s[(int)Form.A]);
            double echo = echoSum.Value * dEpoch;
            _meaningAcc += echo;
            if (_setup.Arrow && _p.ArrowFrom <= e && e <= _p.ArrowTo)
                _meaningAcc += echo * (activeNow ? 1.0 : 0.5 * _attune);     // the rewound Epochs
            var lw = new PyMath.Sum();
            var fs = new PyMath.Sum();
            foreach (var tr in _tiers) { lw.Add(_p.LightW[(int)tr] * s[(int)tr]); fs.Add(_f[(int)tr]); }
            double gain = (_p.LightBase + lw.Value) * (1 + _p.LightPerForm * fs.Value) * step * _lawLight;
            if (_setup.Ember)          // heat feeds Light, best near Haze, poor at the away clamp
                gain *= 1 + _p.EmberGain * Math.Exp(-Math.Pow((_h - _p.EmberPeak) / _p.EmberWidth, 2));
            if (_p.Beats) gain += _p.Hawking * _f[(int)Form.BH] * step;   // PROVISIONAL (Q3): Hawking flux
            _light += gain;
            double aging = _p.Aging * (_h >= _fever ? _p.FeverAgingMult : 1.0) * _lawAging;
            for (int i = 0; i < Forms.Count; i++)
                _f[i] *= Math.Exp(-aging * (_p.Beats && i == (int)Form.SN ? _p.SnAgingMult : 1.0) * dEpoch);
            double fray = Math.Exp(-PyMath.Ln2 * step / _p.ThreadHalfLife);
            foreach (var th in _threads) th.Strength *= fray;
            _threads.RemoveAll(th => th.Strength <= 0.15);
            double kfray = Math.Exp(-PyMath.Ln2 * step / _p.KnotHalfLife);
            for (int i = _knots.Count - 1; i >= 0; i--)
            {
                double k = _knots[i] * kfray;
                if (k > 0.15) _knots[i] = k; else _knots.RemoveAt(i);
            }
            _tension = Math.Min(_tensionCap, _tension + dt / _p.TensionRegenS);
        }

        /// <summary>Scorch: the fuse is lit only while present and active; once lit it burns on.</summary>
        void Scorch(double e, double dt, bool activeNow)
        {
            if ((activeNow || _hotTimer > 0) && _h >= _scorch && Unlocked("L", e) && e > _uLastLight)
            {
                if (_hotTimer <= 0 && 0 < _hotTimer + dt) Emit("fuse_lit", e);
                _hotTimer += dt;
                if (_hotTimer >= _p.ScorchFuse)
                {
                    _hotTimer = -600;
                    foreach (var tr in new[] { Form.L, Form.M, Form.A }) _f[(int)tr] *= 0.6;
                    _threads.RemoveAll(th => th.Links(Form.L));
                    _knots.Clear();
                    _extinctions.Add(e);
                    Emit("extinction", e);
                    _scarNew += 1;
                }
            }
            else if (_hotTimer > 0) _hotTimer = 0;
            else if (_hotTimer < 0) _hotTimer += dt;
        }

        EpochRow Row()
        {
            var r = new EpochRow
            {
                Epoch = _lastEpoch, T = _t, LogO = _logO, Light = _light, H = _h, Tension = _tension,
                MeaningAcc = _meaningAcc, HotTimer = _hotTimer, Attune = _attune, HandActs = _handActs,
                Threads = _threads.Count, Knots = _knots.Count,
            };
            var ts = new PyMath.Sum();
            foreach (var th in _threads) ts.Add(th.Strength);
            r.ThreadStrength = ts.Value;
            var ks = new PyMath.Sum();
            foreach (var k in _knots) ks.Add(k);
            r.KnotStrength = ks.Value;
            Array.Copy(_f, r.Forms, Forms.Count);
            foreach (var tr in _tiers) r.Eta[tr] = _lastEta[(int)tr];
            return r;
        }

        // ---- snapshot (RunState in the save) -----------------------------------------------------
        /// <summary>
        /// Everything needed to continue this universe later, exactly: setup, clock and state.
        /// The player is not part of it; pass whoever acts next to <see cref="Restore"/>.
        /// </summary>
        public JsonObject Snapshot()
        {
            var o = new JsonObject();
            o["setup"] = _setup.ToJson();
            o["t0"] = _t0; o["dt_away"] = _dtAway;
            var f = new JsonObject();
            for (int i = 0; i < Forms.Count; i++) f[Forms.Keys[i]] = _f[i];
            o["forms"] = f;
            var th = new List<object>();
            foreach (var x in _threads)
            {
                var j = new JsonObject();
                var tiers = new List<object>();
                foreach (var tier in x.Tiers) tiers.Add(tier.Key());
                j["tiers"] = tiers; j["strength"] = x.Strength; j["accel"] = x.Accel; j["res"] = x.Res; j["leak"] = x.Leak;
                j["vent"] = x.Vent;
                th.Add(j);
            }
            o["threads"] = th;
            o["knots"] = new List<object>(_knots.ConvertAll(k => (object)k));
            o["unlocks_seen"] = new List<object>(new List<string>(_unlockSeen).ConvertAll(n => (object)n));
            var g = new List<object>();
            for (int i = 0; i < Forms.Count; i++) if (_granted[i]) g.Add(Forms.Keys[i]);
            o["granted"] = g;
            o["logO"] = _logO; o["light"] = _light; o["h"] = _h; o["tension"] = _tension; o["meaning_acc"] = _meaningAcc;
            o["t"] = _t; o["last_act"] = _lastAct; o["last_auto"] = _lastAuto; o["hot_timer"] = _hotTimer; o["max_h"] = _maxH;
            o["shaped"] = _shaped; o["was_present"] = _wasPresent; o["fever_seen"] = _feverSeen; o["knotted"] = _knotted;
            o["prev_present"] = _prevPresent; o["in_fever"] = _inFever; o["attune"] = _attune; o["max_chain"] = _maxChain;
            o["comet_done"] = _cometDone;
            o["hand_acts"] = _handActs; o["scar_new"] = _scarNew; o["last_epoch"] = _lastEpoch;
            o["extinctions"] = new List<object>(_extinctions.ConvertAll(x => (object)x));
            var ut = new JsonObject();
            foreach (var kv in _unlockTimes) ut[kv.Key] = kv.Value;
            o["unlock_times"] = ut;
            var ls = new JsonObject();
            for (int i = 0; i < Forms.Count; i++) if (_lastStir[i] > -1e9) ls[Forms.Keys[i]] = _lastStir[i];
            o["last_stir"] = ls;
            if (DriftOpen) o["drift_until"] = _driftUntil;
            o["drift_next"] = _driftNext;
            var gl = new JsonObject();
            for (int i = 0; i < Forms.Count; i++) if (_glow[i] > _t) gl[Forms.Keys[i]] = _glow[i];
            o["glow"] = gl;
            var laws = new List<object>();
            foreach (var c in _lawChoice) laws.Add(new List<object> { (double)c[0], (double)c[1] });
            o["laws"] = laws;
            return o;
        }

        /// <summary>Continues a universe from <see cref="Snapshot"/> with the given player.</summary>
        public static UniverseSim Restore(UniverseParams balance, JsonObject snap, IUniversePlayer player, double? dtAway = null)
        {
            var setup = UniverseSetup.FromJson(snap.Obj("setup"));
            var sim = new UniverseSim(balance, setup, player, snap.Num("t0"), dtAway ?? snap.Num("dt_away"));
            var f = snap.Obj("forms");
            for (int i = 0; i < Forms.Count; i++) sim._f[i] = f.Num(Forms.Keys[i], 0.0);
            foreach (JsonObject j in snap.Arr("threads"))
            {
                var tiers = new List<Form>();
                foreach (string k in j.Arr("tiers")) tiers.Add(Forms.Parse(k));
                sim._threads.Add(new WovenThread
                {
                    Tiers = tiers.ToArray(), Strength = j.Num("strength"), Accel = j.Bool("accel"), Res = j.Num("res"), Leak = j.Num("leak"), Vent = j.Bool("vent"),
                });
            }
            foreach (var k in snap.Arr("knots")) sim._knots.Add(Convert.ToDouble(k));
            foreach (string n in snap.Arr("unlocks_seen")) sim._unlockSeen.Add(n);
            foreach (string k in snap.Arr("granted")) sim._granted[(int)Forms.Parse(k)] = true;
            sim._logO = snap.Num("logO"); sim._light = snap.Num("light"); sim._h = snap.Num("h");
            sim._tension = snap.Num("tension"); sim._meaningAcc = snap.Num("meaning_acc"); sim._t = snap.Num("t");
            sim._lastAct = snap.Num("last_act"); sim._lastAuto = snap.Num("last_auto"); sim._hotTimer = snap.Num("hot_timer");
            sim._maxH = snap.Num("max_h"); sim._shaped = snap.Bool("shaped"); sim._wasPresent = snap.Bool("was_present");
            sim._feverSeen = snap.Bool("fever_seen"); sim._knotted = snap.Bool("knotted"); sim._prevPresent = snap.Bool("prev_present");
            sim._inFever = snap.Bool("in_fever"); sim._cometDone = snap.Bool("comet_done"); sim._attune = snap.Num("attune"); sim._maxChain = snap.Int("max_chain");
            sim._handActs = snap.Int("hand_acts"); sim._scarNew = snap.Int("scar_new"); sim._lastEpoch = snap.Int("last_epoch");
            foreach (var x in snap.Arr("extinctions")) sim._extinctions.Add(Convert.ToDouble(x));
            var ut = snap.Obj("unlock_times");
            foreach (var k in ut.Keys) sim._unlockTimes[k] = ut.Num(k);
            if (snap.Has("last_stir"))
            {
                var ls = snap.Obj("last_stir");
                foreach (var k in ls.Keys) sim._lastStir[(int)Forms.Parse(k)] = ls.Num(k);
            }
            sim._driftUntil = snap.Num("drift_until", double.NaN);
            sim._driftNext = snap.Num("drift_next", 0.0);
            if (snap.Has("glow"))
            {
                var gl = snap.Obj("glow");
                foreach (var k in gl.Keys) sim._glow[(int)Forms.Parse(k)] = gl.Num(k);
            }
            if (snap.Has("laws"))
                foreach (var x in snap.Arr("laws"))
                {
                    var pair = (List<object>)x;
                    sim.ApplyLaw(Convert.ToInt32(pair[0]), Convert.ToInt32(pair[1]));    // replayed in order: same products
                }
            return sim;
        }

        public UniverseSetup Setup => _setup;
        public double StartTime => _t0;

        public UniverseResult Result()
        {
            double meaning = _meaningAcc / _setup.Order0;
            double size = _setup.Order0 / 120.0;
            double constants = _p.ConstantsC0 * Math.Pow(meaning, _p.ConstantsExp) * size;
            var r = new UniverseResult
            {
                RealMin = _t / 60, Meaning = meaning, Constants = constants,
                ConstantsPerH = constants / (_t / 3600), MaxH = _maxH, NewScars = _scarNew,
                Shaped = _shaped, Attune = _attune, HandActs = _handActs, Present = _wasPresent,
                FeverSeen = _feverSeen, Size = size,
            };
            r.Extinctions.AddRange(_extinctions);
            foreach (var kv in _unlockTimes) r.UnlockTimesSec[kv.Key] = kv.Value;
            Array.Copy(_f, r.Forms, Forms.Count);
            return r;
        }
    }
}
