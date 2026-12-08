using System.Collections.Generic;
using Entropile.Core.Universe;
using Entropile.PresentationLogic;
using UnityEngine;

namespace Entropile.Presentation.Audio
{
    /// <summary>
    /// The generative score on the Sky (concept 8): one looping layer per live tier, mixed by share
    /// (Soundscape.Mix), pitched down per era, Life's plucks scheduled by era tempo, one-shots for Forms,
    /// Threads, Flares, Extinctions and the Big Bang, and the Heat Death's one sustained note. The voices
    /// are synthesised placeholders (Synth) until the composer's stems replace the clips, not the rules.
    /// </summary>
    public sealed class SkyAudio
    {
        readonly Dictionary<Form, AudioSource> _layers = new Dictionary<Form, AudioSource>();
        readonly Dictionary<Form, double> _volume = new Dictionary<Form, double>();
        readonly Dictionary<string, AudioClip> _cues = new Dictionary<string, AudioClip>();
        readonly List<AudioClip> _plucks = new List<AudioClip>();
        readonly AudioSource _oneShots;
        readonly System.Random _rng = new System.Random(11);
        double _nextPluck, _pitch = 1;
        bool _enabled = true, _resting;

        public SkyAudio(GameObject host)
        {
            // the listener lives on its own object, so Start over (which destroys the root) never leaves the scene deaf
            if (Object.FindAnyObjectByType<AudioListener>() == null)
            {
                var ear = new GameObject("Entropile Listener");
                Object.DontDestroyOnLoad(ear);
                ear.AddComponent<AudioListener>();
            }
            foreach (var tier in Soundscape.Layered)
            {
                var src = host.AddComponent<AudioSource>();
                src.clip = Clip("layer_" + tier.Key(), Synth.Layer(tier));
                src.loop = true;
                src.volume = 0;
                src.playOnAwake = false;
                src.Play();
                _layers[tier] = src;
                _volume[tier] = 0;
            }
            foreach (var name in Synth.Cues) _cues[name] = Clip(name, Synth.Cue(name));
            for (int i = 0; i < Soundscape.Pentatonic.Length; i++)
                _plucks.Add(Clip("pluck" + i, Synth.Pluck(Soundscape.FrequencyOf(Form.L) * Soundscape.Pentatonic[i], 1.6, 20 + i)));
            _oneShots = host.AddComponent<AudioSource>();
            _oneShots.playOnAwake = false;
        }

        static AudioClip Clip(string name, float[] data)
        {
            var c = AudioClip.Create("entropile_" + name, Mathf.Max(1, data.Length), 1, Synth.Rate, false);
            if (data.Length > 0) c.SetData(data, 0);
            return c;
        }

        /// <summary>The Music setting: everything fades out (layers) or stays silent (cues).</summary>
        public bool Enabled
        {
            get => _enabled;
            set { _enabled = value; if (!value) foreach (var s in _layers.Values) s.volume = 0; }
        }

        /// <summary>Per frame: layers follow the running universe; a screen over the Sky quiets them.</summary>
        public void Tick(UniverseSim sim, double dt, double now, bool quiet)
        {
            if (!_enabled) return;
            var target = sim == null || _resting
                ? null
                : Soundscape.Mix(sim.LiveTiers(), sim.ShareOf, quiet ? 0.35 : 1.0);
            double t = sim == null ? 1 : Eras.PaletteT(sim.Epoch);
            _pitch = Soundscape.Approach(_pitch, Soundscape.EraPitch(t), dt, 4);
            double heat = sim == null ? 0 : Soundscape.HeatWeight(sim.Heat, sim.ScorchLine);
            foreach (var tier in Soundscape.Layered)
            {
                double goal = target == null ? 0 : target[tier];
                if (tier == Form.P) goal *= 1 + 0.3 * heat;          // the heat thickens the drone
                if (tier == Form.L) goal *= 0.5;                      // Life speaks mostly through its plucks
                _volume[tier] = Soundscape.Approach(_volume[tier], goal, dt);
                var src = _layers[tier];
                src.volume = (float)(0.22 * _volume[tier]);
                src.pitch = (float)(_pitch * (tier == Form.P ? 1 - 0.06 * heat : 1));
            }
            // Life plucks, slower as the universe ages
            if (target != null && target[Form.L] > 0 && now >= _nextPluck)
            {
                _nextPluck = now + Soundscape.PluckInterval(t) * (0.7 + 0.6 * _rng.NextDouble());
                var clip = _plucks[_rng.Next(_plucks.Count)];
                _oneShots.pitch = 1;
                _oneShots.PlayOneShot(clip, (float)(0.25 * target[Form.L]) * (float)_pitch);
            }
        }

        /// <summary>A one-shot (Synth.Cues). The Heat Death's note also lets the layers rest until the next Big Bang.</summary>
        public void Cue(string name, float volume = 0.6f)
        {
            if (name == "heat_death") _resting = true;
            if (name == "big_bang") _resting = false;
            if (!_enabled || !_cues.TryGetValue(name, out var clip)) return;
            _oneShots.PlayOneShot(clip, volume);
        }
    }
}
