using System.Collections.Generic;
using Entropile.Core.Balance;
using Entropile.Core.Bots;
using Entropile.Core.Universe;

namespace Entropile.Meta
{
    /// <summary>
    /// Outcomes of unattended universes, keyed by setup and balance version (implementation
    /// concept 3.5, review R13). An unattended universe depends only on its setup, never on
    /// presence, so a long absence is a chain of lookups. The same table is the unattended
    /// baseline M0 for the Cosmos weight. Persisted in MetaState.
    /// </summary>
    public sealed class AshfallCache
    {
        public sealed class Outcome
        {
            public double RealMin, Meaning, Constants;
            public int NewScars;
        }

        readonly BalanceConfig _balance;
        readonly Dictionary<string, Outcome> _table = new Dictionary<string, Outcome>();
        readonly IUniversePlayer _nobody;

        public int Hits { get; private set; }
        public int Misses { get; private set; }
        public int Count => _table.Count;

        public AshfallCache(BalanceConfig balance)
        {
            _balance = balance;
            _nobody = new BotPlayer(balance.Policies["journey"], Presence.Never);
        }

        public string KeyOf(UniverseSetup setup, double dtAway) => _balance.Version + "|" + dtAway.ToString("R") + "|" + setup.Key();

        public bool TryGet(UniverseSetup setup, double dtAway, out Outcome o) => _table.TryGetValue(KeyOf(setup, dtAway), out o);

        /// <summary>The cached outcome, or a fresh headless run (5–20 ms) stored for next time.</summary>
        public Outcome Get(UniverseSetup setup, double dtAway)
        {
            var key = KeyOf(setup, dtAway);
            if (_table.TryGetValue(key, out var o)) { Hits++; return o; }
            Misses++;
            var r = new UniverseSim(_balance.Universe, setup, _nobody, 0.0, dtAway).Run();
            o = new Outcome { RealMin = r.RealMin, Meaning = r.Meaning, Constants = r.Constants, NewScars = r.NewScars };
            _table[key] = o;
            return o;
        }

        public IEnumerable<KeyValuePair<string, Outcome>> Entries => _table;
        public void Put(string key, Outcome o) => _table[key] = o;
    }
}
