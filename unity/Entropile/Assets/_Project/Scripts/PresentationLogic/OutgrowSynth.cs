using System;

namespace Entropile.PresentationLogic
{
    /// <summary>
    /// The Outgrow voices, synthesised (no audio files): pentatonic notes that climb with a chain
    /// reaction, a filtered boom per supernova, the rising tone of a cloud being charged.
    /// </summary>
    public static class OutgrowSynth
    {
        public const int Rate = 22050;
        static readonly int[] Scale = { 0, 2, 4, 7, 9 };

        /// <summary>Step 0 is A3; every five steps is an octave higher (the prototype's note()).</summary>
        public static double Frequency(int step)
        {
            int oct = (int)Math.Floor(step / 5.0), k = ((step % 5) + 5) % 5;
            return Math.Min(4000, 220 * Math.Pow(2, (oct * 12 + Scale[k]) / 12.0));
        }

        /// <summary>A soft triangle note with a fast attack and an exponential fall.</summary>
        public static float[] Note(int step, double seconds = 0.45)
        {
            int n = (int)(seconds * Rate);
            var x = new float[n];
            double f = Frequency(step);
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)Rate, ph = t * f % 1.0;
                double tri = 4 * Math.Abs(ph - 0.5) - 1;
                double env = Math.Min(1, t / 0.01) * Math.Exp(-t * 7 / seconds);
                x[i] = (float)(0.5 * tri * env);
            }
            return x;
        }

        /// <summary>Low-passed noise falling away: the supernova. A bigger chain rumbles lower and longer.</summary>
        public static float[] Boom(int size, int seed = 1)
        {
            double seconds = 0.5 + 0.08 * Math.Min(8, size);
            int n = (int)(seconds * Rate);
            var x = new float[n];
            var rng = new Random(seed);
            double cut = Math.Min(0.25, (300 + size * 120) * 2 * Math.PI / Rate), y = 0;
            for (int i = 0; i < n; i++)
            {
                double fall = 1 - i / (double)n;
                y += cut * ((rng.NextDouble() * 2 - 1) - y);
                x[i] = (float)Math.Max(-1, Math.Min(1, y * 2.2 * fall * fall));
            }
            return x;
        }

        /// <summary>One second of a sine that loops without a click (the charge tone; its pitch is raised live).</summary>
        public static float[] Hum(double freq = 180)
        {
            var x = new float[Rate];
            double f = Math.Round(freq);
            for (int i = 0; i < x.Length; i++) x[i] = (float)(0.35 * Math.Sin(2 * Math.PI * f * i / Rate));
            return x;
        }
    }
}
