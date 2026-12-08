using System;
using System.Collections.Generic;
using Entropile.Core.Json;

namespace Entropile.Meta.Save
{
    /// <summary>
    /// The save file: four sections, one reset rule each (concept 5.12, implementation concept 3.6).
    /// <list type="table">
    /// <item><term>RunState</term><description>the running universe (snapshot). Heat Death: reset. Afterlight: reset.</description></item>
    /// <item><term>MetaState</term><description>budget, Invariants, Scars, Dimension, offer, Ashfall cache. Heat Death: persists. Afterlight: budget, Scars reset; Invariants become Echoes.</description></item>
    /// <item><term>CosmosState</term><description>Cosmos number, universes on its track (Clarity). Heat Death: persists. Afterlight: a new Cosmos.</description></item>
    /// <item><term>ArchiveState</term><description>Observatory of every universe, epitaph history, settings. Always persists.</description></item>
    /// </list>
    /// </summary>
    public sealed class SaveGame
    {
        public const int CurrentVersion = 1;

        public int Version = CurrentVersion;
        public string BalanceVersion;
        public double SavedAtUnix;                 // wall clock of the last save (UTC seconds)
        public double JourneyClock;                // the game's own clock: seconds since day 0, 00:00 of install
        public RunState Run = new RunState();
        public MetaState Meta = new MetaState();
        public CosmosState Cosmos = new CosmosState();
        public ArchiveState Archive = new ArchiveState();

        public sealed class RunState
        {
            public JsonObject Universe;            // UniverseSim.Snapshot(), null between universes
            public double ConstantsMult = 1.0;     // Braid, fixed at the Big Bang
        }

        public sealed class MetaState
        {
            public double Budget;
            public List<string> Inscribed = new List<string>();
            public string Queued;                       // resets with the Invariants (Afterlight)
            public List<string> Echoes = new List<string>();    // Invariants of earlier Cosmoi (half cost)
            public int Scars;
            public int LastHealDay = -1;
            public double PrevMeaning;
            public int Dimension = 3;
            public bool Paid;
            public bool OfferOk;
            public List<string> FirstLaw;                       // the twelve words (Afterlight), persists
            public double FirstLawMeaning;                      // the ending's score the first law carries, persists
            public FinaleState Finale;                          // the Letting Go in progress
            public Dictionary<string, AshfallCache.Outcome> Ashfall = new Dictionary<string, AshfallCache.Outcome>();
        }

        public sealed class CosmosState
        {
            public int Cosmos = 1;
            public List<UniverseRecord> Universes = new List<UniverseRecord>();   // this Cosmos's track
        }

        public sealed class ArchiveState
        {
            public List<UniverseRecord> Observatory = new List<UniverseRecord>(); // every universe ever
            public List<WeavePattern> Patterns = new List<WeavePattern>();         // saved weaves (5.8), forever
            public AtlasState Atlas = new AtlasState();                             // what the side slot gave, forever
            public SideRun SideRun;                                                 // a Brief Universe or Trial in progress
            public JsonObject Settings = new JsonObject();
        }

        // ---- reset rules -------------------------------------------------------------------------

        /// <summary>Heat Death: only the running universe goes.</summary>
        public void ResetForHeatDeath()
        {
            Run = new RunState();
        }

        /// <summary>The Letting Go: a new Cosmos with Echoes of the old Invariants; the Archive stays.</summary>
        public void ResetForAfterlight()
        {
            Run = new RunState();
            var echoes = new List<string>(Meta.Echoes);
            foreach (var n in Meta.Inscribed) if (!echoes.Contains(n)) echoes.Add(n);
            Meta = new MetaState
            {
                Echoes = echoes, Dimension = Meta.Dimension, Paid = Meta.Paid, OfferOk = true, Ashfall = Meta.Ashfall,
                FirstLaw = Meta.FirstLaw, FirstLawMeaning = Meta.FirstLawMeaning,
            };
            Cosmos = new CosmosState { Cosmos = Cosmos.Cosmos + 1 };
        }

        // ---- journey state <-> save ----------------------------------------------------------------

        public void CaptureJourney(JourneyState s, AshfallCache cache)
        {
            Meta.Budget = s.Budget; Meta.Inscribed = new List<string>(s.Inscribed); Meta.Queued = s.Queued; Meta.Scars = s.Scars;
            Meta.LastHealDay = s.LastHealDay; Meta.PrevMeaning = s.PrevMeaning; Meta.Dimension = s.Dimension;
            Meta.Paid = s.Paid; Meta.OfferOk = s.OfferOk;
            Meta.Echoes = new List<string>(s.Echoes); Meta.FirstLaw = s.FirstLaw == null ? null : new List<string>(s.FirstLaw);
            Meta.FirstLawMeaning = s.FirstLawMeaning;
            Meta.Finale = s.Finale;
            Meta.Ashfall = new Dictionary<string, AshfallCache.Outcome>();
            foreach (var kv in cache.Entries) Meta.Ashfall[kv.Key] = kv.Value;
            Cosmos.Cosmos = s.Cosmos;
            Cosmos.Universes = new List<UniverseRecord>(s.Universes);
        }

        public JourneyState RestoreJourney(AshfallCache cache)
        {
            foreach (var kv in Meta.Ashfall) cache.Put(kv.Key, kv.Value);
            return new JourneyState
            {
                Cosmos = Cosmos.Cosmos, Paid = Meta.Paid, OfferOk = Meta.OfferOk, Budget = Meta.Budget,
                Inscribed = new List<string>(Meta.Inscribed), Queued = Meta.Queued, Scars = Meta.Scars, LastHealDay = Meta.LastHealDay,
                PrevMeaning = Meta.PrevMeaning, Dimension = Meta.Dimension, Universes = new List<UniverseRecord>(Cosmos.Universes),
                Echoes = new List<string>(Meta.Echoes), FirstLaw = Meta.FirstLaw == null ? null : new List<string>(Meta.FirstLaw),
                FirstLawMeaning = Meta.FirstLawMeaning, Finale = Meta.Finale,
            };
        }
    }
}
