using System;
using Entropile.Meta;
using Entropile.PresentationLogic;
using Entropile.Services.Format;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// The menu (mockup 45): the sheet pulled to full height, every place in the game as a tile in thumb
    /// reach, and Clarity once the Braid has given it a name (concept 5.14, stage 5).
    /// </summary>
    public sealed class MenuSheet : Sheet
    {
        public Action<Place> Open;
        public Action ShowCascade;
        /// <summary>Shows the first-run guide again, from the first card.</summary>
        public Action ShowGuide;
        /// <summary>Whether a place is open yet (the same rule as the dock).</summary>
        public Func<Place, bool> Available = _ => true;
        /// <summary>Clarity 0..1 of the current Cosmos.</summary>
        public Func<double> Clarity = () => 0;
        readonly Func<GameSession> _session;

        public MenuSheet(Func<GameSession> session) : base("") { _session = session; }

        public override void Refresh()
        {
            var s = _session();
            var st = s.State;
            var sim = s.Current;
            Body.Clear();
            var grid = El.Box("tiles");
            string order = sim != null ? NumberFormatter.Order(sim.LogOrder, UiPrefs.Notation) : "between universes";
            Tile(grid, "The Sky", $"Universe {st.Universes.Count + 1} · {order}", Hide, current: true);
            Tile(grid, "The Cascade", "Forms, Light, the fall", () => { Hide(); ShowCascade?.Invoke(); });
            AddPlace(grid, Place.Invariants, "Invariants", $"{st.Inscribed.Count} inscribed");
            AddPlace(grid, Place.Patterns, "Patterns", $"{s.Patterns.Count} saved");
            AddPlace(grid, Place.Observatory, "Observatory", $"{s.Observatory.Count} universes");
            AddPlace(grid, Place.SideSlot, "Side slot", "Brief Universes, Trials");
            AddPlace(grid, Place.Atlas, "Atlas", "what the side slot gave");
            AddPlace(grid, Place.Settings, "Settings", "notation, Witness, sound");
            AddPlace(grid, Place.Store, "Store", "no ads · what is never sold");
            Tile(grid, "Guide", "the first steps again", () => { Hide(); ShowGuide?.Invoke(); });
            Body.Add(grid);

            if (st.Inscribed.Contains("Braid"))
            {
                double c = Clarity();
                var card = El.Box("card", "clarity");
                card.Add(El.Row(El.Label("CLARITY", "lab"), El.Label(NumberFormatter.Percent(c), "clarity-pct")));
                var bar = El.Box("bar");
                var fill = El.Box("bar-fill", "bar-fill--gold");
                fill.style.width = Length.Percent((float)Math.Min(100, c * 100));
                bar.Add(fill);
                card.Add(bar);
                card.Add(El.Label("how well it remembers you", "sub", "sub--left"));
                Body.Add(card);
            }
        }

        void AddPlace(VisualElement grid, Place p, string title, string sub)
        {
            if (!Available(p)) return;
            Tile(grid, title, sub, () => { Hide(); Open?.Invoke(p); });
        }

        static void Tile(VisualElement grid, string title, string sub, Action onTap, bool current = false)
        {
            var t = El.Box("tile");
            t.EnableInClassList("tile--current", current);
            t.Add(El.Label(title, "tile-title"));
            t.Add(El.Label(sub, "tile-sub"));
            t.RegisterCallback<PointerUpEvent>(_ => onTap());
            grid.Add(t);
        }
    }
}
