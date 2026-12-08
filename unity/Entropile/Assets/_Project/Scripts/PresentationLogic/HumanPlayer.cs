using System.Collections.Generic;
using Entropile.Core.Universe;

namespace Entropile.PresentationLogic
{
    /// <summary>A command from the Sky or a sheet, applied at the next simulation step.</summary>
    public abstract class Command
    {
        public abstract bool Apply(UniverseSim sim);

        public sealed class BuyForm : Command
        {
            public Form Form;
            public override bool Apply(UniverseSim sim) => sim.Buy(Form);
        }

        /// <summary>PROVISIONAL tap boost: a tap on a node stirs its tier for a burst of Light (0 while it rests).</summary>
        public sealed class Stir : Command
        {
            public Form Tier;
            /// <summary>The Light the stir released, once applied.</summary>
            public double Gained;
            public override bool Apply(UniverseSim sim) => (Gained = sim.Stir(Tier)) > 0;
        }

        /// <summary>PROVISIONAL drifting light: swiped into a node, its tier glows.</summary>
        public sealed class GuideDrift : Command
        {
            public Form Tier;
            public override bool Apply(UniverseSim sim) => sim.Guide(Tier);
        }

        /// <summary>PROVISIONAL era crossroads: takes one side; its law holds for the rest of the universe.</summary>
        public sealed class ChooseLaw : Command
        {
            public int Crossroads, Option;
            public override bool Apply(UniverseSim sim) => sim.ChooseLaw(Crossroads, Option);
        }

        public sealed class WeaveChain : Command
        {
            public Form[] Tiers;
            public bool SkipsTiers;
            public override bool Apply(UniverseSim sim)
            {
                var th = sim.MakeThread(Tiers);
                if (SkipsTiers)
                {
                    th.Res = 1.0;                                  // no Resonance across a gap
                    th.Leak = sim.Params.SkipLeak;                 // tier-skipping leaks heat (5.8)
                }
                if (sim.FlareOpen) th.Strength = sim.Params.FlareStrength;   // grey box: any open Flare; per node later
                return sim.Weave(th);
            }
        }

        public sealed class TieKnot : Command
        {
            public override bool Apply(UniverseSim sim) => sim.TieKnot();
        }

        public sealed class Cut : Command
        {
            public WovenThread Thread;
            public override bool Apply(UniverseSim sim) => sim.CutThread(Thread);
        }

        public sealed class CutKnot : Command
        {
            public override bool Apply(UniverseSim sim) => sim.CutOldestKnot();
        }
    }

    /// <summary>
    /// The human at the Sky as an <see cref="IUniversePlayer"/>: presence comes from the presence
    /// tracker, acts are the queued commands of gestures and sheets. Acts every step while present,
    /// so a Thread drawn mid-second applies at the next step.
    /// </summary>
    public sealed class HumanPlayer : IUniversePlayer
    {
        readonly Queue<Command> _queue = new Queue<Command>();
        public bool Present = true;
        public readonly List<(Command cmd, bool ok)> Log = new List<(Command, bool)>();   // the command log (3.1)
        /// <summary>Every applied command and whether it took (the Sky's feedback listens here).</summary>
        public System.Action<Command, bool> Applied;

        public void Enqueue(Command c) => _queue.Enqueue(c);
        public int Pending => _queue.Count;

        public bool IsPresent(double absT) => Present;
        public double ActEvery => 0;
        public bool LooksAwayWhenFuseLit => false;
        public bool AllowsBuying(double t) => true;

        /// <summary>
        /// Applies the queued commands now, between steps, instead of at the next whole-second step: a tap
        /// answers in the same frame. Same state as the start of the next step, so the run stays the same.
        /// </summary>
        public void Flush(UniverseSim sim)
        {
            if (sim != null && !sim.Ended && Present) Act(sim, true);
        }

        public void Act(UniverseSim sim, bool buyingAllowed)
        {
            while (_queue.Count > 0)
            {
                var c = _queue.Dequeue();
                bool ok = c.Apply(sim);
                Log.Add((c, ok));
                Applied?.Invoke(c, ok);
            }
        }
    }
}
