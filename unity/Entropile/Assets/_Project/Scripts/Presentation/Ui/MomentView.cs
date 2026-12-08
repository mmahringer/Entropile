using System;
using System.Collections.Generic;
using Entropile.PresentationLogic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// First-time events as animation (mockups 02–19): a wash of colour that blooms and fades, a toast pill
    /// that rises in and fades, and for discoveries a card (mockup 14). Animated by hand each frame, so it
    /// needs no USS transitions and looks the same at any frame rate. Never blocks the Sky, except the card.
    /// </summary>
    public sealed class MomentView
    {
        public readonly VisualElement Root = El.Box("moments");
        readonly VisualElement _flash = El.Box("moment-flash");
        readonly Label _toast = El.Label("", "moment-toast");
        readonly VisualElement _toastRow = El.Box("moment-toast-row");
        readonly VisualElement _card = El.Box("moment-card");
        readonly Label _cardTitle = El.Label("", "moment-card-title"), _cardText = El.Label("", "moment-card-text"), _cardAside = El.Label("", "moment-card-aside");
        readonly Queue<FirstMoment> _toasts = new Queue<FirstMoment>();
        FirstMoment _current;
        double _toastAt = double.NaN, _flashAt = double.NaN, _flashSeconds;
        Color _flashColor;
        float _flashFrom;
        bool _dark;
        string _toneClass;

        const double ToastIn = 0.5, ToastHold = 3.2, ToastOut = 0.9, ToastTop = 268, ToastRise = 14;

        public MomentView()
        {
            Root.pickingMode = _flash.pickingMode = _toastRow.pickingMode = _toast.pickingMode = PickingMode.Ignore;
            _flash.style.display = DisplayStyle.None;
            Root.Add(_flash);
            _toastRow.Add(_toast);
            _toastRow.style.display = DisplayStyle.None;
            Root.Add(_toastRow);
            _card.Add(El.Label("DISCOVERED", "lab", "lab--gold"));
            _card.Add(_cardTitle);
            _card.Add(_cardText);
            _card.Add(_cardAside);
            _card.Add(El.Button("let it", () => { _card.style.display = DisplayStyle.None; CardShown = false; }, "btn", "btn--pri"));
            _card.style.display = DisplayStyle.None;
            Root.Add(_card);
        }

        public bool CardShown { get; private set; }

        public static Color ToneColor(MomentTone t)
        {
            switch (t)
            {
                case MomentTone.Gold: return Palette.Gold;
                case MomentTone.Amber: return Palette.Amber;
                case MomentTone.Red: return Palette.Red;
                case MomentTone.Life: return Palette.Life;
                case MomentTone.Blue: return Palette.Blue;
                case MomentTone.Star: return Palette.Star;
                default: return Palette.Ink;
            }
        }

        public void Play(FirstMoment m, double now)
        {
            if (m.Flash != MomentFlash.None)
            {
                _flashAt = now;
                _flashSeconds = m.FlashSeconds;
                _dark = m.Flash == MomentFlash.Dark;
                switch (m.Flash)
                {
                    case MomentFlash.White: _flashColor = new Color(1f, 1f, 1f, 1f); _flashFrom = 0.85f; break;
                    case MomentFlash.Dark: _flashColor = Palette.Bg; _flashFrom = 1f; break;
                    default: _flashColor = ToneColor(m.Tone); _flashFrom = 0.28f; break;
                }
                _flash.style.display = DisplayStyle.Flex;
            }
            if (m.Toast != null) _toasts.Enqueue(m);
            if (m.CardTitle != null)
            {
                _cardTitle.text = m.CardTitle;
                _cardText.text = m.CardText ?? "";
                _cardAside.text = m.CardAside ?? "";
                _card.style.display = DisplayStyle.Flex;
                El.Enter(_card);
                CardShown = true;
            }
        }

        /// <summary>Per frame.</summary>
        public void Tick(double now)
        {
            if (!double.IsNaN(_flashAt))
            {
                double u = (now - _flashAt) / Math.Max(0.01, _flashSeconds);
                if (u >= 1) { _flashAt = double.NaN; _flash.style.display = DisplayStyle.None; }
                else
                {
                    // a fast bloom, then a long ease out
                    float a = u < 0.08 ? (float)(u / 0.08) : (float)Math.Pow(1 - (u - 0.08) / 0.92, 2);
                    if (_dark) a = (float)Math.Pow(1 - u, 1.5);        // out of black: no bloom
                    _flash.style.backgroundColor = Palette.WithAlpha(_flashColor, _flashFrom * a);
                }
            }

            if (_current == null && _toasts.Count > 0)
            {
                _current = _toasts.Dequeue();
                _toastAt = now;
                _toast.text = _current.Toast.ToUpperInvariant();
                if (_toneClass != null) _toast.RemoveFromClassList(_toneClass);
                _toneClass = "moment-toast--" + _current.Tone.ToString().ToLowerInvariant();
                _toast.AddToClassList(_toneClass);
                _toastRow.style.display = DisplayStyle.Flex;
            }
            if (_current != null)
            {
                double t = now - _toastAt, total = ToastIn + ToastHold + ToastOut;
                if (t >= total) { _current = null; _toastRow.style.display = DisplayStyle.None; return; }
                double inU = Math.Min(1, t / ToastIn), outU = Math.Max(0, (t - ToastIn - ToastHold) / ToastOut);
                double ease = 1 - Math.Pow(1 - inU, 3);
                _toastRow.style.opacity = (float)(ease * (1 - outU));
                _toastRow.style.top = (float)(ToastTop + ToastRise * (1 - ease) - 6 * outU);
            }
        }
    }
}
