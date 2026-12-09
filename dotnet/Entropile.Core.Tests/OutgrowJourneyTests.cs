using System;
using System.Linq;
using Entropile.Core.Json;
using Entropile.Core.Outgrow;
using Entropile.PresentationLogic;
using Xunit;

namespace Entropile.Core.Tests
{
    /// <summary>The Outgrow journey around the sim: save and restore, Heat Death booking, laws, time away, the guide.</summary>
    public class OutgrowJourneyTests
    {
        static OutgrowParams P => Repo.Balance.Outgrow;

        static OutgrowSim Played(double seconds, long seed = 3)
        {
            var sim = new OutgrowSim(P, seed, Law.Find("twin"), 1.4);
            var bot = new Autopilot(Autopilot.Style.Good, seed);
            while (sim.T < seconds) { bot.Act(sim); sim.Step(1.0 / 30); sim.TakeEvents(); }
            return sim;
        }

        [Fact]
        public void A_snapshot_restores_every_body_and_counter()
        {
            var a = Played(300);
            Assert.True(a.LifeOn && a.Worlds.Any(w => w.Host != null), "the sample universe should have life and bound worlds");
            string json = JsonWriter.Write(a.ToJson());
            var b = OutgrowSim.FromJson(P, JsonReader.ParseObject(json));

            Assert.Equal(a.T, b.T); Assert.Equal(a.Fuel, b.Fuel); Assert.Equal(a.Light, b.Light); Assert.Equal(a.LogLives, b.LogLives);
            Assert.Equal(a.Levels, b.Levels);
            Assert.Equal(a.Law.Id, b.Law.Id); Assert.Equal(a.Bonus, b.Bonus);
            Assert.Equal((a.Ignited, a.Novae, a.BestChain, a.WorldsMade, a.Minds, a.Merges, a.Ejections), (b.Ignited, b.Novae, b.BestChain, b.WorldsMade, b.Minds, b.Merges, b.Ejections));
            Assert.Equal(a.Stars.Count, b.Stars.Count); Assert.Equal(a.Worlds.Count, b.Worlds.Count); Assert.Equal(a.Nebulae.Count, b.Nebulae.Count);
            Assert.Equal(a.Civs.Select(c => c.Name), b.Civs.Select(c => c.Name));
            for (int i = 0; i < a.Worlds.Count; i++)
            {
                Assert.Equal(a.Worlds[i].X, b.Worlds[i].X);
                Assert.Equal(a.Stars.IndexOf(a.Worlds[i].Host), b.Stars.IndexOf(b.Worlds[i].Host));
                Assert.Equal(a.Civs.IndexOf(a.Worlds[i].Life), b.Civs.IndexOf(b.Worlds[i].Life));
            }
            // the restored universe goes on like the original for a while (same physics, new dice)
            for (int i = 0; i < 60; i++) { a.Step(1.0 / 30); b.Step(1.0 / 30); }
            Assert.True(Math.Abs(a.LogLives - b.LogLives) < 1.0, $"{a.LogLives} vs {b.LogLives}");
            Assert.Equal(JsonWriter.Write(OutgrowSim.FromJson(P, JsonReader.ParseObject(json)).ToJson()), json);
        }

        [Fact]
        public void A_fresh_universe_round_trips_with_no_lives()
        {
            var a = new OutgrowSim(P, 9);
            var b = OutgrowSim.FromJson(P, JsonReader.ParseObject(JsonWriter.Write(a.ToJson())));
            Assert.True(double.IsNegativeInfinity(b.LogLives));
            Assert.Null(b.Law);
            Assert.Equal(a.Nebulae.Count, b.Nebulae.Count);
            Assert.True(b.Banged);
        }

        [Fact]
        public void Heat_death_books_constants_once_and_the_next_universe_is_brighter()
        {
            var j = new OutgrowJourney(P, 5);
            var bot = new Autopilot(Autopilot.Style.Good, 5);
            while (!j.Sim.Ended) { bot.Act(j.Sim); j.Sim.Step(1.0 / 30); j.Sim.TakeEvents(); }
            var r = j.Finish();
            Assert.True(r.Constants > 1);
            Assert.Equal(r.Constants, j.Constants);
            j.Finish();
            Assert.Equal(r.Constants, j.Constants);              // booked once

            var offer = j.Offer();
            Assert.Equal(3, offer.Distinct().Count());
            Assert.Equal(offer, j.Offer());                       // the same three until the Big Bang
            j.BigBang(offer[1]);
            Assert.Equal(2, j.Universe);
            Assert.Equal(offer[1], j.Sim.Law);
            Assert.True(j.Sim.Bonus > 1);
            Assert.False(j.Booked);

            var k = OutgrowJourney.FromJson(P, JsonReader.ParseObject(JsonWriter.Write(j.ToJson())));
            Assert.Equal((2, j.Constants, j.BestLogLives, j.BestChain), (k.Universe, k.Constants, k.BestLogLives, k.BestChain));
            Assert.Equal(offer[1].Id, k.Sim.Law.Id);
        }

        [Fact]
        public void Time_away_burns_the_universe_on_and_chains_big_bangs_up_to_a_cap()
        {
            var j = new OutgrowJourney(P, 11);
            var shortAway = j.Away(60);
            Assert.InRange(j.Sim.T, 60 * P.AwaySpeed - 0.1, 60 * P.AwaySpeed + 0.1);
            Assert.True(shortAway.Ignited > 0);
            Assert.Empty(shortAway.Ended);

            var longAway = j.Away(24 * 3600);
            Assert.Equal(2, longAway.Ended.Count);              // capped: the rest of a day is let go
            Assert.Equal(3, j.Universe);
            Assert.True(longAway.ConstantsGained > 0);
            Assert.True(longAway.Ended.All(r => r.LogLives > 50), "the away autopilot should still grow life");
            Assert.NotNull(j.Sim.Law);
        }

        [Fact]
        public void A_universe_that_ends_just_as_time_runs_out_waits_at_its_heat_death()
        {
            var j = new OutgrowJourney(P, 13);
            while (!j.Sim.Ended) j.Away(5);
            Assert.True(j.Sim.Ended);
            Assert.Equal(1, j.Universe);
            Assert.False(j.Booked);
        }

        [Fact]
        public void The_guide_teaches_one_verb_at_a_time_and_remembers()
        {
            var sim = new OutgrowSim(P, 2);
            var g = new OutgrowGuide();
            g.Update(sim, 0.1);
            Assert.Null(g.Key);                                   // the first two seconds are for looking
            sim.Step(2.5);
            g.Update(sim, 0.1);
            Assert.Equal("hold", g.Key);
            sim.Nebulae[0].Charge = 0.6;
            sim.Ignite(sim.Nebulae[0]);
            g.Update(sim, 0.1);
            Assert.NotEqual("hold", g.Key);
            Assert.True(g.IsDone("hold"));

            var h = OutgrowGuide.From(g.Save());
            Assert.True(h.IsDone("hold"));
            h.Done("throw");
            Assert.Contains("throw", h.Save());
            Assert.All(OutgrowGuide.Keys, k => Assert.False(string.IsNullOrEmpty(OutgrowGuide.TextOf(k))));
        }

        [Fact]
        public void The_synth_makes_bounded_sound()
        {
            Assert.Equal(220, OutgrowSynth.Frequency(0), 6);
            Assert.Equal(440, OutgrowSynth.Frequency(5), 6);
            foreach (var x in new[] { OutgrowSynth.Note(3), OutgrowSynth.Boom(5), OutgrowSynth.Hum() })
            {
                Assert.NotEmpty(x);
                Assert.All(x, v => Assert.InRange(v, -1f, 1f));
                Assert.True(x.Max(Math.Abs) > 0.05f);
            }
        }
    }
}
