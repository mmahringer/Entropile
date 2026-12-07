using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Entropile.Core.Json;
using Entropile.Meta;
using Xunit;
using Xunit.Abstractions;

namespace Entropile.Core.Tests
{
    /// <summary>
    /// The Meta layer against simulate_journey(): every universe of a few days of play (setup from
    /// Invariants, tuning, Scars, Brief Universes, offer, inscribing by the Q1/Q2 options, Cosmos
    /// weight, Clarity) must match Python.
    /// </summary>
    public class JourneyParityTests
    {
        readonly ITestOutputHelper _out;
        public JourneyParityTests(ITestOutputHelper output) => _out = output;

        static JsonObject Doc => JsonReader.ParseObject(File.ReadAllText(Path.Combine(Repo.ParityDir, "cases.json")));

        public static IEnumerable<object[]> Names() =>
            Doc.Arr("journeys").Cast<JsonObject>().Select(c => new object[] { c.Str("name") });

        [Theory]
        [MemberData(nameof(Names))]
        public void Matches_python_journey(string name)
        {
            var spec = Doc.Arr("journeys").Cast<JsonObject>().Single(c => c.Str("name") == name);
            var py = JsonReader.ParseObject(File.ReadAllText(Path.Combine(Repo.FixtureDir, name + ".json")));
            var cfg = JourneyConfig.From(Repo.Balance);
            cfg.TuningSteps = JourneyConfig.ParseTuning(spec.Str("tuning_steps"));
            cfg.Inscribe = JourneyConfig.ParseInscribe(spec.Str("inscribe"));
            int cosmos = (int)spec.Num("cosmos", 1);
            var rules = new JourneyRules(Repo.Balance, cfg);
            var r = new JourneySim(rules).Run(spec.Str("profile"), spec.Num("days"), cosmos: cosmos, seedK: (int)spec.Num("seed_k", 0));

            var recs = py.Arr("records").Cast<JsonObject>().ToList();
            Assert.Equal(recs.Count, r.Records.Count);
            int identical = 0, total = 0;
            void Same(string what, double cs, double p)
            {
                total++;
                if (cs.Equals(p)) { identical++; return; }
                Assert.True(Math.Abs(cs - p) <= 0.005 * Math.Max(Math.Abs(p), 1e-9), $"{what}: {cs:R} vs Python {p:R}");
            }
            for (int i = 0; i < recs.Count; i++)
            {
                var p = recs[i];
                var c = r.Records[i];
                Same($"universe {i} day", c.Day, p.Num("day"));
                Same($"universe {i} meaning", c.Meaning, p.Num("meaning"));
                Same($"universe {i} constants", c.Constants, p.Num("constants"));
                Same($"universe {i} w", c.W, p.Num("w"));
                Same($"universe {i} m0", c.M0, p.Num("m0"));
                Same($"universe {i} size", c.Size, p.Num("size"));
                Assert.Equal(p.Bool("shaped"), c.Shaped);
                Assert.Equal(p.Bool("present"), c.Present);
                Assert.Equal(p.Bool("fever"), c.Fever);
                Assert.Equal(p.Int("scars"), c.Scars);
                Assert.Equal(p.Int("extinctions"), c.Extinctions);
            }
            var log = py.Arr("log").Cast<List<object>>().ToList();
            Assert.Equal(string.Join(", ", log.Select(x => (string)x[1])), string.Join(", ", r.Log.Select(x => x.name)));
            for (int i = 0; i < log.Count; i++) Same($"inscribe {r.Log[i].name} day", r.Log[i].day, Convert.ToDouble(log[i][0]));
            var briefs = py.Arr("briefs").Cast<List<object>>().ToList();
            Assert.Equal(briefs.Count, r.Briefs.Count);
            for (int i = 0; i < briefs.Count; i++) Same($"brief {i}", r.Briefs[i].constants, Convert.ToDouble(briefs[i][1]));
            if (py["offer"] == null) Assert.Null(r.Offer);
            else
            {
                var o = (List<object>)py["offer"];
                Assert.NotNull(r.Offer);
                Same("offer day", r.Offer.Value.day, Convert.ToDouble(o[0]));
                Same("offer attended min", r.Offer.Value.attendedMin, Convert.ToDouble(o[1]));
            }
            var curve = JourneyRules.ClarityCurve(r.Records, cosmos == 1 ? cfg.CosmosC : cfg.CosmosC2);
            var pc = py.Arr("clarity").Cast<List<object>>().ToList();
            for (int i = 0; i < pc.Count; i++) Same($"clarity {i}", curve[i].clarity, Convert.ToDouble(pc[i][1]));
            _out.WriteLine($"{name}: {recs.Count} universes, {log.Count} Invariants, {briefs.Count} Brief Universes; " +
                           $"bit-identical {identical}/{total}; Ashfall cache {rules.Ashfall.Count} setups, {rules.Ashfall.Hits} hits");
        }
    }
}
