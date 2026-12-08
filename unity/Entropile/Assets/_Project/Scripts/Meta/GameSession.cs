using System;
using System.Collections.Generic;
using Entropile.Core.Balance;
using Entropile.Core.Bots;
using Entropile.Core.Json;
using Entropile.Core.Universe;
using Entropile.Meta.Save;

namespace Entropile.Meta
{
    /// <summary>What the return screen shows after an absence (implementation concept 3.5 step 3).</summary>
    public sealed class ReturnSummary
    {
        public double AwaySeconds;
        public int UniversesEnded;            // Heat Deaths during the absence (incl. the one that was running)
        public double ConstantsBanked;
        public double BestMeaning;            // the best Ashfall universe: witnessed on return (Cosmos weight 1)
        public int CacheHits, FreshRuns;      // Ashfall lookups vs. headless runs
        public bool UniverseRunning;
        public List<string> Inscribed = new List<string>();   // the queued Invariant, if it was inscribed while away          // a universe is mid-way when the player looks again
    }

    /// <summary>
    /// The game between the Sky and the save file: the running universe, the journey state, the
    /// game clock, Heat Death and Big Bang, inscribing, and catching up after an absence.
    ///
    /// Away rules (implementation concept 3.5): the running universe is finished by the same
    /// simulation with nobody present; every following universe starts by Auto Big Bang with the
    /// same tuning rule and is taken from the Ashfall cache when its whole length fits into the
    /// absence. The game never inscribes on its own: Invariants are a player command (Q2).
    /// </summary>
    public sealed class GameSession
    {
        public BalanceConfig Balance { get; private set; }
        public JourneyRules Rules { get; private set; }
        BalanceConfig _pendingBalance;
        public JourneyState State { get; private set; }
        public UniverseSim Current { get; private set; }
        public double ConstantsMult { get; private set; } = 1.0;
        /// <summary>Game clock: seconds since 00:00 of the install day.</summary>
        public double Clock { get; private set; }
        double _finaleCarry;
        public double DtAway = 5.0;           // away step (real seconds), as in the journey simulation
        /// <summary>Off only in tests: every away universe is simulated instead of looked up.</summary>
        public bool UseAshfall = true;
        public readonly List<UniverseRecord> Observatory = new List<UniverseRecord>();
        /// <summary>Saved weaves (Archive): never reset.</summary>
        public readonly List<WeavePattern> Patterns = new List<WeavePattern>();
        /// <summary>The side slot (Brief Universes, Trials); null until the presentation attaches it.</summary>
        public SideSlot Side { get; private set; }
        /// <summary>Raised when a side universe ends, present or away.</summary>
        public event Action<SideResult> SideEnded;

        /// <summary>Attaches the side slot, restoring its Atlas and a side universe in progress from a save.</summary>
        public void AttachSide(SideSlot side, SaveGame g = null)
        {
            Side = side;
            if (g != null) side.Restore(g.Archive.Atlas, g.Archive.SideRun, Nobody);
        }

        /// <summary>Opens a Brief Universe or a Trial with the player at it.</summary>
        public bool StartSide(string kind, string trialId, IUniversePlayer player) => Side != null && Side.Start(kind, trialId, State, Clock, player);

        void AdvanceSide(double target)
        {
            if (Side == null || !Side.Busy) return;
            var res = Side.Play(target, State, Observatory.Count + 1);
            if (res == null) return;
            Observatory.Add(res.Record);              // the archive, never the Cosmos track (weight 0)
            SideEnded?.Invoke(res);
        }

        /// <summary>Player settings (Archive): never reset. Read and written by the presentation.</summary>
        public JsonObject Settings = new JsonObject();
        public Func<IUniversePlayer> PresentPlayer;

        static readonly IUniversePlayer Nobody = new AwayPlayer();

        public GameSession(BalanceConfig balance, JourneyRules rules, JourneyState state, double clock, Func<IUniversePlayer> presentPlayer)
        {
            Balance = balance;
            Rules = rules;
            State = state;
            Clock = clock;
            PresentPlayer = presentPlayer;
        }

        public static GameSession NewGame(BalanceConfig balance, JourneyRules rules, Func<IUniversePlayer> presentPlayer, bool paid = false)
        {
            var s = new GameSession(balance, rules, new JourneyState { Paid = paid }, rules.Config.InstallT, presentPlayer);
            s.BigBang(present: true);
            return s;
        }

        /// <summary>A new balance (remote config) takes effect at the next Big Bang, never mid-universe.</summary>
        public void QueueBalance(BalanceConfig next) => _pendingBalance = next;

        void ApplyPendingBalance()
        {
            if (_pendingBalance == null) return;
            var cache = Rules.Ashfall;               // keys carry the balance version: old outcomes stay apart
            Balance = _pendingBalance;
            Rules = new JourneyRules(Balance, Rules.Config, new AshfallCache(Balance));
            foreach (var kv in cache.Entries) Rules.Ashfall.Put(kv.Key, kv.Value);
            _pendingBalance = null;
        }

        /// <summary>Starts the next universe at the current clock with the setup the journey state gives.</summary>
        public void BigBang(bool present)
        {
            ApplyPendingBalance();
            var setup = Rules.BuildSetup(State, out double cmult);
            ConstantsMult = cmult;
            Current = new UniverseSim(Balance.Universe, setup, present ? PresentPlayer() : Nobody, Clock, DtAway);
        }

        /// <summary>The player's command on the Big Bang screen or the Invariants view.</summary>
        public bool Inscribe(string invariant)
        {
            if (!Rules.Inscribe(State, invariant)) return false;
            if (State.Queued == invariant) State.Queued = null;
            return true;
        }

        /// <summary>The player's command: this Invariant comes next, inscribed while away once affordable (null clears).</summary>
        public bool Queue(string invariant) => Rules.Queue(State, invariant);

        public bool WaitingForBigBang => Current == null;

        // ---- the Letting Go and Afterlight (concept 5.14) ----------------------------------------------

        /// <summary>Most memories a final universe holds (its nodes).</summary>
        public const int MaxMemories = 24;
        /// <summary>Away time runs the final universe down to this Epoch, then it waits for the player.</summary>
        public const double LastLightEpoch = 10;
        /// <summary>Raised when the final universe ends: the Last Light is over, the twelve words come next.</summary>
        public event Action<FinaleState> FinaleEnded;

        public bool InFinale => State.Finale != null;

        /// <summary>At 100 % Clarity, between universes, the Letting Go is offered (opt-in). Cosmos I only: later Cosmoi are not built.</summary>
        public bool LettingGoOffered(double clarity) =>
            State.Cosmos == 1 && State.Paid && State.FirstLaw == null && !InFinale && WaitingForBigBang && clarity >= 1.0 - 1e-9;

        /// <summary>The store content id of Cosmos II (products.json: cosmos_ember).</summary>
        public const string EmberContent = "cosmos.ember";

        /// <summary>
        /// The Letting Go is over: Afterlight can begin now (from the twelve words) or later, between universes,
        /// for a player who stayed in Cosmos I at rest. Whether they own Cosmos II is the store's question.
        /// </summary>
        public bool AfterlightReady =>
            State.Cosmos == 1 && ((State.Finale != null && State.Finale.Ended) || (State.AtRest && WaitingForBigBang));

        /// <summary>
        /// PROVISIONAL (the concept has no rule for an ending without Cosmos II): the twelve words become the
        /// first law, and the player stays in Cosmos I at rest. Invariants, budget and Scars stay; universes go
        /// on as before; the Letting Go is not offered again. Cosmos II can begin at any later Big Bang screen.
        /// </summary>
        public void RestAfterLettingGo(List<string> words)
        {
            if (State.Finale == null || !State.Finale.Ended) throw new InvalidOperationException("the Letting Go has not ended");
            State.FirstLaw = new List<string>(words);
            State.FirstLawMeaning = State.Finale.Meaning;
            State.Finale = null;
            BigBang(present: true);
        }

        /// <summary>The player's best past universes, best first: the final universe's nodes.</summary>
        public List<UniverseRecord> Memories()
        {
            var main = Observatory.FindAll(r => r.Kind == null);
            main.Sort((a, b) => b.Meaning.CompareTo(a.Meaning));
            if (main.Count > MaxMemories) main.RemoveRange(MaxMemories, main.Count - MaxMemories);
            return main;
        }

        /// <summary>Begins the final universe at 10^120 with the player present; Scars carry in as hot nodes.</summary>
        public bool BeginLettingGo()
        {
            if (!WaitingForBigBang || InFinale) return false;
            var mem = Memories();
            State.Finale = new FinaleState { Memories = mem.ConvertAll(r => r.Number) };
            ApplyPendingBalance();
            var setup = Rules.BuildSetup(State, out double cmult);
            setup.Order0 = 120.0;                         // it mirrors the first universe
            ConstantsMult = cmult;
            Current = new UniverseSim(Balance.Universe, setup, PresentPlayer(), Clock, DtAway);
            return true;
        }

        /// <summary>The final universe is in the Last Light (Epoch 10 or below): it only moves with the player here.</summary>
        public bool InLastLight => InFinale && Current != null && FinalEpoch <= LastLightEpoch;

        /// <summary>The final universe's Epoch from its Order (also before its first step).</summary>
        public double FinalEpoch => Current == null ? 0 : 120.0 * Current.LogOrder / Current.Setup.Order0;

        void EndFinale()
        {
            var r = Current.Result();
            State.Finale.Ended = true;
            State.Finale.Meaning = r.Meaning;
            var rec = new UniverseRecord
            {
                Number = Observatory.Count + 1, Day = (Clock - Rules.Config.InstallT) / 86400, Meaning = r.Meaning, Shaped = r.Shaped,
                Present = true, Fever = r.FeverSeen, Extinctions = r.Extinctions.Count, Scars = State.Scars, Size = 1, Kind = "final",
            };
            Observatory.Add(rec);                          // the sealed last page of the Observatory
            Current = null;
            FinaleEnded?.Invoke(State.Finale);
        }

        /// <summary>
        /// Afterlight: a new Cosmos (II, Ember). The twelve words become the first law; Invariants become
        /// Echoes (re-inscribe at half cost); budget, Scars, size and the Cosmos track start over. Patterns,
        /// the Observatory, the Atlas and settings stay (concept 5.12).
        /// </summary>
        public void BeginAfterlight(List<string> words = null)
        {
            if (!AfterlightReady) throw new InvalidOperationException("the Letting Go has not ended");
            words = words ?? State.FirstLaw;
            if (words == null) throw new ArgumentException("the first law needs words");
            double score = State.Finale != null ? State.Finale.Meaning : State.FirstLawMeaning;
            var echoes = new List<string>(State.Echoes);
            foreach (var n in State.Inscribed) if (!echoes.Contains(n)) echoes.Add(n);
            State = new JourneyState
            {
                Cosmos = State.Cosmos + 1, Paid = State.Paid, OfferOk = true, Dimension = State.Dimension, LastHealDay = State.LastHealDay,
                Echoes = echoes, FirstLaw = new List<string>(words), FirstLawMeaning = score,
            };
            ConstantsMult = 1.0;
            BigBang(present: true);
        }

        /// <summary>Present play: advance the running universe by <paramref name="seconds"/> of real time.</summary>
        public void Play(double seconds)
        {
            double target = Clock + seconds;
            AdvanceSide(target);
            if (Current == null) { Clock = target; return; }
            if (InFinale)
            {
                // the final universe keeps its own time: it waited in the Last Light while the player was away
                // carry the unspent part of a step to the next frame (a Step is a whole second, a frame is not)
                _finaleCarry += seconds;
                while (!Current.Ended && _finaleCarry > 0)
                {
                    double t0 = Current.T;
                    Current.Step();
                    _finaleCarry -= Current.T - t0;
                }
                Clock = target;
                if (Current.Ended) EndFinale();
                return;
            }
            while (!Current.Ended && Current.StartTime + Current.T < target) Current.Step();
            if (Current.Ended)
            {
                Clock = Current.StartTime + Current.T;
                Book(Current.Result(), Current.Setup);
                Current = null;                 // the Big Bang screen: inscribe, then BigBang(true)
                return;
            }
            // Real time, not the end of the last Step: a Step is a whole second and a frame is ~1/30 s.
            // Snapping the clock to the Step made every frame start a new Step (30x speed at 30 fps).
            Clock = target;
        }

        /// <summary>The player was away for <paramref name="seconds"/>: finish, chain, summarize.</summary>
        /// <param name="holdAtHeatDeath">
        /// A brief absence (a reload, a glance at another tab): the running universe may end, but no Auto Big Bang
        /// follows. The session waits at the Heat Death, as in present play, so the player still sees the epitaph and
        /// chooses the Invariants. Time past the end passes on the Big Bang screen (<see cref="Play"/> does the same).
        /// </param>
        public ReturnSummary CatchUp(double seconds, bool holdAtHeatDeath = false)
        {
            var sum = new ReturnSummary { AwaySeconds = Math.Max(0, seconds) };
            double target = Clock + sum.AwaySeconds;     // a clock that went backwards grants nothing
            if (Side != null && Side.Busy)
            {
                Side.Hand(Nobody);                       // the side universe ends unattended, beside the main chain
                AdvanceSide(target);
            }
            int hits0 = Rules.Ashfall.Hits, misses0 = Rules.Ashfall.Misses;
            int guard = 0;

            if (InFinale)
            {
                // the final universe falls to the Last Light and waits there; no Auto Big Bang after it
                if (Current != null)
                {
                    Current = UniverseSim.Restore(Balance.Universe, Current.Snapshot(), Nobody);
                    while (!Current.Ended && FinalEpoch > LastLightEpoch && Current.StartTime + Current.T < target) Current.Step();
                }
                Clock = Math.Max(Clock, target);
                sum.UniverseRunning = Current != null;
                return sum;
            }
            if (holdAtHeatDeath)
            {
                if (Current != null)
                {
                    Current = UniverseSim.Restore(Balance.Universe, Current.Snapshot(), Nobody);
                    RunUntil(target, sum);
                }
                if (Current == null) Clock = Math.Max(Clock, target);     // waiting at the Heat Death
                Finish(sum, hits0, misses0);
                return sum;
            }
            // 1. finish the running universe with nobody present
            if (Current != null)
            {
                Current = UniverseSim.Restore(Balance.Universe, Current.Snapshot(), Nobody);
                if (!RunUntil(target, sum)) { Finish(sum, hits0, misses0); return sum; }
            }
            // 2. Auto Big Bangs; whole universes come from the Ashfall cache
            while (Clock < target && guard++ < 100000)
            {
                ApplyPendingBalance();
                var setup = Rules.BuildSetup(State, out double cmult);
                ConstantsMult = cmult;
                var o = UseAshfall ? Rules.Ashfall.Get(setup, DtAway) : null;
                if (o != null && Clock + o.RealMin * 60 <= target)
                {
                    var r = new UniverseResult
                    {
                        RealMin = o.RealMin, Meaning = o.Meaning, Constants = o.Constants, NewScars = o.NewScars,
                        Size = setup.Order0 / 120.0, ConstantsPerH = o.Constants / o.RealMin * 60,
                    };
                    Clock += o.RealMin * 60;
                    Book(r, setup, sum);
                    continue;
                }
                Current = new UniverseSim(Balance.Universe, setup, Nobody, Clock, DtAway);
                if (!RunUntil(target, sum)) break;      // still running when the player looks again
            }
            Finish(sum, hits0, misses0);
            return sum;
        }

        /// <summary>The player looks again: the running universe continues with them present.</summary>
        public void Resume()
        {
            if (Current != null && !Current.Ended)
                Current = UniverseSim.Restore(Balance.Universe, Current.Snapshot(), PresentPlayer());
        }

        bool RunUntil(double target, ReturnSummary sum)
        {
            while (!Current.Ended && Current.StartTime + Current.T < target) Current.Step();
            Clock = Current.StartTime + Current.T;
            if (!Current.Ended) return false;
            Book(Current.Result(), Current.Setup, sum);
            Current = null;
            return true;
        }

        void Finish(ReturnSummary sum, int hits0, int misses0)
        {
            sum.UniverseRunning = Current != null;
            sum.CacheHits = Rules.Ashfall.Hits - hits0;
            sum.FreshRuns = Rules.Ashfall.Misses - misses0;
            if (Clock < 0) Clock = 0;
        }

        /// <summary>The last universe that ended, and the setup it ran with (Heat Death screen, epitaph).</summary>
        public UniverseRecord LastEnded { get; private set; }
        public UniverseSetup LastSetup { get; private set; }
        /// <summary>Raised for every Heat Death, present or away.</summary>
        public event Action<UniverseRecord, UniverseSetup> HeatDeath;

        void Book(UniverseResult r, UniverseSetup setup, ReturnSummary sum = null)
        {
            var rec = Rules.HeatDeath(State, setup, ConstantsMult, r, Clock, DtAway);
            LastEnded = rec;
            LastSetup = setup;
            rec.Number = Observatory.Count + 1;
            HeatDeath?.Invoke(rec, setup);
            State.PrevMeaning = r.Meaning;
            State.Universes.Add(rec);
            Observatory.Add(rec);
            if (sum == null) return;
            string q = State.Queued;
            if (Rules.InscribeQueued(State)) sum.Inscribed.Add(q);    // away: only what the player queued
            sum.UniversesEnded++;
            sum.ConstantsBanked += rec.Constants;
            sum.BestMeaning = Math.Max(sum.BestMeaning, rec.Meaning);
        }

        // ---- save --------------------------------------------------------------------------------

        public SaveGame ToSave(double nowUnix)
        {
            var g = new SaveGame { BalanceVersion = Balance.Version, SavedAtUnix = nowUnix, JourneyClock = Clock };
            g.Run.Universe = Current?.Snapshot();
            g.Run.ConstantsMult = ConstantsMult;
            g.CaptureJourney(State, Rules.Ashfall);
            g.Archive.Observatory = new List<UniverseRecord>(Observatory);
            g.Archive.Patterns = new List<WeavePattern>(Patterns);
            g.Archive.Settings = Settings;
            if (Side != null)
            {
                g.Archive.Atlas = Side.Atlas;
                g.Archive.SideRun = Side.Capture();
            }
            return g;
        }

        /// <summary>Loads a save; the universe continues with nobody present until <see cref="Resume"/>.</summary>
        public static GameSession FromSave(BalanceConfig balance, JourneyRules rules, SaveGame g, Func<IUniversePlayer> presentPlayer)
        {
            var s = new GameSession(balance, rules, g.RestoreJourney(rules.Ashfall), g.JourneyClock, presentPlayer)
            {
                ConstantsMult = g.Run.ConstantsMult,
            };
            s.Observatory.AddRange(g.Archive.Observatory);
            s.Patterns.AddRange(g.Archive.Patterns);
            s.Settings = g.Archive.Settings ?? new JsonObject();
            if (g.Run.Universe != null) s.Current = UniverseSim.Restore(balance.Universe, g.Run.Universe, Nobody);
            return s;
        }

        /// <summary>Nobody at the Sky: Self-Organization and Attunement do the work.</summary>
        sealed class AwayPlayer : IUniversePlayer
        {
            public bool IsPresent(double absT) => false;
            public double ActEvery => double.PositiveInfinity;
            public bool LooksAwayWhenFuseLit => false;
            public bool AllowsBuying(double t) => true;
            public void Act(UniverseSim sim, bool buyingAllowed) { }
        }
    }
}
