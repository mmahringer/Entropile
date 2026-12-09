using System;
using Entropile.Core.Balance;
using Entropile.Core.Json;
using Entropile.Core.Outgrow;
using Entropile.Platform;
using Entropile.Presentation.Ui;
using Entropile.PresentationLogic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Outgrow
{
    /// <summary>
    /// The Outgrow game (docs/Fun_Redesign.md option B, the default mode): one universe of about eight
    /// minutes after another. Owns the UI, the frame loop (the sim steps in real time), the sim's events
    /// turned into light, sound and touch, the save (PlayerPrefs, separate from the classic game's) and
    /// the time away (the universe burns on at AwaySpeed under a careless autopilot).
    /// </summary>
    public sealed class OutgrowRoot : MonoBehaviour
    {
        const string SaveKey = "entropile.outgrow", SavedAtKey = "entropile.outgrow.saved_at", GuideKey = "entropile.outgrow.guide", SoundKey = "entropile.outgrow.sound";
        const double FrameGapSeconds = 10, AutosaveSeconds = 10, ReturnCardAfter = 60, EndScreenAfter = 3.5;

        OutgrowParams _p;
        OutgrowJourney _journey;
        OutgrowGuide _guide = new OutgrowGuide();
        UIDocument _doc;
        VisualElement _column;
        OutgrowSky _sky;
        OutgrowHud _hud;
        OutgrowIntro _intro;
        OutgrowEnd _end;
        OutgrowReturn _return;
        OutgrowMenu _menu;
        OutgrowAudio _audio;
        IHaptics _haptics;
        int _fitW = -1, _fitH = -1;
        double _sinceSave, _pausedAt = double.NaN;
        bool _sound = true, _firstOrbit, _firstLife, _firstThree, _firstPlanets, _firstHole;

        static string Ordinal(int n) => n switch { 2 => "second", 3 => "third", 4 => "fourth", 5 => "fifth", 6 => "sixth", 7 => "seventh", _ => n + "th" };

        /// <summary>The running journey (tests, debug).</summary>
        public OutgrowJourney Journey => _journey;

        internal static void Spawn()
        {
            var go = new GameObject("EntropileOutgrow");
            DontDestroyOnLoad(go);
            go.AddComponent<OutgrowRoot>();
        }

        void Awake()
        {
            Application.targetFrameRate = 60;      // physics and throws want smooth frames; the sim steps at 120 Hz inside
            _p = BalanceConfig.FromJson(Resources.Load<TextAsset>("Definitions/balance").text).Outgrow;
            _sound = PlayerPrefs.GetString(SoundKey, "on") != "off";
            _guide = OutgrowGuide.From(PlayerPrefs.GetString(GuideKey, ""));
            BuildUi();
            _audio = new OutgrowAudio(gameObject) { Enabled = _sound };
            _haptics = HapticsDevice.Create();

            string saved = PlayerPrefs.GetString(SaveKey, "");
            if (saved.Length > 0)
            {
                try
                {
                    _journey = OutgrowJourney.FromJson(_p, JsonReader.ParseObject(saved));
                    if (double.TryParse(PlayerPrefs.GetString(SavedAtKey, ""), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var at))
                        _pausedAt = at;
                }
                catch (Exception e) { Debug.LogException(e); _journey = null; }
            }
            if (_journey == null)
            {
                _journey = new OutgrowJourney(_p, (long)(SaveService.NowUnix % 1000000));
                _intro.Show();
            }
            _sky.Sim = _journey.Sim;
        }

        void Start()
        {
            if (!double.IsNaN(_pausedAt)) Away(SaveService.NowUnix - _pausedAt);
            if (_journey.Sim.Ended && !_return.Shown) ShowEnd();
        }

        void BuildUi()
        {
            var panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.themeStyleSheet = Resources.Load<ThemeStyleSheet>("UI/EntropileTheme");
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(430, 932);
            _doc = gameObject.AddComponent<UIDocument>();
            _doc.panelSettings = panel;
            var root = _doc.rootVisualElement;
            root.styleSheets.Add(Resources.Load<StyleSheet>("UI/Entropile"));
            root.styleSheets.Add(Resources.Load<StyleSheet>("UI/EntropileLook"));
            root.styleSheets.Add(Resources.Load<StyleSheet>("UI/Outgrow"));
            root.AddToClassList("root");
            WebPage.FullWindow();
            WebPage.SaveOnHide(gameObject.name, nameof(SaveNow));
            _column = El.Box("column");
            root.Add(_column);
            Fit();

            _sky = new OutgrowSky { Did = k => _guide.Done(k), TooYoung = () => _audio.Note(2, 0.25f) };
            _hud = new OutgrowHud { Buy = Buy, Menu = () => { _sky.Drop(); _menu.Show(_sound); } };
            _intro = new OutgrowIntro { Begin = () => _audio.Note(10) };
            _end = new OutgrowEnd { Note = s => _audio.Note(s, 0.4f), Boom = s => { _audio.Boom(s); Buzz(true); }, Offer = () => _journey.Offer(), Picked = BigBang };
            _return = new OutgrowReturn { Done = () => { if (_journey.Sim.Ended) ShowEnd(); } };
            _menu = new OutgrowMenu
            {
                Sound = on => { _sound = on; _audio.Enabled = on; PlayerPrefs.SetString(SoundKey, on ? "on" : "off"); },
                Classic = () => GameMode.Switch(classic: true),
            };
            _column.Add(_sky);
            _column.Add(_hud.Top);
            _column.Add(_hud.Toast);
            _column.Add(_hud.HintLine);
            _column.Add(_hud.Bar);
            foreach (var c in new OutgrowCard[] { _end, _return, _menu, _intro }) _column.Add(c.Root);
        }

        void Fit()
        {
            int w = Screen.width, h = Screen.height;
            if (w == _fitW && h == _fitH || w <= 0 || h <= 0 || _doc == null || _doc.panelSettings == null) return;
            _fitW = w; _fitH = h;
            bool wide = w > h * 0.75f;
            _doc.panelSettings.screenMatchMode = wide ? PanelScreenMatchMode.Expand : PanelScreenMatchMode.MatchWidthOrHeight;
            _doc.panelSettings.match = 0.5f;
            _column?.EnableInClassList("column--wide", wide);
            if (_doc.rootVisualElement != null) GameRoot.ApplySafeArea(_doc.rootVisualElement);
        }

        bool Paused => _intro.Shown || _menu.Shown || _return.Shown || _awayRun != null;

        // time away is played in slices over frames (a time-lapse), so a phone never freezes
        OutgrowJourney.AwayRun _awayRun;
        bool _awayCard;
        const double AwaySliceSim = 2, AwayFrameBudgetMs = 12;

        void PlayAway()
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            bool done = false;
            while (!done && watch.Elapsed.TotalMilliseconds < AwayFrameBudgetMs) done = _awayRun.Advance(AwaySliceSim);
            if (_sky.Sim != _journey.Sim) _sky.Sim = _journey.Sim;
            if (_awayCard) _return.Progress(_awayRun.Progress);
            if (!done) return;
            var rep = _awayRun.Report;
            _awayRun = null;
            if (_awayCard) _return.Show(rep);
            SaveNow();
        }

        void Update()
        {
            Fit();
            double raw = Time.unscaledDeltaTime;
            if (raw > FrameGapSeconds) { Away(raw); raw = 0; }      // WebGL: a hidden tab stops the frames, the gap arrives at once
            double dt = Math.Min(0.05, raw);
            if (_awayRun != null) PlayAway();
            var sim = _journey.Sim;
            if (!Paused && dt > 0)
            {
                sim.Step(dt);
                foreach (var e in sim.TakeEvents()) On(e);
            }
            if (sim.Ended) _sky.Drop();
            if (sim.Ended && sim.EndedFor > EndScreenAfter && !_end.Shown && !_return.Shown && !_journey.Booked) ShowEnd();
            _guide.Update(sim, dt);
            _audio.Charge(sim.Holding != null ? sim.Holding.Charge : sim.BangHeld ? sim.BangCharge / sim.P.BangFull * 1.25 : -1);
            _hud.Update(sim, Paused ? null : _guide.Text, _journey.Universe, raw);
            _sky.Tick(Paused ? 0 : dt);
            _end.Tick(raw);
            _sinceSave += raw;
            if (_sinceSave > AutosaveSeconds) SaveNow();
        }

        void Buy(int i)
        {
            if (!_journey.Sim.Buy(i)) { _audio.Note(1, 0.2f); return; }
            foreach (var e in _journey.Sim.TakeEvents()) On(e);
        }

        void Buzz(bool strong) => _haptics?.Play(strong ? new[] { (40, 1f), (30, 0f), (60, 0.8f) } : new[] { (12, 0.4f) }, strong);

        /// <summary>A moment of the universe: the sky shows it, the sound and the phone answer it.</summary>
        void On(OutgrowEvent e)
        {
            _sky.Show(e);
            var sim = _journey.Sim;
            switch (e.Kind)
            {
                case OutgrowEventKind.BigBang:
                    _audio.Boom(8); _audio.Note(10, 0.6f); _audio.Note(14, 0.4f); Buzz(true);
                    _hud.ShowToast("Universe " + _journey.Universe, sim.Law != null ? sim.Law.Name + ". " + sim.Law.Text : e.Value > 0.7 ? "a violent bang: the gas flies far" : e.Value < 0.3 ? "a gentle bang: the gas stays close" : null, 3.2);
                    break;
                case OutgrowEventKind.GasMerged: _audio.Note(3, 0.2f); break;
                case OutgrowEventKind.Planets:
                    _audio.Note(9, 0.35f);
                    if (!_firstPlanets) { _firstPlanets = true; _hud.ShowToast("planets", "stars born from the ashes of others grow worlds"); }
                    break;
                case OutgrowEventKind.Giant: _audio.Note(0, 0.3f); break;
                case OutgrowEventKind.WhiteDwarf: _audio.Note(6, 0.3f); break;
                case OutgrowEventKind.BlackHole:
                    _audio.Boom(8); Buzz(true);
                    if (!_firstHole) { _firstHole = true; _hud.ShowToast("a black hole", "it eats what comes close, and every meal is light"); }
                    break;
                case OutgrowEventKind.Swallowed: if (e.Value > 0.5) { _audio.Note(1, 0.35f); Buzz(false); } break;
                case OutgrowEventKind.Evaporated: _audio.Note(17, 0.45f); _audio.Note(20, 0.3f); break;
                case OutgrowEventKind.Generation:
                    _audio.Note(13, 0.45f);
                    _hud.ShowToast(Ordinal((int)e.Value) + " generation", "each generation is richer in metals");
                    break;
                case OutgrowEventKind.Ignite: _audio.Note(e.Value > 1.5 ? 7 : 4, 0.35f); Buzz(false); break;
                case OutgrowEventKind.Nova:
                    int chain = (int)e.Value;
                    _audio.Note(2 + chain * 2, 0.5f);
                    _audio.Boom(chain);
                    Buzz(chain >= 2);
                    if (chain == 4 || chain == 7 || chain == 10) _hud.ShowToast("chain reaction ×" + chain, "every link pays chain × chain");
                    break;
                case OutgrowEventKind.Merge: _audio.Note(1, 0.4f); Buzz(false); break;
                case OutgrowEventKind.Orbit:
                    _audio.Note(7, 0.45f);
                    if (!_firstOrbit && sim.Civs.Count == 0) { _firstOrbit = true; _hud.ShowToast("a world in orbit", "its star shines brighter"); }
                    break;
                case OutgrowEventKind.Life:
                    _audio.Note(12, 0.5f); Buzz(true);
                    if (!_firstLife) { _firstLife = true; _hud.ShowToast("life", "the " + e.Text + " are alive. watch them multiply"); }
                    break;
                case OutgrowEventKind.Mind: _audio.Note(18, 0.55f); Buzz(true); _hud.ShowToast("a mind wakes", "the " + e.Text + " think. all life grows faster"); break;
                case OutgrowEventKind.Buy: _audio.Note(8 + (int)e.Value % 5, 0.35f); break;
                case OutgrowEventKind.Milestone: _audio.Note(15, 0.5f); _hud.ShowToast("×2 all stars", "the " + e.Value + "th brightening"); break;
                case OutgrowEventKind.Binary: _audio.Note(9, 0.3f); break;
                case OutgrowEventKind.ThreeBody:
                    _audio.Note(11, 0.35f);
                    if (!_firstThree) { _firstThree = true; _hud.ShowToast("the three-body problem", "no orbit here is stable. watch for slingshots"); }
                    break;
                case OutgrowEventKind.Ejected: _audio.Note(16, 0.35f); break;
                case OutgrowEventKind.CometArrives: _audio.Note(10, 0.3f); break;
                case OutgrowEventKind.LastLight: _hud.ShowToast("the last light", "the universe is going out"); break;
                case OutgrowEventKind.HeatDeath: _audio.Boom(8); Buzz(true); SaveNow(); break;
            }
        }

        void ShowEnd()
        {
            var r = _journey.Finish();
            _end.Show(r, _journey.Universe, _journey.Sim.Law?.Name, _journey.Constants, _journey.Bonus);
            SaveNow();
        }

        void BigBang(Law law)
        {
            _journey.BigBang(law);
            _sky.Sim = _journey.Sim;
            _audio.Note(5, 0.4f);
            SaveNow();
        }

        /// <summary>Time away: the universe burned on without the player. A long absence gets a card.</summary>
        void Away(double seconds)
        {
            _pausedAt = double.NaN;
            if (seconds <= 1) return;
            _sky.Drop();
            bool waiting = _journey.Sim.Ended;          // ended before they left: it waits at its Heat Death
            if (waiting) return;
            if (_awayRun != null) while (!_awayRun.Advance(1e9)) { }       // a second absence while the first still plays
            _awayRun = _journey.BeginAway(seconds);
            _awayCard = seconds >= ReturnCardAfter;
            if (_awayCard) { _end.Close(); _return.Begin(seconds); }
            PlayAway();
        }

        /// <summary>Writes the journey (also called by the page when the tab hides, and before a mode switch).</summary>
        public void SaveNow()
        {
            _sinceSave = 0;
            if (_journey == null) return;
            try
            {
                PlayerPrefs.SetString(SaveKey, JsonWriter.Write(_journey.ToJson()));
                PlayerPrefs.SetString(SavedAtKey, SaveService.NowUnix.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
                PlayerPrefs.SetString(GuideKey, _guide.Save());
                PlayerPrefs.Save();
            }
            catch (Exception e) { Debug.LogException(e); }
        }

        void OnApplicationPause(bool paused)
        {
            if (_journey == null) return;
            if (paused) { _sky.Drop(); SaveNow(); _pausedAt = SaveService.NowUnix; }
            else if (!double.IsNaN(_pausedAt)) Away(SaveService.NowUnix - _pausedAt);
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused && _journey != null && Application.platform == RuntimePlatform.WebGLPlayer) SaveNow();
        }

        void OnApplicationQuit() => SaveNow();
    }
}
