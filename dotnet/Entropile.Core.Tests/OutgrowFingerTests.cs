using System;
using System.Linq;
using Entropile.Core.Json;
using Entropile.Core.Outgrow;
using Xunit;

namespace Entropile.Core.Tests
{
    /// <summary>docs/Outgrow_Ideas_v2.md step 1: the Big Bang, god's finger (gravity well, time touch), gas merging.</summary>
    public class OutgrowFingerTests
    {
        static OutgrowParams P => Repo.Balance.Outgrow;

        static OutgrowSim Quiet()
        {
            var p = OutgrowParams.FromJson(null);
            p.NebMax = 0; p.NebMaxCap = 0;
            var sim = new OutgrowSim(p, 1);
            sim.Nebulae.Clear();
            return sim;
        }

        static double Spread(OutgrowSim s) => s.Nebulae.Average(n => Math.Sqrt((n.X - s.CenterX) * (n.X - s.CenterX) + (n.Y - s.CenterY) * (n.Y - s.CenterY)));

        [Fact]
        public void Before_the_bang_nothing_burns_and_the_hold_sets_its_strength()
        {
            var soft = new OutgrowSim(P, 4, waitForBang: true);
            soft.Step(5);
            Assert.False(soft.Banged);
            Assert.Equal(0, soft.T);
            Assert.Equal(P.Fuel, soft.Fuel);
            Assert.Empty(soft.Nebulae);

            soft.BeginBang(); soft.Step(0.15); soft.ReleaseBang();
            Assert.True(soft.Banged);
            Assert.Contains(soft.TakeEvents(), e => e.Kind == OutgrowEventKind.BigBang);
            var strong = new OutgrowSim(P, 4, waitForBang: true);
            strong.BeginBang(); strong.Step(P.BangFull + 0.1);              // a full hold lets go by itself
            Assert.True(strong.Banged);
            Assert.Equal(1, strong.BangStrength, 6);
            Assert.True(strong.Nebulae.Count > soft.Nebulae.Count);
            soft.Step(3); strong.Step(3);
            Assert.True(Spread(strong) > Spread(soft) * 1.3, $"strong {Spread(strong):0} vs soft {Spread(soft):0}");
            Assert.True(soft.Fuel < P.Fuel);
        }

        [Fact]
        public void The_gravity_well_pulls_and_gathers()
        {
            var sim = Quiet();
            var w = new World { X = 200, Y = 150 };
            var n = new Nebula { X = 200, Y = 450, Radius = 30 };
            sim.Worlds.Add(w); sim.Nebulae.Add(n);
            sim.Well(200, 320);
            sim.Step(1.5);
            Assert.True(Math.Abs(w.Y - 320) < 120, $"world at {w.Y:0}");
            Assert.True(Math.Abs(n.Y - 320) < 100, $"gas at {n.Y:0}");
            sim.EndWell();
            Assert.False(sim.WellOn);
        }

        [Fact]
        public void Clouds_that_meet_merge_and_make_a_heavier_star()
        {
            var sim = Quiet();
            sim.Nebulae.Add(new Nebula { X = 200, Y = 300, Radius = 30 });
            sim.Nebulae.Add(new Nebula { X = 220, Y = 300, Radius = 30 });
            sim.Step(0.1);
            Assert.Single(sim.Nebulae);
            Assert.Equal(2, sim.Nebulae[0].Mass);
            sim.Nebulae[0].Charge = 0.6;
            var s = sim.Ignite(sim.Nebulae[0]);
            Assert.Equal(Math.Min(P.StarMaxMass, 2 * 1.6), s.Mass, 6);
        }

        [Fact]
        public void A_held_star_ages_faster_and_only_while_held()
        {
            var sim = Quiet();
            var a = sim.Ignite(Add(sim, 100, 300));
            var b = sim.Ignite(Add(sim, 300, 300));
            a.Life = b.Life = 999;
            sim.Hasten(a);
            sim.Step(2);
            Assert.Equal((P.HastenRate - 1) * 2, a.Age - b.Age, 3);
            sim.EndHasten();
            double gap = a.Age - b.Age;
            sim.Step(1);
            Assert.Equal(gap, a.Age - b.Age, 6);
        }

        static Nebula Add(OutgrowSim sim, double x, double y)
        {
            var n = new Nebula { X = x, Y = y, Radius = 20, Charge = 0.6 };
            sim.Nebulae.Add(n);
            return n;
        }

        [Fact]
        public void A_universe_waiting_for_its_bang_round_trips()
        {
            var sim = new OutgrowSim(P, 8, Law.Find("wide"), 1.2, waitForBang: true);
            var back = OutgrowSim.FromJson(P, JsonReader.ParseObject(JsonWriter.Write(sim.ToJson())));
            Assert.False(back.Banged);
            Assert.Empty(back.Nebulae);
            back.Bang(0.5);
            Assert.NotEmpty(back.Nebulae);
        }
    }
}
