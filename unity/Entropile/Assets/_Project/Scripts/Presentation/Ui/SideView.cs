using System;
using Entropile.Core.Universe;
using Entropile.Meta;
using Entropile.PresentationLogic;
using Entropile.Services.Format;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// Inside a Brief Universe or a Trial (mockups 36–37): its own Sky, HUD and Cascade sheet in its own
    /// palette, and a chip that keeps the main chain in view and leads back to it. Leaving does not stop the
    /// side universe: it goes on unattended beside the main chain. When it ends, a one-line epitaph and what
    /// it gave.
    /// </summary>
    public sealed class SideView
    {
        public readonly VisualElement Root = El.Box("screen", "side");
        public readonly SkyElement Sky = new SkyElement(7);
        public readonly HudView Hud = new HudView();
        public readonly CascadeSheet Sheet = new CascadeSheet();
        public Action Leave;
        readonly Button _chip = El.Button("", null, "chip", "side-chip");
        readonly VisualElement _end = El.Box("side-end");
        readonly Label _endTitle = El.Label("", "title"), _endEpitaph = El.Label("", "epitaph"), _endGifts = El.Label("", "sub");

        public SideView()
        {
            Root.Add(Sky);
            Root.Add(Hud.Root);
            Hud.AttachOverlays(Root);
            Root.Add(Sheet.Root);
            _chip.clicked += () => Leave?.Invoke();
            Root.Add(_chip);
            _end.Add(_endTitle);
            _end.Add(_endEpitaph);
            _end.Add(_endGifts);
            _end.Add(El.Button("back to the main sky", () => Leave?.Invoke(), "btn", "btn--pri"));
            Root.Add(_end);
        }

        public bool Shown => Root.ClassListContains("screen--shown");

        public void Show(int seed)
        {
            Sky.NewUniverse(seed);
            _end.style.display = DisplayStyle.None;
            Root.AddToClassList("screen--shown");
            El.Enter(Root);
        }

        public void Hide() => Root.RemoveFromClassList("screen--shown");

        public void Tick(UniverseSim side, UniverseSim main, double dt, double now)
        {
            Sky.Tick(side, dt, now);
            Hud.Refresh(side, now);
            Sheet.Refresh(side);
            _chip.text = "main chain · " + (main != null ? NumberFormatter.Order(main.LogOrder, UiPrefs.Notation) : "between universes") + "  ‹ back";
        }

        /// <summary>The side universe ended while the player watched (mockup 37).</summary>
        public void Ended(SideResult r, SideSlotDefs defs)
        {
            _endTitle.text = r.Kind == "brief" ? "a brief universe ends" : "the trial ends";
            _endEpitaph.text = r.Epitaph;
            var gifts = new System.Collections.Generic.List<string> { "meaning " + NumberFormatter.Percent(r.Meaning) };
            if (r.Constants > 0) gifts.Add("constants " + NumberFormatter.ShortNumber(r.Constants));
            if (r.World != null) gifts.Add("a world for the Atlas: " + (defs.Worlds.Find(w => w.Id == r.World)?.Name ?? r.World));
            if (r.Palette != null) gifts.Add("a palette is complete: " + (defs.Palettes.Find(p => p.Id == r.Palette)?.Name ?? r.Palette));
            if (r.Memory != null) gifts.Add("a memory");
            if (r.Sealed) gifts.Add("a seal");
            _endGifts.text = string.Join("\n", gifts);
            _end.style.display = DisplayStyle.Flex;
        }
    }
}
