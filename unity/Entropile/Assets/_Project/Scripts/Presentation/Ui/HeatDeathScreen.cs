using System;
using Entropile.Meta;
using Entropile.Services.Format;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// Heat Death and the Big Bang (mockups 17, 22): the epitaph, what the universe meant, the Constants
    /// it left, the Invariants to inscribe, the unlock offer (fake door in the closed test), and the
    /// new Big Bang. Decay is progress: nothing here reads as a loss.
    /// </summary>
    public sealed class HeatDeathScreen
    {
        public readonly VisualElement Root = new VisualElement();
        public Action BigBang;
        public Func<string, bool> Inscribe;
        /// <summary>Queue an Invariant to be inscribed while away once affordable (null clears).</summary>
        public Func<string, bool> Queue;
        public Action OfferTapped;
        /// <summary>The point of light at 100 % Clarity (concept 5.14): opens the Letting Go invitation.</summary>
        public Action LetGo;
        /// <summary>After the Letting Go, for a player who stayed in Cosmos I: Cosmos II, Ember (owned or offered).</summary>
        public Action Afterlight;
        /// <summary>The store is a fake door (closed test): a tap is only counted. Otherwise a tap buys.</summary>
        public bool FakeDoor = true;
        /// <summary>The offer's words when the store can sell (product name and price).</summary>
        public string OfferLabel = "The Long Dark";

        readonly Label _title = new Label("heat death"), _epitaph = new Label(), _meaning = new Label(), _budget = new Label();
        /// <summary>Records (docs/UX_Gameplay_Improvements.md, step 1): a new best or the change, and the aims met.</summary>
        readonly Label _record = new Label(), _aims = new Label();
        readonly VisualElement _list = new VisualElement();
        readonly Button _offer = new Button(), _bang = new Button(), _light = new Button();
        GameSession _session;
        bool _lightIsAfterlight;

        public HeatDeathScreen()
        {
            Root.AddToClassList("screen");
            _title.AddToClassList("title");
            _epitaph.AddToClassList("epitaph");
            _meaning.AddToClassList("sub");
            _budget.AddToClassList("sub");
            _record.AddToClassList("sub");
            _record.AddToClassList("record");
            _aims.AddToClassList("sub");
            _aims.AddToClassList("record-aims");
            var lab = new Label("INVARIANTS");
            lab.AddToClassList("lab");
            _list.AddToClassList("list");
            var scroll = new ScrollView();
            scroll.AddToClassList("list");
            scroll.Add(_list);
            _offer.AddToClassList("btn");
            _offer.AddToClassList("btn--ghost");
            _offer.text = "the whole of the law · coming soon";
            _offer.clicked += () =>
            {
                OfferTapped?.Invoke();
                if (FakeDoor) { _offer.text = "noted. it will come."; _offer.SetEnabled(false); }
                else { _offer.style.display = DisplayStyle.None; if (_session != null) Rebuild(); }
            };
            _bang.AddToClassList("btn");
            _bang.AddToClassList("btn--pri");
            _bang.text = "big bang";
            _bang.clicked += () => BigBang?.Invoke();
            _light.AddToClassList("btn");
            _light.AddToClassList("btn--gold");
            _light.text = "a point of light";
            _light.clicked += () => { if (_lightIsAfterlight) Afterlight?.Invoke(); else LetGo?.Invoke(); };
            foreach (var e in new VisualElement[] { _title, _epitaph, _meaning, _record, _aims, _budget, lab, scroll, _offer, _light, _bang }) Root.Add(e);
        }

        public bool Shown => Root.ClassListContains("screen--shown");

        public void Show(GameSession session, UniverseRecord last, string epitaph, bool offer, bool lettingGo = false, bool afterlight = false)
        {
            _lightIsAfterlight = afterlight && !lettingGo;
            _light.text = _lightIsAfterlight ? "afterlight · cosmos II" : "a point of light";
            _light.style.display = lettingGo || afterlight ? DisplayStyle.Flex : DisplayStyle.None;
            _session = session;
            _epitaph.text = epitaph ?? "";
            _meaning.text = last == null ? "" : $"meaning {NumberFormatter.Percent(last.Meaning)} · constants {NumberFormatter.ShortNumber(last.Constants)}";
            _offer.style.display = offer ? DisplayStyle.Flex : DisplayStyle.None;
            _offer.SetEnabled(true);
            _offer.text = FakeDoor ? "the whole of the law · coming soon" : OfferLabel;
            Rebuild();
            Root.AddToClassList("screen--shown");
            El.Enter(Root);
        }

        public void Hide() => Root.RemoveFromClassList("screen--shown");

        /// <summary>Under the Meaning line: how this universe compares, and the aims it met. Empty hides a line.</summary>
        public void ShowRecords(string record, string aims, bool newBest)
        {
            _record.text = record ?? "";
            _record.style.display = string.IsNullOrEmpty(record) ? DisplayStyle.None : DisplayStyle.Flex;
            _record.EnableInClassList("record--best", newBest);
            _aims.text = aims ?? "";
            _aims.style.display = string.IsNullOrEmpty(aims) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        void Rebuild()
        {
            var s = _session;
            _budget.text = $"unspent constants {NumberFormatter.ShortNumber(s.State.Budget)} · {s.State.Inscribed.Count}/{s.Rules.InscribeLimit(s.State)} inscribed";
            _list.Clear();
            foreach (var inv in s.Rules.Config.Invariants)
            {
                bool done = s.State.Inscribed.Contains(inv.Name);
                var card = new VisualElement();
                card.AddToClassList("card");
                card.AddToClassList("invariant");
                card.EnableInClassList("invariant--inscribed", done);
                var name = new Label(inv.Name.ToLowerInvariant());
                name.AddToClassList("invariant-name");
                card.Add(name);
                if (done)
                {
                    var l = new Label("inscribed");
                    l.AddToClassList("pct");
                    card.Add(l);
                }
                else
                {
                    string n = inv.Name;
                    bool room = s.State.Inscribed.Count < s.Rules.InscribeLimit(s.State);
                    double cost = inv.Cost * s.Rules.CostMult(s.State);
                    var b = new Button();
                    b.AddToClassList("buy");
                    if (room && s.State.Budget >= cost)
                    {
                        b.text = NumberFormatter.ShortNumber(cost);
                        b.clicked += () => { if (Inscribe?.Invoke(n) == true) Rebuild(); };
                    }
                    else
                    {
                        // not affordable yet: queue it, and it is inscribed while you are away once it is
                        bool queued = s.State.Queued == n;
                        b.text = queued ? "next · " + NumberFormatter.ShortNumber(cost) : NumberFormatter.ShortNumber(cost);
                        card.EnableInClassList("invariant--queued", queued);
                        b.SetEnabled(room || queued);
                        b.clicked += () => { if (Queue?.Invoke(queued ? null : n) == true) Rebuild(); };
                    }
                    card.Add(b);
                }
                _list.Add(card);
            }
        }
    }
}
