using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Entropile.Core.Json;
using Entropile.Core.Universe;
using Xunit;
using Xunit.Abstractions;

namespace Entropile.Core.Tests
{
    /// <summary>
    /// C# vs. Python, per Epoch, for every case in tools/parity/cases.json (implementation concept
    /// 3.3 step 4). Gates: Meaning and Constants within 0.5 %, every event in the same order and
    /// within ±1 Epoch, every per-Epoch value within 0.5 %. The port is written to match Python bit
    /// for bit; the test output reports the largest deviation so drift shows long before it fails.
    /// </summary>
    public class ParityTests
    {
        const double RelTol = 0.005;
        const double AbsTol = 1e-9;
        readonly ITestOutputHelper _out;

        public ParityTests(ITestOutputHelper output) => _out = output;

        static JsonObject CasesDoc => JsonReader.ParseObject(File.ReadAllText(Path.Combine(Repo.ParityDir, "cases.json")));

        public static IEnumerable<object[]> CaseNames() =>
            CasesDoc.Arr("cases").Cast<JsonObject>().Select(c => new object[] { c.Str("name") });

        [Theory]
        [MemberData(nameof(CaseNames))]
        public void Matches_python_trace(string name)
        {
            var spec = CasesDoc.Arr("cases").Cast<JsonObject>().Single(c => c.Str("name") == name);
            var fixturePath = Path.Combine(Repo.FixtureDir, name + ".json");
            Assert.True(File.Exists(fixturePath), $"missing Python trace {fixturePath}: run tools/parity/generate.py");
            var py = JsonReader.ParseObject(File.ReadAllText(fixturePath));
            Assert.Equal(Repo.Balance.Version, py.Str("balance_version"));

            var sim = Sim.Make(spec.Str("policy"),
                               Sim.FromSpec(spec.Has("setup") ? spec.Obj("setup") : null),
                               Sim.PresenceFromSpec(spec.Has("presence") ? spec["presence"] : null),
                               spec.Num("dt_away", 1.0), trace: true, p: ParamsFor(spec));
            var r = sim.Run();
            var worst = new Worst();

            // result
            var pr = py.Obj("result");
            worst.Check("meaning", r.Meaning, pr.Num("meaning"));
            worst.Check("constants", r.Constants, pr.Num("constants"));
            worst.Check("real_min", r.RealMin, pr.Num("real_min"));
            worst.Check("max_h", r.MaxH, pr.Num("max_h"));
            Assert.Equal(pr.Bool("shaped"), r.Shaped);
            Assert.Equal(pr.Bool("fever_seen"), r.FeverSeen);
            Assert.Equal(pr.Int("new_scars"), r.NewScars);
            Assert.Equal(pr.Int("hand_acts"), r.HandActs);

            // events: same order, ±1 Epoch
            var pev = py.Arr("events").Cast<List<object>>().ToList();
            var cev = sim.Events;
            Assert.Equal(string.Join(", ", pev.Select(x => (string)x[2])), string.Join(", ", cev.Select(x => x.Kind)));
            for (int i = 0; i < pev.Count; i++)
                Assert.True(Math.Abs(Convert.ToDouble(pev[i][1]) - cev[i].Epoch) <= 1.0,
                    $"event {cev[i].Kind}: Epoch {cev[i].Epoch:0.00} vs Python {Convert.ToDouble(pev[i][1]):0.00}");

            // per-Epoch rows
            var rows = py.Arr("rows").Cast<JsonObject>().ToList();
            Assert.Equal(rows.Count, sim.Trace.Count);
            for (int i = 0; i < rows.Count; i++)
            {
                var p = rows[i];
                var c = sim.Trace[i];
                Assert.Equal(p.Int("epoch"), c.Epoch);
                string at = $"Epoch {c.Epoch} ";
                worst.Check(at + "t", c.T, p.Num("t"));
                worst.Check(at + "logO", c.LogO, p.Num("logO"));
                worst.Check(at + "light", c.Light, p.Num("light"));
                worst.Check(at + "h", c.H, p.Num("h"));
                worst.Check(at + "tension", c.Tension, p.Num("tension"));
                worst.Check(at + "meaning_acc", c.MeaningAcc, p.Num("meaning_acc"));
                worst.Check(at + "attune", c.Attune, p.Num("attune"));
                worst.Check(at + "thread_strength", c.ThreadStrength, p.Num("thread_strength"));
                worst.Check(at + "knot_strength", c.KnotStrength, p.Num("knot_strength"));
                Assert.Equal(p.Int("hand_acts"), c.HandActs);
                Assert.Equal(p.Int("threads"), c.Threads);
                Assert.Equal(p.Int("knots"), c.Knots);
                var pf = p.Obj("forms");
                foreach (var k in pf.Keys) worst.Check(at + "F" + k, c.Forms[(int)Forms.Parse(k)], pf.Num(k));
                var pe = p.Obj("eta");
                Assert.Equal(pe.Count, c.Eta.Count);
                foreach (var k in pe.Keys) worst.Check(at + "eta" + k, c.Eta[Forms.Parse(k)], pe.Num(k));
            }

            _out.WriteLine($"{name}: {rows.Count} Epoch rows, {cev.Count} events, {worst.Count} values; " +
                           $"bit-identical {worst.Identical}/{worst.Count}; largest deviation {worst.Rel:E2} at {worst.Where}");
            Assert.True(worst.Rel <= RelTol, $"{name}: {worst.Where} deviates {worst.Rel:P3} from Python (tolerance {RelTol:P1})");
        }

        static Entropile.Core.Balance.UniverseParams ParamsFor(JsonObject spec)
        {
            if (!spec.Has("params")) return null;
            var p = Repo.Balance.Universe.Clone();
            var o = spec.Obj("params");
            foreach (var k in o.Keys)
                if (k == "beats") p.Beats = o.Bool(k);
                else p = p.With(k, o.Num(k));
            return p;
        }

        sealed class Worst
        {
            public double Rel;
            public string Where = "-";
            public int Count, Identical;

            public void Check(string what, double cs, double py)
            {
                Count++;
                if (cs.Equals(py)) { Identical++; return; }
                double rel = Math.Abs(cs - py) <= AbsTol ? 0 : Math.Abs(cs - py) / Math.Max(Math.Abs(py), 1e-12);
                if (rel > Rel || Where == "-") { Rel = Math.Max(Rel, rel); Where = $"{what} ({cs:R} vs {py:R})"; }
            }
        }
    }
}
