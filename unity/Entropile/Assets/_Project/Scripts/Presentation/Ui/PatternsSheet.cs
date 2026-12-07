using System;
using System.Collections.Generic;
using Entropile.Core.Universe;
using Entropile.Meta;
using Entropile.PresentationLogic;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// Weave Patterns (mockup 11): saved weaves with Apply, and "Save the current weave". Patterns are
    /// permanent (concept 5.12). Applying costs the Tension of its Threads, like weaving by hand.
    /// </summary>
    public sealed class PatternsSheet : Sheet
    {
        /// <summary>The root applies the commands to the running universe.</summary>
        public Action<List<Command>> Apply;
        public Action<string> Note;
        Func<GameSession> _session;

        public PatternsSheet(Func<GameSession> session) : base("Patterns") { _session = session; }

        public override void Refresh()
        {
            var s = _session();
            var patterns = s.Patterns;
            var sim = s.Current;
            Aside.text = $"{patterns.Count} of {PatternBook.Capacity} saved";
            Body.Clear();
            Body.Add(El.Label("Tap Apply to weave a saved pattern again. It costs the Tension of its Threads.", "sub", "sub--left"));
            if (patterns.Count == 0)
                Body.Add(El.Label("Nothing saved yet. Weave something worth keeping, then save it here.", "sub", "sub--left", "empty"));
            foreach (var p in patterns)
            {
                var pattern = p;
                var card = El.Box("card", "pattern");
                card.Add(new PatternGlyph(pattern));
                var text = El.Box("pattern-text");
                text.Add(El.Label(pattern.Name, "pattern-name"));
                text.Add(El.Label(PatternBook.Describe(pattern), "pattern-desc"));
                int knotT = sim?.Params.KnotTension ?? 3;
                text.Add(El.Label($"{PatternBook.TensionCost(pattern, knotT)} Tension · {PatternBook.Character(pattern)}", "pattern-meta"));
                card.Add(text);
                var col = El.Box("pattern-actions");
                var apply = El.Button("Apply", () => DoApply(pattern), "buy");
                apply.SetEnabled(sim != null && !sim.Ended);
                col.Add(apply);
                col.Add(El.Button("forget", () => { patterns.Remove(pattern); Refresh(); }, "link"));
                card.Add(col);
                Body.Add(card);
            }
            var save = El.Button("Save the current weave", SaveCurrent, "btn", "btn--ghost");
            save.SetEnabled(sim != null && patterns.Count < PatternBook.Capacity && (sim.Threads.Count > 0 || sim.KnotCount > 0));
            Body.Add(save);
        }

        void DoApply(WeavePattern p)
        {
            var sim = _session().Current;
            if (sim == null) return;
            var cmds = PatternBook.Plan(p, sim.LiveTiers(), sim.Tension, sim.Params.KnotTension, sim.HasKnots, out bool partial);
            if (cmds.Count == 0) { Note?.Invoke("not enough tension yet"); return; }
            Apply?.Invoke(cmds);
            if (partial) Note?.Invoke("part of it. the rest wants more tension");
            Hide();
        }

        void SaveCurrent()
        {
            var s = _session();
            if (s.Current == null || s.Patterns.Count >= PatternBook.Capacity) return;
            var p = PatternBook.Capture(s.Current.Threads, s.Current.KnotCount, s.Patterns);
            if (p != null) s.Patterns.Add(p);
            Refresh();
        }
    }

    /// <summary>A small drawing of a pattern's Threads (mockup 11, left of each card).</summary>
    public sealed class PatternGlyph : VisualElement
    {
        readonly WeavePattern _p;

        public PatternGlyph(WeavePattern p)
        {
            _p = p;
            AddToClassList("pattern-glyph");
            generateVisualContent += Draw;
        }

        void Draw(MeshGenerationContext ctx)
        {
            var r = contentRect;
            if (r.width <= 0 || _p.Chains.Count == 0) return;
            var g = ctx.painter2D;
            g.lineWidth = 2f;
            int n = _p.Chains.Count;
            for (int i = 0; i < n; i++)
            {
                var ch = _p.Chains[i];
                g.strokeColor = PatternBook.Character(_p) == "hot" ? Palette.Amber : Palette.Gold;
                g.BeginPath();
                for (int k = 0; k < ch.Length; k++)
                {
                    float x = r.width * (0.12f + 0.76f * (n == 1 ? k / (float)Math.Max(1, ch.Length - 1) : (i + k / (float)Math.Max(1, ch.Length - 1)) / n));
                    float y = r.height * (0.8f - 0.6f * ((int)ch[k] / 4f));
                    if (k == 0) g.MoveTo(new UnityEngine.Vector2(x, y)); else g.LineTo(new UnityEngine.Vector2(x, y));
                }
                g.Stroke();
            }
        }
    }
}
