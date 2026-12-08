using System;
using Entropile.PresentationLogic;
using Entropile.Services.Format;
using Entropile.Services.Witness;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// Settings (concept 7.7, mockup 46): notation, the Witness (off / faint / clear), notifications by kind
    /// (at most two a day either way), sound and touch, battery saver, weaving by tapping nodes in turn.
    /// Every change applies at once and is saved with the Archive. "Start over" erases the save after a
    /// second, explicit confirmation (the confirmation closes again with the sheet).
    /// </summary>
    public sealed class SettingsSheet : Sheet
    {
        public Action<GameSettings> Changed;
        /// <summary>The player confirmed "erase everything": wipe the save and begin a new first Big Bang.</summary>
        public Action HardReset;
        /// <summary>Back to the new game (Outgrow), the default since the core rebuild.</summary>
        public Action Outgrow;
        /// <summary>How the phone's motion stands just now ("turn your phone to look around", "tap to allow motion").</summary>
        public Func<string> LookNote;
        readonly Func<GameSettings> _settings;
        bool _confirming;

        public SettingsSheet(Func<GameSettings> settings) : base("Settings", full: true) { _settings = settings; }

        public override void Refresh()
        {
            var s = _settings();
            Body.Clear();
            Body.Add(El.Label("NUMBERS", "lab", "set-head"));
            Body.Add(El.Setting("Notation", null, El.Segmented(new[] { "10^87", "1e87", "named" }, (int)s.Notation,
                k => { s.Notation = (Notation)k; Apply(s); })));

            Body.Add(El.Label("THE WITNESS", "lab", "set-head"));
            Body.Add(El.Setting("Voice", "faint follows your Clarity", El.Segmented(new[] { "off", "faint", "clear" }, (int)s.Witness,
                k => { s.Witness = (WitnessSetting)k; Apply(s); })));

            Body.Add(El.Label("NOTIFICATIONS · AT MOST 2 A DAY", "lab", "set-head"));
            Body.Add(El.Setting("First life", null, El.Switch(s.NotifyFirstLife, v => { s.NotifyFirstLife = v; Apply(s, false); })));
            Body.Add(El.Setting("Fever approaching", null, El.Switch(s.NotifyFever, v => { s.NotifyFever = v; Apply(s, false); })));
            Body.Add(El.Setting("Heat Death in ~1 h", null, El.Switch(s.NotifyHeatDeath, v => { s.NotifyHeatDeath = v; Apply(s, false); })));

            Body.Add(El.Label("SOUND AND TOUCH", "lab", "set-head"));
            Body.Add(El.Setting("Sound · tier layers and cues", "each tier adds a voice; the score sinks with the eras", El.Switch(s.Music, v => { s.Music = v; Apply(s, false); })));
            Body.Add(El.Setting("Haptics", "a pulse per Epoch and Thread, a long fade at Heat Death", El.Switch(s.Haptics, v => { s.Haptics = v; Apply(s, false); })));

            Body.Add(El.Label("DEVICE", "lab", "set-head"));
            Body.Add(El.Setting("Battery saver", $"{new GameSettings { BatterySaver = true }.TargetFrameRate} fps", El.Switch(s.BatterySaver, v => { s.BatterySaver = v; Apply(s, false); })));
            Body.Add(El.Setting("Look around by moving the phone", LookNote?.Invoke() ?? "drag empty sky to look around",
                El.Switch(s.LookAround, v => { s.LookAround = v; Apply(s); })));
            Body.Add(El.Setting("Weave by tapping nodes in turn", "tap the last one again to weave · same effect as drawing",
                El.Switch(s.SequentialWeave, v => { s.SequentialWeave = v; Apply(s, false); })));
            Body.Add(El.Setting("Cloud save", null, El.Label("not connected yet", "setting-note")));

            Body.Add(El.Label("GAME", "lab", "set-head"));
            Body.Add(El.Setting("Outgrow the end", "the new game: physics, supernova chains, eight-minute universes",
                El.Button("play", () => Outgrow?.Invoke(), "btn", "btn--ghost", "set-btn")));

            Body.Add(El.Label("DATA", "lab", "set-head"));
            Body.Add(El.Setting("Start over", "erases every universe, Invariant and record on this device",
                El.Button("erase", () => { _confirming = true; Refresh(); }, "btn", "btn--ghost", "set-btn")));
            if (_confirming)
            {
                var box = El.Box("set-confirm");
                box.Add(El.Label("Erase everything and begin again from the first Big Bang? This cannot be undone.", "setting-title"));
                box.Add(El.Row(
                    El.Button("keep", () => { _confirming = false; Refresh(); }, "btn", "btn--ghost", "set-confirm-btn"),
                    El.Button("erase everything", () => { _confirming = false; HardReset?.Invoke(); }, "btn", "btn--danger", "set-confirm-btn")));
                Body.Add(box);
            }
        }

        protected override void OnHidden() => _confirming = false;

        void Apply(GameSettings s, bool redraw = true)
        {
            Changed?.Invoke(s);
            if (redraw) Refresh();
        }
    }
}
