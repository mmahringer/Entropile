using Entropile.Core.Json;
using Entropile.PresentationLogic;
using Xunit;

namespace Entropile.Core.Tests
{
    public class FirstMomentsTests
    {
        [Fact]
        public void Each_moment_plays_once_and_is_remembered_in_the_save()
        {
            var f = FirstMoments.From(new JsonObject());
            Assert.NotNull(f.Trigger("unlock:L"));
            Assert.Null(f.Trigger("unlock:L"));
            var j = new JsonObject();
            f.WriteTo(j);
            var g = FirstMoments.From(j);
            Assert.Null(g.Trigger("unlock:L"));
            Assert.NotNull(g.Trigger("haze"));
        }

        [Fact]
        public void Unknown_events_are_not_moments_and_are_not_marked()
        {
            var f = FirstMoments.From(null);
            Assert.Null(f.Trigger("unlock:radiators"));
            Assert.False(f.Seen("unlock:radiators"));
        }

        [Fact]
        public void Every_listed_moment_shows_something()
        {
            foreach (var id in FirstMoments.Ids)
            {
                var m = FirstMoments.Define(id);
                Assert.NotNull(m);
                Assert.True(m.Toast != null || m.Flash != MomentFlash.None || m.CardTitle != null || m.Ripple != null, id);
            }
        }
    }
}
