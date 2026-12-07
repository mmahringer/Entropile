using System;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>Small factories so the code-built screens read like their mockups.</summary>
    public static class El
    {
        public static Label Label(string text, params string[] classes)
        {
            var l = new Label(text);
            foreach (var c in classes) l.AddToClassList(c);
            return l;
        }

        public static Button Button(string text, Action onClick, params string[] classes)
        {
            var b = new Button { text = text };
            foreach (var c in classes) b.AddToClassList(c);
            if (onClick != null) b.clicked += onClick;
            return b;
        }

        public static VisualElement Box(params string[] classes)
        {
            var v = new VisualElement();
            foreach (var c in classes) v.AddToClassList(c);
            return v;
        }

        public static VisualElement Row(params VisualElement[] children)
        {
            var v = Box("row");
            foreach (var c in children) v.Add(c);
            return v;
        }

        /// <summary>A label / value line of a detail sheet (mockup 32: "Tuning steps   9 → 8").</summary>
        public static VisualElement KeyValue(string key, Label value)
        {
            value.AddToClassList("kv-value");
            var r = Row(Label(key, "kv-key"), value);
            r.AddToClassList("kv");
            return r;
        }
    }

    /// <summary>
    /// A full-height sheet over the Sky (mockups 11, 45): grab handle and title on top, closes on the handle
    /// or "close". The Sky keeps running behind it; the Witness stays quiet while it is open.
    /// </summary>
    public class Sheet
    {
        public readonly VisualElement Root = El.Box("panel");
        public readonly VisualElement Body = El.Box("panel-body");
        public Action Closed;
        protected readonly Label Title, Aside;

        public Sheet(string title)
        {
            var grab = El.Box("grab");
            grab.RegisterCallback<PointerUpEvent>(_ => Hide());
            Root.Add(grab);
            Title = El.Label(title, "panel-title");
            Aside = El.Label("", "panel-aside");
            var head = El.Row(Title, Aside);
            head.AddToClassList("panel-head");
            Root.Add(head);
            var scroll = new ScrollView();
            scroll.AddToClassList("panel-scroll");
            scroll.Add(Body);
            Root.Add(scroll);
            Root.Add(El.Button("close", Hide, "btn", "btn--ghost", "panel-close"));
        }

        public bool Shown => Root.ClassListContains("panel--shown");

        public void Show()
        {
            Refresh();
            Root.AddToClassList("panel--shown");
        }

        public void Hide()
        {
            if (!Shown) return;
            Root.RemoveFromClassList("panel--shown");
            Closed?.Invoke();
        }

        /// <summary>Rebuilds the body from the current state; called on Show and after every command.</summary>
        public virtual void Refresh() { }
    }
}
