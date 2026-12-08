using System.Collections.Generic;

namespace Entropile.Meta
{
    /// <summary>
    /// What persists across Heat Deaths (concept 5.12: MetaState + CosmosState): the uninscribed
    /// Constants budget, inscribed Invariants, Scars and their healing, the Cosmos and its history.
    /// Tuning is not stored: it is rebuilt from the budget at every Big Bang.
    /// </summary>
    public sealed class JourneyState
    {
        public int Cosmos = 1;                 // 1, or 2 after the Letting Go (Afterlight "Ember")
        public bool Paid = true;               // the unlock purchase (free tier: FreeInvariants)
        public bool OfferOk;                   // the unlock has been offered (O5)
        public double Budget;                  // uninscribed Constants (the tuning budget)
        public List<string> Inscribed = new List<string>();
        public string Queued;                  // the Invariant the player picked to come next (null = none)
        public int Scars;
        public int LastHealDay = -1;
        public double PrevMeaning;
        public int Dimension = 3;              // the player's pick once Dimensions is inscribed
        public List<UniverseRecord> Universes = new List<UniverseRecord>();
        public List<string> Echoes = new List<string>();     // Invariants of earlier Cosmoi (re-inscribe at half cost)
        public List<string> FirstLaw;          // the twelve words of the Letting Go: the player's first law (Afterlight)
        public double FirstLawMeaning;         // the ending's score (the final universe's Meaning): what the first law carries
        public FinaleState Finale;             // the Letting Go in progress (null otherwise)

        public bool First => Universes.Count == 0;

        /// <summary>The Letting Go is over and the player stays in Cosmos I without Cosmos II (yet).</summary>
        public bool AtRest => Cosmos == 1 && FirstLaw != null && Finale == null;
    }

    /// <summary>The Letting Go (concept 5.14): the final universe of memories and how it ended.</summary>
    public sealed class FinaleState
    {
        public List<int> Memories = new List<int>();   // Observatory numbers of the universes that became its nodes
        public bool Ended;
        public double Meaning;                         // the ending's score: the Meaning of the final universe
    }

    /// <summary>One finished universe, as the Observatory and the Cosmos track see it.</summary>
    public sealed class UniverseRecord
    {
        public double Day, Meaning, W, M0, Size, Constants;
        public bool Shaped, Fever, Present;
        public int Extinctions, Scars;
        public int Number;                     // the universe's number over the whole game (Observatory)
        public int NewScars;                   // Scars this universe left
        public string Epitaph;                 // the Witness's epitaph (null until written)
        public string Kind;                    // null: the main chain; "brief" or "trial": the side slot (Cosmos weight 0)
    }
}
