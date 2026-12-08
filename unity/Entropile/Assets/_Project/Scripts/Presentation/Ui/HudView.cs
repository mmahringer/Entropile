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
        readonly Label _cosmos = new Label(), _clarity = new Label();
        double _witnessUntil, _softUntil, _flickerAt = double.NaN, _emergeAt = double.NaN;

        public HudView()
        {
            Root.AddToClassList("hud");
            Root.pickingMode = PickingMode.Ignore;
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
            var stats = new VisualElement();
            stats.AddToClassList("stats");
            stats.Add(Stat(_light, "light"));
            stats.Add(Stat(_meaning, "meaning"));
            Root.Add(stats);
            _tension.AddToClassList("tension");
            Root.Add(_tension);
            var bar = new VisualElement();
            bar.AddToClassList("heat-bar");
            _heatFill.AddToClassList("heat-fill");
            bar.Add(_heatFill);
            Root.Add(bar);
            _witness.AddToClassList("witness");
            _soft.AddToClassList("soft");
            foreach (var e in new VisualElement[] { _cosmos, _clarity, _exp, _era, _light, _meaning, _witness, _soft }) e.pickingMode = PickingMode.Ignore;
        }

        /// <summary>The Witness line and the soft notes live on the Sky layer, not in the HUD column.</summary>
        public void AttachOverlays(VisualElement layer)
        {
            layer.Add(_witness);
            layer.Add(_soft);
        }

        static VisualElement Stat(Label value, string label)
        {
            var s = new VisualElement();
            s.AddToClassList("stat");
            value.AddToClassList("stat-value");
            var l = new Label(label);
            l.AddToClassList("stat-label");
            s.Add(value);
            s.Add(l);
            return s;
        }

        public void Refresh(UniverseSim sim, double now)
        {
            if (sim == null) return;
            _exp.text = NumberFormatter.Order(sim.LogOrder, UiPrefs.Notation);
            _era.text = Eras.Name(sim.Epoch, sim.FormsOf(Form.M) > 0, sim.FormsOf(Form.A) > 0).ToUpperInvariant();
            _light.text = NumberFormatter.ShortNumber(sim.Light);
            _meaning.text = NumberFormatter.Percent(sim.MeaningSoFar);

            int cap = sim.TensionCap;
            while (_tension.childCount < cap) { var p = new VisualElement(); p.AddToClassList("pip"); _tension.Add(p); }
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
            _cosmos.text = "Cosmos " + NumberFormatter.Order(Revelations.CosmosLog10(clarity01.Value), UiPrefs.Notation);
            _clarity.text = "CLARITY " + NumberFormatter.Percent(clarity01.Value);
        }

        /// <summary>A first-time moment: the Order exponent flickers (mockup 03: paying shows in the number).</summary>
        public void Flicker(double now) => _flickerAt = now;

        /// <summary>A first-time moment: the exponent fades in out of the Big Bang's light.</summary>
        public void Emerge(double now) => _emergeAt = now;

        /// <summary>Per frame: the exponent's own animations.</summary>
        public void Animate(double now)
        {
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
