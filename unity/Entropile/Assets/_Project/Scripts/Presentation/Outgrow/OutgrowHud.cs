using System;
using Entropile.Core.Outgrow;
using Entropile.Presentation.Ui;
using Entropile.Services.Format;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Outgrow
{
    /// <summary>
    /// Everything over the Outgrow sky: the fuse (how much universe is left), the hero number (stars,
    /// then worlds, then the lives lived), the light, one hint, a toast for big moments, and the four
    /// upgrades at the bottom, each appearing when it first means something.
    /// </summary>
    public sealed class OutgrowHud
    {
        public readonly VisualElement Top, Bar, HintLine, Toast;
        readonly VisualElement _fuelFill;
        readonly Label _fuelText, _burn, _hero, _heroLabel, _light, _hint, _toastTitle, _toastNote;
        readonly Button[] _ups = new Button[4];
        readonly Label[] _upCost = new Label[4];
        double _toastFor;
        string _lastHeroWord = "";
        double _popFor;

        public static readonly string[] UpgradeNames = { "More gas", "Brighter", "Shockwave", "Evolve" };
        public static readonly string[] UpgradeNotes = { "more clouds, faster", "every star ×1.25", "wider, harder blasts", "life grows faster" };

        /// <summary>A finger asked for upgrade i.</summary>
        public Action<int> Buy;
        /// <summary>The menu button (back to the classic game, sound).</summary>
        public Action Menu;

        public OutgrowHud()
        {
            Top = El.Box("og-top");
            Top.pickingMode = PickingMode.Ignore;
            var fuel = El.Box("og-fuel");
            fuel.pickingMode = PickingMode.Ignore;
            _fuelText = El.Label("10^120 left", "og-fuel-text");
            var track = El.Box("og-fuel-track");
            _fuelFill = El.Box("og-fuel-fill");
            track.Add(_fuelFill);
            _burn = El.Label("", "og-burn");
            var menu = El.Button("···", () => Menu?.Invoke(), "og-menu");
            fuel.Add(_fuelText); fuel.Add(track); fuel.Add(_burn); fuel.Add(menu);
            Top.Add(fuel);
            _hero = El.Label("0", "og-hero");
            _heroLabel = El.Label("stars ignited", "og-hero-label");
            _light = El.Label("", "og-light");
            foreach (var l in new[] { _fuelText, _burn, _hero, _heroLabel, _light }) l.pickingMode = PickingMode.Ignore;
            Top.Add(_hero); Top.Add(_heroLabel); Top.Add(_light);

            HintLine = El.Box("og-hint-box");
            HintLine.pickingMode = PickingMode.Ignore;
            _hint = El.Label("", "og-hint");
            _hint.pickingMode = PickingMode.Ignore;
            HintLine.Add(_hint);

            Toast = El.Box("og-toast");
            Toast.pickingMode = PickingMode.Ignore;
            _toastTitle = El.Label("", "og-toast-title");
            _toastNote = El.Label("", "og-toast-note");
            _toastTitle.pickingMode = _toastNote.pickingMode = PickingMode.Ignore;
            Toast.Add(_toastTitle); Toast.Add(_toastNote);

            Bar = El.Box("og-bar");
            for (int i = 0; i < 4; i++)
            {
                int k = i;
                var b = El.Button("", () => Buy?.Invoke(k), "og-up");
                b.Add(El.Label(UpgradeNames[i], "og-up-name"));
                b.Add(El.Label(UpgradeNotes[i], "og-up-note"));
                _upCost[i] = El.Label("", "og-up-cost");
                b.Add(_upCost[i]);
                b.style.display = DisplayStyle.None;
                _ups[i] = b;
                Bar.Add(b);
            }
        }

        /// <summary>Light and costs: "950", "2.4K", up to "1.2e40".</summary>
        public static string Short(double x) => x < 10 ? (Math.Floor(x * 10) / 10).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) : NumberFormatter.ShortNumber(x);

        public void ShowToast(string title, string note, double seconds = 2.4)
        {
            _toastTitle.text = title;
            _toastNote.text = note ?? "";
            _toastNote.style.display = string.IsNullOrEmpty(note) ? DisplayStyle.None : DisplayStyle.Flex;
            Toast.AddToClassList("og-toast--on");
            _toastFor = seconds;
        }

        public void Update(OutgrowSim sim, string hint, int universe, double dt)
        {
            double f = Math.Max(0, sim.Fuel);
            _fuelText.text = sim.Ended ? "heat death" : sim.Fuel < sim.P.LastLight ? "the last light" : "10^" + Math.Ceiling(f).ToString("0") + " left";
            _fuelFill.style.width = Length.Percent((float)(f / sim.P.Fuel * 100));
            _fuelFill.EnableInClassList("og-fuel-fill--low", sim.Fuel < sim.P.LastLight * 2);
            _burn.text = sim.Burn > 1.05 && !sim.Ended ? "burning ×" + sim.Burn.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) : "";

            string h, l;
            if (sim.LifeOn) { h = NumberFormatter.Huge(sim.LogLives); l = "lives lived"; }
            else if (sim.WorldsMade > 0) { h = sim.WorldsMade.ToString(); l = sim.WorldsMade == 1 ? "world made" : "worlds made"; }
            else { h = sim.Ignited.ToString(); l = sim.Ignited == 1 ? "star ignited" : "stars ignited"; }
            if (h != _hero.text)
            {
                string word = h.Contains(" ") ? h.Substring(h.IndexOf(' ') + 1) : l;
                if (word != _lastHeroWord) { _hero.AddToClassList("og-hero--pop"); _popFor = 0.16; _lastHeroWord = word; }
                _hero.text = h;
            }
            _heroLabel.text = l;
            if (_popFor > 0) { _popFor -= dt; if (_popFor <= 0) _hero.RemoveFromClassList("og-hero--pop"); }

            string law = (sim.Generation > 1 ? " · gen " + sim.Generation : "") + (sim.Law != null ? " · " + sim.Law.Name : "");
            _light.text = sim.Ignited > 0 ? Short(sim.Light) + " light · +" + Short(sim.LightRate) + "/s" + law : universe > 1 ? "Universe " + universe + law : "";

            _hint.text = hint ?? "";
            HintLine.EnableInClassList("og-hint-box--on", !string.IsNullOrEmpty(hint));

            for (int i = 0; i < 4; i++)
            {
                bool show = sim.Unlocked(i) && !sim.Ended;
                _ups[i].style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
                if (!show) continue;
                _ups[i].EnableInClassList("og-up--ok", sim.Light >= sim.Cost(i));
                _upCost[i].text = (sim.Levels[i] > 0 ? sim.Levels[i] + " · " : "") + Short(sim.Cost(i));
            }

            if (_toastFor > 0) { _toastFor -= dt; if (_toastFor <= 0) Toast.RemoveFromClassList("og-toast--on"); }
        }
    }
}
