using System.Collections.Generic;
using Entropile.Core.Json;
using Entropile.Core.Universe;
using Entropile.Core.Util;
using System.Linq;
using Xunit;

namespace Entropile.Core.Tests
{
    public class CoreUnitTests
    {
        [Fact]
        public void Sum_matches_python_compensated_sum()
        {
            // Python >= 3.12: sum([1e16, 1.0, -1e16]) == 1.0 (a naive loop gives 0.0)
            Assert.Equal(1.0, PyMath.SumOf(new List<double> { 1e16, 1.0, -1e16 }));
            Assert.Equal(0.30000000000000004, PyMath.SumOf(new List<double> { 0.1, 0.2 }));
            Assert.Equal(0.0, PyMath.SumOf(new List<double>()));
        }

        [Fact]
        public void Json_reader_keeps_key_order_and_round_trips_doubles()
        {
            var o = JsonReader.ParseObject("{\"b\": 1, \"a\": [0.008333333333333333, -2.5e-3, null, true], \"s\": \"x\\\"y\\u00e9\"}");
            Assert.Equal(new[] { "b", "a", "s" }, o.Keys);
            Assert.Equal(1.0 / 120, (double)o.Arr("a")[0]);
            Assert.Equal(-0.0025, (double)o.Arr("a")[1]);
            Assert.Null(o.Arr("a")[2]);
            Assert.Equal("x\"yé", o.Str("s"));
        }

        [Fact]
        public void Balance_loads_every_number_the_simulator_uses()
        {
            var b = Repo.Balance;
            Assert.Equal(0.07, b.Universe.LamO);
            Assert.Equal("P", b.Universe.Unlock[0].Key);
            Assert.Equal(13, b.Universe.Unlock.Count);
            Assert.Equal(16, b.Policies.Count);
            Assert.True(b.Policies["drifter"].Drift);
            Assert.Equal(0.06, b.Universe.DriftBonus);
            Assert.Equal(90.0, b.Universe.DriftHold);
            Assert.Equal(3.0, b.Universe.StirLight);
            Assert.Equal(20.0, b.Universe.StirCooldown);
            Assert.True(b.Presets.ContainsKey("LATE"));
        }

        [Fact]
        public void Unknown_setup_keys_are_rejected()
        {
            Assert.Throws<System.FormatException>(() => Sim.Setup("{\"mind\": true}"));
        }

        [Fact]
        public void Form_costs_grow_geometrically()
        {
            var sim = Sim.Make("idle");
            double c0 = sim.Cost(Form.S);
            Assert.Equal(4.0 * System.Math.Pow(1.11, 3.0), c0, 12);   // 3 starting Nebula Forms
        }

        [Fact]
        public void Weaving_is_refused_before_Threads_unlock_and_without_Tension()
        {
            var sim = Sim.Make("idle");
            sim.Step();
            Assert.False(sim.Weave(sim.MakeThread(new[] { Form.S, Form.P })));   // Epoch 120: no Threads yet
        }

        [Fact]
        public void Unmodelled_beats_still_fire_as_events()
        {
            // Design gap Q3: comet, Supernovae, Vents, Black Holes have no rules yet, only unlock beats.
            var sim = Sim.Make("active");
            sim.Run();
            foreach (var beat in new[] { "supernovae", "vents", "comet", "blackholes" })
                Assert.Contains(sim.Events, e => e.Kind == "unlock:" + beat);
        }
    }
}

namespace Entropile.Core.Tests
{
    public class PythonCompatTests
    {
        [Fact]
        public void PyRandom_draws_what_python_draws()
        {
            var r = new PyRandom(12);
            Assert.Equal(0.4745706786885481, r.Random());
            Assert.Equal(0.6574725026572553, r.Random());
            Assert.Equal(0.6664104711248381, r.Random());
            Assert.Equal(new[] { 2, 4, 1, 3, 4, 3, 6, 4 }, Enumerable.Range(0, 8).Select(_ => r.RandRange(1, 7)));
            Assert.Equal(0.6905926530386846, r.Random());
            Assert.Equal(0.7522422518991818, new PyRandom(4013).Random());
        }

        [Fact]
        public void Round_matches_python_round()
        {
            Assert.Equal(0.12, PyMath.Round(0.125, 2));
            Assert.Equal(0.07, PyMath.Round(1.4115098915078963 * 0.05, 2));
            Assert.Equal(3.5, PyMath.Round(3.45, 1));
            Assert.Equal(2.67, PyMath.Round(2.675, 2));
            Assert.Equal(6.3, PyMath.Round(6.35, 1));
        }

        [Fact]
        public void Log2_matches_python()
        {
            Assert.Equal(6.959491973822768, PyMath.Log2(1 + 12345.6 / 100));
        }
    }
}
