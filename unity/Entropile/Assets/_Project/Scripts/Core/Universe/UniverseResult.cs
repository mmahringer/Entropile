using System.Collections.Generic;

namespace Entropile.Core.Universe
{
    /// <summary>What a finished universe leaves behind (Heat Death summary).</summary>
    public sealed class UniverseResult
    {
        public double RealMin, Meaning, Constants, ConstantsPerH, MaxH, Attune, Size;
        public int NewScars, HandActs;
        public bool Shaped, Present, FeverSeen;
        public List<double> Extinctions = new List<double>();   // Epochs of Extinction events
        public Dictionary<string, double> UnlockTimesSec = new Dictionary<string, double>();
        public double[] Forms = new double[Universe.Forms.Count];
    }

    /// <summary>A beat of the universe the UI, the Witness and the parity test listen to.</summary>
    public readonly struct UniverseEvent
    {
        public readonly double T;       // universe-local real seconds
        public readonly double Epoch;
        public readonly string Kind;    // unlock:&lt;name&gt;, fever_enter, fever_exit, fuse_lit, extinction, heat_death

        public UniverseEvent(double t, double epoch, string kind) { T = t; Epoch = epoch; Kind = kind; }
        public override string ToString() => $"{T:0} s, Epoch {Epoch:0.0}: {Kind}";
    }

    /// <summary>Per-Epoch state, written when the universe crosses an integer Epoch (parity traces).</summary>
    public sealed class EpochRow
    {
        public int Epoch;
        public double T, LogO, Light, H, Tension, MeaningAcc, HotTimer, Attune;
        public int HandActs, Threads, Knots;
        public double ThreadStrength, KnotStrength;
        public double[] Forms = new double[Universe.Forms.Count];
        public Dictionary<Form, double> Eta = new Dictionary<Form, double>();
    }
}
