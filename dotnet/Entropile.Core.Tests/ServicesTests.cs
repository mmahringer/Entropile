using System.IO;
using Entropile.Core.Bots;
using Entropile.Meta;
using Entropile.Services.Analytics;
using Entropile.Services.Format;
using Entropile.Services.Notifications;
using Entropile.Services.Presence;
using Entropile.Services.RemoteConfig;
using Entropile.Services.Store;
using Xunit;

namespace Entropile.Core.Tests
{
    public class ServicesTests
    {
        static string Definitions => Path.Combine(Repo.Root, "unity", "Entropile", "Assets", "_Project", "Resources", "Definitions");
        static Catalog Catalog => Catalog.FromJson(File.ReadAllText(Path.Combine(Definitions, "products.json")));

        [Fact]
        public void No_product_sells_what_is_never_sold()
        {
            Assert.Empty(Catalog.NeverSoldViolations());
        }

        [Fact]
        public void Entitlements_unlock_content_not_products()
        {
            var e = new Entitlements(Catalog);
            Assert.False(e.LongDark);
            e.Grant("long_dark");
            Assert.True(e.LongDark);
            Assert.True(e.Has("feature.letting_go"));
            Assert.False(e.Has("cosmos.ember"));
            e.Revoke("long_dark");                       // refund
            Assert.False(e.LongDark);
            Assert.True(new Entitlements(Catalog) { Premium = true }.Has("cosmos.ember"));
        }

        [Fact]
        public void The_offer_shows_on_the_Big_Bang_screen_only_and_after_attention()
        {
            Assert.True(OfferRule.ShouldShow(OfferRule.Screen.BigBang, false, true, 60, false));
            Assert.True(OfferRule.ShouldShow(OfferRule.Screen.BigBang, false, true, 20, true));
            Assert.False(OfferRule.ShouldShow(OfferRule.Screen.BigBang, false, true, 59, false));
            Assert.False(OfferRule.ShouldShow(OfferRule.Screen.Return, false, true, 600, true));
            Assert.False(OfferRule.ShouldShow(OfferRule.Screen.BigBang, true, true, 600, true));
            Assert.False(OfferRule.ShouldShow(OfferRule.Screen.BigBang, false, false, 600, true));
        }

        [Fact]
        public void Idle_screen_counts_as_away_and_long_returns_show_the_return_screen()
        {
            var p = new PresenceTracker(0);
            Assert.Equal(PresenceState.Present, p.State);
            Assert.Equal(PresenceTracker.Transition.WentAway, p.Evaluate(61));
            Assert.Equal(PresenceTracker.Transition.Returned, p.Input(100));
            Assert.Equal(PresenceTracker.Transition.WentAway, p.Foreground(false, 110));
            Assert.Equal(PresenceTracker.Transition.None, p.Foreground(true, 500));   // no touch yet
            Assert.Equal(PresenceTracker.Transition.ReturnedShowScreen, p.Input(501));
        }

        [Fact]
        public void Analytics_waits_for_consent_and_rejects_unknown_events()
        {
            var sink = new MemorySink();
            var a = new AnalyticsService(sink);
            a.Track("session_start");
            Assert.Empty(sink.Events);
            a.SetConsent(true);
            Assert.Single(sink.Events);
            Assert.Throws<System.ArgumentException>(() => a.Track("player_email"));
            var b = new AnalyticsService(sink);
            b.Track("session_start");
            b.SetConsent(false);
            a.Track("session_end");
            Assert.Equal(2, sink.Events.Count);
        }

        [Fact]
        public void Numbers_read_the_same_on_every_phone()
        {
            Assert.Equal("10^87", NumberFormatter.Order(87.42));
            Assert.Equal("2.6e87", NumberFormatter.Order(87.42, Notation.Scientific));
            Assert.Equal("4.5 million", NumberFormatter.Order(6.65, Notation.Named));
            Assert.Equal("137 %", NumberFormatter.Percent(1.3749));
            Assert.Equal("950", NumberFormatter.ShortNumber(950.7));
            Assert.Equal("2.4K", NumberFormatter.ShortNumber(2412));
            Assert.Equal("13M", NumberFormatter.ShortNumber(13.2e6));
            Assert.Equal("6 h", NumberFormatter.Duration(6.2 * 3600));
            Assert.Equal("2 days", NumberFormatter.Duration(50 * 3600));
        }

        [Fact]
        public void Remote_config_changes_only_named_levers_and_waits_for_the_Big_Bang()
        {
            string baseJson = File.ReadAllText(Repo.BalancePath);
            var b2 = BalanceOverlay.Apply(baseJson, "{\"id\": \"dusk09\", \"universe\": {\"dusk_heat\": 0.9}}");
            Assert.Equal(0.9, b2.Universe.DuskHeat);
            Assert.EndsWith("+rc.dusk09", b2.Version);
            Assert.Throws<System.ArgumentException>(() => BalanceOverlay.Apply(baseJson, "{\"universe\": {\"lines\": 0.6}}"));
            Assert.Throws<System.ArgumentException>(() => BalanceOverlay.Apply(baseJson, "{\"universe\": {\"lamO\": 0.1}}"));

            var rules = new JourneyRules(Repo.Balance);
            var s = GameSession.NewGame(Repo.Balance, rules, () => new BotPlayer(Repo.Balance.Policies["journey"], Presence.Always));
            s.Play(10 * 60);
            s.QueueBalance(b2);
            s.Play(10 * 60);
            Assert.Equal(Repo.Balance.Version, s.Balance.Version);   // mid-universe: unchanged
            s.Play(3 * 3600);
            s.BigBang(true);
            Assert.Equal(b2.Version, s.Balance.Version);
        }

        [Fact]
        public void Notifications_respect_the_daily_cap_quiet_hours_and_never_announce_an_unshaped_end()
        {
            var rules = new JourneyRules(Repo.Balance);
            var s = GameSession.NewGame(Repo.Balance, rules, () => new BotPlayer(Repo.Balance.Policies["journey"], Presence.Always));
            s.Play(5 * 60);                                    // universe 1, shaped by the careful bot
            var plan = new NotificationPlanner { MinDelaySeconds = 0 }.Plan(s, 6 * 3600);
            Assert.True(plan.Count <= 2);
            Assert.All(plan, n => Assert.Contains(n.Kind, new[] { "first_life", "fever_approaching", "heat_death_soon" }));
            Assert.All(plan, n => { double h = n.At % 86400 / 3600; Assert.True(h >= 8 && h < 22, $"{n} in quiet hours"); });

            var idle = GameSession.NewGame(Repo.Balance, rules, () => new BotPlayer(Repo.Balance.Policies["idle"], Presence.Never));
            idle.Play(60);
            var plan2 = new NotificationPlanner { MinDelaySeconds = 0 }.Plan(idle, 6 * 3600);
            Assert.DoesNotContain(plan2, n => n.Kind == "heat_death_soon");
        }
    }
}

namespace Entropile.Core.Tests
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Entropile.Services.Witness;
    using Xunit;

    public class WitnessTests
    {
        static string Json => File.ReadAllText(Path.Combine(Repo.Root, "unity", "Entropile", "Assets", "_Project", "Resources", "Definitions", "witness.json"));

        [Fact]
        public void Every_line_keeps_the_voice_rules()
        {
            var w = new WitnessDirector(Json);
            foreach (var l in w.Lines) Assert.True(WitnessDirector.Violations(l.Text).Count == 0, $"{l.Id}: {string.Join(", ", WitnessDirector.Violations(l.Text))}");
        }

        [Fact]
        public void Notifications_speak_in_the_same_voice_for_every_planned_kind()
        {
            var w = new WitnessDirector(Json);
            foreach (var key in new[] { "notify.first_life", "notify.fever_approaching", "notify.heat_death_soon" })
            {
                Assert.True(w.Notifications.ContainsKey(key), key);
                Assert.Empty(WitnessDirector.Violations(w.Notifications[key]));
            }
        }

        [Fact]
        public void The_first_three_lines_are_legible_then_the_voice_slips_and_waits()
        {
            var w = new WitnessDirector(Json);
            Assert.Equal("…light. everywhere. it won't last.", w.Trigger("first_big_bang", false, 0));
            Assert.NotNull(w.Trigger("first_form", false, 0));
            Assert.NotNull(w.Trigger("unlock:P", false, 0));
            Assert.Null(w.Trigger("unlock:L", false, 0));          // cooldown: 3 min of active play
            w.ActiveTime(200);
            Assert.Null(w.Trigger("unlock:L", true, 0));           // never in menus
            var faded = w.Trigger("unlock:L", false, 0, seed: 7);
            Assert.NotNull(faded);
            Assert.True(faded.Length <= "something here is looking back.".Length);
            w.ActiveTime(200);
            Assert.Equal("too much, too fast. the edges are blurring.", w.Trigger("fever_enter", false, 0));   // hints stay legible
        }

        [Fact]
        public void Fading_is_deterministic_and_clears_with_Clarity()
        {
            const string t = "nearly everyone has gone home and the lights are low";
            Assert.Equal(WitnessDirector.Fade(t, 0.5, 3), WitnessDirector.Fade(t, 0.5, 3));
            Assert.Equal(t, WitnessDirector.Fade(t, WitnessDirector.Legibility(1.0, 0), 3));
            Assert.Contains("…", WitnessDirector.Fade(t, WitnessDirector.Legibility(0.0, 0), 3));
        }

        [Fact]
        public void Epitaphs_follow_the_universe_and_avoid_repeats()
        {
            var w = new WitnessDirector(Json);
            var g = new EpitaphGenerator(w.Epitaph);
            var e1 = g.Write(new EpitaphInput { Alpha = 0, Grav = 4, Meaning = 0.33, Seed = 1 });
            Assert.Contains(new[] { "heavy gravity", "deep wells", "strong pull" }, f => e1.Contains(f));
            var seen = new HashSet<string>();
            for (int i = 0; i < 3; i++) seen.Add(g.Write(new EpitaphInput { Alpha = 0, Grav = 4, Meaning = 0.33, Seed = 1 }));
            Assert.Equal(3, seen.Count);
            var burned = g.Write(new EpitaphInput { Alpha = 3, Grav = 0, Meaning = 1.5, Extinctions = 1, Seed = 2, Witnessed = true });
            Assert.True(burned.Contains("burned") || burned.Contains("fire"));
            Assert.DoesNotContain(WitnessDirector.Violations(burned), v => v != "more than 12 words");
        }
    }
}
