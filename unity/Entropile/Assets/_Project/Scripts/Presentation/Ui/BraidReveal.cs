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
    /// The Braid, the reveal (mockup 39, stage 5): the many universes appear braided, one strand per past
    /// universe in the colour of how it ended; the Witness quotes the player's first epitaph verbatim, fully
    /// clear, and says whose words they are; Clarity gets its label. A tap goes on.
    /// </summary>
    public sealed class BraidReveal : Moment
    {
        public Action Done;
        readonly Strands _braid = new Strands();
        readonly Label _quote = El.Label("", "epitaph", "braid-quote"), _kept = El.Label("", "braid-kept");
        readonly Label _pct = El.Label("", "clarity-pct", "braid-pct");
        readonly VisualElement _fill = El.Box("bar-fill", "bar-fill--gold");
        double _shownAt;

        public BraidReveal()
        {
            Root.AddToClassList("braid");
            Root.Add(_braid);
            var front = El.Box("braid-front");
            front.pickingMode = PickingMode.Ignore;
            front.Add(El.Label("THE MANY", "lab", "center", "braid-head"));
            var spacer = El.Box();
            spacer.style.flexGrow = 1;
            front.Add(spacer);
            front.Add(_quote);
            front.Add(_kept);
            var spacer2 = El.Box();
            spacer2.style.flexGrow = 1;
            front.Add(spacer2);
            var card = El.Box("clarity", "braid-clarity");
            card.Add(El.Row(El.Label("CLARITY", "lab", "lab--gold"), _pct));
            var bar = El.Box("bar");
            bar.Add(_fill);
            card.Add(bar);
            card.Add(El.Label("how well it remembers you", "sub", "sub--left"));
            front.Add(card);
            front.Add(El.Label("tap to go on", "link", "link--big"));
            Root.Add(front);
            Root.RegisterCallback<PointerUpEvent>(_ => { if (Shown && Time.realtimeSinceStartupAsDouble - _shownAt > 1.5) { Hide(); Done?.Invoke(); } });
        }

        /// <param name="kept">The Witness's own line after the quote (null in Witness off: the quote stays, it is the player's).</param>
        public void Show(string firstEpitaph, string kept, double clarity01, List<UniverseRecord> strands, double now)
        {
            _quote.text = firstEpitaph ?? "";
            _kept.text = kept ?? "";
            _pct.text = NumberFormatter.Percent(clarity01);
            _fill.style.width = Length.Percent((float)Math.Min(100, clarity01 * 100));
            _braid.Set(strands, now);
            _shownAt = now;
            Open();
        }

        public void Tick(double now) { if (Shown) _braid.Tick(now); }

        /// <summary>Sine strands crossing down the screen, each a past universe, slowly turning.</summary>
        sealed class Strands : VisualElement
        {
            readonly List<Color> _colors = new List<Color>();
            double _t0, _now;

            public Strands()
            {
                AddToClassList("braid-strands");
                pickingMode = PickingMode.Ignore;
                generateVisualContent += Draw;
            }

            public void Set(List<UniverseRecord> strands, double now)
            {
                _colors.Clear();
                foreach (var r in strands) _colors.Add(ColorOf(r));
                if (_colors.Count == 0) _colors.Add(Palette.Gold);
                _t0 = _now = now;
                MarkDirtyRepaint();
            }

            /// <summary>Life-rich universes green, minded ones violet, scarred ones amber, the rest star-white or gold.</summary>
            static Color ColorOf(UniverseRecord r)
            {
                if (r.NewScars > 0 || r.Fever) return Palette.Amber;
                if (r.Meaning >= 1.3) return Palette.Mind;
                if (r.Meaning >= 1.0) return Palette.Life;
                if (r.Shaped) return Palette.Gold;
                return Palette.Arch;
            }

            public void Tick(double now) { _now = now; MarkDirtyRepaint(); }

            void Draw(MeshGenerationContext ctx)
            {
                var rect = contentRect;
                if (rect.width <= 0 || rect.height <= 0) return;
                var g = ctx.painter2D;
                float cx = rect.width / 2, amp = rect.width * 0.28f;
                float top = rect.height * 0.18f, bottom = rect.height * 0.96f;
                double turn = (_now - _t0) * 0.25;                 // a slow turn of the whole braid
                double fadeIn = Math.Min(1, (_now - _t0) / 2.0);
                int n = _colors.Count;
                g.lineWidth = 1.6f;
                for (int k = 0; k < n; k++)
                {
                    double phase = k * Math.PI * 2 / n + turn;
                    g.strokeColor = Palette.WithAlpha(_colors[k], (float)(0.65 * fadeIn));
                    g.BeginPath();
                    const int steps = 64;
                    for (int i = 0; i <= steps; i++)
                    {
                        float y = top + (bottom - top) * i / steps;
                        float x = cx + amp * (float)Math.Sin(phase + i / (double)steps * Math.PI * 3);
                        if (i == 0) g.MoveTo(new Vector2(x, y));
                        else g.LineTo(new Vector2(x, y));
                    }
                    g.Stroke();
                }
            }
        }
    }
}
