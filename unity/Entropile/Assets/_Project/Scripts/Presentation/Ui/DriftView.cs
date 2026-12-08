using System;
using System.Collections.Generic;
using Entropile.Core.Universe;
using Entropile.PresentationLogic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// PROVISIONAL drifting light (docs/UX_Gameplay_Improvements.md, step 2): a light crosses the Sky while the player
    /// is present; drag it into a node and that tier glows (+capture above the cap for a while). Lies over the Sky with
    /// the Sky's size; only the light itself takes a touch, so weaving everywhere else is untouched. Draws the light,
    /// its tail, the drag line, and a gold halo on every node of a glowing tier.
    /// </summary>
    public sealed class DriftView : VisualElement
    {
        /// <summary>Released over a node: guide the light into its tier.</summary>
        public Action<Form, Vector2> Guided;
        public Action Touched;
        /// <summary>How far the Sky's bodies sway off their places (SkyElement.Sway): halos and the catch follow them.</summary>
        public Func<Vector2> Sway;

        readonly VisualElement _handle = new VisualElement();
        readonly Label _note = new Label(), _hint = new Label("drag the light into a star");
        /// <summary>The hint under the light, until the player has guided a few.</summary>
        public bool ShowHint = true;
        const float HandleSize = 76;
        Func<IReadOnlyList<SkyNode>> _nodes;
        UniverseSim _sim;
        int _count;                     // drifts seen this universe: seeds each path
        bool _wasOpen, _dragging, _shown;
        Vector2 _light, _finger;
        double _clock, _noteUntil;
        Vector2 _noteAt;

        public DriftView(Func<IReadOnlyList<SkyNode>> nodes)
        {
            _nodes = nodes;
            AddToClassList("drift-layer");
            pickingMode = PickingMode.Ignore;
            generateVisualContent = Draw;
            _handle.AddToClassList("drift-handle");
            _handle.style.display = DisplayStyle.None;
            _handle.RegisterCallback<PointerDownEvent>(OnDown);
            _handle.RegisterCallback<PointerMoveEvent>(OnMove);
            _handle.RegisterCallback<PointerUpEvent>(OnUp);
            Add(_handle);
            _note.AddToClassList("drift-note");
            _note.pickingMode = PickingMode.Ignore;
            _note.style.opacity = 0;
            Add(_note);
            _hint.AddToClassList("drift-hint");
            _hint.pickingMode = PickingMode.Ignore;
            Add(_hint);
        }

        public void NewUniverse() { _count = 0; _wasOpen = false; _dragging = false; }

        /// <summary>Per frame. <paramref name="show"/> is false while a sheet or screen covers the Sky.</summary>
        public void Tick(UniverseSim sim, double clock, bool show)
        {
            _sim = sim;
            _clock = clock;
            bool open = show && sim != null && !sim.Ended && sim.DriftOpen;
            if (sim != null && sim.DriftOpen && !_wasOpen) _count++;
            _wasOpen = sim != null && sim.DriftOpen;
            if (!open) _dragging = false;
            float w = contentRect.width, h = contentRect.height;
            if (open && !_dragging)
            {
                double u = sim.Params.DriftLife > 0 ? sim.DriftAge / sim.Params.DriftLife : 0;
                var (x, y) = Drift.At(_count, u);
                _light = new Vector2((float)(x * w), (float)(y * h));
            }
            if (_dragging) _light = _finger;
            _shown = open;
            _handle.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;
            _handle.style.left = _light.x - HandleSize / 2;
            _handle.style.top = _light.y - HandleSize / 2;
            _hint.style.display = open && ShowHint && !_dragging ? DisplayStyle.Flex : DisplayStyle.None;
            _hint.style.left = _light.x - 100;
            _hint.style.top = _light.y + 26;
            _note.style.opacity = clock < _noteUntil ? 1 : 0;
            _note.style.left = _noteAt.x - 90;
            _note.style.top = _noteAt.y - 52 - (float)(14 * Math.Max(0, 1 - (_noteUntil - clock) / 2.5));
            MarkDirtyRepaint();
        }

        /// <summary>A guided light took: "+6 % capture · 90 s" over the node.</summary>
        public void Took(Vector2 at, string text)
        {
            _noteAt = at;
            _note.text = text;
            _noteUntil = _clock + 2.5;
        }

        void OnDown(PointerDownEvent e)
        {
            Touched?.Invoke();
            _dragging = true;
            _finger = _light;
            _handle.CapturePointer(e.pointerId);
            e.StopPropagation();
        }

        void OnMove(PointerMoveEvent e)
        {
            if (!_dragging) return;
            // the handle follows the finger, so the finger sits at local (HandleSize/2, HandleSize/2) plus the move
            _finger += new Vector2(e.localPosition.x - HandleSize / 2, e.localPosition.y - HandleSize / 2);
            _light = _finger;
            _handle.style.left = _light.x - HandleSize / 2;
            _handle.style.top = _light.y - HandleSize / 2;
            e.StopPropagation();
        }

        void OnUp(PointerUpEvent e)
        {
            _handle.ReleasePointer(e.pointerId);
            e.StopPropagation();
            if (!_dragging) return;
            _dragging = false;
            float unit = contentRect.width / 430f;
            var nodes = _nodes?.Invoke();
            var sway = Sway?.Invoke() ?? Vector2.zero;          // the bodies may hang a little off their places
            var target = nodes == null ? null : Drift.Target(_finger.x - sway.x, _finger.y - sway.y, nodes, contentRect.width, contentRect.height, Drift.CatchRadius * unit);
            if (target != null) Guided?.Invoke(target.Tier, new Vector2((float)(target.X * contentRect.width) + sway.x, (float)(target.Y * contentRect.height) + sway.y));
        }

        void Draw(MeshGenerationContext ctx)
        {
            var p = ctx.painter2D;
            float w = contentRect.width, h = contentRect.height;
            if (p == null || w <= 0 || _sim == null) return;
            float unit = w / 430f;
            float pulse = 0.5f + 0.5f * Mathf.Sin((float)(_clock * 3.2));

            // glowing tiers: a gold halo on each of their nodes
            var nodes = _nodes?.Invoke();
            var sw = Sway?.Invoke() ?? Vector2.zero;
            if (nodes != null)
                foreach (var n in nodes)
                {
                    double left = _sim.GlowLeft(n.Tier);
                    if (left <= 0 || n.Leaving) continue;
                    float fade = (float)Math.Min(1, left / 10);
                    var c = new Vector2((float)(n.X * w) + sw.x, (float)(n.Y * h) + sw.y);
                    p.strokeColor = new Color(0.95f, 0.77f, 0.43f, (0.25f + 0.3f * pulse) * fade);
                    p.lineWidth = 2.5f * unit;
                    p.BeginPath();
                    p.Arc(c, (26 + 4 * pulse) * unit, Angle.Degrees(0f), Angle.Degrees(360f));
                    p.Stroke();
                }

            if (!_shown) return;
            // tail: fading dots behind the light along its path
            double u = _sim.Params.DriftLife > 0 ? _sim.DriftAge / _sim.Params.DriftLife : 0;
            if (!_dragging)
                for (int i = 1; i <= 7; i++)
                {
                    var (tx, ty) = Drift.At(_count, u - i * 0.012);
                    p.fillColor = new Color(1f, 0.93f, 0.78f, 0.35f * (1 - i / 8f));
                    p.BeginPath();
                    p.Arc(new Vector2((float)(tx * w), (float)(ty * h)), (5 - i * 0.5f) * unit, Angle.Degrees(0f), Angle.Degrees(360f));
                    p.Fill();
                }
            p.fillColor = new Color(1f, 0.86f, 0.55f, 0.16f + 0.1f * pulse);
            p.BeginPath();
            p.Arc(_light, (22 + 6 * pulse) * unit, Angle.Degrees(0f), Angle.Degrees(360f));
            p.Fill();
            p.fillColor = new Color(1f, 0.97f, 0.88f, 0.95f);
            p.BeginPath();
            p.Arc(_light, 6.5f * unit, Angle.Degrees(0f), Angle.Degrees(360f));
            p.Fill();
        }
    }
}
