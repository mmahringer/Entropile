using System;
using System.Collections.Generic;
using Entropile.Core.Universe;

namespace Entropile.PresentationLogic
{
    /// <summary>
    /// The generative score's rules (concept 8, implementation concept 6), without any engine: each tier
    /// adds a layer (Stars glassy tones, Planets a drone, Life plucks, Minds choir pads), mixed by tier
    /// share; pitch steps down with each era; the heat thickens the drone; Heat Death resolves on one
    /// sustained note. The presentation plays what this decides.
    /// </summary>
    public static class Soundscape
    {
        /// <summary>The tiers that have a layer of their own, in the order they join.</summary>
        public static readonly Form[] Layered = { Form.S, Form.P, Form.L, Form.M, Form.A };

        /// <summary>Root of the score (A2) and each layer's note above it, all in one key (A minor pentatonic).</summary>
        public const double Root = 110.0;
        static readonly Dictionary<Form, double> LayerNote = new Dictionary<Form, double>
        {
            [Form.S] = 4.0,       // A4, glassy, high
            [Form.P] = 0.5,       // A1, the drone
            [Form.L] = 2.0,       // A3 register for the plucks
            [Form.M] = 1.5,       // E3, choir
            [Form.A] = 3.0,       // E4, a cool bell
        };
        /// <summary>Notes of the plucks (Life), as ratios to the layer's note: a minor pentatonic.</summary>
        public static readonly double[] Pentatonic = { 1.0, 1.189, 1.335, 1.498, 1.782, 2.0 };

        public static double FrequencyOf(Form tier) => Root * (LayerNote.TryGetValue(tier, out var r) ? r : 1.0);

        /// <summary>
        /// Pitch for the era: one semitone down per era step (blue-white, gold, amber, red, infrared), so the
        /// score sinks as the universe ages. <paramref name="paletteT"/> is Eras.PaletteT (0 → 1).
        /// </summary>
        public static double EraPitch(double paletteT)
        {
            int step = (int)Math.Floor(Math.Max(0, Math.Min(0.999, paletteT)) * 5);
            return Math.Pow(2, -step / 12.0);
        }

        /// <summary>Tempo of the plucks for the era: slower as the universe ages (seconds between plucks).</summary>
        public static double PluckInterval(double paletteT) => 1.6 + 2.4 * Math.Max(0, Math.Min(1, paletteT));

        /// <summary>
        /// Target volume (0..1) of each layer from the tier shares: a live tier is always audible a little, more
        /// with its share; the whole mix stays under 0.8 so one-shots sit on top. Tiers not live are silent.
        /// </summary>
        public static Dictionary<Form, double> Mix(IReadOnlyList<Form> live, Func<Form, double> share, double master = 1.0)
        {
            var outp = new Dictionary<Form, double>();
            double sum = 0;
            foreach (var t in Layered) if (Contains(live, t)) sum += Math.Max(0, share(t));
            foreach (var t in Layered)
            {
                if (!Contains(live, t)) { outp[t] = 0; continue; }
                double sh = sum > 0 ? Math.Max(0, share(t)) / sum : 1.0 / live.Count;
                outp[t] = master * Math.Min(0.8, 0.18 + 0.6 * sh);
            }
            return outp;
        }

        /// <summary>Heat makes the drone heavier and lower (a low-pass the engine applies): 0 cold → 1 at Scorch.</summary>
        public static double HeatWeight(double heat, double scorch) => scorch <= 0 ? 0 : Math.Max(0, Math.Min(1, heat / scorch));

        /// <summary>A step toward a target: layers fade, never jump.</summary>
        public static double Approach(double value, double target, double dt, double seconds = 1.5) =>
            seconds <= 0 ? target : value + (target - value) * Math.Min(1, dt / seconds);

        static bool Contains(IReadOnlyList<Form> list, Form f)
        {
            for (int i = 0; i < list.Count; i++) if (list[i] == f) return true;
            return false;
        }
    }

    /// <summary>
    /// Placeholder voices until the composer's stems (implementation concept 6): small synthesised PCM clips.
    /// Loops close on whole cycles so they never click; one-shots fade in and out. Mono, 22.05 kHz.
    /// </summary>
    public static class Synth
    {
        public const int Rate = 22050;

        /// <summary>A frequency moved to the nearest one that fits whole cycles into the loop.</summary>
        public static double LoopFit(double freq, double seconds) => Math.Max(1, Math.Round(freq * seconds)) / seconds;

        /// <summary>The loop of a layer: glassy partials for Stars, a slow drone for Planets, a pad for Minds, a bell for Archives.</summary>
        public static float[] Layer(Form tier, double seconds = 8)
        {
            int n = (int)(seconds * Rate);
            var x = new float[n];
            double f = Soundscape.FrequencyOf(tier);
            // partials (ratio, gain) per voice; every partial fits the loop, and so does the tremolo
            (double r, double g)[] parts;
            switch (tier)
            {
                case Form.S: parts = new[] { (1.0, 0.5), (2.0, 0.25), (3.0, 0.12), (4.0, 0.06) }; break;   // glass
                case Form.P: parts = new[] { (1.0, 0.6), (2.0, 0.3), (1.5, 0.15), (3.0, 0.08) }; break;    // drone
                case Form.M: parts = new[] { (1.0, 0.4), (1.003, 0.35), (2.0, 0.2), (2.997, 0.1) }; break; // choir, detuned
                case Form.A: parts = new[] { (1.0, 0.5), (2.76, 0.18), (5.4, 0.08) }; break;               // bell
                default: parts = new[] { (1.0, 0.5), (2.0, 0.2) }; break;
            }
            double trem = 1.0 / seconds * (tier == Form.P ? 1 : 2);     // one or two swells per loop
            double norm = 0;
            foreach (var p in parts) norm += p.g;
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)Rate, v = 0;
                foreach (var (r, g) in parts) v += g * Math.Sin(2 * Math.PI * LoopFit(f * r, seconds) * t);
                double amp = 0.75 + 0.25 * Math.Sin(2 * Math.PI * trem * t);
                x[i] = (float)(0.5 * amp * v / norm);
            }
            return x;
        }

        /// <summary>A plucked string (Karplus–Strong, seeded): Life's voice and the Thread's.</summary>
        public static float[] Pluck(double freq, double seconds = 1.6, int seed = 1)
        {
            int n = (int)(seconds * Rate);
            var x = new float[n];
            int period = Math.Max(2, (int)Math.Round(Rate / freq));
            var buf = new float[period];
            var rng = new Random(seed);
            for (int i = 0; i < period; i++) buf[i] = (float)(rng.NextDouble() * 2 - 1);
            for (int i = 0; i < n; i++)
            {
                int k = i % period;
                float y = buf[k];
                buf[k] = 0.996f * 0.5f * (y + buf[(k + 1) % period]);
                x[i] = 0.45f * y * Envelope(i, n, 0.002, 0.3);
            }
            return x;
        }

        /// <summary>The one-shots: a Form bought, a Thread complete, a Flare, an Extinction, a Big Bang, the Heat Death's note.</summary>
        public static float[] Cue(string name)
        {
            switch (name)
            {
                case "form": return Tone(Soundscape.Root * 8, 0.25, new[] { (1.0, 1.0), (2.0, 0.3) }, 0.002, 0.6, 0.25f);
                case "thread": return Mix(Pluck(Soundscape.Root * 4, 1.4, 7), Pluck(Soundscape.Root * 4 * 1.498, 1.4, 8), 0.12);
                case "flare": return Shimmer(Soundscape.Root * 16, 2.2);
                case "extinction": return Tone(Soundscape.Root / 2, 2.5, new[] { (1.0, 1.0), (1.06, 0.6), (0.5, 0.5) }, 0.01, 0.8, 0.5f);
                case "big_bang": return Bloom(3.5);
                case "stir": return Mix(Pluck(Soundscape.Root * 8, 0.7, 11), Pluck(Soundscape.Root * 12, 0.7, 12), 0.18);
                case "milestone": return Mix(Tone(Soundscape.Root * 4, 1.6, new[] { (1.0, 1.0), (1.25, 0.7), (1.5, 0.6), (2.0, 0.4) }, 0.01, 1.2, 0.35f), Shimmer(Soundscape.Root * 16, 1.6), 0.15);
                case "heat_death": return Tone(Soundscape.Root, 9.0, new[] { (1.0, 1.0), (2.0, 0.35), (3.0, 0.12) }, 0.25, 0.7, 0.5f);
                default: return new float[0];
            }
        }

        public static readonly string[] Cues = { "form", "thread", "flare", "extinction", "big_bang", "heat_death", "stir", "milestone" };

        static float[] Tone(double freq, double seconds, (double r, double g)[] parts, double attack, double release, float gain)
        {
            int n = (int)(seconds * Rate);
            var x = new float[n];
            double norm = 0;
            foreach (var p in parts) norm += p.g;
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)Rate, v = 0;
                foreach (var (r, g) in parts) v += g * Math.Sin(2 * Math.PI * freq * r * t);
                x[i] = (float)(gain * v / norm) * Envelope(i, n, attack, release);
            }
            return x;
        }

        static float[] Shimmer(double freq, double seconds)
        {
            int n = (int)(seconds * Rate);
            var x = new float[n];
            var rng = new Random(3);
            var fs = new double[6];
            for (int k = 0; k < fs.Length; k++) fs[k] = freq * Soundscape.Pentatonic[rng.Next(Soundscape.Pentatonic.Length)] * (1 + 0.004 * k);
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)Rate, v = 0;
                for (int k = 0; k < fs.Length; k++) v += Math.Sin(2 * Math.PI * fs[k] * t) * (0.5 + 0.5 * Math.Sin(2 * Math.PI * (3 + k) * t));
                x[i] = (float)(0.25 * v / fs.Length) * Envelope(i, n, 0.15, 0.7);
            }
            return x;
        }

        static float[] Bloom(double seconds)
        {
            int n = (int)(seconds * Rate);
            var x = new float[n];
            double[] chord = { 1.0, 1.498, 2.0, 2.378, 3.0 };
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)Rate, v = 0;
                double sweep = 1 + 0.5 * Math.Exp(-t * 2);          // the light settles down into the chord
                for (int k = 0; k < chord.Length; k++) v += Math.Sin(2 * Math.PI * Soundscape.Root * 2 * chord[k] * sweep * t) / (k + 1);
                x[i] = (float)(0.35 * v / 2.28) * Envelope(i, n, 0.05, 0.8);
            }
            return x;
        }

        static float[] Mix(float[] a, float[] b, double delaySeconds)
        {
            int d = (int)(delaySeconds * Rate);
            var x = new float[Math.Max(a.Length, b.Length + d)];
            for (int i = 0; i < a.Length; i++) x[i] += 0.7f * a[i];
            for (int i = 0; i < b.Length; i++) x[i + d] += 0.7f * b[i];
            return x;
        }

        /// <summary>Linear attack, exponential-ish release over the last <paramref name="release"/> share.</summary>
        static float Envelope(int i, int n, double attackSeconds, double release)
        {
            double t = i / (double)Rate;
            double a = attackSeconds <= 0 ? 1 : Math.Min(1, t / attackSeconds);
            double u = i / (double)n, r0 = 1 - release;
            double rel = u <= r0 ? 1 : Math.Pow(1 - (u - r0) / release, 2);
            return (float)(a * rel);
        }
    }

    /// <summary>The haptic language (concept 8): soft pulses on Epochs and Thread completion, a long fading vibration at Heat Death.</summary>
    public static class HapticCues
    {
        public enum Kind { None, Epoch, Thread, Flare, Extinction, HeatDeath, BigBang, Tap, Milestone }

        /// <summary>One pulse or a fading train: (milliseconds, amplitude 0..1) steps.</summary>
        public static (int ms, float amp)[] Pattern(Kind k)
        {
            switch (k)
            {
                case Kind.Epoch: return new[] { (12, 0.25f) };
                case Kind.Thread: return new[] { (18, 0.45f), (40, 0f), (14, 0.3f) };
                case Kind.Flare: return new[] { (25, 0.5f) };
                case Kind.Extinction: return new[] { (60, 0.8f), (80, 0f), (40, 0.5f) };
                case Kind.BigBang: return new[] { (30, 0.6f), (60, 0.35f), (90, 0.15f) };
                case Kind.Tap: return new[] { (10, 0.3f) };
                case Kind.Milestone: return new[] { (20, 0.5f), (50, 0f), (20, 0.5f), (60, 0f), (35, 0.35f) };
                case Kind.HeatDeath:
                    var steps = new List<(int, float)>();
                    for (int i = 0; i < 10; i++) steps.Add((120, 0.7f * (1 - i / 10f)));
                    return steps.ToArray();
                default: return new (int, float)[0];
            }
        }

        /// <summary>The cue for a universe event kind (UniverseSim events) or null for none.</summary>
        public static Kind ForEvent(string kind)
        {
            switch (kind)
            {
                case "flare": case "flare_open": return Kind.Flare;
                case "extinction": return Kind.Extinction;
                case "heat_death": return Kind.HeatDeath;
                default: return Kind.None;
            }
        }

        public static int TotalMs(Kind k)
        {
            int t = 0;
            foreach (var (ms, _) in Pattern(k)) t += ms;
            return t;
        }
    }
}
