using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Entropile.Core.Bots;
using Entropile.Core.Json;
using Entropile.Core.Universe;
using Entropile.Meta;
using Entropile.Meta.Save;
using Xunit;
using Xunit.Abstractions;

namespace Entropile.Core.Tests
{
    /// <summary>Snapshots, saves, reset rules and away catch-up (implementation concept 3.5, 3.6, 10).</summary>
    public class SessionTests
    {
        readonly ITestOutputHelper _out;
        public SessionTests(ITestOutputHelper output) => _out = output;

        static JourneyRules Rules(TuningSteps t = TuningSteps.Whole)
        {
            var cfg = JourneyConfig.From(Repo.Balance);
            cfg.TuningSteps = t;
            cfg.Inscribe = InscribeRule.NextCheckin;
            return new JourneyRules(Repo.Balance, cfg);
        }

        static IUniversePlayer Careful() => new BotPlayer(Repo.Balance.Policies["journey"], Presence.Always);

        static GameSession LateSession(JourneyRules rules)
        {
            var st = new JourneyState { Paid = true, OfferOk = true, Budget = 30000, Dimension = 3 };
            st.Inscribed.AddRange(rules.Config.Invariants.Select(i => i.Name));
            st.Universes.Add(new UniverseRecord { Shaped = true, Meaning = 1.4, W = 1, M0 = 1.3, Size = 4.5 });
            var s = new GameSession(Repo.Balance, rules, st, rules.Config.InstallT + 30 * 86400, Careful);
            s.BigBang(present: true);
            return s;
        }

        [Fact]
        public void A_universe_continues_identically_after_snapshot_and_restore()
        {
            var whole = Sim.Make("knotter", Sim.Setup("{\"minds\": true, \"knots\": true}"));
            var r0 = whole.Run();
            var cut = Sim.Make("knotter", Sim.Setup("{\"minds\": true, \"knots\": true}"));
            for (int i = 0; i < 1500; i++) cut.Step();
            var json = JsonWriter.Write(cut.Snapshot());
            var rest = UniverseSim.Restore(Repo.Balance.Universe, JsonReader.ParseObject(json),
                                           new BotPlayer(Repo.Balance.Policies["knotter"]));
            var r1 = rest.Run();
            Assert.Equal(r0.Meaning, r1.Meaning);
            Assert.Equal(r0.RealMin, r1.RealMin);
            Assert.Equal(r0.Extinctions, r1.Extinctions);
            Assert.Equal(r0.HandActs, r1.HandActs);
        }

        [Theory]
        [InlineData(TuningSteps.Whole)]
        [InlineData(TuningSteps.Tenths)]
        public void Away_catch_up_from_the_Ashfall_cache_equals_simulating_every_universe(TuningSteps t)
        {
            var a = LateSession(Rules(t));
            var b = LateSession(Rules(t));
            b.UseAshfall = false;
            a.Play(20 * 60); b.Play(20 * 60);
            var sa = a.CatchUp(36 * 3600);
            var sb = b.CatchUp(36 * 3600);
            Assert.Equal(sb.UniversesEnded, sa.UniversesEnded);
            Assert.Equal(b.State.Budget, a.State.Budget);
            Assert.Equal(b.Clock, a.Clock);
            Assert.Equal(b.State.Universes.Select(u => u.Meaning), a.State.Universes.Select(u => u.Meaning));
            _out.WriteLine($"{t}: {sa.UniversesEnded} universes in 36 h, {sa.CacheHits} cache hits, {sa.FreshRuns} fresh runs");
        }

        [Fact]
        public void Catching_up_in_two_parts_across_a_save_equals_one_long_absence()
        {
            var rules1 = Rules();
            var one = LateSession(rules1);
            one.Play(10 * 60);
            one.CatchUp(30 * 3600);

            var rules2 = Rules();
            var two = LateSession(rules2);
            two.Play(10 * 60);
            two.CatchUp(11.3 * 3600);
            var json = SaveSerializer.Write(two.ToSave(0));
            var loaded = GameSession.FromSave(Repo.Balance, Rules(), SaveSerializer.Read(json), Careful);
            loaded.CatchUp(30 * 3600 - 11.3 * 3600);

            Assert.Equal(one.State.Universes.Count, loaded.State.Universes.Count);
            Assert.Equal(one.State.Budget, loaded.State.Budget, 9);
            Assert.Equal(one.Clock, loaded.Clock, 6);
        }

        [Fact]
        public void A_brief_absence_holds_at_the_Heat_Death_instead_of_an_Auto_Big_Bang()
        {
            var s = LateSession(Rules());
            int before = s.State.Universes.Count;
            double clock = s.Clock;
            var sum = s.CatchUp(48 * 3600, holdAtHeatDeath: true);
            Assert.Equal(1, sum.UniversesEnded);                 // the running universe ends ...
            Assert.True(s.WaitingForBigBang);                     // ... and waits for the player's Big Bang
            Assert.Equal(before + 1, s.State.Universes.Count);
            Assert.Same(s.LastEnded, s.State.Universes[^1]);
            Assert.Equal(clock + 48 * 3600, s.Clock, 6);          // the time still passes, as on the Big Bang screen

            var again = s.CatchUp(600, holdAtHeatDeath: true);   // a reload while on the Heat Death screen
            Assert.Equal(0, again.UniversesEnded);
            Assert.True(s.WaitingForBigBang);

            s.BigBang(present: true);
            Assert.False(s.WaitingForBigBang);
        }

        [Fact]
        public void A_brief_absence_that_ends_nothing_matches_a_normal_catch_up()
        {
            var a = LateSession(Rules());
            var b = LateSession(Rules());
            a.CatchUp(90, holdAtHeatDeath: true);
            b.CatchUp(90);
            Assert.False(a.WaitingForBigBang);
            Assert.Equal(b.Clock, a.Clock, 9);
            Assert.Equal(b.Current.LogOrder, a.Current.LogOrder, 12);
        }

        [Fact]
        public void A_clock_that_went_backwards_grants_nothing()
        {
            var s = LateSession(Rules());
            double budget = s.State.Budget, clock = s.Clock;
            var sum = s.CatchUp(-3600);
            Assert.Equal(0, sum.UniversesEnded);
            Assert.Equal(budget, s.State.Budget);
            Assert.Equal(clock, s.Clock);
        }

        [Fact]
        public void Absence_never_inscribes()
        {
            var s = LateSession(Rules());
            s.State.Inscribed.RemoveAt(s.State.Inscribed.Count - 1);
            int n = s.State.Inscribed.Count;
            s.CatchUp(48 * 3600);
            Assert.Equal(n, s.State.Inscribed.Count);
            s.State.Budget = Math.Max(s.State.Budget, 240000);
            Assert.True(s.Inscribe("Conservation of Memory"));    // the player does it on return
        }

        [Fact]
        public void Absence_inscribes_only_the_queued_Invariant_once_affordable()
        {
            var s = LateSession(Rules());
            string last = s.State.Inscribed[s.State.Inscribed.Count - 1];
            s.State.Inscribed.RemoveAt(s.State.Inscribed.Count - 1);
            double cost = s.Rules.Config.Invariant(last).Cost * s.Rules.CostMult(s.State);
            s.State.Budget = cost - 1;                            // not affordable now; one away universe covers it
            Assert.False(s.Inscribe(last));
            Assert.True(s.Queue(last));
            int n = s.State.Inscribed.Count;
            var sum = s.CatchUp(48 * 3600);
            Assert.Contains(last, s.State.Inscribed);
            Assert.Equal(n + 1, s.State.Inscribed.Count);         // nothing else
            Assert.Equal(new[] { last }, sum.Inscribed);
            Assert.Null(s.State.Queued);
            Assert.False(s.Queue(last));                          // already inscribed
        }

        [Fact]
        public void The_queue_survives_a_save()
        {
            var s = LateSession(Rules());
            s.State.Inscribed.RemoveAt(s.State.Inscribed.Count - 1);
            var name = s.Rules.Config.Invariants.Find(i => !s.State.Inscribed.Contains(i.Name)).Name;
            Assert.True(s.Queue(name));
            var json = Entropile.Meta.Save.SaveSerializer.Write(s.ToSave(0));
            var back = Entropile.Meta.Save.SaveSerializer.Read(json);
            Assert.Equal(name, back.Meta.Queued);
        }

        [Fact]
        public void A_two_day_absence_late_in_the_journey_is_cheap()
        {
            foreach (var t in new[] { TuningSteps.Whole, TuningSteps.Tenths })
            {
                var s = LateSession(Rules(t));
                var sw = Stopwatch.StartNew();
                var sum = s.CatchUp(48 * 3600);
                _out.WriteLine($"{t}: 48 h away = {sum.UniversesEnded} universes, {sum.CacheHits} cache hits, " +
                               $"{sum.FreshRuns} fresh runs, {sw.ElapsedMilliseconds} ms");
                Assert.True(sw.ElapsedMilliseconds < 5000);
            }
        }

        [Fact]
        public void Heat_Death_resets_only_the_run_and_Afterlight_keeps_the_archive()
        {
            var s = LateSession(Rules());
            s.Play(30 * 60);
            var g = s.ToSave(0);
            g.Archive.Observatory.Add(new UniverseRecord { Meaning = 1 });
            Assert.NotNull(g.Run.Universe);
            double budget = g.Meta.Budget;
            g.ResetForHeatDeath();
            Assert.Null(g.Run.Universe);
            Assert.Equal(budget, g.Meta.Budget);
            int inscribed = g.Meta.Inscribed.Count, observed = g.Archive.Observatory.Count;
            g.ResetForAfterlight();
            Assert.Equal(0, g.Meta.Budget);
            Assert.Empty(g.Meta.Inscribed);
            Assert.Equal(inscribed, g.Meta.Echoes.Count);
            Assert.Equal(0, g.Meta.Scars);
            Assert.Equal(2, g.Cosmos.Cosmos);
            Assert.Empty(g.Cosmos.Universes);
            Assert.Equal(observed, g.Archive.Observatory.Count);
        }

        [Fact]
        public void A_corrupt_save_falls_back_to_the_backup()
        {
            var dir = Path.Combine(Path.GetTempPath(), "entropile-save-" + Guid.NewGuid());
            var store = new SaveStore(dir);
            var s = LateSession(Rules());
            store.Save(s.ToSave(1));
            s.Play(5 * 60);
            store.Save(s.ToSave(2));
            File.WriteAllText(store.MainPath, "{\"version\": 1, \"run\": {");   // torn write
            var g = store.Load(out var used);
            Assert.Equal(store.BackupPath, used);
            Assert.Equal(1, g.SavedAtUnix);
            Directory.Delete(dir, true);
        }

        [Fact]
        public void A_deleted_save_loads_as_a_first_launch()
        {
            var dir = Path.Combine(Path.GetTempPath(), "entropile-save-" + Guid.NewGuid());
            var store = new SaveStore(dir);
            var s = LateSession(Rules());
            store.Save(s.ToSave(1));
            store.Save(s.ToSave(2));         // main and backup both exist
            Assert.True(File.Exists(store.BackupPath));
            store.Delete();
            Assert.False(File.Exists(store.MainPath));
            Assert.False(File.Exists(store.BackupPath));
            Assert.Null(store.Load(out var used));
            Assert.Null(used);
            store.Delete();                  // nothing left to delete: no error
            Directory.Delete(dir, true);
        }

        [Fact]
        public void Saves_round_trip_exactly()
        {
            var s = LateSession(Rules());
            s.Play(25 * 60);
            s.CatchUp(3 * 3600);
            var a = SaveSerializer.Write(s.ToSave(123.5));
            var b = SaveSerializer.Write(SaveSerializer.Read(a));
            Assert.Equal(a, b);
        }

        [Fact]
        public void Version_1_save_fixture_still_loads()
        {
            var path = Path.Combine(Repo.Root, "dotnet", "Entropile.Core.Tests", "Fixtures", "save_v1.json");
            var g = SaveSerializer.Read(File.ReadAllText(path));
            var s = GameSession.FromSave(Repo.Balance, Rules(), g, Careful);
            s.CatchUp(3600);
            Assert.True(s.State.Universes.Count > 0);
        }

        [Fact]
        public void A_new_game_starts_present_and_waits_for_the_Big_Bang_after_Heat_Death()
        {
            var s = GameSession.NewGame(Repo.Balance, Rules(), Careful);
            s.Play(3 * 3600);
            Assert.True(s.WaitingForBigBang);
            Assert.Single(s.State.Universes);
            Assert.True(s.Inscribe("Stellar Nurseries"));
            s.BigBang(present: true);
            Assert.Equal(150.0, s.Current.Setup.Order0);
        }
    }
}
