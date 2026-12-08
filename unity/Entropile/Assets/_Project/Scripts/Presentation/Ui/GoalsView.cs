using System.Collections.Generic;
using Entropile.PresentationLogic;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// The goal strip under the heat bar (docs/UX_Gameplay_Improvements.md, step 1): the next beat of the universe
    /// with the Epochs to go and a thin progress bar, and the universe's three aims as dots. A tap opens the aims
    /// with their hints; a met aim shows in gold for a moment. It says what is coming, never what to do.
    /// </summary>
    public sealed class GoalsView
    {
        public readonly VisualElement Root = new VisualElement();
        readonly Label _next = new Label(), _dots = new Label();
        readonly VisualElement _fill = new VisualElement(), _list = new VisualElement();
        readonly List<Label> _aimRows = new List<Label>();
        readonly Label _laws = new Label();
        double _metUntil;
        string _metText;
        bool _open;

        public GoalsView()
        {
            Root.AddToClassList("goals");
            var row = new VisualElement();
            row.AddToClassList("goals-row");
            _next.AddToClassList("goals-next");
            _dots.AddToClassList("goals-dots");
            row.Add(_next);
            row.Add(_dots);
            Root.Add(row);
            var bar = new VisualElement();
            bar.AddToClassList("goals-bar");
            _fill.AddToClassList("goals-fill");
            bar.Add(_fill);
            Root.Add(bar);
            _list.AddToClassList("goals-aims");
            _list.style.display = DisplayStyle.None;
            _laws.AddToClassList("goals-laws");
            _laws.pickingMode = PickingMode.Ignore;
            _list.Add(_laws);
            Root.Add(_list);
            Root.RegisterCallback<PointerUpEvent>(_ => Toggle());
            foreach (var e in new VisualElement[] { row, _next, _dots, bar, _fill }) e.pickingMode = PickingMode.Ignore;
        }

        public System.Action Touched;

        void Toggle()
        {
            _open = !_open;
            _list.style.display = _open ? DisplayStyle.Flex : DisplayStyle.None;
            Touched?.Invoke();
        }

        public void Hide() => Root.style.display = DisplayStyle.None;

        /// <summary>A met aim, shown in gold in place of the next beat for a few seconds.</summary>
        public void AimMet(string id, double now) => Flash("aim met · " + (Aims.Def(id)?.Name ?? id), now);

        /// <summary>A gold line in place of the next beat for a few seconds.</summary>
        public void Flash(string text, double now)
        {
            _metText = text;
            _metUntil = now + 4;
        }

        /// <summary>The laws this universe runs under (era crossroads), listed under the aims; empty hides the line.</summary>
        public void SetLaws(string laws)
        {
            _laws.text = string.IsNullOrEmpty(laws) ? "" : "laws · " + laws;
            _laws.style.display = string.IsNullOrEmpty(laws) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        public void Refresh(NextBeat next, Aims aims, double now)
        {
            Root.style.display = DisplayStyle.Flex;
            bool met = now < _metUntil;
            _next.text = met ? _metText : $"next · {next.Name} · {Goals.Distance(next.EpochsLeft)}";
            _next.EnableInClassList("goals-next--met", met);
            _fill.style.width = Length.Percent((float)(next.Progress * 100));

            var picked = aims?.Picked;
            int n = picked?.Count ?? 0;
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < n; i++) sb.Append(i == 0 ? "" : " ").Append(aims.IsMet(picked[i]) ? "●" : "○");
            _dots.text = sb.ToString();
            _dots.style.display = n > 0 ? DisplayStyle.Flex : DisplayStyle.None;

            while (_aimRows.Count < n)
            {
                var l = new Label();
                l.AddToClassList("goals-aim");
                l.pickingMode = PickingMode.Ignore;
                _aimRows.Add(l);
                _list.Add(l);
            }
            for (int i = 0; i < _aimRows.Count; i++)
            {
                var l = _aimRows[i];
                if (i >= n) { l.style.display = DisplayStyle.None; continue; }
                var def = Aims.Def(picked[i]);
                bool done = aims.IsMet(picked[i]);
                l.style.display = DisplayStyle.Flex;
                l.text = (done ? "● " : "○ ") + (def?.Name ?? picked[i]) + (done ? "" : " — " + def?.Hint);
                l.EnableInClassList("goals-aim--met", done);
            }
        }
    }
}
