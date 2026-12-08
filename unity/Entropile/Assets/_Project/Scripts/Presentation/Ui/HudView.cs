using Entropile.Core.Universe;
using Entropile.PresentationLogic;
using Entropile.Services.Format;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>The top of the Sky (mockup 06): Order exponent, era, Light / Meaning, Tension, the heat line.</summary>
    public sealed class HudView
    {
        public readonly VisualElement Root = new VisualElement();
        readonly Label _exp = new Label(), _era = new Label(), _light = new Label(), _meaning = new Label();
        readonly VisualElement _tension = new VisualElement(), _heatFill = new VisualElement();
        readonly Label _witness = new Label(), _soft = new Label();
        readonly VisualElement _cosmosRow = new VisualElement();
        /// <summary>A soft light behind the Order, tinted by the era and slowly breathing (EntropileLook.uss).</summary>
        readonly VisualElement _halo = new VisualElement();
        int _eraClass = -1;
        readonly Label _cosmos = new Label(), _clarity = new Label();
        double _witnessUntil, _softUntil, _flickerAt = double.NaN, _emergeAt = double.NaN;
        readonly Label _lightLabel = new Label("light");
        /// <summary>The ridiculous number (step 3): lives lived in this universe, 10^(Meaning × universe size), rising as Order falls.</summary>
        readonly Label _lives = new Label(), _livesLabel = new Label("LIVES LIVED");
        int _livesGroup = -1;
        double _livesPopUntil;
        VisualElement _meaningStat;
        readonly VisualElement _livesRow = new VisualElement(), _heatBar = new VisualElement();
        bool _showTension = true, _showHeat = true, _showMeaning = true, _showLives = true;
        double _lightTarget, _lightShown, _meaningTarget, _meaningShown, _lastAnimate, _lightPopUntil, _meaningPopUntil;
        bool _rolled;

        /// <summary>A tap on the Meaning number: the root opens "Your universe".</summary>
        public System.Action Admire;

        public HudView()
        {
            Root.AddToClassList("hud");
            Root.pickingMode = PickingMode.Ignore;
            _halo.AddToClassList("hud-halo");
            _halo.pickingMode = PickingMode.Ignore;
            Root.Add(_halo);
            _cosmosRow.AddToClassList("hud-cosmos");
            _cosmos.AddToClassList("hud-cosmos-exp");
            _clarity.AddToClassList("hud-cosmos-clarity");
            _cosmosRow.Add(_cosmos);
            _cosmosRow.Add(_clarity);
            _cosmosRow.pickingMode = PickingMode.Ignore;
            _cosmosRow.style.display = DisplayStyle.None;
            Root.Add(_cosmosRow);
            _exp.AddToClassList("exp");
            _era.AddToClassList("era");
            Root.Add(_exp);
            Root.Add(_era);
            var lives = _livesRow;
            lives.AddToClassList("lives");
            lives.pickingMode = PickingMode.Ignore;
            _lives.AddToClassList("lives-value");
            _livesLabel.AddToClassList("lives-label");
            _lives.pickingMode = _livesLabel.pickingMode = PickingMode.Ignore;
            lives.Add(_lives);
            lives.Add(_livesLabel);
            Root.Add(lives);
            var stats = new VisualElement();
            stats.AddToClassList("stats");
            stats.Add(Stat(_light, _lightLabel));
            _meaningStat = Stat(_meaning, new Label("meaning  ›"));
            _meaningStat.AddToClassList("stat--tappable");
            _meaningStat.RegisterCallback<PointerUpEvent>(_ => Admire?.Invoke());
            stats.Add(_meaningStat);
            Root.Add(stats);
            _tension.AddToClassList("tension");
            Root.Add(_tension);
            var bar = _heatBar;
            bar.AddToClassList("heat-bar");
            _heatFill.AddToClassList("heat-fill");
            bar.Add(_heatFill);
            Root.Add(bar);
            _witness.AddToClassList("witness");
            _soft.AddToClassList("soft");
            // the HUD floats over the Sky: only the Meaning number takes a touch, so a light under the numbers, the
            // Tension dots or the heat bar can still be pressed and woven (web build check, Dec 2026)
            IgnoreTouches(Root);
            _witness.pickingMode = _soft.pickingMode = PickingMode.Ignore;     // these two sit on another layer
            _meaningStat.pickingMode = PickingMode.Position;
        }

        /// <summary>
        /// Progressive disclosure (the Path): a newcomer sees the falling number, the era and Light; Tension, the heat
        /// line and Meaning with the lives counter appear when the Path introduces them. A part that appears pops in.
        /// </summary>
        public void Reveal(bool tension, bool heat, bool meaning)
        {
            Show(_tension, tension, ref _showTension);
            Show(_heatBar, heat, ref _showHeat);
            Show(_meaningStat, meaning, ref _showMeaning);
            Show(_livesRow, meaning, ref _showLives);
        }

        static void Show(VisualElement e, bool on, ref bool shown)
        {
            if (on == shown) return;
            shown = on;
            e.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
        }

        static void IgnoreTouches(VisualElement e)
        {
            e.pickingMode = PickingMode.Ignore;
            for (int i = 0; i < e.childCount; i++) IgnoreTouches(e[i]);
        }

        /// <summary>
        /// Lives lived so far as a log10: Meaning so far times the universe's size in Epochs (Order0). Universe 1 ends near
        /// 10^93; larger universes (Invariants) go far past the centillion. The same share the Meaning % shows, as a count.
        /// </summary>
        public static double LivesLog10(UniverseSim sim) => System.Math.Max(0, sim.MeaningSoFar) * sim.Setup.Order0;

        /// <summary>The Witness line and the soft notes live on the Sky layer, not in the HUD column.</summary>
        public void AttachOverlays(VisualElement layer)
        {
            layer.Add(_witness);
            layer.Add(_soft);
        }

        static VisualElement Stat(Label value, Label l)
        {
            var s = new VisualElement();
            s.AddToClassList("stat");
            s.pickingMode = PickingMode.Ignore;
            value.AddToClassList("stat-value");
            l.pickingMode = PickingMode.Ignore;
            l.AddToClassList("stat-label");
            s.Add(value);
            s.Add(l);
            return s;
        }

        public void Refresh(UniverseSim sim, double now)
        {
            if (sim == null) return;
            _exp.text = Sup(NumberFormatter.Order(sim.LogOrder, UiPrefs.Notation));
            int era = (int)System.Math.Round(Eras.PaletteT(sim.Epoch) * 4);   // blue, gold, amber, red, dark (Palette.EraTint)
            if (era != _eraClass)
            {
                if (_eraClass >= 0) Root.RemoveFromClassList("hud--era-" + _eraClass);
                Root.AddToClassList("hud--era-" + era);
                _eraClass = era;
            }
            Root.EnableInClassList("hud--breathe", ((long)(now / 3.2)) % 2 == 0);
            _era.text = Eras.Name(sim.Epoch, sim.FormsOf(Form.M) > 0, sim.FormsOf(Form.A) > 0).ToUpperInvariant();
            _lightTarget = sim.Light;
            _meaningTarget = sim.MeaningSoFar;
            if (!_rolled) { _rolled = true; _lightShown = _lightTarget; _meaningShown = _meaningTarget; }
            _lightLabel.text = "light  +" + NumberFormatter.Fine(sim.LightRate) + "/s";
            double livesLog = LivesLog10(sim);
            _lives.text = NumberFormatter.Huge(livesLog);
            int group = (int)System.Math.Floor(livesLog / 3);
            if (_livesGroup >= 0 && group > _livesGroup) _livesPopUntil = now + 0.5;     // a new word: it pops
            _livesGroup = group;
            _lives.EnableInClassList("lives-value--pop", now < _livesPopUntil);

            int cap = sim.TensionCap;
            while (_tension.childCount < cap) { var p = new VisualElement { pickingMode = PickingMode.Ignore }; p.AddToClassList("pip"); _tension.Add(p); }
            while (_tension.childCount > cap) _tension.RemoveAt(_tension.childCount - 1);
            for (int i = 0; i < cap; i++) _tension[i].EnableInClassList("pip--full", i < (int)sim.Tension);

            double share = sim.ScorchLine > 0 ? System.Math.Min(1, sim.Heat / sim.ScorchLine) : 0;
            _heatFill.style.width = Length.Percent((float)(share * 100));
            _heatFill.EnableInClassList("heat-fill--fever", sim.Heat >= sim.FeverLine);

            _witness.style.opacity = now < _witnessUntil ? 1 : 0;
            _soft.style.opacity = now < _softUntil ? 1 : 0;
        }

        /// <summary>
        /// The Cosmos on the Sky (mockup 40): from 40 % Clarity a second, slow exponent above the universe's own,
        /// the multiverse's Order (120 → 0 as Clarity rises). Null hides it.
        /// </summary>
        public void SetCosmos(double? clarity01)
        {
            bool on = clarity01.HasValue && Revelations.CosmosOnSky(clarity01.Value);
            _cosmosRow.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
            if (!on) return;
            _cosmos.text = "Cosmos " + Sup(NumberFormatter.Order(Revelations.CosmosLog10(clarity01.Value), UiPrefs.Notation));
            _clarity.text = "CLARITY " + NumberFormatter.Percent(clarity01.Value);
        }

        /// <summary>"10^87" as a real power: 10 with a raised exponent (rich text), as in the mockups. Other notations stay.</summary>
        public static string Sup(string order) =>
            order.StartsWith("10^", System.StringComparison.Ordinal) ? "10<sup>" + order.Substring(3) + "</sup>" : order;

        /// <summary>A first-time moment: the Order exponent flickers (mockup 03: paying shows in the number).</summary>
        public void Flicker(double now) => _flickerAt = now;

        /// <summary>A first-time moment: the exponent fades in out of the Big Bang's light.</summary>
        public void Emerge(double now) => _emergeAt = now;

        /// <summary>The Light number jumps (a stir, a purchase): it pops, gold for a gain.</summary>
        public void PopLight(double now) => _lightPopUntil = now + 0.14;

        /// <summary>The Meaning number passed a milestone.</summary>
        public void PopMeaning(double now) => _meaningPopUntil = now + 0.2;

        /// <summary>Where the Light and Meaning numbers are on screen (motes fly to them).</summary>
        public UnityEngine.Rect LightBounds => _light.worldBound;
        public UnityEngine.Rect MeaningBounds => _meaning.worldBound;

        /// <summary>A new universe or a loaded game: the numbers start where they are, without rolling.</summary>
        public void Snap() => _rolled = false;

        /// <summary>Per frame: the counters roll towards their values (the Light quickly, the Meaning steadily).</summary>
        void Roll(double now)
        {
            double dt = System.Math.Min(0.25, System.Math.Max(0, now - _lastAnimate));
            _lastAnimate = now;
            double k = 1 - System.Math.Exp(-dt * (_lightTarget < _lightShown ? 14 : 7));
            _lightShown += (_lightTarget - _lightShown) * k;
            if (System.Math.Abs(_lightTarget - _lightShown) < 0.05) _lightShown = _lightTarget;
            _meaningShown += (_meaningTarget - _meaningShown) * (1 - System.Math.Exp(-dt * 5));
            _light.text = NumberFormatter.ShortNumber(_lightShown);
            _meaning.text = (_meaningShown * 100).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " %";
            _light.EnableInClassList("stat-value--pop", now < _lightPopUntil);
            _meaning.EnableInClassList("stat-value--pop", now < _meaningPopUntil);
        }

        /// <summary>Per frame: the exponent's own animations.</summary>
        public void Animate(double now)
        {
            Roll(now);
            float a = 1;
            if (!double.IsNaN(_emergeAt))
            {
                double u = (now - _emergeAt) / 2.8;
                if (u >= 1) _emergeAt = double.NaN;
                else a *= (float)System.Math.Max(0, (u - 0.2) / 0.8);
            }
            if (!double.IsNaN(_flickerAt))
            {
                double t = now - _flickerAt;
                if (t >= 1.2) _flickerAt = double.NaN;
                else a *= 0.45f + 0.55f * (float)System.Math.Abs(System.Math.Cos(t * 17 + System.Math.Sin(t * 41)));
            }
            _exp.style.opacity = a;
        }

        /// <summary>The Witness speaks (already faded by the director). Never an instruction.</summary>
        public void Say(string line, bool clear, double now)
        {
            _witness.text = line;
            _witness.EnableInClassList("witness--clear", clear);
            _witnessUntil = now + 8;
        }

        /// <summary>Why a gesture did nothing, shown softly (never as an error).</summary>
        public void Soft(string note, double now)
        {
            _soft.text = note;
            _softUntil = now + 2.5;
        }
    }
}
