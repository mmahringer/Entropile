using System.Collections.Generic;
using Entropile.PresentationLogic;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// The goal card (docs/UX_Gameplay_Improvements.md §8, PROVISIONAL): one goal, always visible, at the top of the
    /// Cascade sheet. Through the first universe it is the Path ("STEP 3 / 10 · Own 3 Stars · 1/3"), after that the
    /// advisor ("NEXT · Buy Life · the weakest link"). A thin bar fills toward it; a met step or a new part of the
    /// screen flashes gold in its place. A tap opens the why, the universe's aims and laws, and "skip guide".
    /// </summary>
    public sealed class GoalsView
    {
        public readonly VisualElement Root = new VisualElement();
        readonly Label _tag = new Label(), _text = new Label(), _count = new Label(), _why = new Label(), _laws = new Label();
        readonly VisualElement _bar = new VisualElement(), _fill = new VisualElement(), _more = new VisualElement(), _aimList = new VisualElement();
        readonly List<Label> _aimRows = new List<Label>();
        readonly Button _skip;
        readonly Queue<string> _flashes = new Queue<string>();
        string _flash;
        double _flashUntil, _newUntil;
        string _key;
        bool _open;

        public System.Action Touched, Skip;

        public GoalsView()
        {
            Root.AddToClassList("goal");
            var row = new VisualElement();
            row.AddToClassList("goal-row");
            _tag.AddToClassList("goal-tag");
            _text.AddToClassList("goal-text");
            _count.AddToClassList("goal-count");
            row.Add(_tag);
            row.Add(_text);
            row.Add(_count);
            Root.Add(row);
            _bar.AddToClassList("goal-bar");
            _fill.AddToClassList("goal-fill");
            _bar.Add(_fill);
            Root.Add(_bar);
            _more.AddToClassList("goal-more");
            _why.AddToClassList("goal-why");
            _more.Add(_why);
            _aimList.AddToClassList("goal-aims");
            _more.Add(_aimList);
            _laws.AddToClassList("goals-laws");
            _more.Add(_laws);
            _skip = El.Button("skip guide", () => { Skip?.Invoke(); }, "goal-skip");
            _more.Add(_skip);
            Root.Add(_more);
            foreach (var e in new VisualElement[] { row, _tag, _text, _count, _bar, _fill, _why, _aimList, _laws }) e.pickingMode = PickingMode.Ignore;
            _skip.RegisterCallback<PointerUpEvent>(e => e.StopPropagation());    // "skip guide" does not also fold the card
            Root.RegisterCallback<PointerUpEvent>(e =>
            {
                _open = !_open;
                Touched?.Invoke();
                e.StopPropagation();
            });
            SetOpen();
        }

        void SetOpen()
        {
            _more.style.display = _open ? DisplayStyle.Flex : DisplayStyle.None;
            Root.EnableInClassList("goal--open", _open);
        }

        public bool Open => _open;

        public void Hide() => Root.style.display = DisplayStyle.None;

        /// <summary>A met aim, shown in gold in place of the goal for a few seconds.</summary>
        public void AimMet(string id, double now) => Flash("aim met · " + (Aims.Def(id)?.Name ?? id), now);

        /// <summary>A gold line in place of the goal for a few seconds; several wait their turn.</summary>
        public void Flash(string text, double now)
        {
            if (_flash == null || now >= _flashUntil) { _flash = text; _flashUntil = now + 3; }
            else if (_flashes.Count < 4) _flashes.Enqueue(text);
        }

        /// <summary>The laws this universe runs under (era crossroads); empty hides the line.</summary>
        public void SetLaws(string laws)
        {
            _laws.text = string.IsNullOrEmpty(laws) ? "" : "laws · " + laws;
            _laws.style.display = string.IsNullOrEmpty(laws) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        /// <summary>The goal to show; aims null while they are not revealed yet.</summary>
        public void Refresh(Goal goal, Aims aims, double now)
        {
            Root.style.display = DisplayStyle.Flex;
            if (_flash != null && now >= _flashUntil)
            {
                _flash = _flashes.Count > 0 ? _flashes.Dequeue() : null;
                if (_flash != null) _flashUntil = now + 3;
            }
            bool flashing = _flash != null;
            Root.EnableInClassList("goal--flash", flashing);
            Root.EnableInClassList("goal--teach", goal.Teaching);
            if (goal.Key != _key)
            {
                _key = goal.Key;
                _newUntil = now + 0.9;
            }
            Root.EnableInClassList("goal--new", now < _newUntil);
            _tag.text = flashing ? "✦" : goal.Teaching ? $"{goal.StepNo}/{goal.Steps}" : "NEXT";
            _text.text = flashing ? _flash : goal.Text;
            _count.text = flashing ? "" : goal.Count ?? "";
            _count.style.display = !flashing && !string.IsNullOrEmpty(goal.Count) ? DisplayStyle.Flex : DisplayStyle.None;
            bool bar = !flashing && goal.Progress >= 0;
            _bar.style.opacity = bar ? 1 : 0;
            _fill.style.width = Length.Percent((float)(System.Math.Max(0, System.Math.Min(1, goal.Progress)) * 100));
            _why.text = goal.Why ?? "";
            _skip.style.display = goal.Teaching ? DisplayStyle.Flex : DisplayStyle.None;

            var picked = aims?.Picked;
            int n = picked?.Count ?? 0;
            while (_aimRows.Count < n)
            {
                var l = new Label();
                l.AddToClassList("goals-aim");
                l.pickingMode = PickingMode.Ignore;
                _aimRows.Add(l);
                _aimList.Add(l);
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
            _aimList.style.display = n > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
