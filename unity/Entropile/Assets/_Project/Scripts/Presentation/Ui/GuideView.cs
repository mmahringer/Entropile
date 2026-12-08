using System;
using Entropile.PresentationLogic;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// The first-run hint card (mockups 02–05): a small gold-edged card over the Sky with "next" or a wait
    /// for the player's own action, and "skip guide". Touches pass through the card to the Sky, so the
    /// gesture it explains can be made right under it.
    /// </summary>
    public sealed class GuideView
    {
        public readonly VisualElement Root = El.Box("hint");
        public Action Next, Skip;
        readonly Label _lab = El.Label("", "hint-lab"), _text = El.Label("", "hint-text");
        readonly Button _next;
        OnboardingStep? _shown;

        public GuideView()
        {
            Root.pickingMode = PickingMode.Ignore;
            _lab.pickingMode = _text.pickingMode = PickingMode.Ignore;
            Root.Add(_lab);
            Root.Add(_text);
            _next = El.Button("next", () => Next?.Invoke(), "hint-btn", "hint-btn--next");
            var row = El.Row(El.Button("skip guide", () => Skip?.Invoke(), "hint-btn"), _next);
            row.AddToClassList("hint-row");
            row.pickingMode = PickingMode.Ignore;
            Root.Add(row);
        }

        public bool Shown => Root.ClassListContains("hint--shown");

        /// <summary>Shows a card (null hides it). Hidden while a screen or place covers the Sky.</summary>
        public void Show(OnboardingCard card, bool covered)
        {
            bool visible = card != null && !covered;
            Root.EnableInClassList("hint--shown", visible);
            if (card == null || _shown == card.Step) return;
            _shown = card.Step;
            _lab.text = card.Label;
            _text.text = card.Text;
            _next.text = card.NextText;
            _next.style.display = card.NeedsNext ? DisplayStyle.Flex : DisplayStyle.None;
            Root.EnableInClassList("hint--low", card.Anchor == HintAnchor.Low);
        }
    }
}
