using System;
using System.Collections.Generic;
using Entropile.Core.Universe;
using Entropile.PresentationLogic;
using Entropile.Services.Format;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// The Cascade sheet (mockup 08): where the decay is going, tier by tier, and the Forms to buy.
    /// Pulled up from the bottom; the grab handle collapses it so the Sky stays the main surface.
    /// </summary>
    public sealed class CascadeSheet
    {
        public readonly VisualElement Root = new VisualElement();
        public Action<Form> Buy;
        readonly Label _caption = new Label("CASCADE");
        readonly Dictionary<Form, Row> _rows = new Dictionary<Form, Row>();
        readonly VisualElement _list = new VisualElement();
        bool _collapsed;

        sealed class Row
        {
            public VisualElement El, Fill;
            public Label Pct;
            public Button BuyBtn;
        }

        public CascadeSheet()
        {
            Root.AddToClassList("sheet");
            var grab = new VisualElement();
            grab.AddToClassList("grab");
            grab.RegisterCallback<PointerUpEvent>(_ => Toggle());
            Root.Add(grab);
            _caption.AddToClassList("lab");
            _caption.RegisterCallback<PointerUpEvent>(_ => Toggle());
            Root.Add(_caption);
            Root.Add(_list);
        }

        /// <summary>The dock sits under the sheet and stays when it is collapsed (mockup 06).</summary>
        public void AddFooter(VisualElement footer) => Root.Add(footer);

        public void Expand() { if (_collapsed) Toggle(); }

        public void Toggle()
        {
            _collapsed = !_collapsed;
            Root.EnableInClassList("sheet--collapsed", _collapsed);
        }

        public void Focus(Form tier)
        {
            if (_collapsed) Toggle();
            if (_rows.TryGetValue(tier, out var r)) r.El.Focus();
        }

        Row RowFor(Form f)
        {
            if (_rows.TryGetValue(f, out var r)) return r;
            r = new Row { El = new VisualElement(), Fill = new VisualElement(), Pct = new Label(), BuyBtn = new Button() };
            r.El.AddToClassList("tier-row");
            r.El.focusable = true;
            var name = new Label(Eras.TierName(f));
            name.AddToClassList("tier-name");
            var bar = new VisualElement();
            bar.AddToClassList("bar");
            r.Fill.AddToClassList("bar-fill");
            r.Fill.style.backgroundColor = Palette.Tier(f);
            bar.Add(r.Fill);
            r.Pct.AddToClassList("pct");
            r.BuyBtn.AddToClassList("buy");
            r.BuyBtn.clicked += () => Buy?.Invoke(f);
            r.El.Add(name);
            r.El.Add(bar);
            r.El.Add(r.Pct);
            r.El.Add(r.BuyBtn);
            _list.Add(r.El);
            _rows[f] = r;
            return r;
        }

        public void Refresh(UniverseSim sim)
        {
            if (sim == null) return;
            var buyable = sim.BuyOptions();
            var live = sim.LiveTiers();
            foreach (var b in buyable) if (!live.Contains(b)) live.Add(b);    // Red Dwarfs, Supernovae: bought, not cascaded
            foreach (var f in live)
            {
                var r = RowFor(f);
                double share = sim.ShareOf(f);
                r.Fill.style.width = Length.Percent((float)Math.Min(100, share * 100));
                r.Pct.text = NumberFormatter.Percent(share);
                bool can = buyable.Contains(f);
                r.BuyBtn.SetEnabled(can && sim.Light >= sim.Cost(f));
                r.BuyBtn.text = can ? $"+1 · {NumberFormatter.ShortNumber(sim.Cost(f))}" : "—";
                r.El.style.display = DisplayStyle.Flex;
            }
            foreach (var kv in _rows) if (!live.Contains(kv.Key)) kv.Value.El.style.display = DisplayStyle.None;
            _caption.text = _collapsed ? "CASCADE  ⌃" : "CASCADE";
        }
    }
}
