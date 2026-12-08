using System;
using Entropile.Meta;
using Entropile.Services.Format;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// The return (mockup 27): what happened while you were away. Away time accelerated the decay; the
    /// screen tells it as a story of universes, never as a loss or a missed reward.
    /// </summary>
    public sealed class ReturnScreen
    {
        public readonly VisualElement Root = new VisualElement();
        public Action Closed;
        readonly Label _title = new Label(), _line1 = new Label(), _line2 = new Label(), _line3 = new Label();

        public ReturnScreen()
        {
            Root.AddToClassList("screen");
            _title.AddToClassList("title");
            foreach (var l in new[] { _line1, _line2, _line3 }) l.AddToClassList("sub");
            var look = new Button { text = "look" };
            look.AddToClassList("btn");
            look.AddToClassList("btn--pri");
            look.clicked += () => { Root.RemoveFromClassList("screen--shown"); Closed?.Invoke(); };
            var spacer = new VisualElement();
            spacer.style.flexGrow = 1;
            foreach (var e in new VisualElement[] { _title, _line1, _line2, _line3, spacer, look }) Root.Add(e);
        }

        public bool Shown => Root.ClassListContains("screen--shown");

        public void Show(ReturnSummary s)
        {
            _title.text = $"{NumberFormatter.Duration(s.AwaySeconds)} later";
            _line1.text = s.UniversesEnded == 0 ? "the same universe, further along."
                : s.UniversesEnded == 1 ? "one universe ran its course." : $"{s.UniversesEnded} universes ran their course.";
            _line2.text = s.ConstantsBanked > 0 ? $"constants {NumberFormatter.ShortNumber(s.ConstantsBanked)}" : "";
            _line3.text = s.UniversesEnded > 0 ? $"the best of them meant {NumberFormatter.Percent(s.BestMeaning)}" : "";
            if (s.Inscribed.Count > 0) _line3.text += $"\n{string.Join(", ", s.Inscribed).ToLowerInvariant()} was inscribed, as you asked.";
            Root.AddToClassList("screen--shown");
            El.Enter(Root);
        }
    }
}
