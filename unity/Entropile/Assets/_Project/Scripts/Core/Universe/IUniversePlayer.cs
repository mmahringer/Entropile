namespace Entropile.Core.Universe
{
    /// <summary>
    /// Whoever acts in a universe: a bot policy (tests, balance) or, later, the gesture layer that
    /// turns a human's Weaving into the same commands. The simulation asks at fixed points of each
    /// step, so a bot and a human are scheduled identically.
    /// </summary>
    public interface IUniversePlayer
    {
        /// <summary>Is the player looking at the Sky at absolute time <paramref name="absT"/> (seconds)?</summary>
        bool IsPresent(double absT);

        /// <summary>Real seconds between the player's acts while present.</summary>
        double ActEvery { get; }

        /// <summary>Bot shortcut for "the player puts the phone down when the fuse is lit".</summary>
        bool LooksAwayWhenFuseLit { get; }

        /// <summary>False once the player stops caring (the stop20 policy); also stops Self-Organization.</summary>
        bool AllowsBuying(double t);

        /// <summary>One act: buy Forms, weave Threads, tie or cut Knots via the sim's commands.</summary>
        void Act(UniverseSim sim, bool buyingAllowed);
    }
}
