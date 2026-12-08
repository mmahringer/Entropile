using Entropile.PresentationLogic;
using UnityEngine;

namespace Entropile.Presentation.Outgrow
{
    /// <summary>The Outgrow sound: notes (a chain climbs the scale), booms, the charge tone. All synthesised once at start.</summary>
    public sealed class OutgrowAudio
    {
        const int Notes = 30;
        readonly AudioClip[] _notes = new AudioClip[Notes];
        readonly AudioClip[] _booms = new AudioClip[4];
        readonly AudioSource _shots, _charge;
        public bool Enabled = true;

        public OutgrowAudio(GameObject host)
        {
            if (Object.FindAnyObjectByType<AudioListener>() == null)
            {
                var ear = new GameObject("Entropile Listener");
                Object.DontDestroyOnLoad(ear);
                ear.AddComponent<AudioListener>();
            }
            for (int i = 0; i < Notes; i++) _notes[i] = Clip("og_note" + i, OutgrowSynth.Note(i));
            for (int i = 0; i < _booms.Length; i++) _booms[i] = Clip("og_boom" + i, OutgrowSynth.Boom(1 + i * 2, 5 + i));
            _shots = host.AddComponent<AudioSource>();
            _shots.playOnAwake = false;
            _charge = host.AddComponent<AudioSource>();
            _charge.clip = Clip("og_hum", OutgrowSynth.Hum());
            _charge.loop = true;
            _charge.volume = 0;
            _charge.playOnAwake = false;
            _charge.Play();
        }

        static AudioClip Clip(string name, float[] data)
        {
            var c = AudioClip.Create("entropile_" + name, Mathf.Max(1, data.Length), 1, OutgrowSynth.Rate, false);
            if (data.Length > 0) c.SetData(data, 0);
            return c;
        }

        /// <summary>A note of the pentatonic scale (0 = A3, +5 = an octave).</summary>
        public void Note(int step, float volume = 0.5f)
        {
            if (!Enabled) return;
            _shots.PlayOneShot(_notes[Mathf.Clamp(step, 0, Notes - 1)], volume);
        }

        public void Boom(int size)
        {
            if (!Enabled) return;
            _shots.PlayOneShot(_booms[Mathf.Clamp(size / 2, 0, _booms.Length - 1)], Mathf.Min(1f, 0.45f + size * 0.1f));
        }

        /// <summary>The rising tone while a cloud charges (0..1.25); null/negative = silent.</summary>
        public void Charge(double charge)
        {
            if (!Enabled || charge < 0) { _charge.volume = 0; return; }
            _charge.volume = 0.22f;
            _charge.pitch = Mathf.Min(3f, 1f + (float)charge * 2.2f);
        }
    }
}
