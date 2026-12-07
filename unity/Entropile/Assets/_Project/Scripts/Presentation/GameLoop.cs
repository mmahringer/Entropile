using Entropile.Core.Balance;
using Entropile.Core.Universe;
using UnityEngine;

namespace Entropile.Presentation
{
    /// <summary>
    /// Grey-box game loop (implementation concept 3.4): accumulates unscaled real time and steps the
    /// universe at the simulator's fixed 1 s present step. Until the Sky and the gesture layer exist,
    /// the player is a passive watcher and the loop only logs the universe's beats.
    /// </summary>
    public sealed class GameLoop : MonoBehaviour
    {
        [SerializeField] TextAsset balanceJson;      // Assets/_Project/Definitions/balance.json
        [SerializeField, Min(1f)] float timeScale = 1f;   // editor fast-forward for the grey box

        UniverseSim _sim;
        double _accumulator;
        int _eventsLogged;

        public UniverseSim Universe => _sim;

        void Start()
        {
            var balance = BalanceConfig.FromJson(balanceJson.text);
            _sim = new UniverseSim(balance.Universe, new UniverseSetup(), new WatchingPlayer());
            Debug.Log($"Entropile: Big Bang, balance {balance.Version}");
        }

        void Update()
        {
            if (_sim == null || _sim.Ended) return;
            _accumulator += Time.unscaledDeltaTime * timeScale;
            // The present step is 1 s real; the sim advances by its own dt per Step.
            while (_accumulator >= 1.0 && !_sim.Ended)
            {
                double before = _sim.T;
                _sim.Step();
                _accumulator -= _sim.T - before;
            }
            for (; _eventsLogged < _sim.Events.Count; _eventsLogged++)
                Debug.Log($"Entropile: {_sim.Events[_eventsLogged]}");
            if (_sim.Ended)
            {
                var r = _sim.Result();
                Debug.Log($"Entropile: Heat Death after {r.RealMin:0.0} min, Meaning {r.Meaning:P1}, Constants {r.Constants:0.0}");
            }
        }

        /// <summary>Present, never acts: Self-Organization does the work once it unlocks.</summary>
        sealed class WatchingPlayer : IUniversePlayer
        {
            public bool IsPresent(double absT) => Application.isFocused;
            public double ActEvery => double.PositiveInfinity;
            public bool LooksAwayWhenFuseLit => false;
            public bool AllowsBuying(double t) => true;
            public void Act(UniverseSim sim, bool buyingAllowed) { }
        }
    }
}
