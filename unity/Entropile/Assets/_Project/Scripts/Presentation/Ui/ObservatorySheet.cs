using System;
using Entropile.Meta;
using Entropile.PresentationLogic;
using Entropile.Services.Format;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// The Observatory (mockups 33–34): every universe, permanent through every reset. Shaped universes
    /// in full, Ashfall grouped by the absence it ran in with its witnessed epitaph. Tapping a universe
    /// opens it. Sharing it as an image comes with the art pass.
    /// </summary>
    public sealed class ObservatorySheet : Sheet
    {
        static readonly string[] Filters = { "All", "Shaped", "Ashfall", "Brief", "Scars" };
        readonly Func<GameSession> _session;
        /// <summary>Local calendar date of the install day and the day index of "now".</summary>
        public Func<(DateTime installDay, int today)> Calendar = () => (DateTime.Today, 0);
        ObservatoryFilter _filter = ObservatoryFilter.All;
        UniverseRecord _open;
        const int MaxItems = 120;           // older universes stay in the save; the list shows the recent ones

        public ObservatorySheet(Func<GameSession> session) : base("Observatory", full: true) { _session = session; }

        public override void Refresh()
        {
            var s = _session();
            Body.Clear();
            if (_open != null) { Detail(_open); return; }
            int shaped = 0;
            foreach (var r in s.Observatory) if (r.Shaped && r.Kind == null) shaped++;
            Aside.text = "";
            Body.Add(El.Label($"{s.Observatory.Count} UNIVERSES · {shaped} SHAPED", "lab"));
            Body.Add(El.Segmented(Filters, (int)_filter, k => { _filter = (ObservatoryFilter)k; Refresh(); }));
            if (s.Observatory.Count == 0)
            {
                Body.Add(El.Label("Nothing has ended yet.", "sub", "sub--left", "empty"));
                return;
            }
            var (installDay, today) = Calendar();
            var sections = ObservatoryModel.Build(s.Observatory, _filter, installDay, today, s.Rules.Config.InstallT);
            int shown = 0;
            foreach (var sec in sections)
            {
                if (shown >= MaxItems) break;
                Body.Add(El.Label(sec.Heading.ToUpperInvariant(), "lab", "obs-head"));
                foreach (var it in sec.Items)
                {
                    if (shown++ >= MaxItems) break;
                    Body.Add(it.IsGroup ? Group(it) : Line(it.Universe));
                }
            }
        }

        VisualElement Line(UniverseRecord r)
        {
            var row = El.Box("obs-row");
            var dot = El.Box("obs-dot");
            dot.style.backgroundColor = Tint(r);
            row.Add(dot);
            var text = El.Box("obs-text");
            text.Add(El.Row(El.Label(ObservatoryModel.Title(r), "obs-title"), El.Label(NumberFormatter.Percent(r.Meaning), "obs-pct")));
            if (!string.IsNullOrEmpty(r.Epitaph)) text.Add(El.Label(r.Epitaph, "obs-epitaph"));
            if (r.NewScars > 0) text.Add(El.Label(r.NewScars == 1 ? "Scar" : $"{r.NewScars} Scars", "obs-scar"));
            row.Add(text);
            row.RegisterCallback<PointerUpEvent>(_ => { _open = r; Refresh(); });
            return row;
        }

        VisualElement Group(ObservatoryItem g)
        {
            var card = El.Box("card", "obs-group");
            card.Add(El.Row(El.Label(ObservatoryModel.GroupTitle(g), "obs-title"), El.Label("avg " + NumberFormatter.Percent(g.AverageMeaning), "obs-pct")));
            if (!string.IsNullOrEmpty(g.Witnessed.Epitaph)) card.Add(El.Label("witnessed: " + g.Witnessed.Epitaph, "obs-epitaph"));
            card.RegisterCallback<PointerUpEvent>(_ => { _open = g.Witnessed; Refresh(); });
            return card;
        }

        void Detail(UniverseRecord r)
        {
            Body.Add(El.Button("‹ Observatory", () => { _open = null; Refresh(); }, "back"));
            var dot = El.Box("obs-dot", "obs-dot--big");
            dot.style.backgroundColor = Tint(r);
            Body.Add(dot);
            Body.Add(El.Label(ObservatoryModel.Title(r).ToUpperInvariant(), "lab", "lab--gold"));
            Body.Add(El.Label(string.IsNullOrEmpty(r.Epitaph) ? "the Witness was not there." : r.Epitaph, "epitaph"));
            Body.Add(El.KeyValue("Meaning", new Label(NumberFormatter.Percent(r.Meaning))));
            Body.Add(El.KeyValue("Constants", new Label(NumberFormatter.ShortNumber(r.Constants))));
            Body.Add(El.KeyValue("Began at", new Label(NumberFormatter.Order(r.Size * 120, UiPrefs.Notation))));
            Body.Add(El.KeyValue("Scars", new Label(r.NewScars > 0 ? $"left {r.NewScars} · carried {r.Scars}" : $"carried {r.Scars}")));
            Body.Add(El.KeyValue("Extinctions", new Label(r.Extinctions.ToString())));
            Body.Add(El.KeyValue("Fever", new Label(r.Fever ? "reached" : "never")));
            Body.Add(El.KeyValue("Watched", new Label(r.Present ? "you were there" : "while you were away")));
        }

        /// <summary>A universe's colour: cool when clean, gold when rich, amber when it ran hot, red when it scarred.</summary>
        static UnityEngine.Color Tint(UniverseRecord r) =>
            r.NewScars > 0 ? Palette.Amber : r.Fever ? Palette.Gold : r.Meaning >= 1.2 ? Palette.Life : r.Shaped ? Palette.Star : Palette.Blue;

        public void ShowClosed()
        {
            _open = null;
            Show();
        }
    }
}
