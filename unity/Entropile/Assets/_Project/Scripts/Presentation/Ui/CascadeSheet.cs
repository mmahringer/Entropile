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
    /// Pulled up from the bottom. The whole header row is the handle: a tap toggles, a swipe down hides the Forms and a
    /// swipe up shows them, and a "hide / show forms" pill says so. Collapsed, only the header and the dock stay, so
    /// the whole Sky is visible (Martin's iPhone playtest: the 5 px grab bar could not be hit).
    /// </summary>
    public sealed class CascadeSheet
    {
        public readonly VisualElement Root = new VisualElement();
        public Action<Form> Buy;
        readonly Label _caption = new Label("CASCADE"), _toggle = new Label();
        readonly VisualElement _head = new VisualElement();
        float _downY = float.NaN;
        /// <summary>A swipe longer than this (points) opens or closes instead of toggling.</summary>
        const float SwipePoints = 18;
        /// <summary>Live Meaning and the Constants it has made so far (concept 7: live Meaning and projected Constants).</summary>
        readonly Label _projection = new Label();
        readonly Dictionary<Form, Row> _rows = new Dictionary<Form, Row>();
        readonly VisualElement _list = new VisualElement();
        bool _collapsed;

        sealed class Row
        {
            public VisualElement El, Fill;
            public Label Pct, Note, Weak;
            public Button BuyBtn;
        }

        public CascadeSheet()
        {
            Root.AddToClassList("sheet");
            // the header: grab bar, caption + toggle label, projection; one large touch target
            _head.AddToClassList("sheet-head");
            var grab = new VisualElement();
            grab.AddToClassList("grab");
            var line = new VisualElement();
            line.AddToClassList("sheet-head-row");
            _caption.AddToClassList("lab");
            _toggle.AddToClassList("sheet-toggle");
            line.Add(_caption);
            line.Add(_toggle);
            _projection.AddToClassList("cascade-projection");
            _head.Add(grab);
            _head.Add(line);
            _head.Add(_projection);
            foreach (var e in new VisualElement[] { grab, line, _caption, _toggle, _projection }) e.pickingMode = PickingMode.Ignore;
            _head.RegisterCallback<PointerDownEvent>(e => { _downY = e.localPosition.y; _head.CapturePointer(e.pointerId); });
            _head.RegisterCallback<PointerUpEvent>(e =>
            {
                _head.ReleasePointer(e.pointerId);
                if (float.IsNaN(_downY)) return;
                float dy = e.localPosition.y - _downY;
                _downY = float.NaN;
                if (dy > SwipePoints) SetCollapsed(true);
                else if (dy < -SwipePoints) SetCollapsed(false);
                else Toggle();
            });
            Root.Add(_head);
            Root.Add(_list);
            UpdateToggle();
        }

        /// <summary>The dock sits under the sheet and stays when it is collapsed (mockup 06).</summary>
        public void AddFooter(VisualElement footer) => Root.Add(footer);

        /// <summary>The goal card sits on top of the sheet and stays when it is collapsed.</summary>
        public void AddHeader(VisualElement header) => Root.Insert(0, header);

        /// <summary>
        /// Progressive disclosure: until the Path reveals them, the Cascade shows only name, bar and buy button
        /// (no projection line, no %, no gains, no weakest link).
        /// </summary>
        public void SetDetails(bool details) => Root.EnableInClassList("sheet--simple", !details);

        Form? _goalTier;

        /// <summary>The goal points at a buy: that row and its button glow. Null clears.</summary>
        public void Highlight(Form? tier)
        {
            _goalTier = tier;
            foreach (var kv in _rows)
            {
                bool on = tier.HasValue && kv.Key == tier.Value;
                kv.Value.El.EnableInClassList("tier-row--goal", on);
                kv.Value.BuyBtn.EnableInClassList("buy--goal", on);
            }
        }

        public void Expand() { if (_collapsed) Toggle(); }

        public bool Collapsed => _collapsed;

        public void Toggle() => SetCollapsed(!_collapsed);

        public void SetCollapsed(bool collapsed)
        {
            _collapsed = collapsed;
            Root.EnableInClassList("sheet--collapsed", _collapsed);
            UpdateToggle();
        }

        void UpdateToggle() => _toggle.text = _collapsed ? "show forms" : "hide";

        public void Focus(Form tier)
        {
            if (_collapsed) Toggle();
            if (_rows.TryGetValue(tier, out var r)) r.El.Focus();
        }

        Row RowFor(Form f)
        {
            if (_rows.TryGetValue(f, out var r)) return r;
            r = new Row { El = new VisualElement(), Fill = new VisualElement(), Pct = new Label(), BuyBtn = new Button(), Note = new Label(), Weak = new Label("weakest link") };
            r.El.AddToClassList("tier-row");
            r.El.focusable = true;
            var nameCol = new VisualElement();
            nameCol.AddToClassList("tier-name-col");
            var name = new Label(Eras.TierName(f));
            name.AddToClassList("tier-name");
            r.Weak.AddToClassList("tier-weak");
            nameCol.Add(name);
            nameCol.Add(r.Weak);
            var bar = new VisualElement();
            bar.AddToClassList("bar");
            r.Fill.AddToClassList("bar-fill");
            r.Fill.style.backgroundColor = Palette.Tier(f);
            bar.Add(r.Fill);
            r.Pct.AddToClassList("pct");
            r.BuyBtn.AddToClassList("buy");
            r.BuyBtn.clicked += () => Buy?.Invoke(f);
            var buyCol = new VisualElement();
            buyCol.AddToClassList("buy-col");
            r.Note.AddToClassList("buy-note");
            buyCol.Add(r.BuyBtn);
            buyCol.Add(r.Note);
            r.El.Add(nameCol);
            r.El.Add(bar);
            r.El.Add(r.Pct);
            r.El.Add(buyCol);
            _list.Add(r.El);
            _rows[f] = r;
            Highlight(_goalTier);
            return r;
        }

        public void Refresh(UniverseSim sim) => Refresh(sim, null, 1.0);

        /// <summary>
        /// With the Light income: buttons the Light does not cover yet say when it will ("in 8 s"); the others say
        /// what one more Form carries to the end of the cascade ("+2.1 %", or "full"). The weakest link is marked.
        /// </summary>
        public void Refresh(UniverseSim sim, LightIncome income, double constantsMult)
        {
            if (sim == null) return;
            var buyable = sim.BuyOptions();
            var live = sim.LiveTiers();
            var weakest = CascadeAdvice.Weakest(sim);
            _projection.text = $"meaning {NumberFormatter.Percent(sim.MeaningSoFar)} · ≈ {NumberFormatter.ShortNumber(CascadeAdvice.ConstantsSoFar(sim, constantsMult))} constants so far";
            foreach (var b in buyable) if (!live.Contains(b)) live.Add(b);    // Red Dwarfs, Supernovae: bought, not cascaded
            foreach (var f in live)
            {
                var r = RowFor(f);
                double share = sim.ShareOf(f);
                r.Fill.style.width = Length.Percent((float)Math.Min(100, share * 100));
                r.Pct.text = NumberFormatter.Percent(share);
                bool can = buyable.Contains(f);
                double cost = sim.Cost(f);
                bool afford = sim.Light >= cost;
                r.BuyBtn.SetEnabled(can && afford);
                r.BuyBtn.text = can ? $"+1 · {NumberFormatter.ShortNumber(cost)}" : "—";
                bool weak = weakest.HasValue && weakest.Value == f;
                r.El.EnableInClassList("tier-row--weak", weak);
                r.Weak.style.display = weak ? DisplayStyle.Flex : DisplayStyle.None;
                string note = "";
                if (can && income != null)
                    note = afford ? CascadeAdvice.GainLabel(sim.ProductGain(f)) : LightIncome.Label(income.SecondsTo(cost, sim.Light));
                r.Note.text = note;
                r.Note.EnableInClassList("buy-note--full", note == "full");
                r.Note.style.display = note.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                // no inline display here: an inline Flex beat ".sheet--collapsed .tier-row { display: none }",
                // so "hide" changed its label but the Forms stayed (web build check, Dec 2026)
                r.El.style.display = StyleKeyword.Null;
            }
            foreach (var kv in _rows) if (!live.Contains(kv.Key)) kv.Value.El.style.display = DisplayStyle.None;
        }
    }
}
