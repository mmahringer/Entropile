using System;
using System.Collections.Generic;
using System.Globalization;
using Entropile.Core.Universe;
using Entropile.Meta;
using Entropile.PresentationLogic;
using Entropile.Services.Format;
using UnityEngine;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// "Your universe": what the player built in the running universe, to look at with some pride. The Meaning
    /// so far against the best and the last universe, its curve over the Epochs, the Forms per tier (and how many
    /// by hand), Threads, Knots, the Light it earns. Opened by tapping the Meaning number. Presentation only.
    /// </summary>
    public sealed class CreationSheet : Sheet
    {
        readonly Func<GameSession> _session;
        readonly Func<CreationLog> _log;
        readonly VisualElement _curve = new VisualElement();
        List<double> _points = new List<double>();
        double _best, _now;

        public CreationSheet(Func<GameSession> session, Func<CreationLog> log) : base("Your universe")
        {
            _session = session;
            _log = log;
            _curve.AddToClassList("creation-curve");
            _curve.generateVisualContent += DrawCurve;
        }

        public override void Refresh()
        {
            var s = _session();
            var sim = s?.Current;
            var log = _log();
            Body.Clear();
            if (sim == null || log == null)
            {
                Body.Add(El.Label("Nothing is running.", "sub", "sub--left", "empty"));
                return;
            }
            _now = sim.MeaningSoFar;
            double best = 0, last = double.NaN;
            int number = 0;
            foreach (var r in s.State.Universes)
            {
                if (r.Kind != null) continue;
                best = Math.Max(best, r.Meaning);
                last = r.Meaning;
                number++;
            }
            _best = best;
            Aside.text = "UNIVERSE " + (number + 1).ToString(CultureInfo.InvariantCulture);

            Body.Add(El.Label(Pct(_now), "creation-big"));
            string compare = number == 0 ? "meaning so far · your first universe"
                : _now > best ? "meaning so far · beyond every universe before"
                : "meaning so far · best " + Pct(best) + " · last " + Pct(last);
            Body.Add(El.Label(compare, "lab", "creation-compare"));

            _points = new List<double>(log.MeaningByEpoch) { _now };
            Body.Add(_curve);
            _curve.MarkDirtyRepaint();
            Body.Add(El.Label("EPOCH 120  →  " + Math.Ceiling(sim.Epoch).ToString("0", CultureInfo.InvariantCulture), "lab", "creation-axis"));

            Body.Add(El.Label("WHAT YOU BUILT", "lab", "creation-head"));
            var tiers = sim.LiveTiers();
            foreach (var f in new[] { Form.RD, Form.R, Form.SN, Form.BH }) if (sim.FormsOf(f) >= 0.5 && !tiers.Contains(f)) tiers.Add(f);
            foreach (var f in tiers)
            {
                int have = (int)Math.Round(sim.FormsOf(f));
                int hand = log.Bought[(int)f];
                var row = El.Box("creation-row");
                var dot = El.Box("creation-dot");
                dot.style.backgroundColor = Palette.Tier(f);
                row.Add(dot);
                row.Add(El.Label(Eras.TierName(f), "creation-name"));
                row.Add(El.Label(have.ToString(CultureInfo.InvariantCulture), "creation-value"));
                row.Add(El.Label(hand > 0 ? hand + " by your hand" : "", "creation-note"));
                Body.Add(row);
            }

            Body.Add(El.Label("WHAT YOU WOVE", "lab", "creation-head"));
            Body.Add(El.KeyValue("Threads by hand", El.Label(log.Woven.ToString(CultureInfo.InvariantCulture))));
            if (log.LongestChain > 0) Body.Add(El.KeyValue("Longest chain", El.Label(log.LongestChain + " tiers")));
            if (sim.HasKnots) Body.Add(El.KeyValue("Knots tied", El.Label(log.Knots.ToString(CultureInfo.InvariantCulture))));
            Body.Add(El.KeyValue("Threads holding now", El.Label(sim.Threads.Count.ToString(CultureInfo.InvariantCulture))));

            Body.Add(El.Label("LIGHT", "lab", "creation-head"));
            Body.Add(El.KeyValue("Earning now", El.Label("+" + NumberFormatter.Fine(sim.LightRate) + " /s")));
            Body.Add(El.KeyValue("Brightest", El.Label("+" + NumberFormatter.Fine(log.PeakLightRate) + " /s")));
            if (log.Stirs > 0) Body.Add(El.KeyValue("Stirred by touch", El.Label(log.Stirs + " × · +" + NumberFormatter.Fine(log.StirLight))));
            if (log.AutoBought > 0) Body.Add(El.KeyValue("Self-Organization", El.Label(log.AutoBought + " Forms")));
        }

        static string Pct(double share) => (share * 100).ToString("0.0", CultureInfo.InvariantCulture) + " %";

        void DrawCurve(MeshGenerationContext ctx)
        {
            var p = ctx.painter2D;
            float w = _curve.contentRect.width, h = _curve.contentRect.height;
            if (w <= 0 || h <= 0 || _points.Count == 0) return;
            double top = Math.Max(0.05, Math.Max(_best, _now) * 1.15);
            Vector2 At(int i, double v) => new Vector2(w * (i + 1) / 120f, h - (float)(v / top) * h);

            // the best universe so far, a faint line to pass
            if (_best > 0)
            {
                float y = h - (float)(_best / top) * h;
                p.strokeColor = Palette.WithAlpha(Palette.Mute, 0.5f);
                p.lineWidth = 1f;
                for (float x = 0; x < w; x += 10) { p.BeginPath(); p.MoveTo(new Vector2(x, y)); p.LineTo(new Vector2(Mathf.Min(w, x + 5), y)); p.Stroke(); }
            }
            // the area under the curve, then the curve
            p.fillColor = Palette.WithAlpha(Palette.Life, 0.12f);
            p.BeginPath();
            p.MoveTo(new Vector2(0, h));
            for (int i = 0; i < _points.Count; i++) p.LineTo(At(i, _points[i]));
            p.LineTo(new Vector2(At(_points.Count - 1, 0).x, h));
            p.ClosePath();
            p.Fill();
            p.strokeColor = Palette.Life;
            p.lineWidth = 2f;
            p.BeginPath();
            p.MoveTo(new Vector2(0, h));
            for (int i = 0; i < _points.Count; i++) p.LineTo(At(i, _points[i]));
            p.Stroke();
            SkyArt.Glow(p, At(_points.Count - 1, _points[_points.Count - 1]), 12, Palette.Life, 0.6f);
            SkyArt.Disc(p, At(_points.Count - 1, _points[_points.Count - 1]), 3, Palette.Ink);
        }
    }
}
