using Entropile.Core.Json;
using Entropile.PresentationLogic;
using Xunit;

namespace Entropile.Core.Tests
{
    public class OnboardingTests
    {
        [Fact]
        public void New_game_starts_the_guide_and_an_old_save_without_one_does_not()
        {
            Assert.Equal(OnboardingStep.Order, Onboarding.From(new JsonObject(), newGame: true).Step);
            Assert.False(Onboarding.From(new JsonObject(), newGame: false).Active);
        }

        [Fact]
        public void Step_round_trips_through_the_settings()
        {
            var g = Onboarding.From(null, newGame: true);
            g.Next();
            var j = new JsonObject();
            g.WriteTo(j);
            Assert.Equal(OnboardingStep.Form, Onboarding.From(j, newGame: false).Step);
            g.Skip();
            g.WriteTo(j);
            Assert.False(Onboarding.From(j, newGame: false).Active);
        }

        [Fact]
        public void Walks_the_first_universe_in_order()
        {
            var g = Onboarding.From(null, newGame: true);
            var v = new OnboardingView { Epoch = 120 };
            Assert.True(g.Card.NeedsNext);
            g.Next();
            Assert.Equal(OnboardingStep.Form, g.Step);
            g.Next();                                      // an action card ignores "next"
            Assert.Equal(OnboardingStep.Form, g.Step);
            v.BoughtForm = true;
            Assert.True(g.Update(v));
            Assert.Equal(OnboardingStep.Light, g.Step);
            g.Next();
            Assert.Equal(OnboardingStep.WaitPlanets, g.Step);
            Assert.Null(g.Card);
            v.PlanetsLive = true;
            g.Update(v);
            Assert.Equal(OnboardingStep.Planets, g.Step);
            g.Next();
            g.Update(v);
            Assert.Equal(OnboardingStep.WaitThreads, g.Step);
            v.CanWeave = true;
            g.Update(v);
            Assert.Equal(OnboardingStep.Weave, g.Step);
            Assert.True(g.Card.Ghost);
            v.Woven = true;
            g.Update(v);
            Assert.Equal(OnboardingStep.Heat, g.Step);
            v.LifeLive = true;
            g.Update(v);
            Assert.Equal(OnboardingStep.Heat, g.Step);     // a card being read never vanishes by itself
            g.Next(); g.Next();
            g.Update(v);
            Assert.Equal(OnboardingStep.Life, g.Step);
            g.Next(); g.Next();
            Assert.False(g.Active);
        }

        [Fact]
        public void A_restarted_guide_passes_the_actions_already_done()
        {
            var g = Onboarding.From(null, newGame: false);
            g.Restart();
            g.Next();
            var v = new OnboardingView { BoughtForm = true, PlanetsLive = true, CanWeave = true, Woven = true, LifeLive = true };
            g.Update(v);
            Assert.Equal(OnboardingStep.Light, g.Step);
            g.Next();
            g.Update(v);
            Assert.Equal(OnboardingStep.Planets, g.Step);
            g.Next();
            g.Update(v);
            Assert.Equal(OnboardingStep.Heat, g.Step);
        }
    }
}
