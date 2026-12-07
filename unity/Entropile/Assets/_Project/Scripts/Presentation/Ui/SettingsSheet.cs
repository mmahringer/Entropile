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
    /// Every change applies at once and is saved with the Archive.
    /// </summary>
    public sealed class SettingsSheet : Sheet
    {
        public Action<GameSettings> Changed;
        readonly Func<GameSettings> _settings;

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
            Body.Add(El.Setting("Music · tier layers", "comes with the sound pass", El.Switch(s.Music, v => { s.Music = v; Apply(s, false); })));
            Body.Add(El.Setting("Haptics", "comes with the sound pass", El.Switch(s.Haptics, v => { s.Haptics = v; Apply(s, false); })));

            Body.Add(El.Label("DEVICE", "lab", "set-head"));
            Body.Add(El.Setting("Battery saver", $"{new GameSettings { BatterySaver = true }.TargetFrameRate} fps", El.Switch(s.BatterySaver, v => { s.BatterySaver = v; Apply(s, false); })));
            Body.Add(El.Setting("Weave by tapping nodes in turn", "tap the last one again to weave · same effect as drawing",
                El.Switch(s.SequentialWeave, v => { s.SequentialWeave = v; Apply(s, false); })));
            Body.Add(El.Setting("Cloud save", null, El.Label("not connected yet", "setting-note")));
        }

        void Apply(GameSettings s, bool redraw = true)
        {
            Changed?.Invoke(s);
            if (redraw) Refresh();
        }
    }
}
