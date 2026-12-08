using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>The places the dock and the menu open (mockups 06, 45).</summary>
    public enum Place { Invariants, Patterns, Observatory, SideSlot, Menu, Settings, Atlas, Store }

    /// <summary>
    /// The dock under the Cascade sheet (mockup 06, a design proposal of the mockups): Invariants, Patterns,
    /// Observatory, Side slot, Menu. Entries appear as the journey unlocks them (implementation concept 4).
    /// </summary>
    public sealed class Dock
    {
        public readonly VisualElement Root = El.Box("dock");
        public Action<Place> Open;
        readonly Dictionary<Place, Button> _buttons = new Dictionary<Place, Button>();

        public static readonly (Place place, string label)[] Entries =
        {
            (Place.Invariants, "Invariants"), (Place.Patterns, "Patterns"), (Place.Observatory, "Observatory"),
            (Place.SideSlot, "Side slot"), (Place.Menu, "Menu"),
        };

        public Dock()
        {
            foreach (var (place, label) in Entries)
            {
                var p = place;
                // an icon (Lucide, docs/third-party) over a small label; the button itself carries no text
                var b = El.Button("", () => Open?.Invoke(p), "dock-item");
                var icon = El.Box("dock-icon", "dock-icon--" + p.ToString().ToLowerInvariant());
                var text = El.Label(label, "dock-label");
                icon.pickingMode = text.pickingMode = PickingMode.Ignore;
                b.Add(icon);
                b.Add(text);
                _buttons[p] = b;
                Root.Add(b);
            }
        }

        public void SetAvailable(Place p, bool available)
        {
            if (_buttons.TryGetValue(p, out var b)) b.style.display = available ? DisplayStyle.Flex : DisplayStyle.None;
        }

        /// <summary>A soft mark on an entry with something new (an affordable Invariant, a ready Brief Universe).</summary>
        public void SetLit(Place p, bool lit)
        {
            if (_buttons.TryGetValue(p, out var b)) b.EnableInClassList("dock-item--lit", lit);
        }
    }
}
