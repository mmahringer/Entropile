using System;
using System.Linq;
using Entropile.Core.Json;
using Entropile.Core.Outgrow;
using Xunit;

namespace Entropile.Core.Tests
{
    /// <summary>docs/Outgrow_Ideas_v2.md step 2: protostars and planets, giants and white dwarfs, supernova remnants, black holes, enriched gas.</summary>
    public class OutgrowLifeCycleTests
    {
        static OutgrowParams P => Repo.Balance.Outgrow;

        static OutgrowSim Quiet()
        {
            var p = Repo.Balance.Outgrow;
            var q = OutgrowParams.FromJson(null);
            foreach (var f in typeof(OutgrowParams).GetFields()) f.SetValue(q, f.GetValue(p));
            q.NebMax = 0; q.NebMaxCap = 0; q.CometFirst = 1e9; q.CometEvery = 1e9;
            var sim = new OutgrowSim(q, 1);
            sim.Nebulae.Clear();
            return sim;
        }

        static Star Star(OutgrowSim sim, double x, double y, int z = 0, double charge = 0.2)
        {
            var n = new Nebula { X = x, Y = y, Charge = charge, Z = z };
            sim.Nebulae.Add(n);
            return sim.Ignite(n);
        }

        [Fact]
        public void Only_stars_from_enriched_gas_grow_planets()
        {
            var sim = Quiet();
            var first = Star(sim, 100, 300, z: 0);
            var second = Star(sim, 300, 300, z: 1);
            var third = Star(sim, 200, 500, z: 3);
            Assert.All(new[] { first, second, third }, s => Assert.Equal(StarKind.Proto, s.Kind));
            Assert.Equal(4, sim.Generation);                                // the youngest generation is the fourth (Z = 3)
            sim.Step(P.ProtoSeconds + 0.1);
            Assert.All(new[] { first, second, third }, s => Assert.Equal(StarKind.Main, s.Kind));
            Assert.Equal(0, sim.Worlds.Count(w => w.Host == first));
            Assert.Equal(1, sim.Worlds.Count(w => w.LastCapture == second));
            Assert.Equal(2, sim.Worlds.Count(w => w.LastCapture == third));
            Assert.All(sim.Worlds, w => Assert.True(w.Kept));
            Assert.Equal(3, sim.WorldsMade);
        }

        [Fact]
        public void A_light_star_becomes_a_giant_then_a_white_dwarf_and_gives_its_gas_back()
        {
            var sim = Quiet();
            var s = Star(sim, 200, 320, z: 2, charge: 0);
            Assert.True(s.Mass < P.NovaMass);
            s.Kind = StarKind.Main; s.Age = s.Life - 0.01;
            sim.Step(0.1);
            Assert.Equal(StarKind.Giant, s.Kind);
            Assert.True(s.Dying(sim.P));
            sim.Step(P.GiantSeconds + 0.1);
            Assert.Equal(StarKind.WhiteDwarf, s.Kind);
            Assert.False(s.Dying(sim.P));
            Assert.False(sim.TapStar(s));
            Assert.Contains(sim.Nebulae, n => n.Z == 3);
            sim.Step(P.RemnantLife + 0.5);
            Assert.DoesNotContain(s, sim.Stars);
        }

        [Fact]
        public void A_heavy_star_goes_supernova_by_itself_and_leaves_a_neutron_star_or_a_black_hole()
        {
            var sim = Quiet();
            var heavy = Star(sim, 120, 320, charge: 1);
            var heavier = Star(sim, 300, 320, charge: 1);
            heavier.Mass = P.BlackHoleMass;
            Assert.True(heavy.Mass >= P.NovaMass);
            heavy.Kind = heavier.Kind = StarKind.Main;
            heavy.Age = heavy.Life; heavier.Age = heavier.Life;
            sim.Step(0.05);
            Assert.Equal(2, sim.Novae);
            Assert.Single(sim.Stars, q => q.Kind == StarKind.Neutron);
            var hole = Assert.Single(sim.Stars, q => q.Kind == StarKind.BlackHole);
            Assert.Equal(2, sim.Nebulae.Count(n => n.Z == 1));
            sim.Step(0.5);
            Assert.Equal(2, sim.Nebulae.Count(n => n.Z == 1) + sim.Stars.Count(q => q.Z == 1));   // shocks do not ignite their own gas

            // the hole eats a star that falls inside its horizon, and the meal flares as light
            double light = sim.Light, m = hole.Mass;
            var prey = Star(sim, 200, 100);
            prey.X = hole.X + 1; prey.Y = hole.Y + 1; prey.Vx = hole.Vx; prey.Vy = hole.Vy;   // birth spin would have set it in orbit
            sim.Step(0.02);
            Assert.DoesNotContain(prey, sim.Stars);
            Assert.True(hole.Mass > m);
            Assert.True(sim.Light > light);

            // and evaporates in the end (Hawking radiation)
            sim.Step(P.HoleLife);
            Assert.DoesNotContain(hole, sim.Stars);
        }

        [Fact]
        public void The_life_cycle_survives_a_save()
        {
            var sim = Quiet();
            var s = Star(sim, 200, 300, z: 2);
            sim.Step(0.5);
            var back = OutgrowSim.FromJson(sim.P, JsonReader.ParseObject(JsonWriter.Write(sim.ToJson())));
            var t = back.Stars.Single();
            Assert.Equal((StarKind.Proto, 2), (t.Kind, t.Z));
            Assert.Equal(s.PhaseT, t.PhaseT);
            Assert.Equal(sim.Generation, back.Generation);
        }
    }
}
