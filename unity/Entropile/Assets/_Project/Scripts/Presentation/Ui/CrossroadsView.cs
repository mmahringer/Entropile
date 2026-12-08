using System;
using System.Collections.Generic;
using Entropile.Core.Balance;
using Entropile.Core.Universe;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// PROVISIONAL era crossroads (docs/UX_Gameplay_Improvements.md, step 3): when a new era opens, a card over the Sky
    /// offers two laws for the rest of the universe. Tap one; or let it pass and the universe keeps its plain physics.
    /// A bar shows the Epochs left to choose. The rule is in the core (<c>UniverseSim.OpenCrossroads</c>, <c>ChooseLaw</c>).
    /// </summary>
    public sealed class CrossroadsView
    {
        public readonly VisualElement Root = new VisualElement();
        /// <summary>The player took a side: crossroads index, option index.</summary>
        public Action<int, int> Chose;
        public Action Touched;

        readonly Label _title = new Label(), _ask = new Label("choose a law for the rest of this universe");
        readonly VisualElement _options = new VisualElement(), _fill = new VisualElement();
        readonly Button _pass = new Button();
        readonly List<Button> _buttons = new List<Button>();
        int _shownFor = -1;
        readonly HashSet<int> _passed = new HashSet<int>();
        UniverseSim _sim;

        public CrossroadsView()
        {
            Root.AddToClassList("crossroads");
            _title.AddToClassList("crossroads-title");
            _ask.AddToClassList("crossroads-ask");
            _options.AddToClassList("crossroads-options");
            var bar = new VisualElement();
            bar.AddToClassList("crossroads-bar");
            _fill.AddToClassList("crossroads-fill");
            bar.Add(_fill);
            _pass.AddToClassList("link");
            _pass.text = "let it pass";
            _pass.clicked += () => { Touched?.Invoke(); if (_shownFor >= 0) _passed.Add(_shownFor); Hide(); };
            Root.Add(_title);
            Root.Add(_ask);
            Root.Add(_options);
            Root.Add(bar);
            Root.Add(_pass);
            Root.style.display = DisplayStyle.None;
        }

        public bool Shown { get; private set; }

        void Hide()
        {
            Root.style.display = DisplayStyle.None;
            Shown = false;
            _shownFor = -1;
        }

        /// <summary>Per HUD refresh: shows the open crossroads while the player is on the Sky.</summary>
        public void Refresh(UniverseSim sim, bool onSky)
        {
            if (!ReferenceEquals(sim, _sim)) { _sim = sim; _passed.Clear(); }
            int open = sim == null || sim.Ended || !onSky ? -1 : sim.OpenCrossroads();
            if (open < 0 || _passed.Contains(open)) { if (_shownFor >= 0 || open < 0) Hide(); return; }
            var cr = sim.Params.Crossroads[open];
            if (_shownFor != open) Build(open, cr);
            if (!Shown) El.Enter(Root);
            Root.style.display = DisplayStyle.Flex;
            Shown = true;
            double left = sim.CrossroadsLeft(open) / Math.Max(1e-9, sim.Params.CrossroadsWindow);
            _fill.style.width = Length.Percent((float)(Math.Max(0, Math.Min(1, left)) * 100));
        }

        void Build(int index, CrossroadsDef cr)
        {
            _shownFor = index;
            _title.text = cr.Name.ToUpperInvariant();
            _options.Clear();
            _buttons.Clear();
            for (int i = 0; i < cr.Options.Count; i++)
            {
                int o = i;
                var law = cr.Options[i];
                var b = new Button();
                b.AddToClassList("crossroads-option");
                var name = new Label(law.Name);
                name.AddToClassList("crossroads-name");
                name.pickingMode = PickingMode.Ignore;
                var line = new Label(law.Line);
                line.AddToClassList("crossroads-line");
                line.pickingMode = PickingMode.Ignore;
                b.Add(name);
                b.Add(line);
                b.clicked += () => { Touched?.Invoke(); Chose?.Invoke(index, o); Hide(); };
                _buttons.Add(b);
                _options.Add(b);
            }
        }
    }
}
