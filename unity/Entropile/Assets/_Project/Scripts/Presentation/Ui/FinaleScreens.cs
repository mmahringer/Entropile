using System;
using System.Collections.Generic;
using Entropile.PresentationLogic;
using Entropile.Services.Format;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>A full-screen moment over the Sky (Letting Go, twelve words, Afterlight).</summary>
    public class Moment
    {
        public readonly VisualElement Root = El.Box("screen", "moment");
        public bool Shown => Root.ClassListContains("screen--shown");
        public void Hide() => Root.RemoveFromClassList("screen--shown");
        protected void Open() { Root.AddToClassList("screen--shown"); El.Enter(Root); }
    }

    /// <summary>
    /// The invitation (mockup 41): at 100 % Clarity a point of light. Opt-in: the player can keep shaping
    /// universes instead, and the light stays on every later Big Bang screen.
    /// </summary>
    public sealed class LettingGoInvitation : Moment
    {
        public Action Begin, NotYet;

        public LettingGoInvitation()
        {
            Root.Add(El.Label("CLARITY 100 %", "lab", "lab--gold", "center"));
            Root.Add(El.Label("The Cosmos has come to rest", "title"));
            Root.Add(El.Box("point-of-light"));
            Root.Add(El.Label("i can hear you clearly now. i think it's time.", "epitaph"));
            var sheet = El.Box("detail");
            sheet.Add(El.Label("The Letting Go", "detail-name"));
            sheet.Add(El.Label($"A last universe made of your memories: your best {Entropile.Meta.GameSession.MaxMemories} universes as its nodes, your Scars as hot ones. When you leave, it falls to Epoch 10 and waits. The Last Light plays only with you here.", "sub", "sub--left"));
            sheet.Add(El.Button("Begin the Letting Go", () => Begin?.Invoke(), "btn", "btn--gold"));
            sheet.Add(El.Button("Not yet · a new Big Bang", () => NotYet?.Invoke(), "link", "link--big"));
            Root.Add(sheet);
        }

        public void Show() => Open();
    }

    /// <summary>
    /// The last epitaph (mockup 43): up to twelve words chosen from the player's own epitaphs, in any order.
    /// The only epitaph the player writes; it becomes the first law and the new voice's first line.
    /// </summary>
    public sealed class TwelveWordsScreen : Moment
    {
        public Action<List<string>> LetGo;
        readonly Label _head = El.Label("", "lab"), _sentence = El.Label("", "epitaph", "words-sentence"), _score = El.Label("", "sub");
        readonly VisualElement _pool = El.Box("words-pool");
        readonly Button _go;
        readonly List<string> _chosen = new List<string>();
        List<string> _words = new List<string>();

        public TwelveWordsScreen()
        {
            Root.Add(_head);
            Root.Add(_sentence);
            Root.Add(_score);
            Root.Add(El.Label("FROM YOUR EPITAPHS", "lab", "set-head"));
            var scroll = new ScrollView();
            scroll.AddToClassList("list");
            scroll.Add(_pool);
            Root.Add(scroll);
            _go = El.Button("Let go", () => LetGo?.Invoke(new List<string>(_chosen)), "btn", "btn--pri");
            Root.Add(_go);
        }

        public void Show(List<string> words, double meaning)
        {
            _words = words;
            _chosen.Clear();
            _score.text = "the last universe meant " + NumberFormatter.Percent(meaning);
            Rebuild();
            Open();
        }

        void Rebuild()
        {
            _head.text = $"THE LAST EPITAPH · {_chosen.Count} OF {FinaleText.MaxWords}";
            _sentence.text = _chosen.Count == 0 ? "…" : FinaleText.Sentence(_chosen);
            _go.SetEnabled(_chosen.Count > 0);
            _pool.Clear();
            foreach (var w in _words)
            {
                string word = w;
                bool used = _chosen.Contains(w);
                var b = El.Button(w, () =>
                {
                    if (_chosen.Contains(word)) _chosen.Remove(word);
                    else if (_chosen.Count < FinaleText.MaxWords) _chosen.Add(word);
                    Rebuild();
                }, "word");
                b.EnableInClassList("word--on", used);
                _pool.Add(b);
            }
        }
    }

    /// <summary>
    /// Afterlight (mockup 44): Cosmos II, Ember. Its rules in a few lines, the player's words as the first law,
    /// and the Big Bang that begins it. Cosmos II is an expansion (concept 9): without it the screen offers it,
    /// and the player may stay in Cosmos I at rest instead (PROVISIONAL rule, GameSession.RestAfterLettingGo).
    /// </summary>
    public sealed class AfterlightScreen : Moment
    {
        public Action BigBang, Buy, Stay;
        readonly Label _law = El.Label("", "epitaph"), _carry = El.Label("", "sub");
        readonly Button _bang, _buy, _stay;

        public AfterlightScreen()
        {
            Root.Add(El.Label("AFTERLIGHT · COSMOS II", "lab", "lab--gold", "center"));
            Root.Add(El.Label("Ember", "title"));
            Root.Add(_law);
            Root.Add(_carry);
            foreach (var line in new[]
            {
                "A fresh Cosmos with its own Clarity and its own end.",
                "Heat feeds Light here, most of all near the Haze.",
                "Your Invariants return as Echoes, at half cost.",
                "Universes begin again at 10^120. Patterns, the Observatory and the Atlas stay.",
            })
                Root.Add(El.Label(line, "sub"));
            var spacer = El.Box();
            spacer.style.flexGrow = 1;
            Root.Add(spacer);
            _buy = El.Button("", () => Buy?.Invoke(), "btn", "btn--gold");
            _bang = El.Button("big bang", () => BigBang?.Invoke(), "btn", "btn--pri");
            _stay = El.Button("stay in this Cosmos · a new Big Bang", () => Stay?.Invoke(), "link", "link--big");
            Root.Add(_buy);
            Root.Add(_bang);
            Root.Add(_stay);
        }

        /// <param name="owned">Cosmos II is owned: its Big Bang. Otherwise: the offer, or stay.</param>
        /// <param name="offer">The offer's words (product and price), or "coming soon" for a fake door.</param>
        public void Show(IReadOnlyList<string> words, double carry, bool owned, string offer)
        {
            _law.text = "the first law: " + FinaleText.Sentence(words);
            _carry.text = carry > 0 ? $"it holds in every universe from now on: each begins with {NumberFormatter.Percent(carry)} Meaning, what the last one left" : "";
            Set(owned, offer);
            Open();
        }

        /// <summary>After a purchase (or a fake-door tap) on this screen.</summary>
        public void Set(bool owned, string offer)
        {
            _bang.style.display = owned ? DisplayStyle.Flex : DisplayStyle.None;
            _buy.style.display = owned ? DisplayStyle.None : DisplayStyle.Flex;
            _stay.style.display = owned ? DisplayStyle.None : DisplayStyle.Flex;
            _buy.text = offer ?? "";
            _buy.SetEnabled(true);
        }

        public void Noted()
        {
            _buy.text = "noted. it will come.";
            _buy.SetEnabled(false);
        }
    }
}
