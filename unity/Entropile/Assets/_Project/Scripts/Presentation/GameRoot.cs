using System;
using System.Collections.Generic;
using Entropile.Core.Balance;
using Entropile.Core.Universe;
using Entropile.Meta;
using Entropile.Platform;
using Entropile.Presentation.Audio;
using Entropile.Presentation.Ui;
using Entropile.PresentationLogic;
using Entropile.Services.Analytics;
using Entropile.Services.Format;
using Entropile.Services.Notifications;
using Entropile.Services.Presence;
using Entropile.Services.Store;
using Entropile.Services.Witness;
using UnityEngine;
using UnityEngine.UIElements;

namespace Entropile.Presentation
{
    /// <summary>
    /// Composition root (implementation concept 3.3). Builds itself at start-up, so the scene needs
    /// nothing: definitions from Resources/Definitions, the session from the save (or a new game),
    /// the UI Toolkit panel in code. Owns the frame loop, presence, lifecycle and the screens.
    /// </summary>
    public sealed class GameRoot : MonoBehaviour
    {
        [SerializeField, Min(1f)] float timeScale = 1f;     // editor fast-forward for the grey box
        const double AutosaveSeconds = 30;
        /// <summary>A frame longer than this means the game was not running (a hidden browser tab, a
        /// locked phone): that time is an absence, not one long present frame.</summary>
        const double FrameGapSeconds = 10;
        const double NotifyHorizonSeconds = 24 * 3600;

        GameSession _session;
        HumanPlayer _human;
        SaveService _saves;
        PresenceTracker _presence;
        WitnessDirector _witness;
        EpitaphGenerator _epitaphs;
        AnalyticsService _analytics;
        NotificationPlanner _planner;
        INotificationScheduler _scheduler;
        Catalog _catalog;
        Entitlements _entitlements;
        IStoreGateway _store;

        UIDocument _doc;
        SkyElement _sky;
        HudView _hud;
        CascadeSheet _sheet;
        HeatDeathScreen _heatDeath;
        ReturnScreen _return;
        Dock _dock;
        MenuSheet _menu;
        InvariantsView _invariants;
        PatternsSheet _patterns;
        ObservatorySheet _observatory;
        SettingsSheet _settingsSheet;
        SideSlotSheet _sideSheet;
        AtlasSheet _atlas;
        SideView _sideView;
        HumanPlayer _sideHuman;
        SideSlotDefs _sideDefs;
        LettingGoInvitation _invite;
        TwelveWordsScreen _words;
        AfterlightScreen _afterlight;
        StoreSheet _storeSheet;
        SkyAudio _audio;
        IHaptics _haptics;
        readonly ITilt _tilt = TiltDevice.Create();
        TiltState _tiltShown;
        bool _tiltStarted, _lookWasOn;
        int _lastEpoch = -1;
        bool _wasFlare;
        BraidReveal _braid;
        List<string> _lastLight;
        int _lastLightSaid = 99;
        GameSettings _settings = new GameSettings();
        // the Path: one goal, always; teaches universe 1 and reveals the screen bit by bit (docs/UX_Gameplay_Improvements.md §8)
        GuidePath _path = new GuidePath();
        bool _pathStirred, _pathGuided;
        FirstMoments _firsts = new FirstMoments();
        readonly Impact _impact = new Impact();
        CreationSheet _creation;
        UniverseSim _impactSim;
        SkyNode _tapped;
        MomentView _moments;
        // goal strip, aims and the Light income for the Cascade (docs/UX_Gameplay_Improvements.md, step 1)
        GoalsView _goals;
        // PROVISIONAL drifting light (docs/UX_Gameplay_Improvements.md, step 2)
        DriftView _drift;
        CrossroadsView _cross;
        int _driftGuided;
        const string DriftKey = "drift_guided";
        Aims _aims = new Aims();
        readonly LightIncome _income = new LightIncome();
        UniverseSim _goalsSim;
        int _aimThreads, _aimKnots;
        double _incomeAt = double.NaN;
        bool _newGame;
        double _guideStepAt;

        int _eventsSeen;
        double _lastSave, _hudAt, _dockAt, _pausedAtUnix = double.NaN, _attendedSeconds;
        bool _wasHaze, _wasFever, _boughtOnce, _wovenOnce, _catchingUp, _returnedThisFrame, _resetting;
        const string AttendedKey = "entropile.attended";
        /// <summary>Owned products, kept outside the save as a real store keeps them (Start over does not erase them).</summary>
        const string OwnedKey = "entropile.owned";
        /// <summary>
        /// PROVISIONAL until Unity IAP: purchases are free test purchases (StubStore), so The Long Dark and
        /// Cosmos II can be played through. false = the closed test's fake door (taps are only counted).
        /// </summary>
        const bool StubPurchases = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Bootstrap()
        {
            if (FindAnyObjectByType<GameRoot>() != null || FindAnyObjectByType<Outgrow.OutgrowRoot>() != null) return;
            if (GameMode.Classic) Spawn();
            else Outgrow.OutgrowRoot.Spawn();
        }

        internal static void Spawn()
        {
            var go = new GameObject("Entropile");
            DontDestroyOnLoad(go);
            go.AddComponent<GameRoot>();
        }

        /// <summary>The running game (tests, debug tools).</summary>
        public GameSession Session => _session;
        /// <summary>Fast-forward (editor and tests): universe seconds per real second.</summary>
        public float TimeScale { get => timeScale; set => timeScale = Mathf.Max(1f, value); }

        static string Definition(string name) => Resources.Load<TextAsset>("Definitions/" + name).text;
        static double Now => Time.realtimeSinceStartupAsDouble;

        void Awake()
        {
            Application.targetFrameRate = 30;     // battery budget (concept 7): the sky is slow by nature (settings may lower it)
            var balance = BalanceConfig.FromJson(Definition("balance"));
            var rules = new JourneyRules(balance);
            _witness = new WitnessDirector(Definition("witness"));
            _epitaphs = new EpitaphGenerator(_witness.Epitaph);
            _catalog = Catalog.FromJson(Definition("products"));
            _entitlements = new Entitlements(_catalog);
            var owned = LoadOwned();
            _entitlements.SetOwned(owned);
            _store = StubPurchases ? new StubStore(owned) : (IStoreGateway)new FakeDoorStore();
            _analytics = new AnalyticsService(new LogAnalyticsSink());
            _planner = new NotificationPlanner();
            _scheduler = NotificationSchedulers.Create();
            _saves = new SaveService();
            _presence = new PresenceTracker(Now);
            _attendedSeconds = PlayerPrefs.GetFloat(AttendedKey, 0);

            BuildUi();
            _audio = new SkyAudio(gameObject);
            _haptics = HapticsDevice.Create();

            var save = _saves.Load();
            if (save == null)
            {
                _session = GameSession.NewGame(balance, rules, NewHuman, paid: false);
                Say("first_big_bang");
            }
            else
            {
                _session = GameSession.FromSave(balance, rules, save, NewHuman);
                _pausedAtUnix = save.SavedAtUnix;
            }
            SyncPaid();
            _session.HeatDeath += OnHeatDeath;
            _sideDefs = SideSlotDefs.FromJson(Definition("sideslot"));
            _session.AttachSide(new SideSlot(balance, rules, _sideDefs), save);
            _session.SideEnded += OnSideEnded;
            _session.FinaleEnded += OnFinaleEnded;
            _settings = GameSettings.From(_session.Settings);
            ApplySettings();
            StartGuide(newGame: save == null);
            _firsts = FirstMoments.From(_session.Settings);
            _impact.Log = CreationLog.From(_session.Settings);
            _aims = Aims.From(_session.Settings);
            _driftGuided = _session.Settings.Has(DriftKey) ? (int)_session.Settings.Num(DriftKey) : 0;
            _newGame = save == null;
            _analytics.Track("session_start");
        }

        void Start()
        {
            if (_session.InFinale) ResumeFinale();
            if (!double.IsNaN(_pausedAtUnix)) Return(SaveService.NowUnix - _pausedAtUnix);
            _sky.NewUniverse(_session.State.Universes.Count + 1);
            if (_newGame) { First("big_bang"); BigBangCue(); }
        }

        IUniversePlayer NewHuman()
        {
            _human = new HumanPlayer { Present = _presence == null || _presence.State == PresenceState.Present };
            _human.Applied = (c, ok) => _impact.Applied(c, ok, _session?.Current);
            _eventsSeen = 0;
            return _human;
        }

        // ---- UI ------------------------------------------------------------------------------------

        void BuildUi()
        {
            var panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.themeStyleSheet = Resources.Load<ThemeStyleSheet>("UI/EntropileTheme");
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(430, 932);
            // the scale mode follows the window's shape (FitPanel, every frame a size changes)
            _doc = gameObject.AddComponent<UIDocument>();
            _doc.panelSettings = panel;

            var root = _doc.rootVisualElement;
            root.styleSheets.Add(Resources.Load<StyleSheet>("UI/Entropile"));
            root.styleSheets.Add(Resources.Load<StyleSheet>("UI/EntropileLook"));   // the visual pass: fonts, glow, glass, motion
            root.AddToClassList("root");
            ApplySafeArea(root);
            WebPage.FullWindow();
            WebPage.SaveOnHide(gameObject.name, nameof(SaveFromPage));
            // every screen lives in a phone-shaped column, centred; on a phone it is the whole screen
            var column = _column = El.Box("column");
            root.Add(column);
            root = column;
            _fitW = _fitH = -1;
            FitPanel();                         // scale mode and column width for this window (again on every resize)

            _sky = new SkyElement(1);
            _hud = new HudView();
            _sheet = new CascadeSheet();
            _heatDeath = new HeatDeathScreen();
            _return = new ReturnScreen();
            _dock = new Dock();
            _menu = new MenuSheet(() => _session) { Available = Available, Clarity = Clarity };
            _invariants = new InvariantsView();
            _patterns = new PatternsSheet(() => _session);
            _observatory = new ObservatorySheet(() => _session) { Calendar = Calendar };
            _settingsSheet = new SettingsSheet(() => _settings);
            _sideSheet = new SideSlotSheet(() => _session);
            _atlas = new AtlasSheet(() => _session);
            _sideView = new SideView();
            _invite = new LettingGoInvitation();
            _words = new TwelveWordsScreen();
            _afterlight = new AfterlightScreen();
            _storeSheet = new StoreSheet(_catalog, _entitlements, () => _store);
            _creation = new CreationSheet(() => _session, () => _impact.Log);
            _braid = new BraidReveal();
            _moments = new MomentView();
            _goals = new GoalsView { Touched = () => _presence.Input(Now) };
            _sheet.AddHeader(_goals.Root);  // the one goal, on top of the Cascade; it stays when the sheet is collapsed
            _sheet.AddFooter(_dock.Root);
            root.Add(_sky);
            var vignette = El.Box("vignette");   // dark corners and floor over the Sky, under everything else
            vignette.pickingMode = PickingMode.Ignore;
            root.Add(vignette);
            _drift = new DriftView(() => _sky.Nodes) { Touched = () => _presence.Input(Now), Guided = GuideDrift, Sway = () => _sky.Sway };
            _sideView.Sky.Look = _sky.Look;  // one look into the Sky, also inside a Brief Universe
            root.Add(_drift);               // over the Sky, under the HUD and the sheets; only the light takes a touch
            root.Add(_hud.Root);
            _hud.AttachOverlays(root);
            root.Add(_sheet.Root);
            _cross = new CrossroadsView { Touched = () => _presence.Input(Now), Chose = ChooseLaw };
            root.Add(_cross.Root);          // PROVISIONAL era crossroads: over the Sky and the sheet, under every place      // the hint card sits over the Sky and the sheet, under every place
            root.Add(_menu.Root);           // places open over the Sky; Heat Death and the return cover them
            root.Add(_patterns.Root);
            root.Add(_observatory.Root);
            root.Add(_settingsSheet.Root);
            root.Add(_sideView.Root);
            root.Add(_sideSheet.Root);
            root.Add(_atlas.Root);
            root.Add(_storeSheet.Root);
            root.Add(_creation.Root);
            root.Add(_invariants.Root);
            root.Add(_heatDeath.Root);
            root.Add(_return.Root);
            root.Add(_invite.Root);
            root.Add(_words.Root);
            root.Add(_afterlight.Root);
            root.Add(_braid.Root);          // the Braid reveal covers whatever screen it was inscribed from
            root.Add(_moments.Root);        // first-time moments wash over everything, and never take a touch

            _sky.Touched = () => _presence.Input(Now);
            _sky.Commanded = cmd => { _human?.Enqueue(cmd); _human?.Flush(_session.Current); if (cmd is Command.WeaveChain && !_wovenOnce) { _wovenOnce = true; Say("first_thread"); } if (cmd is Command.WeaveChain) { First("first_thread"); Cue("thread"); Haptic(HapticCues.Kind.Thread); } };
            _sky.Inspected = tier => _sheet.Focus(tier);
            _sky.Tapped = Stir;                 // PROVISIONAL tap boost; the side slot's Sky still only inspects
            _sky.ShowStir = true;               // until the Path says otherwise (Reveal)
            _sky.LightAnchor = () => _sky.WorldToLocal(_hud.LightBounds.center);
            _sky.MeaningAnchor = () => _sky.WorldToLocal(_hud.MeaningBounds.center);
            _hud.Admire = () => { Touch(); CloseAll(); _creation.Show(); };
            _sky.Declined = why => _hud.Soft(why, Now);
            _sheet.Buy = f => { _presence.Input(Now); Cue("form", 0.35f); _human?.Enqueue(new Command.BuyForm { Form = f }); _human?.Flush(_session.Current); if (!_boughtOnce) { _boughtOnce = true; Say("first_form"); } First("first_form"); };
            _heatDeath.Inscribe = name => SavedIf(_session.Inscribe(name));
            _heatDeath.Queue = name => SavedIf(_session.Queue(name));
            _heatDeath.OfferTapped = () => Purchase(LongDarkProduct);
            _heatDeath.FakeDoor = _invariants.FakeDoor = _store.IsFakeDoor;
            _heatDeath.OfferLabel = _invariants.OfferLabel = OfferLabel(LongDarkProduct);
            _heatDeath.Afterlight = AfterlightFromBigBang;
            _heatDeath.BigBang = DoBigBang;
            _return.Closed = () => _presence.Input(Now);

            _dock.Open = Open;
            _menu.Open = Open;
            _menu.ShowCascade = _sheet.Expand;
            _menu.ShowGuide = () => { _path.Restart(); _pathStirred = _pathGuided = false; GuideChanged(); };
            _goals.Skip = () => { Touch(); _path.Finish(); GuideChanged(); };
            _invariants.Inscribe = name => SavedIf(_session.Inscribe(name));
            _invariants.Queue = name => SavedIf(_session.Queue(name));
            _invariants.OfferTapped = _heatDeath.OfferTapped;
            _patterns.Apply = cmds => { _presence.Input(Now); foreach (var c in cmds) _human?.Enqueue(c); };
            _patterns.Note = why => _hud.Soft(why, Now);
            _invariants.Closed = _menu.Closed = _patterns.Closed = _observatory.Closed = _settingsSheet.Closed = Touch;
            _settingsSheet.Changed = s => { _settings = s; ApplySettings(); Save(); };
            _settingsSheet.HardReset = HardReset;
            _settingsSheet.Outgrow = () => { Save(); GameMode.Switch(classic: false); };
            _settingsSheet.LookNote = LookNote;
            _sideSheet.Closed = _atlas.Closed = _storeSheet.Closed = _creation.Closed = Touch;
            _storeSheet.Buy = Purchase;
            _storeSheet.Restore = RestorePurchases;
            _afterlight.Buy = () => Purchase(EmberProduct);
            _afterlight.Stay = StayInCosmos;
            _braid.Done = Touch;
            _sideSheet.Begin = BeginSide;
            _sideSheet.Enter = EnterSide;
            _sideSheet.OpenAtlas = () => Open(Place.Atlas);
            _sideView.Leave = LeaveSide;
            _heatDeath.LetGo = () => { Touch(); _invite.Show(); };
            _invite.Begin = BeginLettingGo;
            _invite.NotYet = () => { _invite.Hide(); DoBigBang(); };
            _words.LetGo = BeginAfterlight;
            _afterlight.BigBang = AfterlightBigBang;
            _sideView.Sky.Touched = Touch;
            _sideView.Sky.Commanded = cmd => _sideHuman?.Enqueue(cmd);
            _sideView.Sky.Inspected = tier => _sideView.Sheet.Focus(tier);
            _sideView.Sky.Declined = why => _sideView.Hud.Soft(why, Now);
            _sideView.Sheet.Buy = f => { Touch(); _sideHuman?.Enqueue(new Command.BuyForm { Form = f }); };
        }

        void Touch() => _presence.Input(Now);

        // ---- first-time moments (mockups 02-19) -----------------------------------------------------

        /// <summary>The first time something happens in the whole journey, it is shown, once.</summary>
        void First(string id)
        {
            if (_catchingUp || _firsts == null) return;      // what happened while away is told by the return
            var m = _firsts.Trigger(id);
            if (m == null) return;
            _firsts.WriteTo(_session.Settings);
            double now = Now;
            _moments.Play(m, now);
            var tone = MomentView.ToneColor(m.Tone);
            if (m.RippleCenter) _sky.Ripple(null, tone, now);
            if (m.Ripple != null) _sky.Ripple(m.Ripple, tone, now);
            if (m.Flicker) _hud.Flicker(now);
            if (m.Emerge) _hud.Emerge(now);
            if (m.ThreadsGlow) _sky.GlowThreads(now);
        }

        // ---- the Path: the first-run guide and the one goal (docs/UX_Gameplay_Improvements.md §8) ----------

        /// <summary>
        /// The Path for this session: a new game (first launch, or a hard reset) starts it from the first step; a
        /// loaded save goes on where it was, or shows everything and advises once done (also saves from before it).
        /// </summary>
        void StartGuide(bool newGame)
        {
            _path = GuidePath.From(_session.Settings, newGame);
            _pathStirred = _pathGuided = false;
            _guideStepAt = Now;
            if (newGame) GuideChanged(save: false);
        }

        /// <summary>Tests and debug tools: the Path's current step.</summary>
        public PathStep GuideStep => _path.Step;

        /// <summary>Tests and debug tools: the goal on the card now.</summary>
        public Goal CurrentGoal { get; private set; }

        void GuideChanged(bool save = true)
        {
            _path.WriteTo(_session.Settings);
            _analytics.Track("onboarding_step", new Dictionary<string, object>
            {
                ["step"] = _path.Step.ToString().ToLowerInvariant(),
                ["seconds"] = Math.Round(Now - _guideStepAt, 1),
            });
            _guideStepAt = Now;
            if (save) Save();
        }

        /// <summary>
        /// Every HUD refresh: move the Path on, show what it has revealed, and point at the goal ("show me": the buy
        /// button glows, a finger taps or weaves on the Sky, the drifting light shows its hint).
        /// </summary>
        void TickPath(UniverseSim sim, double now, bool inMenu)
        {
            bool main = sim != null && !_session.InFinale;
            if (main)
            {
                var input = GoalInput.From(sim, _pathStirred, _pathGuided);
                var entered = _path.Update(input);
                if (entered.Count > 0)
                {
                    if (!_catchingUp)
                    {
                        _goals.Flash("done · " + CurrentGoal.Text, now);
                        foreach (var step in entered)
                            foreach (var f in GuidePath.RevealedBy(step)) _goals.Flash(GuidePath.NewLine(f), now);
                        Cue("form", 0.5f);
                    }
                    GuideChanged();
                }
                CurrentGoal = _path.Current(input);
            }
            Reveal(sim);
            var g = CurrentGoal;
            bool point = main && !inMenu;
            _sheet.Highlight(point && g.Target == GoalTarget.Buy ? g.Tier : (Form?)null);
            Form[] ghost = null;
            if (point && g.Target == GoalTarget.Stir) ghost = new[] { g.Tier };
            else if (point && g.Target == GoalTarget.Weave && g.Teaching) ghost = new[] { g.Tier, g.Tier2 };
            _sky.Ghost = ghost;
        }

        /// <summary>Progressive disclosure: the parts of the screen the Path has shown so far.</summary>
        void Reveal(UniverseSim sim)
        {
            _hud.Reveal(_path.Shows(Feature.Tension), _path.Shows(Feature.Heat), _path.Shows(Feature.Meaning));
            _sheet.SetDetails(_path.Shows(Feature.CascadeDetails));
            _sky.ShowStir = _path.Shows(Feature.Stir);
        }

        // ---- the Letting Go and Afterlight ----------------------------------------------------------

        void BeginLettingGo()
        {
            _invite.Hide();
            _heatDeath.Hide();
            if (!_session.BeginLettingGo()) return;
            _sky.NewUniverse(_session.State.Universes.Count + 1);
            ResumeFinale();
            Save();
        }

        /// <summary>The final universe on the Sky: its nodes are past universes with their epitaphs.</summary>
        void ResumeFinale()
        {
            var f = _session.State.Finale;
            _lastLight = FinaleText.LastLight(_session.Observatory, _session.Clock / 86400);
            if (f.Ended) { _words.Show(WordPool(), f.Meaning); return; }
            var mem = new List<(string, bool)>();
            foreach (var n in f.Memories)
            {
                var r = _session.Observatory.Find(x => x.Number == n);
                if (r != null) mem.Add((string.IsNullOrEmpty(r.Epitaph) ? $"universe {r.Number}" : r.Epitaph, r.NewScars > 0));
            }
            _sky.SetMemories(mem);
            _lastLightSaid = 99;
        }

        /// <summary>In the Last Light the Witness speaks one clear line per Epoch, counting back (concept 5.13).</summary>
        void LastLight(UniverseSim sim)
        {
            int ep = (int)Math.Ceiling(_session.FinalEpoch);
            if (ep > GameSession.LastLightEpoch || ep >= _lastLightSaid || _lastLight == null) return;
            _lastLightSaid = ep;
            var line = FinaleText.LineFor(_lastLight, ep);
            if (line != null && _settings.Witness != WitnessSetting.Off) _hud.Say(line, true, Now);
        }

        List<string> WordPool()
        {
            var eps = new List<string>();
            foreach (var n in _session.State.Finale.Memories)
            {
                var r = _session.Observatory.Find(x => x.Number == n);
                if (r?.Epitaph != null) eps.Add(r.Epitaph);
            }
            foreach (var r in _session.Observatory) if (r.Epitaph != null) eps.Add(r.Epitaph);
            return FinaleText.WordPool(eps);
        }

        void OnFinaleEnded(FinaleState f)
        {
            _sky.SetMemories(null);
            CloseAll();
            if (_sideView.Shown) LeaveSide();
            _words.Show(WordPool(), f.Meaning);
            Save();
        }

        List<string> _law;

        /// <summary>The twelve words are chosen: Cosmos II if it is owned, otherwise its offer or staying (PROVISIONAL).</summary>
        void BeginAfterlight(List<string> words)
        {
            _words.Hide();
            _law = words;
            ShowAfterlight(words, _session.State.Finale?.Meaning ?? 0);
            Save();
        }

        /// <summary>A player who stayed in Cosmos I at rest opens Cosmos II from a later Big Bang screen.</summary>
        void AfterlightFromBigBang()
        {
            if (!_session.AfterlightReady) return;
            Touch();
            _heatDeath.Hide();
            _law = _session.State.FirstLaw;
            ShowAfterlight(_law, _session.State.FirstLawMeaning);
        }

        void ShowAfterlight(List<string> words, double score)
        {
            double carry = _session.Rules.FirstLawCarry(new JourneyState { FirstLaw = words, FirstLawMeaning = score });
            bool owned = _entitlements.Ember;
            if (owned) _session.BeginAfterlight(words);
            _afterlight.Show(words, carry, owned, OfferLabel(EmberProduct));
        }

        /// <summary>Cosmos II was bought on the Afterlight screen: it begins now.</summary>
        void EmberBought()
        {
            if (!_afterlight.Shown || !_entitlements.Ember || !_session.AfterlightReady) return;
            _session.BeginAfterlight(_law ?? _session.State.FirstLaw);
            _afterlight.Set(true, null);
        }

        /// <summary>Not (yet) Cosmos II: the first law is kept and the player goes on in Cosmos I at rest.</summary>
        void StayInCosmos()
        {
            _afterlight.Hide();
            if (_session.State.Finale != null && _session.State.Finale.Ended)
            {
                _session.RestAfterLettingGo(_law);
                _sky.NewUniverse(_session.State.Universes.Count + 1);
                _wasHaze = _wasFever = false;
                _eventsSeen = 0;
                if (_settings.Witness != WitnessSetting.Off) _hud.Say(FinaleText.Sentence(_law), false, Now);
                Save();
            }
            else DoBigBang();
        }

        void AfterlightBigBang()
        {
            _afterlight.Hide();
            BigBangCue();
            _sky.NewUniverse(_session.State.Universes.Count + 1);
            _wasHaze = _wasFever = false;
            _eventsSeen = 0;
            var words = _law ?? _session.State.FirstLaw;
            if (words != null && _settings.Witness != WitnessSetting.Off) _hud.Say(FinaleText.Sentence(words), false, Now);   // the new voice, faint
            Save();
        }

        // ---- the store (mockup 47) ------------------------------------------------------------------

        const string LongDarkProduct = "long_dark", EmberProduct = "cosmos_ember";

        string OfferLabel(string productId)
        {
            var p = _catalog.Find(productId);
            if (p == null) return productId;
            return $"{p.Name} · {StoreSheet.Price(p)}" + (_store is StubStore ? " · test purchase" : "");
        }

        void Purchase(string productId)
        {
            Touch();
            _store.Purchase(productId, ok =>
            {
                _analytics.Track(_store.IsFakeDoor ? "offer_tapped" : "iap_purchase", new Dictionary<string, object> { ["product"] = productId });
                if (!ok)
                {
                    if (_afterlight.Shown) _afterlight.Noted();
                    return;
                }
                _entitlements.Grant(productId);
                OwnedChanged();
            });
        }

        void RestorePurchases()
        {
            _store.Restore(ids =>
            {
                foreach (var id in ids) _entitlements.Grant(id);
                _analytics.Track("iap_restore");
                OwnedChanged();
            });
        }

        void OwnedChanged()
        {
            SaveOwned();
            SyncPaid();
            EmberBought();
            Save();
        }

        /// <summary>The Long Dark owned: every Invariant can be inscribed (the offer counts as made).</summary>
        void SyncPaid()
        {
            if (_session == null || !_entitlements.LongDark) return;
            _session.State.Paid = true;
            _session.State.OfferOk = true;
        }

        static List<string> LoadOwned()
        {
            var owned = new List<string>();
            foreach (var id in PlayerPrefs.GetString(OwnedKey, "").Split(','))
                if (id.Length > 0) owned.Add(id);
            return owned;
        }

        void SaveOwned()
        {
            PlayerPrefs.SetString(OwnedKey, string.Join(",", _entitlements.OwnedProducts));
            PlayerPrefs.Save();
        }

        // ---- the long reveals: the Braid, the Cosmos on the Sky (mockups 39, 40) --------------------

        double _clarity;

        /// <summary>Once a second: the Cosmos exponent on the Sky, its first Witness line, and the Braid reveal when due.</summary>
        void TickReveals(double now, bool covered)
        {
            _clarity = Clarity();
            _hud.SetCosmos(_session.InFinale ? (double?)null : _clarity);
            if (_catchingUp || _return.Shown) return;
            if (!covered && !_session.InFinale && Revelations.CosmosDue(_clarity, _session.Settings))
            {
                Revelations.MarkSeen(_session.Settings, Revelations.CosmosKey);
                var line = _witness.Reveal("cosmos_on_sky");
                if (line != null) _hud.Say(line, true, now);
                Save();
            }
            if (!_braid.Shown && !_words.Shown && !_afterlight.Shown && !_invite.Shown && Revelations.BraidDue(_session.State, _session.Settings))
            {
                Revelations.MarkSeen(_session.Settings, Revelations.BraidKey);
                _braid.Show(Revelations.FirstEpitaph(_session.Observatory), _witness.Reveal("braid"), _clarity,
                            Revelations.Strands(_session.Observatory), now);
                Save();
            }
        }

        // ---- side slot -----------------------------------------------------------------------------

        void BeginSide(string kind, string trialId)
        {
            _sideHuman = new HumanPlayer { Present = true };
            if (!_session.StartSide(kind, trialId, _sideHuman)) return;
            if (kind == "brief") Say("brief_universe", false);
            EnterSide();
        }

        void EnterSide()
        {
            if (_session.Side == null || !_session.Side.Busy) return;
            if (_sideHuman == null) _sideHuman = new HumanPlayer { Present = true };
            _session.Side.Hand(_sideHuman);
            CloseAll();
            _sideView.Show(_session.Side.Atlas.Briefs + _session.Side.Atlas.Trials + 7);
            Touch();
        }

        void LeaveSide()
        {
            _sideView.Hide();
            _session.Side?.Hand(new HumanPlayer { Present = false });    // it goes on beside the main chain, unattended
            _sideHuman = null;
            Touch();
        }

        void OnSideEnded(SideResult r)
        {
            if (_sideView.Shown) _sideView.Ended(r, _sideDefs);
            else if (!_catchingUp) _hud.Soft(r.Kind == "brief" ? "a brief universe ended" : "a trial ended", Now);
            Save();
        }

        /// <summary>
        /// Settings → Start over (confirmed): erase the save, its backup and the attended time, cancel the
        /// planned notifications, and replace this root with a fresh one, which finds no save and begins
        /// a new game exactly as a first launch does. Public for the PlayMode test.
        /// </summary>
        public void HardReset()
        {
            if (_resetting) return;
            _resetting = true;                  // from here nothing may write the old universe back
            // no analytics event: Track throws on names outside the event schema, which stopped the reset cold
            try { _scheduler.CancelAll(); }
            catch (Exception e) { Debug.LogException(e); }
            try { _saves.Delete(); }
            catch (Exception e) { Debug.LogException(e); }
            PlayerPrefs.DeleteKey(AttendedKey);
            PlayerPrefs.Save();
            var panel = _doc.panelSettings;
            Destroy(gameObject);
            if (panel != null) Destroy(panel);
            Spawn();
        }

        void ApplySettings()
        {
            UiPrefs.Notation = _settings.Notation;
            _witness.Setting = _settings.Witness;
            Application.targetFrameRate = _settings.TargetFrameRate;
            _sky.Sequential = _settings.SequentialWeave;
            // tilt starts once the game shows (LookAround below), not over the splash; switching it on asks again
            if (_settings.LookAround) { if (_tiltStarted) _tilt.Start(askAgain: !_lookWasOn); }
            else { _tilt.Stop(); _sky.Look.PauseTilt(); }
            _lookWasOn = _settings.LookAround;
            if (_audio != null) _audio.Enabled = _settings.Music;
            _settings.WriteTo(_session.Settings);
        }

        /// <summary>The install day as a local date, and today's index on the game clock (Observatory headings).</summary>
        (DateTime installDay, int today) Calendar()
        {
            double clock = _session?.Clock ?? 0;
            var installDay = DateTime.Now.AddSeconds(-clock).Date;
            return (installDay, (int)Math.Floor(clock / 86400));
        }

        // ---- places (dock and menu) ------------------------------------------------------------------

        /// <summary>Which places are open yet: dock entries appear as the journey unlocks them (implementation concept 4).</summary>
        bool Available(Place p)
        {
            var s = _session?.State;
            if (s == null) return p == Place.Menu;
            switch (p)
            {
                case Place.Menu: return true;
                case Place.Invariants: return s.Universes.Count > 0 || s.Inscribed.Count > 0;
                case Place.Patterns: return s.Universes.Count > 0 || _session.Patterns.Count > 0;    // weaving is known by universe 2
                case Place.Observatory: return _session.Observatory.Count > 0;
                case Place.Settings: return true;
                case Place.SideSlot: return SideSlot.BriefOpen(_session.Observatory.Count);
                case Place.Atlas: return _session.Side != null && _session.Side.Found.found > 0;
                case Place.Store: return true;
                default: return false;          // built in later steps
            }
        }

        bool InPlace => _menu.Shown || _invariants.Shown || _patterns.Shown || _observatory.Shown || _settingsSheet.Shown || _sideSheet.Shown || _atlas.Shown || _storeSheet.Shown || _creation.Shown;

        void CloseAll()
        {
            _menu.Hide();
            _invariants.Hide();
            _patterns.Hide();
            _observatory.Hide();
            _settingsSheet.Hide();
            _sideSheet.Hide();
            _atlas.Hide();
            _storeSheet.Hide();
            _creation.Hide();
        }

        /// <summary>Tests and debug tools: open a place even if the journey has not unlocked it yet.</summary>
        public void OpenPlace(Place p) => Open(p, force: true);
        public bool PlaceOpen => InPlace;
        public void ClosePlaces() => CloseAll();

        void Open(Place p) => Open(p, force: false);

        void Open(Place p, bool force)
        {
            _presence.Input(Now);
            if (!force && !Available(p)) return;
            CloseAll();
            switch (p)
            {
                case Place.Menu: _menu.Show(); break;
                case Place.Invariants: _invariants.Show(_session); break;
                case Place.Patterns: _patterns.Show(); break;
                case Place.Observatory: _observatory.ShowClosed(); break;
                case Place.Settings: _settingsSheet.Show(); break;
                case Place.SideSlot: _sideSheet.Show(); break;
                case Place.Atlas: _atlas.Show(); break;
                case Place.Store: _storeSheet.Show(); break;
            }
        }

        void RefreshDock()
        {
            foreach (var (place, _) in Dock.Entries) _dock.SetAvailable(place, Available(place));
            _dock.SetLit(Place.SideSlot, _session.Side != null && !_session.Side.Busy && Available(Place.SideSlot));
            _dock.SetLit(Place.Invariants, InvariantsModel.Build(_session.Rules, _session.State).Exists(e => e.Status == InvariantStatus.Affordable));
        }

        internal static void ApplySafeArea(VisualElement root)
        {
            var sa = Screen.safeArea;
            if (Screen.height <= 0 || Screen.width <= 0) return;
            float k = 932f / Screen.height;     // approximate points per pixel at the reference height
            root.style.paddingTop = (Screen.height - sa.yMax) * k;
            root.style.paddingBottom = sa.yMin * k;
            root.style.paddingLeft = sa.xMin * k;
            root.style.paddingRight = (Screen.width - sa.xMax) * k;
        }

        // ---- impact: every act answers (purchases, taps, Threads, milestones) -----------------------------

        int MainUniverses()
        {
            int n = 0;
            foreach (var r in _session.State.Universes) if (r.Kind == null) n++;
            return n;
        }

        /// <summary>A tap on a node: stir its tier (PROVISIONAL tap boost). The answer comes back through Applied.</summary>
        void Stir(SkyNode node)
        {
            Touch();
            if (_human == null || _session.Current == null || node == null) return;
            _tapped = node;
            _human.Enqueue(new Command.Stir { Tier = node.Tier });
            _human.Flush(_session.Current);
        }

        void ImpactFrame(UniverseSim sim, double now)
        {
            if (sim != _impactSim)
            {
                _impactSim = sim;
                _impact.Begin(MainUniverses() + 1, sim);
                _hud.Snap();
            }
            if (sim == null || _catchingUp) { _impact.Clear(); return; }
            _impact.Observe(sim);
            foreach (var ev in _impact.Pending)
            {
                switch (ev.Kind)
                {
                    case ImpactKind.Bought:
                        _sky.Bought(ev.Tier);
                        Haptic(HapticCues.Kind.Tap);
                        break;
                    case ImpactKind.AutoBought:
                        _sky.AutoBought(ev.Tier);
                        break;
                    case ImpactKind.Stirred:
                        _pathStirred = true;
                        _sky.Stirred(_tapped, ev.Value);
                        _hud.PopLight(now);
                        Cue("stir", 0.4f);
                        Haptic(HapticCues.Kind.Tap);
                        break;
                    case ImpactKind.Resting:
                        _sky.Resting(_tapped, ev.Value);
                        break;
                    case ImpactKind.Woven:
                        _sky.Woven(sim.Threads.Count - 1, (int)ev.Value);
                        break;
                    case ImpactKind.FormMilestone:
                        _sky.Milestone(ev.Tier, ((int)ev.Value).ToString(System.Globalization.CultureInfo.InvariantCulture) + " " + Eras.TierName(ev.Tier), Palette.Tier(ev.Tier));
                        Cue("milestone", 0.5f);
                        Haptic(HapticCues.Kind.Milestone);
                        break;
                    case ImpactKind.MeaningMilestone:
                        _sky.Milestone(null, "Meaning " + (ev.Value * 100).ToString("0", System.Globalization.CultureInfo.InvariantCulture) + " %", Palette.Life);
                        _hud.PopMeaning(now);
                        Cue("milestone", 0.5f);
                        Haptic(HapticCues.Kind.Milestone);
                        break;
                }
            }
            _impact.Clear();
        }

        // ---- frame loop ------------------------------------------------------------------------------

        VisualElement _column;
        int _fitW = -1, _fitH = -1;

        /// <summary>
        /// Fits the 430 x 932 layout to the window. Portrait (a phone, also Safari with its bars, about 393 x 700): the
        /// old fit, half width and half height (MatchWidthOrHeight 0.5), and the column fills the whole width. Wider
        /// than 3:4 (a desktop browser, a tablet across): Expand, so the full 932-point height fits, and the game is a
        /// 430-point column in the middle. (PR 35/36 used Expand everywhere, which left bands beside the game on the
        /// iPhone; Shrink cut a landscape window to 430 x 240 points.)
        /// </summary>
        void FitPanel()
        {
            int w = Screen.width, h = Screen.height;
            if (w == _fitW && h == _fitH || w <= 0 || h <= 0 || _doc == null || _doc.panelSettings == null) return;
            _fitW = w; _fitH = h;
            bool wide = w > h * 0.75f;
            var panel = _doc.panelSettings;
            panel.screenMatchMode = wide ? PanelScreenMatchMode.Expand : PanelScreenMatchMode.MatchWidthOrHeight;
            panel.match = 0.5f;
            _column?.EnableInClassList("column--wide", wide);
            if (_doc.rootVisualElement != null) ApplySafeArea(_doc.rootVisualElement);
        }

        void Update()
        {
            if (_resetting) return;
            FitPanel();
            double now = Now;
            double raw = Time.unscaledDeltaTime;
            if (_returnedThisFrame) raw = 0;     // Return already caught up this gap (OnApplicationPause or Start)
            _returnedThisFrame = false;
            if (raw > FrameGapSeconds)
            {
                // WebGL gets no OnApplicationPause: a hidden tab or locked phone just stops the frames,
                // and the whole gap arrives as one delta. Book it as an absence (away decay, return
                // screen) instead of letting the Order fall through it in a single frame.
                _presence.Foreground(true, now);
                Return(raw);
                _returnedThisFrame = false;
                raw = 0;
            }
            double dt = raw * timeScale;
            _presence.Evaluate(now);
            bool here = _presence.State == PresenceState.Present;
            if (_human != null) _human.Present = here && !_sideView.Shown;      // time in the side slot is instead of the main chain
            if (_sideHuman != null) _sideHuman.Present = here && _sideView.Shown;
            bool inMenu = _heatDeath.Shown || _return.Shown || InPlace || _invite.Shown || _words.Shown || _afterlight.Shown || _braid.Shown;
            if (_presence.State == PresenceState.Present && !inMenu)
            {
                _attendedSeconds += dt;
                _witness.ActiveTime(dt);
            }

            if (!_heatDeath.Shown && !_words.Shown && !_afterlight.Shown && !_invite.Shown && !_braid.Shown) _session.Play(dt);
            var sim = _session.Current;
            if (_session.InFinale && sim != null) LastLight(sim);
            if (sim != null) ReadEvents(sim, inMenu);

            LookAround(raw);
            _sky.Tick(sim, dt, now);
            _drift.ShowHint = _driftGuided < 3 || CurrentGoal.Target == GoalTarget.Drift;
            _drift.Tick(sim, now, !inMenu && here && !_sideView.Shown && _path.Shows(Feature.Drift));
            if (!_resetting) ImpactFrame(sim, now);
            _audio.Tick(_sideView.Shown ? _session.Side?.Current : sim, raw, now, inMenu);
            if (sim != null && !inMenu && here) SkyPulses(sim);
            if (_sideView.Shown) _sideView.Tick(_session.Side?.Current, sim, dt, now);
            if (now - _hudAt > 0.1)
            {
                _hudAt = now;
                _hud.Refresh(sim, now);
                TickGoals(sim, now, inMenu);
                _cross.Refresh(sim, !inMenu && here && !_sideView.Shown && !_session.InFinale && _path.Shows(Feature.Crossroads));
                _sheet.Refresh(sim, _income, _session.ConstantsMult);
            }
            _hud.Animate(now);
            _moments.Tick(now);
            _braid.Tick(now);
            if (now - _dockAt > 1.0) { _dockAt = now; RefreshDock(); TickReveals(now, inMenu); if (_creation.Shown) _creation.Refresh(); }
            if (now - _lastSave > AutosaveSeconds) Save();
        }

        // ---- goal strip and aims (docs/UX_Gameplay_Improvements.md, step 1) -------------------------------

        /// <summary>Best Meaning of the universes before this one (main chain), NaN if there is none.</summary>
        double BestMeaning(UniverseRecord except = null)
        {
            double best = double.NaN;
            foreach (var u in _session.State.Universes)
                if (u.Kind == null && !ReferenceEquals(u, except) && (double.IsNaN(best) || u.Meaning > best)) best = u.Meaning;
            return best;
        }

        /// <summary>Every HUD refresh: the Light income, the next beat, the aims of this universe.</summary>
        void TickGoals(UniverseSim sim, double now, bool inMenu)
        {
            if (sim == null || _session.InFinale) { _goals.Hide(); _goalsSim = null; TickPath(null, now, inMenu); return; }
            if (!ReferenceEquals(sim, _goalsSim))
            {
                _goalsSim = sim;
                _income.Reset();
                _incomeAt = double.NaN;
                _aimThreads = sim.Threads.Count;
                _aimKnots = sim.KnotCount;
                var tiers = new HashSet<Form>(sim.Tiers);
                _aims.Begin(_session.State.Universes.Count + 1, tiers.Contains(Form.M), sim.HasKnots, BestMeaning());
            }
            if (!double.IsNaN(_incomeAt)) _income.Sample(sim.Light, now - _incomeAt);
            else _income.Sample(sim.Light, 0);
            _incomeAt = now;

            bool here = _presence.State == PresenceState.Present && !inMenu;
            bool wovenInFlare = here && sim.Threads.Count > _aimThreads && sim.FlareOpen;
            bool knotCool = here && sim.KnotCount > _aimKnots && sim.Heat < sim.HazeLine;
            _aimThreads = sim.Threads.Count;
            _aimKnots = sim.KnotCount;
            bool aims = _path.Shows(Feature.Aims);
            foreach (var id in _aims.Update(Aims.View(sim, wovenInFlare, knotCool)))
                if (!_catchingUp && aims) { _goals.AimMet(id, now); Cue("form", 0.5f); }
            TickPath(sim, now, inMenu);
            _goals.Refresh(CurrentGoal, aims ? _aims : null, now);
            _goals.SetLaws(Laws(sim));
        }

        /// <summary>The laws chosen at this universe's crossroads, by name ("blaze · the weave").</summary>
        static string Laws(UniverseSim sim)
        {
            var names = new List<string>();
            for (int i = 0; i < sim.Params.Crossroads.Count; i++)
            {
                int o = sim.ChosenAt(i);
                if (o >= 0) names.Add(sim.Params.Crossroads[i].Options[o].Name);
            }
            return string.Join(" · ", names);
        }

        /// <summary>PROVISIONAL era crossroads: the player took a side; the Sky answers.</summary>
        void ChooseLaw(int crossroads, int option)
        {
            Touch();
            var sim = _session.Current;
            if (sim == null || _human == null) return;
            _human.Enqueue(new Command.ChooseLaw { Crossroads = crossroads, Option = option });
            _human.Flush(sim);
            if (sim.ChosenAt(crossroads) != option) return;
            var law = sim.Params.Crossroads[crossroads].Options[option];
            _goals.Flash("a new law · " + law.Name, Now);
            _sky.Ripple(null, Palette.Gold, Now);
            Cue("flare", 0.6f);
            Haptic(HapticCues.Kind.Flare);
        }

        /// <summary>PROVISIONAL drifting light: dragged into a node, its tier glows (core rule: UniverseSim.Guide).</summary>
        /// <summary>Per frame, in real seconds: the phone's turn moves the look into the endless Sky (not presence: a phone in a pocket moves too).</summary>
        void LookAround(double raw)
        {
            if (!_tiltStarted && UnityEngine.Rendering.SplashScreen.isFinished)
            {
                _tiltStarted = true;
                if (_settings.LookAround) _tilt.Start();
            }
            if (_settings.LookAround && _tilt.Read(out var x, out var y)) _sky.Look.Tilt(x, y);
            else _sky.Look.PauseTilt();
            _sky.Look.Step(raw);
            var state = _tilt.State;
            if (state != _tiltShown)
            {
                _tiltShown = state;
                if (_settingsSheet.Shown) _settingsSheet.Refresh();     // the note under "Look around" follows
            }
        }

        string LookNote()
        {
            if (!_settings.LookAround) return "drag empty sky to look around";
            switch (_tilt.State)
            {
                case TiltState.Live: return "turn your phone to look around · or drag empty sky";
                case TiltState.NeedsTap: return "tap the gold \"allow motion\" pill at the top · switch off and on to see it again";
                case TiltState.Denied: return "motion access was declined · drag empty sky instead";
                case TiltState.Waiting: return "waiting for the phone's motion · drag empty sky meanwhile";
                default: return "no motion sensor here · drag empty sky to look around";
            }
        }

        void GuideDrift(Form tier, Vector2 at)
        {
            Touch();
            var sim = _session.Current;
            if (sim == null || _human == null) return;
            _human.Enqueue(new Command.GuideDrift { Tier = tier });
            _human.Flush(sim);
            if (sim.GlowLeft(tier) <= 0) return;
            _driftGuided++;
            _pathGuided = true;
            _session.Settings[DriftKey] = (double)_driftGuided;
            var p = sim.Params;
            _drift.Took(at, $"{Eras.TierName(tier).ToLowerInvariant()} glow · +{p.DriftBonus * 100:0} % · {p.DriftHold:0} s");
            Cue("flare", 0.5f);
            Haptic(HapticCues.Kind.Flare);
        }

        /// <summary>Heat Death: the end-only aims (a cool dusk), and the records line for the Heat Death screen.</summary>
        string Records(UniverseRecord rec, out string aims)
        {
            aims = "";
            var sim = _session.Current;
            if (sim != null && ReferenceEquals(sim, _goalsSim)) { _aims.Update(Aims.View(sim, false, false)); aims = _aims.Summary(); }
            // rec is already in the list when the screen is shown after a brief absence: compare with the ones before it
            UniverseRecord last = null;
            for (int i = _session.State.Universes.Count - 1; i >= 0 && last == null; i--)
                if (_session.State.Universes[i].Kind == null && !ReferenceEquals(_session.State.Universes[i], rec)) last = _session.State.Universes[i];
            if (last == null) return "the first universe";
            double best = BestMeaning(rec);
            if (rec.Meaning > best) return "a new best · " + NumberFormatter.Percent(best) + " before";
            double d = (rec.Meaning - last.Meaning) * 100;
            string pts = (d >= 0 ? "+" : "−") + System.Math.Abs(System.Math.Round(d)).ToString("0") + " pts";
            return pts + " against the last universe · best " + NumberFormatter.Percent(best);
        }

        /// <summary>Haptics and cues of the running universe: a soft pulse per Epoch, the Flare opening.</summary>
        void SkyPulses(UniverseSim sim)
        {
            int ep = (int)System.Math.Ceiling(sim.Epoch);
            if (_lastEpoch >= 0 && ep != _lastEpoch) Haptic(HapticCues.Kind.Epoch);
            _lastEpoch = ep;
            if (sim.FlareOpen && !_wasFlare) { Cue("flare", 0.45f); Haptic(HapticCues.Kind.Flare); }
            _wasFlare = sim.FlareOpen;
        }

        void Cue(string name, float volume = 0.6f) { if (!_catchingUp) _audio?.Cue(name, volume); }

        void Haptic(HapticCues.Kind kind)
        {
            if (_catchingUp || !_settings.Haptics || _haptics == null) return;
            _haptics.Play(HapticCues.Pattern(kind), kind == HapticCues.Kind.HeatDeath || kind == HapticCues.Kind.Extinction);
        }

        void ReadEvents(UniverseSim sim, bool inMenu)
        {
            for (; _eventsSeen < sim.Events.Count; _eventsSeen++)
            {
                var ev = sim.Events[_eventsSeen];
                if (ev.Kind != "heat_death") { Say(ev.Kind, inMenu); First(ev.Kind); }
                if (ev.Kind == "extinction") { Cue("extinction"); Haptic(HapticCues.Kind.Extinction); }
            }
            if (sim.FlareOpen && sim.Threads.Count > 0 && !inMenu) First("flare");
            bool haze = sim.Heat >= sim.HazeLine, fever = sim.Heat >= sim.FeverLine;
            if (haze && !_wasHaze) { Say("haze", inMenu); First("haze"); }
            if (fever && !_wasFever) Say("fever_enter", inMenu);
            _wasHaze = haze;
            _wasFever = fever;
        }

        void Say(string trigger, bool inMenu = false)
        {
            if (_witness == null || _hud == null) return;
            double clarity = Clarity();
            var line = _witness.Trigger(trigger, inMenu, clarity, 0, _session?.State.Universes.Count ?? 0);
            if (line != null) _hud.Say(line, _witness.Setting == WitnessSetting.Clear, Now);
        }

        double Clarity()
        {
            if (_session == null || _session.State.Universes.Count == 0) return 0;
            var cfg = _session.Rules.Config;
            var curve = JourneyRules.ClarityCurve(_session.State.Universes, _session.State.Cosmos == 1 ? cfg.CosmosC : cfg.CosmosC2);
            return curve.Count == 0 ? 0 : curve[curve.Count - 1].clarity / 100.0;
        }

        // ---- Heat Death and Big Bang -------------------------------------------------------------

        void OnHeatDeath(UniverseRecord rec, UniverseSetup setup)
        {
            var sim = _session.Current;
            _analytics.UniverseEnd(_session.State.Universes.Count, rec, sim?.Attunement ?? 0,
                                   sim != null ? sim.T / 60 : 0, rec.Present ? 1 : 0, false);
            // every universe gets its epitaph for the Observatory, watched or not
            string epitaph = rec.Epitaph = _epitaphs.Write(new EpitaphInput
            {
                Alpha = setup.Alpha, Grav = setup.Grav, Meaning = rec.Meaning, ScarsCarried = setup.Scars,
                Extinctions = rec.Extinctions, Witnessed = rec.Present, Seed = _session.State.Universes.Count,
            });
            if (_catchingUp) return;           // away Heat Deaths are told by the return screen (or ShowHeatDeath after a brief one)
            ShowHeatDeath(rec, epitaph);
        }

        /// <summary>The Heat Death screen: epitaph, records, the Invariants, the Big Bang.</summary>
        void ShowHeatDeath(UniverseRecord rec, string epitaph)
        {
            bool lettingGo = _session.LettingGoOffered(Clarity());
            bool offer = OfferRule.ShouldShow(OfferRule.Screen.BigBang, _session.State.Paid, DirectedAffordable(),
                                              _attendedSeconds / 60, rec.Present, _session.Rules.Config.OfferMinAttended);
            if (offer)
            {
                _session.State.OfferOk = true;
                _analytics.OfferShown(_attendedSeconds / 60, _session.Clock / 86400, 0);
            }
            if (_path.Teaching) { _path.Finish(); GuideChanged(save: false); }     // universe 2 shows everything
            Say("heat_death");
            First("heat_death");
            Cue("heat_death", 0.7f);
            Haptic(HapticCues.Kind.HeatDeath);
            CloseAll();
            if (_sideView.Shown) LeaveSide();
            _heatDeath.Show(_session, rec, epitaph, offer, lettingGo, afterlight: _session.State.AtRest);
            string recordLine = Records(rec, out string aimsLine);
            _heatDeath.ShowRecords(recordLine, aimsLine, recordLine.StartsWith("a new best"));
            Save();
        }

        /// <summary>The player could afford an Invariant beyond the free ones: the moment the offer means something.</summary>
        bool DirectedAffordable()
        {
            var s = _session.State;
            if (s.Inscribed.Count < _session.Rules.Config.FreeInvariants) return false;
            foreach (var inv in _session.Rules.Config.Invariants)
                if (!s.Inscribed.Contains(inv.Name) && inv.Cost <= s.Budget) return true;
            return false;
        }

        void BigBangCue() { _lastEpoch = -1; _wasFlare = false; Cue("big_bang", 0.55f); Haptic(HapticCues.Kind.BigBang); }

        void DoBigBang()
        {
            _heatDeath.Hide();
            if (_session.WaitingForBigBang) _session.BigBang(present: true);
            _sky.NewUniverse(_session.State.Universes.Count + 1);
            _wasHaze = _wasFever = false;
            if (_session.Current.Setup.Scars > 0) Say("scar_carried");
            BigBangCue();
            First("second_big_bang");
            _analytics.Track("big_bang");
            Save();
        }

        // ---- lifecycle -----------------------------------------------------------------------------

        void OnApplicationPause(bool paused)
        {
            if (_session == null || _resetting) return;
            if (paused)
            {
                _pausedAtUnix = SaveService.NowUnix;
                _presence.Foreground(false, Now);
                Save();
                ScheduleNotifications();
            }
            else if (!double.IsNaN(_pausedAtUnix))
            {
                _presence.Foreground(true, Now);
                Return(SaveService.NowUnix - _pausedAtUnix);
            }
        }

        void OnApplicationFocus(bool focused)
        {
            // WebGL: the closest thing to a pause. Save, so a browser that drops the tab keeps the universe.
            if (!focused && _session != null && !_resetting && Application.platform == RuntimePlatform.WebGLPlayer) Save();
        }

        void OnApplicationQuit()
        {
            if (_session == null || _resetting) return;
            Save();
            ScheduleNotifications();
        }

        /// <summary>Back after an absence: away time accelerated the decay; chain the universes, then tell it.</summary>
        void Return(double awaySeconds)
        {
            _pausedAtUnix = double.NaN;
            _returnedThisFrame = true;
            _scheduler.CancelAll();
            // a brief absence (a reload, another tab for a moment) is not an away: a universe that ends in it waits
            // at its Heat Death for the player, instead of an Auto Big Bang nobody sees
            bool brief = awaySeconds < _presence.ReturnScreenAfterSeconds;
            if (awaySeconds <= 0)
            {
                _session.Resume();
                if (_session.WaitingForBigBang && !_session.InFinale) ShowHeldHeatDeath();
                return;
            }
            var t0 = Now;
            _catchingUp = true;
            ReturnSummary sum;
            try { sum = _session.CatchUp(awaySeconds, holdAtHeatDeath: brief); }
            finally { _catchingUp = false; }
            double ms = (Now - t0) * 1000;
            if (ms > 500) Debug.LogWarning($"Entropile: catch-up of {awaySeconds / 3600:0.0} h took {ms:0} ms");
            if (_session.InFinale)
            {
                if (_session.State.Finale.Ended) { if (!_words.Shown) _words.Show(WordPool(), _session.State.Finale.Meaning); }
                else _session.Resume();
            }
            else if (_session.WaitingForBigBang && !brief) _session.BigBang(present: true);
            else _session.Resume();
            _eventsSeen = _session.Current?.Events.Count ?? 0;
            _impactSim = _session.Current;
            _impact.Begin(MainUniverses() + 1, _impactSim);
            _impact.Quiet(_impactSim);          // the return tells the absence; no burst of blooms for it
            _hud.Snap();
            if (_sideView.Shown)
            {
                if (_session.Side != null && _session.Side.Busy) _session.Side.Hand(_sideHuman ??= new HumanPlayer());
                else _sideView.Hide();
            }
            _sky.NewUniverse(_session.State.Universes.Count + 1);
            if (_session.WaitingForBigBang && !_session.InFinale) ShowHeldHeatDeath();
            else if (!brief)
            {
                CloseAll();
                _return.Show(sum);
                _analytics.ReturnScreen(sum);
                if (awaySeconds > 6 * 3600) Say("return_long", true);
            }
            Save();
        }

        /// <summary>After a brief absence the universe waits at its Heat Death: show the screen for it (once).</summary>
        void ShowHeldHeatDeath()
        {
            if (_heatDeath.Shown) return;
            UniverseRecord rec = _session.LastEnded;
            for (int i = _session.State.Universes.Count - 1; i >= 0 && rec == null; i--)
                if (_session.State.Universes[i].Kind == null) rec = _session.State.Universes[i];
            if (rec == null) { _session.BigBang(present: true); return; }      // nothing to tell: begin again
            ShowHeatDeath(rec, rec.Epitaph ?? "");
        }

        /// <summary>An Invariant inscribed or queued is permanent: save at once, not at the next autosave.</summary>
        bool SavedIf(bool changed)
        {
            if (changed) Save();
            return changed;
        }

        /// <summary>Called by the web page (EntropilePage.jslib) when the tab is hidden or closed.</summary>
        public void SaveFromPage()
        {
            if (_session == null || _resetting) return;
            Save();
        }

        void Save()
        {
            if (_resetting) return;
            _impact.Log.WriteTo(_session.Settings);
            _lastSave = Now;
            PlayerPrefs.SetFloat(AttendedKey, (float)_attendedSeconds);
            _aims?.WriteTo(_session.Settings);
            try { _saves.Save(_session.ToSave(SaveService.NowUnix)); }
            catch (Exception e) { Debug.LogException(e); }
        }

        void ScheduleNotifications()
        {
            if (!_scheduler.Permitted) return;
            _scheduler.CancelAll();
            double offset = TimeZoneInfo.Local.GetUtcOffset(DateTime.UtcNow).TotalSeconds;
            List<PlannedNotification> plan;
            try { plan = _planner.Plan(_session, NotifyHorizonSeconds, offset); }
            catch (Exception e) { Debug.LogException(e); return; }
            foreach (var n in plan)
                if (_settings.Allows(n.Kind) && _witness.Notifications.TryGetValue(n.TextKey, out var text))
                    _scheduler.Schedule(n.Kind, "", text, n.At - _session.Clock);
        }
    }
}
