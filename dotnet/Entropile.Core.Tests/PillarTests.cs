using System.Diagnostics;
using System.Linq;
using Entropile.Core.Balance;
using Entropile.Core.Bots;
using Entropile.Core.Universe;
using Xunit;
using Xunit.Abstractions;

namespace Entropile.Core.Tests
{
    /// <summary>
    /// Bot runs in C# (implementation concept 10): the core pillars of balance_sim.py --checks must
    /// hold in the ported core too, including under ±20 % of the ten swept parameters (S5).
    /// </summary>
    public class PillarTests
    {
        readonly ITestOutputHelper _out;
        public PillarTests(ITestOutputHelper output) => _out = output;

        static readonly UniverseSetup TimeFlow = Sim.Setup("{\"time_flow\": true}");
        static readonly UniverseSetup Advanced = Sim.Setup("{\"minds\": true, \"knots\": true}");

        static string[] PillarFails(UniverseParams p)
        {
            var fails = new System.Collections.Generic.List<string>();
            double active = Sim.Run("active", TimeFlow, p: p).ConstantsPerH;
            foreach (var pol in new[] { "naive", "sloppy", "shortcut", "noweave", "checkin" })
                if (Sim.Run(pol, TimeFlow, p: p).ConstantsPerH > active) fails.Add($"{pol} > active");
            if (Sim.Run("stop20", p: p).Extinctions.Count == 0) fails.Add("stop20 no Extinction");
            if (Sim.Run("reckless", Advanced, p: p).Extinctions.Count == 0) fails.Add("reckless no Extinction");
            return fails.ToArray();
        }

        [Fact]
        public void Careful_play_beats_every_careless_profile_per_hour_and_carelessness_scorches()
        {
            Assert.Empty(PillarFails(Repo.Balance.Universe));
        }

        [Theory]
        [InlineData("constants_exp")] [InlineData("dilution")] [InlineData("dusk_heat")] [InlineData("aging")]
        [InlineData("knot_heat")] [InlineData("accel_heat")] [InlineData("thread_bonus")] [InlineData("radiator_k")]
        [InlineData("skip_leak")] [InlineData("attune_first")]
        public void Pillars_hold_under_20_percent_parameter_changes(string param)
        {
            var u = Repo.Balance.Universe;
            double baseValue = (double)typeof(UniverseParams).GetFields()
                .Single(f => Snake(f.Name) == param).GetValue(u);
            foreach (var f in new[] { 0.8, 1.2 })
                Assert.Empty(PillarFails(u.With(param, baseValue * f)).Select(x => $"{param} x{f}: {x}"));
        }

        static string Snake(string pascal) =>
            string.Concat(pascal.Select((c, i) => i > 0 && char.IsUpper(c) ? "_" + char.ToLowerInvariant(c) : char.ToLowerInvariant(c).ToString()));

        [Fact]
        public void Looking_away_after_the_warning_does_not_dodge_the_Extinction()
        {
            Assert.NotEmpty(Sim.Run("dodger", Advanced).Extinctions);
        }

        [Fact]
        public void Away_heavy_profiles_never_go_extinct()
        {
            Assert.Empty(Sim.Run("idle").Extinctions);
            Assert.Empty(Sim.Run("checkin").Extinctions);
        }

        [Fact]
        public void Absence_never_lights_the_fuse()
        {
            var late = Sim.FromSpec(Json.JsonReader.ParseObject("{\"preset\": \"LATE\"}"));
            var sim = Sim.Make("journey", late, Presence.Never, 5.0);
            var r = sim.Run();
            Assert.DoesNotContain(sim.Events, e => e.Kind == "fuse_lit");
            Assert.True(r.MaxH < sim.ScorchLine, $"max h {r.MaxH} reached Scorch {sim.ScorchLine}");
        }

        [Fact]
        public void State_stays_in_bounds_every_Epoch()
        {
            foreach (var (pol, setup) in new[] { ("active", (UniverseSetup)null), ("reckless", Advanced), ("stop20", null), ("idle", null) })
            {
                var sim = Sim.Make(pol, setup, trace: true);
                sim.Run();
                double lastMeaning = double.NegativeInfinity;
                foreach (var row in sim.Trace)
                {
                    Assert.InRange(row.H, 0.0, 1.0);
                    Assert.All(row.Forms, f => Assert.True(f >= 0));
                    Assert.All(row.Eta.Values, e => Assert.InRange(e, 0.0, 0.995));
                    Assert.True(row.MeaningAcc >= lastMeaning, "Echo never falls");
                    Assert.InRange(row.Tension, 0.0, sim.TensionCap);
                    lastMeaning = row.MeaningAcc;
                }
            }
        }

        [Fact]
        public void Runs_are_deterministic()
        {
            var a = Sim.Run("knotter", Advanced);
            var b = Sim.Run("knotter", Advanced);
            Assert.Equal(a.Meaning, b.Meaning);
            Assert.Equal(a.RealMin, b.RealMin);
        }

        [Fact]
        public void A_late_unattended_universe_is_cheap_enough_for_catch_up()
        {
            var late = Sim.FromSpec(Json.JsonReader.ParseObject("{\"preset\": \"LATE\"}"));
            Sim.Run("journey", late, Presence.Never, 5.0);   // warm up
            var sw = Stopwatch.StartNew();
            const int n = 20;
            for (int i = 0; i < n; i++) Sim.Run("journey", late, Presence.Never, 5.0);
            double ms = sw.Elapsed.TotalMilliseconds / n;
            _out.WriteLine($"late unattended universe (dt_away 5 s): {ms:0.0} ms per universe on this machine");
            Assert.True(ms < 1000, $"{ms} ms");
        }
    }
}
