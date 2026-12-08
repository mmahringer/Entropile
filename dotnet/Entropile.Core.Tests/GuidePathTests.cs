using System;
using Entropile.Core.Json;
using Entropile.Core.Universe;
using Entropile.PresentationLogic;
using Xunit;

namespace Entropile.Core.Tests
{
    /// <summary>The Path: one goal, progressive disclosure, the advisor (docs/UX_Gameplay_Improvements.md §8).</summary>
    public class GuidePathTests
    {
        [Fact]
        public void New_game_starts_the_path_old_saves_see_everything()
        {
            var s = new JsonObject();
            var p = GuidePath.From(s, newGame: true);
            Assert.Equal(PathStep.BuyStar, p.Step);
            Assert.True(p.Teaching);
            p.WriteTo(s);
            Assert.Equal(PathStep.BuyStar, GuidePath.From(s, newGame: false).Step);

            var old = GuidePath.From(new JsonObject(), newGame: false);    // a save from before the Path
            Assert.Equal(PathStep.Done, old.Step);
            foreach (Feature f in Enum.GetValues(typeof(Feature))) Assert.True(old.Shows(f), f.ToString());
        }

        [Fact]
        public void A_newcomer_starts_with_an_almost_empty_screen()
        {
            var p = GuidePath.From(null, newGame: true);
            foreach (Feature f in Enum.GetValues(typeof(Feature))) Assert.False(p.Shows(f), f.ToString());
            // every feature is revealed by exactly one step, and each step that reveals has a line for it
            foreach (Feature f in Enum.GetValues(typeof(Feature)))
            {
                Assert.Contains(f, GuidePath.RevealedBy(GuidePath.RevealedAt(f)));
                Assert.StartsWith("new · ", GuidePath.NewLine(f));
            }
        }

        [Fact]
        public void A_player_who_is_ahead_skips_steps_and_reveals_as_they_pass()
        {
            var p = GuidePath.From(null, newGame: true);
            var v = new GoalInput { FormsS = 4, Stirred = true, PlanetsLive = true };
            var entered = p.Update(v);
            Assert.Equal(PathStep.BuyPlanet, p.Step);
            Assert.Equal(new[] { PathStep.Stir, PathStep.ThreeStars, PathStep.WaitPlanets, PathStep.BuyPlanet }, entered);
            Assert.True(p.Shows(Feature.Stir));
            Assert.False(p.Shows(Feature.Tension));

            v.FormsP = 1;
            p.Update(v);
            Assert.Equal(PathStep.Weave, p.Step);
            Assert.True(p.Shows(Feature.Tension));
            var g = p.Current(v);                      // threads not unlocked yet: the card waits, with a countdown
            Assert.Equal(GoalTarget.Wait, g.Target);
            v.CanWeave = true;
            g = p.Current(v);
            Assert.Equal(GoalTarget.Weave, g.Target);
            Assert.Equal(Form.S, g.Tier);
            Assert.Equal(Form.P, g.Tier2);
            Assert.Equal(6, g.StepNo);
            Assert.Equal(10, g.Steps);
        }

        [Fact]
        public void Every_step_has_a_goal_in_words()
        {
            var v = new GoalInput { CostS = 10, Light = 4, LightRate = 1 };
            for (var s = PathStep.BuyStar; s < PathStep.Done; s++)
            {
                var p = GuidePath.From(new JsonObject { ["path"] = s.ToString().ToLowerInvariant() }, newGame: false);
                Assert.Equal(s, p.Step);
                var g = p.Current(v);
                Assert.True(g.Teaching);
                Assert.False(string.IsNullOrEmpty(g.Text), s.ToString());
                Assert.False(string.IsNullOrEmpty(g.Why), s.ToString());
                Assert.StartsWith("path.", g.Key);
            }
            var first = GuidePath.From(null, true).Current(v);
            Assert.Equal(GoalTarget.Buy, first.Target);
            Assert.Equal(0.4, first.Progress, 6);
            Assert.Equal("in 6 s", first.Count);
        }

        [Fact]
        public void The_advisor_names_one_thing_in_order_of_urgency()
        {
            var v = new GoalInput
            {
                CrossroadsOpen = true, DriftOpen = true, Hot = true, Threads = 2,
                Best = Form.L, Weakest = Form.L, BestCost = 5, BestGain = 0.02, Light = 9,
                TensionFull = true, CanWeave = true, StirReady = Form.S,
                Beat = new NextBeat { Key = "reddwarfs", Name = "the long dusk", EpochsLeft = 6, Progress = 0.5 },
            };
            Assert.Equal("advice.crossroads", GuidePath.Advise(v).Key);
            v.CrossroadsOpen = false;
            var g = GuidePath.Advise(v);
            Assert.Equal("advice.drift", g.Key);
            Assert.Contains("Life", g.Text);
            v.DriftOpen = false;
            Assert.Equal(GoalTarget.Cut, GuidePath.Advise(v).Target);
            v.Hot = false;
            g = GuidePath.Advise(v);
            Assert.Equal("advice.buy", g.Key);
            Assert.Equal("Buy Life · the weakest link", g.Text);
            Assert.Equal("+2.0 %", g.Count);
            v.Light = 1;
            Assert.Equal("advice.weave", GuidePath.Advise(v).Key);
            v.TensionFull = false;
            g = GuidePath.Advise(v);
            Assert.Equal("advice.save", g.Key);
            Assert.Equal(0.2, g.Progress, 6);
            v.Best = null;
            g = GuidePath.Advise(v);
            Assert.Equal("advice.beat", g.Key);
            Assert.Equal("The long dusk", g.Text);
            Assert.Equal("6 epochs", g.Count);
            Assert.False(g.Teaching);
        }

        [Fact]
        public void A_real_first_universe_walks_the_whole_path()
        {
            var sim = Sim.Make("active");
            var p = GuidePath.From(null, newGame: true);
            var seen = new System.Collections.Generic.List<PathStep> { p.Step };
            bool threadSeen = false;
            for (int i = 0; i < 200000 && !sim.Ended && p.Teaching; i++)
            {
                sim.Step();
                threadSeen |= sim.Threads.Count > 0;
                var v = GoalInput.From(sim, stirred: true, guided: threadSeen);
                var g = p.Current(v);
                Assert.False(string.IsNullOrEmpty(g.Text));
                seen.AddRange(p.Update(v));
            }
            Assert.Equal(PathStep.Done, p.Step);
            Assert.True(sim.Epoch > 20, "the path ends well before the Heat Death: epoch " + sim.Epoch);
            Assert.Equal((int)PathStep.Done + 1, seen.Count);

            // after it, the advisor always has something to say
            for (int i = 0; i < 2000 && !sim.Ended; i++)
            {
                sim.Step();
                var g = GuidePath.Advise(GoalInput.From(sim, true, true));
                Assert.False(string.IsNullOrEmpty(g.Text));
                Assert.StartsWith("advice.", g.Key);
            }
        }
    }
}
