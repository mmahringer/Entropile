using System;
using Entropile.Meta;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// The side slot (mockup 35): a Brief Universe on demand and the Trials, beside the main chain and never
    /// pausing it. Nothing waits here and nothing expires: there is no bank.
    /// </summary>
    public sealed class SideSlotSheet : Sheet
    {
        /// <summary>Open ("brief", null) or ("trial", id); the root starts it and shows the side view.</summary>
        public Action<string, string> Begin;
        /// <summary>Back into the side universe that is running.</summary>
        public Action Enter;
        public Action OpenAtlas;
        readonly Func<GameSession> _session;

        public SideSlotSheet(Func<GameSession> session) : base("Side slot", full: true) { _session = session; }

        public override void Refresh()
        {
            var s = _session();
            var side = s.Side;
            Body.Clear();
            Body.Add(El.Label("BESIDE THE MAIN CHAIN", "lab"));
            if (side == null) return;
            bool busy = side.Busy;

            var brief = El.Box("card", "side-card");
            brief.Add(El.Row(El.Label("Brief Universe", "side-title"), El.Label("SHORT", "chip")));
            brief.Add(El.Label("A small seeded universe at 10^120, Λ ×1.5. Fast, bright, hard to cool. Your main universe keeps falling meanwhile.", "sub", "sub--left"));
            var gifts = El.Box("chips");
            foreach (var g in new[] { "PALETTE FRAGMENT", "ATLAS ENTRY", "WITNESS MEMORY", "SOME CONSTANTS" }) gifts.Add(El.Label(g, "chip"));
            brief.Add(gifts);
            if (busy && side.Run.Kind == "brief") brief.Add(El.Button("Return to it", () => Enter?.Invoke(), "btn", "btn--pri"));
            else
            {
                var open = El.Button("Open one", () => Begin?.Invoke("brief", null), "btn", "btn--pri");
                open.SetEnabled(!busy && SideSlot.BriefOpen(s.Observatory.Count));
                brief.Add(open);
            }
            if (!SideSlot.BriefOpen(s.Observatory.Count)) brief.Add(El.Label("opens after the first Heat Death", "sub", "sub--left"));
            Body.Add(brief);

            Body.Add(El.Label("TRIALS", "lab", "set-head"));
            if (!SideSlot.TrialsOpen(s.State))
                Body.Add(El.Label("Trials open with Knotwork.", "sub", "sub--left"));
            else
                foreach (var t in side.Defs.Trials)
                {
                    var trial = t;
                    bool sealedAlready = side.Atlas.Seals.Contains(t.Id);
                    bool running = busy && side.Run.Kind == "trial" && side.Run.TrialId == t.Id;
                    Button act;
                    if (running) act = El.Button("RETURN", () => Enter?.Invoke(), "pill");
                    else
                    {
                        act = El.Button(sealedAlready ? "SEAL EARNED" : "OPEN", () => Begin?.Invoke("trial", trial.Id), "pill");
                        act.EnableInClassList("pill--gold", sealedAlready);
                        act.SetEnabled(!busy);
                    }
                    var text = El.Box("setting-text");
                    text.Add(El.Label(t.Name, "setting-title"));
                    text.Add(El.Label(t.Line, "setting-note"));
                    var row = El.Row(text, act);
                    row.AddToClassList("setting");
                    Body.Add(row);
                }

            var (found, total) = side.Found;
            Body.Add(El.Button($"Atlas · {found} of {total} found", () => OpenAtlas?.Invoke(), "btn", "btn--ghost"));
            Body.Add(El.Label("The side slot never moves the Cosmos. Nothing waits here, nothing expires.", "sub", "sub--left", "empty"));
        }
    }

    /// <summary>The Atlas (mockup 38): worlds, palettes, Witness memories and Trial seals the side slot gave. Permanent.</summary>
    public sealed class AtlasSheet : Sheet
    {
        static readonly string[] Tabs = { "Worlds", "Palettes", "Memories", "Seals" };
        readonly Func<GameSession> _session;
        int _tab;

        public AtlasSheet(Func<GameSession> session) : base("Atlas", full: true) { _session = session; }

        public override void Refresh()
        {
            var side = _session().Side;
            Body.Clear();
            if (side == null) return;
            var (found, total) = side.Found;
            Body.Add(El.Label($"{found} OF {total} FOUND", "lab"));
            Body.Add(El.Segmented(Tabs, _tab, k => { _tab = k; Refresh(); }));
            var grid = El.Box("atlas-grid");
            var d = side.Defs;
            var a = side.Atlas;
            switch (_tab)
            {
                case 0:
                    foreach (var w in d.Worlds) grid.Add(Cell(a.Worlds.Contains(w.Id) ? w.Name : null, w.Color));
                    break;
                case 1:
                    for (int i = 0; i < d.Palettes.Count; i++)
                    {
                        var p = d.Palettes[i];
                        bool done = i < side.PalettesComplete;
                        var cell = Cell(done ? p.Name : null, done ? p.Colors[0] : null);
                        if (!done && i == side.PalettesComplete)
                            cell.Add(El.Label($"{a.PaletteFragments % d.PaletteFragments} of {d.PaletteFragments}", "atlas-frag"));
                        grid.Add(cell);
                    }
                    break;
                case 2:
                    foreach (var m in d.Memories)
                        Body.Add(El.Label(a.Memories.Contains(m.Id) ? m.Text : "…", "obs-epitaph", "atlas-memory"));
                    break;
                case 3:
                    foreach (var t in d.Trials) grid.Add(Cell(a.Seals.Contains(t.Id) ? t.Name : null, a.Seals.Contains(t.Id) ? "#f2c46d" : null));
                    break;
            }
            Body.Add(grid);
        }

        static VisualElement Cell(string name, string color)
        {
            var c = El.Box("atlas-cell");
            if (name == null)
            {
                c.AddToClassList("atlas-cell--unknown");
                c.Add(El.Label("?", "atlas-q"));
                return c;
            }
            var glow = El.Box("atlas-glow");
            if (color != null && UnityEngine.ColorUtility.TryParseHtmlString(color, out var col)) glow.style.backgroundColor = col;
            c.Add(glow);
            c.Add(El.Label(name, "atlas-name"));
            return c;
        }
    }
}
