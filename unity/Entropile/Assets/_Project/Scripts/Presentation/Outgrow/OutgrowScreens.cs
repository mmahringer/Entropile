using System;
using System.Collections.Generic;
using Entropile.Core.Outgrow;
using Entropile.Presentation.Ui;
using Entropile.Services.Format;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Outgrow
{
    /// <summary>A full-screen card over the sky (intro, Heat Death, law, return, menu).</summary>
    public abstract class OutgrowCard
    {
        public readonly VisualElement Root;
        protected readonly VisualElement Body;

        protected OutgrowCard()
        {
            Root = El.Box("og-card");
            Body = El.Box("og-card-body");
            Root.Add(Body);
            Root.style.display = DisplayStyle.None;
        }

        public bool Shown { get; private set; }

        protected void Open()
        {
            Shown = true;
            Root.style.display = DisplayStyle.Flex;
            El.Enter(Body);
        }

        public void Close() { Shown = false; Root.style.display = DisplayStyle.None; }
    }

    /// <summary>The first screen of a new journey: what this is in two lines, and Begin (which also wakes the sound).</summary>
    public sealed class OutgrowIntro : OutgrowCard
    {
        public Action Begin;

        public OutgrowIntro()
        {
            Body.Add(El.Label("Outgrow the end", "og-h1"));
            Body.Add(El.Label("The universe is burning down. You have about eight minutes.", "og-p"));
            Body.Add(El.Label("Make as much of it as you can before the last light goes out.", "og-p"));
            Body.Add(El.Button("Begin", () => { Close(); Begin?.Invoke(); }, "og-btn"));
        }

        public void Show() => Open();
    }

    /// <summary>
    /// The Heat Death: the tally climbs line by line with a note each, the lives lived count up to the
    /// final ridiculous number with a boom, the civilizations that lived are named, the Constants land;
    /// then three laws to pick one for the next Big Bang.
    /// </summary>
    public sealed class OutgrowEnd : OutgrowCard
    {
        public Action<int> Note;
        public Action<int> Boom;
        public Action<Law> Picked;
        public Func<Law[]> Offer;

        readonly List<(double at, VisualElement e, int note)> _reveal = new List<(double, VisualElement, int)>();
        Label _big;
        double _t, _countFrom, _countTo, _countAt, _countFor;
        bool _counting, _boomed;
        int _lastTick;

        public void Show(OutgrowResult r, int universe, string lawName, double constantsTotal, double bonus)
        {
            Body.Clear();
            _reveal.Clear();
            _t = 0; _counting = false; _boomed = false; _lastTick = -1;
            Body.Add(El.Label("Heat death", "og-h1"));
            Body.Add(El.Label("Universe " + universe + (lawName != null ? " · " + lawName : ""), "og-p"));
            var rows = new (string k, string v)[]
            {
                ("stars ignited", r.Ignited.ToString()), ("supernovae", r.Novae.ToString()), ("longest chain", "×" + r.BestChain),
                ("worlds made", r.WorldsMade.ToString()), ("civilizations", r.Civs.Count.ToString()), ("minds woke", r.Minds.ToString()),
                ("stars flung away", r.Ejections.ToString()),
            };
            double at = 0.3;
            for (int i = 0; i < rows.Length; i++, at += 0.26)
            {
                var row = El.Box("og-tally");
                row.Add(El.Label(rows[i].k, "og-tally-key"));
                row.Add(El.Label(rows[i].v, "og-tally-value"));
                Hide(row, at, i * 2);
            }
            _big = El.Label("0", "og-big");
            Body.Add(_big);
            var lab = El.Label("lives lived", "og-p");
            Body.Add(lab);
            _countAt = at; _countFor = 2.2; _countFrom = 0; _countTo = Math.Max(0, r.LogLives);
            at += _countFor + 0.4;
            for (int i = 0; i < Math.Min(5, r.Civs.Count); i++, at += 0.3)
            {
                var c = r.Civs[i];
                Hide(El.Label("the " + c.Name + " · " + NumberFormatter.Huge(c.Peak) + (c.Mind ? " · they thought" : ""), "og-civ"), at, -1);
            }
            var consts = El.Box("og-tally");
            consts.Add(El.Label("constants", "og-tally-key"));
            consts.Add(El.Label("+" + NumberFormatter.ShortNumber(r.Constants), "og-tally-value"));
            Hide(consts, at + 0.2, 20);
            Hide(El.Label(NumberFormatter.ShortNumber(constantsTotal) + " constants: every star shines ×" + bonus.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), "og-p"), at + 0.5, -1);
            Hide(El.Button("A new Big Bang", ShowLaws, "og-btn"), at + 0.8, -1);
            Open();
        }

        void Hide(VisualElement e, double at, int note)
        {
            e.AddToClassList("og-hidden");
            Body.Add(e);
            _reveal.Add((at, e, note));
        }

        public void Tick(double dt)
        {
            if (!Shown) return;
            _t += dt;
            for (int i = _reveal.Count - 1; i >= 0; i--)
            {
                if (_reveal[i].at > _t) continue;
                _reveal[i].e.RemoveFromClassList("og-hidden");
                if (_reveal[i].note >= 0) Note?.Invoke(_reveal[i].note);
                _reveal.RemoveAt(i);
            }
            if (_big == null || _t < _countAt || _boomed) return;
            // the count speeds up as it climbs, a note per step, a boom at the top
            double u = Math.Min(1, (_t - _countAt) / _countFor);
            double eased = 1 - Math.Pow(1 - u, 2);
            _big.text = NumberFormatter.Huge(_countFrom + (_countTo - _countFrom) * eased);
            int tick = (int)(u * 24);
            if (tick != _lastTick) { _lastTick = tick; Note?.Invoke(5 + tick); }
            _counting = true;
            if (u >= 1 && _counting) { _boomed = true; _big.AddToClassList("og-big--done"); Boom?.Invoke(6); }
        }

        void ShowLaws()
        {
            Body.Clear();
            _reveal.Clear();
            _big = null;
            Body.Add(El.Label("Choose a law", "og-h1"));
            Body.Add(El.Label("One rule of physics for the next universe.", "og-p"));
            var laws = Offer != null ? Offer() : new Law[0];
            foreach (var law in laws)
            {
                var l = law;
                var b = El.Button("", () => { Close(); Picked?.Invoke(l); }, "og-law");
                b.Add(El.Label(l.Name, "og-law-name"));
                b.Add(El.Label(l.Text, "og-law-text"));
                Body.Add(b);
            }
            El.Enter(Body);
        }
    }

    /// <summary>Back after time away: what the universe did without you.</summary>
    public sealed class OutgrowReturn : OutgrowCard
    {
        public Action Done;
        Label _bar;

        /// <summary>The absence is being played (a time-lapse behind the card).</summary>
        public void Begin(double seconds)
        {
            Body.Clear();
            Body.Add(El.Label("While you were away", "og-h1"));
            Body.Add(El.Label(NumberFormatter.Duration(seconds) + ". The universe burns on without you, faster and more carelessly…", "og-p"));
            _bar = El.Label("", "og-tally-value");
            Body.Add(_bar);
            Progress(0);
            Open();
        }

        public void Progress(double f)
        {
            if (_bar == null) return;
            int n = (int)Math.Round(Math.Max(0, Math.Min(1, f)) * 20);
            _bar.text = new string('●', n) + new string('·', 20 - n);
        }

        public void Show(OutgrowJourney.AwayReport r)
        {
            Body.Clear();
            _bar = null;
            Body.Add(El.Label("While you were away", "og-h1"));
            Body.Add(El.Label(NumberFormatter.Duration(r.Seconds) + ". The universe burned on without you, faster and more carelessly.", "og-p"));
            void Row(string k, string v)
            {
                var row = El.Box("og-tally");
                row.Add(El.Label(k, "og-tally-key"));
                row.Add(El.Label(v, "og-tally-value"));
                Body.Add(row);
            }
            if (r.Ignited > 0) Row("stars ignited", r.Ignited.ToString());
            if (r.Novae > 0) Row("supernovae", r.Novae.ToString());
            if (r.Ended.Count > 0) Row("universes ended", r.Ended.Count.ToString());
            if (r.ConstantsGained > 0) Row("constants", "+" + NumberFormatter.ShortNumber(r.ConstantsGained));
            if (r.Ended.Count == 0 && r.LogLivesAfter > 0) Row("lives lived", NumberFormatter.Huge(r.LogLivesAfter));
            Body.Add(El.Button("Back to the sky", () => { Close(); Done?.Invoke(); }, "og-btn"));
            Open();
        }
    }

    /// <summary>The small menu: sound, the classic game, close.</summary>
    public sealed class OutgrowMenu : OutgrowCard
    {
        public Action<bool> Sound;
        public Action Classic;
        public Action Closed;
        Button _sound;
        bool _on = true;

        public OutgrowMenu()
        {
            Body.Add(El.Label("Entropile", "og-h1"));
            _sound = El.Button("Sound: on", () => { _on = !_on; _sound.text = _on ? "Sound: on" : "Sound: off"; Sound?.Invoke(_on); }, "og-btn", "og-btn--quiet");
            Body.Add(_sound);
            Body.Add(El.Button("Play the classic game", () => { Close(); Classic?.Invoke(); }, "og-btn", "og-btn--quiet"));
            Body.Add(El.Label("The classic game keeps its own save. You can come back here from its Settings.", "og-p"));
            Body.Add(El.Button("Back to the sky", () => { Close(); Closed?.Invoke(); }, "og-btn"));
        }

        public void Show(bool soundOn)
        {
            _on = soundOn;
            _sound.text = _on ? "Sound: on" : "Sound: off";
            Open();
        }
    }
}
