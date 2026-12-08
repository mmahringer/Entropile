using System;
using System.Collections.Generic;
using Entropile.Meta;
using Entropile.PresentationLogic;
using Entropile.Services.Format;
using UnityEngine;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// The Invariants (mockups 31–32): the inscribed laws as a constellation, gold when inscribed,
    /// outlined when affordable, faint when ahead. Tapping a star opens its sheet with both costs of
    /// inscribing: fewer tuning steps now, a larger universe from the next Big Bang on. An Invariant the
    /// budget does not cover yet can be picked as the next one; it is inscribed while away once affordable.
    /// </summary>
    public sealed class InvariantsView
    {
        public readonly VisualElement Root = El.Box("screen", "invariants");
        public Action Closed;
        public Func<string, bool> Inscribe;
        public Func<string, bool> Queue;
        /// <summary>The unlock offer (fake door in the closed test), for an Invariant beyond the free tier.</summary>
        public Action OfferTapped;
        /// <summary>The store is a fake door (closed test). Otherwise the locked action buys the unlock.</summary>
        public bool FakeDoor = true;
        public string OfferLabel = "The Long Dark";

        readonly Label _head = El.Label("", "lab"), _size = El.Label("", "sub", "sub--left");
        readonly Constellation _sky;
        readonly VisualElement _detail = El.Box("detail");
        readonly Label _name = El.Label("", "detail-name"), _stage = El.Label("", "lab", "lab--gold"),
                       _line = El.Label("", "sub", "sub--left"), _effect = El.Label("", "sub", "sub--left");
        readonly Label _cost = new Label(), _steps = new Label(), _universe = new Label(), _holds = new Label();
        readonly Button _act = El.Button("", null, "btn", "btn--gold");
        GameSession _session;
        List<InvariantEntry> _entries;
        InvariantEntry _selected;

        public InvariantsView()
        {
            Root.Add(El.Button("‹ the sky", Hide, "back"));
            Root.Add(_head);
            Root.Add(El.Label("Invariants", "title", "title--left"));
            Root.Add(_size);
            _sky = new Constellation { Picked = Select };
            Root.Add(_sky);
            _detail.Add(El.Box("grab"));
            _detail.Add(_stage);
            _detail.Add(_name);
            _detail.Add(_effect);
            _detail.Add(_line);
            _detail.Add(El.KeyValue("Cost", _cost));
            _detail.Add(El.KeyValue("Tuning steps", _steps));
            _detail.Add(El.KeyValue("Universe size", _universe));
            _detail.Add(El.KeyValue("Holds in", _holds));
            _act.clicked += Act;
            _detail.Add(_act);
            Root.Add(_detail);
        }

        public bool Shown => Root.ClassListContains("screen--shown");

        public void Show(GameSession session)
        {
            _session = session;
            _selected = null;
            Refresh();
            Root.AddToClassList("screen--shown");
            El.Enter(Root);
        }

        public void Hide()
        {
            if (!Shown) return;
            Root.RemoveFromClassList("screen--shown");
            Closed?.Invoke();
        }

        void Refresh()
        {
            var s = _session.State;
            _entries = InvariantsModel.Build(_session.Rules, s);
            _head.text = $"CONSTANTS {NumberFormatter.ShortNumber(s.Budget)} · {s.Inscribed.Count} INSCRIBED";
            _size.text = "Universes now begin at " + NumberFormatter.Order(InvariantsModel.StartOrder(_session.Rules, s), UiPrefs.Notation);
            if (s.FirstLaw != null)
            {
                _size.text += "\nThe first law: " + FinaleText.Sentence(s.FirstLaw);
                double carry = _session.Rules.FirstLawCarry(s);
                if (carry > 0) _size.text += $"\nEvery universe begins with {NumberFormatter.Percent(carry)} Meaning: what the last universe left.";
            }
            if (_selected != null) _selected = _entries.Find(e => e.Name == _selected.Name);
            _selected ??= InvariantsModel.Focus(_entries);
            _sky.Set(_entries, _selected);
            ShowDetail();
        }

        void Select(InvariantEntry e)
        {
            _selected = e;
            _sky.Set(_entries, _selected);
            ShowDetail();
        }

        void ShowDetail()
        {
            var e = _selected;
            _detail.style.display = e == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (e == null) return;
            var s = _session.State;
            var pv = InvariantsModel.Preview(_session.Rules, s, e);
            _stage.text = (e.Echo ? "ECHO · " : "") + (e.Stage > 0 ? $"INVARIANT · STAGE {e.Stage}" : "INVARIANT");
            _name.text = e.Name;
            _effect.text = e.Effect.Length > 0 ? char.ToUpperInvariant(e.Effect[0]) + e.Effect.Substring(1) + "." : "";
            _line.text = e.Line;
            _cost.text = NumberFormatter.ShortNumber(e.Cost);
            bool inscribed = e.Status == InvariantStatus.Inscribed;
            _steps.text = inscribed ? "—" : $"{Steps(pv.StepsBefore)} → {Steps(pv.StepsAfter)}";
            _universe.text = inscribed ? "—" : $"{NumberFormatter.Order(pv.SizeBefore, UiPrefs.Notation)} → {NumberFormatter.Order(pv.SizeAfter, UiPrefs.Notation)}";
            _holds.text = inscribed ? "every universe" : "every universe from the next Big Bang";
            _act.SetEnabled(true);
            _act.RemoveFromClassList("btn--ghost");
            switch (e.Status)
            {
                case InvariantStatus.Inscribed:
                    _act.text = "inscribed";
                    _act.SetEnabled(false);
                    break;
                case InvariantStatus.Affordable:
                    _act.text = "Inscribe forever";
                    break;
                case InvariantStatus.Ahead:
                    _act.AddToClassList("btn--ghost");
                    _act.text = e.Queued ? "next · inscribed while you are away (tap to clear)" : "make it the next one";
                    break;
                case InvariantStatus.Locked:
                    _act.AddToClassList("btn--ghost");
                    _act.text = FakeDoor ? "the whole of the law · coming soon" : OfferLabel;
                    break;
            }
        }

        static string Steps(double t) => t.ToString(Math.Abs(t - Math.Round(t)) < 1e-9 ? "0" : "0.0", System.Globalization.CultureInfo.InvariantCulture);

        void Act()
        {
            var e = _selected;
            if (e == null) return;
            switch (e.Status)
            {
                case InvariantStatus.Affordable: Inscribe?.Invoke(e.Name); break;
                case InvariantStatus.Ahead: Queue?.Invoke(e.Queued ? null : e.Name); break;
                case InvariantStatus.Locked:
                    OfferTapped?.Invoke();
                    if (!FakeDoor) break;
                    _act.text = "noted. it will come.";
                    _act.SetEnabled(false);
                    return;
                default: return;
            }
            Refresh();
        }

        /// <summary>The constellation: lines drawn with Painter2D, stars as small elements with their names.</summary>
        sealed class Constellation : VisualElement
        {
            public Action<InvariantEntry> Picked;
            List<InvariantEntry> _entries = new List<InvariantEntry>();

            public Constellation()
            {
                AddToClassList("constellation");
                generateVisualContent += Draw;
            }

            // inset so the names fit inside the box
            static float Px(double x) => (float)(0.10 + 0.80 * x);
            static float Py(double y) => (float)(0.04 + 0.88 * y);

            public void Set(List<InvariantEntry> entries, InvariantEntry selected)
            {
                _entries = entries;
                Clear();
                foreach (var e in entries)
                {
                    var entry = e;
                    var star = El.Box("cstar", "cstar--" + e.Status.ToString().ToLowerInvariant());
                    star.EnableInClassList("cstar--queued", e.Queued);
                    star.EnableInClassList("cstar--selected", e == selected);
                    star.style.position = Position.Absolute;
                    star.style.left = Length.Percent(Px(e.X) * 100);
                    star.style.top = Length.Percent(Py(e.Y) * 100);
                    star.Add(El.Box("cstar-dot"));
                    star.Add(El.Label(e.Name, "cstar-name"));
                    star.RegisterCallback<PointerUpEvent>(_ => Picked?.Invoke(entry));
                    Add(star);
                }
                MarkDirtyRepaint();
            }

            void Draw(MeshGenerationContext ctx)
            {
                var r = contentRect;
                if (r.width <= 0) return;
                var g = ctx.painter2D;
                g.lineWidth = 1.2f;
                foreach (var (a, b) in InvariantsModel.Edges)
                {
                    var ea = _entries.Find(e => e.Name == a);
                    var eb = _entries.Find(e => e.Name == b);
                    if (ea == null || eb == null) continue;
                    bool lit = ea.Status == InvariantStatus.Inscribed && eb.Status == InvariantStatus.Inscribed;
                    g.strokeColor = lit ? Palette.WithAlpha(Palette.Gold, 0.6f) : Palette.WithAlpha(Palette.Faint, 0.6f);
                    g.BeginPath();
                    g.MoveTo(new Vector2(Px(ea.X) * r.width, Py(ea.Y) * r.height));
                    g.LineTo(new Vector2(Px(eb.X) * r.width, Py(eb.Y) * r.height));
                    g.Stroke();
                }
            }
        }
    }
}
