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

        readonly Label _title = new Label("heat death"), _epitaph = new Label(), _meaning = new Label(), _budget = new Label();
        readonly VisualElement _list = new VisualElement();
        readonly Button _offer = new Button(), _bang = new Button(), _light = new Button();
        GameSession _session;

        public HeatDeathScreen()
        {
            Root.AddToClassList("screen");
            _title.AddToClassList("title");
            _epitaph.AddToClassList("epitaph");
            _meaning.AddToClassList("sub");
            _budget.AddToClassList("sub");
            var lab = new Label("INVARIANTS");
            lab.AddToClassList("lab");
            _list.AddToClassList("list");
            var scroll = new ScrollView();
            scroll.AddToClassList("list");
            scroll.Add(_list);
            _offer.AddToClassList("btn");
            _offer.AddToClassList("btn--ghost");
            _offer.text = "the whole of the law · coming soon";
            _offer.clicked += () => { OfferTapped?.Invoke(); _offer.text = "noted. it will come."; _offer.SetEnabled(false); };
            _bang.AddToClassList("btn");
            _bang.AddToClassList("btn--pri");
            _bang.text = "big bang";
            _bang.clicked += () => BigBang?.Invoke();
            _light.AddToClassList("btn");
            _light.AddToClassList("btn--gold");
            _light.text = "a point of light";
            _light.clicked += () => LetGo?.Invoke();
            foreach (var e in new VisualElement[] { _title, _epitaph, _meaning, _budget, lab, scroll, _offer, _light, _bang }) Root.Add(e);
        }

        public bool Shown => Root.ClassListContains("screen--shown");

        public void Show(GameSession session, UniverseRecord last, string epitaph, bool offer, bool lettingGo = false)
        {
            _light.style.display = lettingGo ? DisplayStyle.Flex : DisplayStyle.None;
            _session = session;
            _epitaph.text = epitaph ?? "";
            _meaning.text = last == null ? "" : $"meaning {NumberFormatter.Percent(last.Meaning)} · constants {NumberFormatter.ShortNumber(last.Constants)}";
            _offer.style.display = offer ? DisplayStyle.Flex : DisplayStyle.None;
            _offer.SetEnabled(true);
            _offer.text = "the whole of the law · coming soon";
            Rebuild();
            Root.AddToClassList("screen--shown");
        }

        public void Hide() => Root.RemoveFromClassList("screen--shown");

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
