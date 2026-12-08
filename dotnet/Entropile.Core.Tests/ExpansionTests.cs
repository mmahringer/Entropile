using System.Collections.Generic;
using System.IO;
using Entropile.Core.Json;
using Entropile.Meta;
using Entropile.Meta.Save;
using Entropile.PresentationLogic;
using Entropile.Services.Store;
using Entropile.Services.Witness;
using Xunit;

namespace Entropile.Core.Tests
{
    /// <summary>The open gaps of the journey's end: the first law, the Cosmos II gate, the Braid and Cosmos reveals.</summary>
    public class ExpansionTests
    {
        static string Definitions => Path.Combine(Repo.Root, "unity", "Entropile", "Assets", "_Project", "Resources", "Definitions");
        static Catalog Catalog => Catalog.FromJson(File.ReadAllText(Path.Combine(Definitions, "products.json")));

        /// <summary>A session whose Letting Go has just ended, its score 1.4, between universes.</summary>
        static GameSession Ended(double score = 1.4)
        {
            var s = ScreensTests.FinaleSession();
            s.State.Finale = new FinaleState { Ended = true, Meaning = score };
            return s;
        }

        static readonly List<string> Words = new List<string> { "it", "was", "enough" };

        // ---- the first law -----------------------------------------------------------------------------

        [Fact]
        public void The_first_law_carries_a_share_of_the_endings_score_into_every_universe()
        {
            var s = Ended(1.4);
            double before = s.Rules.BuildSetup(s.State, out _).MemoryCarry;
            Assert.Equal(0, before);                                                    // no law before the Letting Go
            s.BeginAfterlight(Words);
            double carry = s.Rules.Config.FirstLawCarry * 1.4;
            Assert.Equal(1.4, s.State.FirstLawMeaning);
            Assert.Equal(System.Math.Round(carry, 2), s.Current.Setup.MemoryCarry, 6);
            Assert.True(s.Current.Setup.MemoryCarry > 0);
            Assert.True(s.Current.MeaningSoFar > 0);                                     // the universe begins with Meaning made

            var g = SaveSerializer.Read(SaveSerializer.Write(s.ToSave(0)));
            Assert.Equal(1.4, g.Meta.FirstLawMeaning);
            var back = GameSession.FromSave(Repo.Balance, s.Rules, g, () => new Entropile.Core.Bots.BotPlayer(Repo.Balance.Policies["active"]));
            Assert.Equal(s.Rules.FirstLawCarry(s.State), back.Rules.FirstLawCarry(back.State));
        }

        [Fact]
        public void Conservation_of_Memory_and_the_first_law_add_up()
        {
            var s = Ended(2.0);
            s.BeginAfterlight(Words);
            s.State.Inscribed.Add("Conservation of Memory");
            s.State.PrevMeaning = 1.0;
            var setup = s.Rules.BuildSetup(s.State, out _);
            Assert.Equal(System.Math.Round(0.05 * 1.0, 2) + s.Rules.FirstLawCarry(s.State), setup.MemoryCarry, 6);
        }

        // ---- the Cosmos II gate ------------------------------------------------------------------------

        [Fact]
        public void Without_Cosmos_II_the_player_rests_in_Cosmos_I_and_can_begin_Afterlight_later()
        {
            var s = Ended(1.2);
            Assert.True(s.AfterlightReady);
            int inscribed = s.State.Inscribed.Count;
            double budget = s.State.Budget;
            s.RestAfterLettingGo(Words);

            Assert.Equal(1, s.State.Cosmos);
            Assert.True(s.State.AtRest);
            Assert.Null(s.State.Finale);
            Assert.Equal(Words, s.State.FirstLaw);
            Assert.Equal(inscribed, s.State.Inscribed.Count);                           // nothing resets
            Assert.Equal(budget, s.State.Budget);
            Assert.NotNull(s.Current);
            Assert.False(s.Current.Setup.Ember);
            Assert.True(s.Current.Setup.MemoryCarry > 0);                               // the first law holds here too
            Assert.False(s.AfterlightReady);                                            // only between universes
            Assert.False(s.LettingGoOffered(1.0));                                      // the Letting Go happened once

            for (int i = 0; i < 100000 && !s.WaitingForBigBang; i++) s.Play(10);
            Assert.True(s.WaitingForBigBang);
            Assert.True(s.AfterlightReady);
            Assert.False(s.LettingGoOffered(1.0));

            var g = SaveSerializer.Read(SaveSerializer.Write(s.ToSave(0)));
            var back = GameSession.FromSave(Repo.Balance, s.Rules, g, () => new Entropile.Core.Bots.BotPlayer(Repo.Balance.Policies["active"]));
            Assert.True(back.State.AtRest);
            Assert.True(back.AfterlightReady);

            back.BeginAfterlight();                                                      // the words are the kept first law
            Assert.Equal(2, back.State.Cosmos);
            Assert.Equal(Words, back.State.FirstLaw);
            Assert.Equal(1.2, back.State.FirstLawMeaning);
            Assert.True(back.Current.Setup.Ember);
            Assert.Equal(inscribed, back.State.Echoes.Count);
            Assert.False(back.State.AtRest);
            Assert.False(back.AfterlightReady);
        }

        [Fact]
        public void Afterlight_cannot_begin_before_the_Letting_Go_has_ended()
        {
            var s = ScreensTests.FinaleSession();
            Assert.False(s.AfterlightReady);
            Assert.Throws<System.InvalidOperationException>(() => s.BeginAfterlight(Words));
            Assert.Throws<System.InvalidOperationException>(() => s.RestAfterLettingGo(Words));
        }

        [Fact]
        public void Cosmos_II_is_sold_by_the_catalog_and_owned_only_after_a_purchase()
        {
            var c = Catalog;
            var ember = c.Granting(GameSession.EmberContent);
            Assert.Equal("cosmos_ember", ember.Id);
            Assert.Equal(3.99, ember.PriceEur);
            Assert.Equal("Ember · Cosmos II", ember.Name);
            Assert.Equal("long_dark", c.Granting("invariant.after_emergence").Id);
            foreach (var p in c.Products) { Assert.False(string.IsNullOrEmpty(p.Name)); Assert.False(string.IsNullOrEmpty(p.Line)); }
            Assert.Contains("Clarity", c.NeverSoldText);

            var e = new Entitlements(c);
            var store = new StubStore();
            Assert.False(store.IsFakeDoor);
            Assert.False(e.Ember);
            bool? result = null;
            store.Purchase("cosmos_ember", ok => { result = ok; if (ok) e.Grant("cosmos_ember"); });
            Assert.True(result);
            Assert.True(e.Ember);
            Assert.False(e.LongDark);                                                   // one product, one grant
            Assert.True(e.Owns("cosmos_ember"));

            var restored = new List<string>();
            new StubStore(new[] { "long_dark" }).Restore(ids => restored.AddRange(ids));
            Assert.Equal(new[] { "long_dark" }, restored);

            var fake = new FakeDoorStore();
            fake.Purchase("cosmos_ember", ok => result = ok);
            Assert.False(result);                                                       // the closed test grants nothing
            Assert.Equal(1, fake.Taps);
        }

        // ---- the Braid and the Cosmos on the Sky -------------------------------------------------------

        [Fact]
        public void The_Braid_reveals_once_and_quotes_the_first_epitaph_verbatim()
        {
            var s = ScreensTests.FinaleSession();
            var settings = new JsonObject();
            s.State.Inscribed.Remove("Braid");
            Assert.False(Revelations.BraidDue(s.State, settings));
            s.State.Inscribed.Add("Braid");
            Assert.True(Revelations.BraidDue(s.State, settings));
            Revelations.MarkSeen(settings, Revelations.BraidKey);
            Assert.False(Revelations.BraidDue(s.State, settings));

            Assert.Equal("here lay universe 1, quiet.", Revelations.FirstEpitaph(s.Observatory));
            var side = new List<UniverseRecord> { new UniverseRecord { Number = 1, Kind = "brief", Epitaph = "brief." }, new UniverseRecord { Number = 2, Epitaph = "mine." } };
            Assert.Equal("mine.", Revelations.FirstEpitaph(side));                       // side universes are not the player's first
            Assert.Null(Revelations.FirstEpitaph(new List<UniverseRecord>()));

            var strands = Revelations.Strands(s.Observatory, 7);
            Assert.Equal(7, strands.Count);
            Assert.Equal(1, strands[0].Number);
            Assert.Equal(30, strands[6].Number);
            Assert.DoesNotContain(strands, r => r.Kind != null);
        }

        [Fact]
        public void The_Cosmos_comes_onto_the_Sky_at_forty_percent_Clarity()
        {
            var settings = new JsonObject();
            Assert.False(Revelations.CosmosOnSky(0.39));
            Assert.True(Revelations.CosmosOnSky(0.40));
            Assert.Equal(72, Revelations.CosmosLog10(0.40), 6);                         // mockup 40: Cosmos 10^72 at 40 %
            Assert.Equal(120, Revelations.CosmosLog10(0), 6);
            Assert.Equal(0, Revelations.CosmosLog10(1.2), 6);
            Assert.True(Revelations.CosmosDue(0.41, settings));
            Revelations.MarkSeen(settings, Revelations.CosmosKey);
            Assert.False(Revelations.CosmosDue(0.5, settings));
            Assert.True(Revelations.CosmosOnSky(0.5));                                  // it stays on the Sky
        }

        [Fact]
        public void The_reveals_have_Witness_lines_that_keep_the_voice_rules()
        {
            var w = new WitnessDirector(File.ReadAllText(Path.Combine(Definitions, "witness.json")));
            Assert.Equal("you wrote that. i kept it.", w.Reveal("braid"));
            Assert.Equal("i can see further now. there were so many.", w.Reveal("cosmos_on_sky"));
            foreach (var t in new[] { "braid", "cosmos_on_sky" }) Assert.Empty(WitnessDirector.Violations(w.Reveal(t)));
            w.Setting = WitnessSetting.Off;
            Assert.Null(w.Reveal("braid"));
        }
    }
}
