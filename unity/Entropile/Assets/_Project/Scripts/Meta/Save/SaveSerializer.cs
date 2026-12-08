using System;
using System.Collections.Generic;
using Entropile.Core.Json;
using Entropile.Core.Universe;

namespace Entropile.Meta.Save
{
    /// <summary>
    /// SaveGame ↔ JSON, with a migration chain: every past version keeps a Migrate step and a fixture
    /// save in the tests, so a player's 16-week journey survives every update.
    /// </summary>
    public static class SaveSerializer
    {
        /// <summary>Migrations from version N to N+1, applied in order to the raw JSON.</summary>
        static readonly Dictionary<int, Func<JsonObject, JsonObject>> Migrations = new Dictionary<int, Func<JsonObject, JsonObject>>
        {
            // { 1, MigrateV1ToV2 },   // add here when the format changes
        };

        public static string Write(SaveGame g)
        {
            var o = new JsonObject();
            o["version"] = g.Version;
            o["balance_version"] = g.BalanceVersion;
            o["saved_at_unix"] = g.SavedAtUnix;
            o["journey_clock"] = g.JourneyClock;
            var run = new JsonObject();
            run["universe"] = g.Run.Universe;
            run["constants_mult"] = g.Run.ConstantsMult;
            o["run"] = run;
            var m = new JsonObject();
            m["budget"] = g.Meta.Budget;
            m["inscribed"] = Strings(g.Meta.Inscribed);
            m["queued"] = g.Meta.Queued;
            m["echoes"] = Strings(g.Meta.Echoes);
            m["scars"] = g.Meta.Scars;
            m["last_heal_day"] = g.Meta.LastHealDay;
            m["prev_meaning"] = g.Meta.PrevMeaning;
            m["dimension"] = g.Meta.Dimension;
            m["paid"] = g.Meta.Paid;
            m["offer_ok"] = g.Meta.OfferOk;
            if (g.Meta.FirstLaw != null) m["first_law"] = Strings(g.Meta.FirstLaw);
            if (g.Meta.FirstLaw != null) m["first_law_meaning"] = g.Meta.FirstLawMeaning;
            if (g.Meta.Finale != null)
            {
                var f = new JsonObject();
                f["memories"] = g.Meta.Finale.Memories.ConvertAll(x => (object)x);
                f["ended"] = g.Meta.Finale.Ended;
                f["meaning"] = g.Meta.Finale.Meaning;
                m["finale"] = f;
            }
            var ash = new JsonObject();
            foreach (var kv in g.Meta.Ashfall)
            {
                var e = new JsonObject();
                e["real_min"] = kv.Value.RealMin; e["meaning"] = kv.Value.Meaning;
                e["constants"] = kv.Value.Constants; e["new_scars"] = kv.Value.NewScars;
                ash[kv.Key] = e;
            }
            m["ashfall"] = ash;
            o["meta"] = m;
            var c = new JsonObject();
            c["cosmos"] = g.Cosmos.Cosmos;
            c["universes"] = Records(g.Cosmos.Universes);
            o["cosmos"] = c;
            var a = new JsonObject();
            a["observatory"] = Records(g.Archive.Observatory);
            a["settings"] = g.Archive.Settings;
            a["patterns"] = g.Archive.Patterns.ConvertAll(pt =>
            {
                var j = new JsonObject();
                j["name"] = pt.Name;
                j["chains"] = pt.Chains.ConvertAll(ch => (object)new List<object>(System.Array.ConvertAll(ch, f => (object)f.Key())));
                j["knots"] = pt.Knots;
                return (object)j;
            });
            var at = new JsonObject();
            at["worlds"] = Strings(g.Archive.Atlas.Worlds);
            at["memories"] = Strings(g.Archive.Atlas.Memories);
            at["seals"] = Strings(g.Archive.Atlas.Seals);
            at["palette_fragments"] = g.Archive.Atlas.PaletteFragments;
            at["briefs"] = g.Archive.Atlas.Briefs;
            at["trials"] = g.Archive.Atlas.Trials;
            a["atlas"] = at;
            if (g.Archive.SideRun != null)
            {
                var sr = new JsonObject();
                sr["kind"] = g.Archive.SideRun.Kind;
                sr["trial"] = g.Archive.SideRun.TrialId;
                sr["constants_scale"] = g.Archive.SideRun.ConstantsScale;
                sr["baseline"] = g.Archive.SideRun.Baseline;
                sr["universe"] = g.Archive.SideRun.Universe;
                a["side_run"] = sr;
            }
            o["archive"] = a;
            return JsonWriter.Write(o);
        }

        public static SaveGame Read(string json)
        {
            var o = JsonReader.ParseObject(json);
            int v = o.Int("version");
            if (v > SaveGame.CurrentVersion) throw new FormatException($"save version {v} is newer than this game ({SaveGame.CurrentVersion})");
            while (v < SaveGame.CurrentVersion)
            {
                if (!Migrations.TryGetValue(v, out var step)) throw new FormatException($"no migration from save version {v}");
                o = step(o);
                v++;
                o["version"] = v;
            }
            var g = new SaveGame
            {
                Version = v, BalanceVersion = o.Str("balance_version"),
                SavedAtUnix = o.Num("saved_at_unix"), JourneyClock = o.Num("journey_clock"),
            };
            var run = o.Obj("run");
            g.Run.Universe = run["universe"] as JsonObject;
            g.Run.ConstantsMult = run.Num("constants_mult");
            var m = o.Obj("meta");
            g.Meta.Budget = m.Num("budget");
            g.Meta.Inscribed = StringList(m.Arr("inscribed"));
            g.Meta.Queued = m.Has("queued") ? (string)m["queued"] : null;
            g.Meta.Echoes = StringList(m.Arr("echoes"));
            g.Meta.Scars = m.Int("scars");
            g.Meta.LastHealDay = m.Int("last_heal_day");
            g.Meta.PrevMeaning = m.Num("prev_meaning");
            g.Meta.Dimension = m.Int("dimension");
            g.Meta.Paid = m.Bool("paid");
            g.Meta.OfferOk = m.Bool("offer_ok");
            if (m.Has("first_law") && m["first_law"] is List<object> law) g.Meta.FirstLaw = StringList(law);
            if (m.Has("first_law_meaning")) g.Meta.FirstLawMeaning = m.Num("first_law_meaning");
            if (m.Has("finale") && m["finale"] is JsonObject fo)
                g.Meta.Finale = new FinaleState
                {
                    Memories = fo.Arr("memories").ConvertAll(x => Convert.ToInt32(x)), Ended = fo.Bool("ended"), Meaning = fo.Num("meaning"),
                };
            var ash = m.Obj("ashfall");
            foreach (var k in ash.Keys)
            {
                var e = ash.Obj(k);
                g.Meta.Ashfall[k] = new AshfallCache.Outcome
                {
                    RealMin = e.Num("real_min"), Meaning = e.Num("meaning"), Constants = e.Num("constants"), NewScars = e.Int("new_scars"),
                };
            }
            var c = o.Obj("cosmos");
            g.Cosmos.Cosmos = c.Int("cosmos");
            g.Cosmos.Universes = ReadRecords(c.Arr("universes"));
            var a = o.Obj("archive");
            g.Archive.Observatory = ReadRecords(a.Arr("observatory"));
            g.Archive.Settings = a.Obj("settings");
            if (a.Has("atlas"))                        // added in version 1 without a migration
            {
                var at = a.Obj("atlas");
                g.Archive.Atlas = new AtlasState
                {
                    Worlds = StringList(at.Arr("worlds")), Memories = StringList(at.Arr("memories")), Seals = StringList(at.Arr("seals")),
                    PaletteFragments = at.Int("palette_fragments"), Briefs = at.Int("briefs"), Trials = at.Int("trials"),
                };
            }
            if (a.Has("side_run") && a["side_run"] is JsonObject sr)
                g.Archive.SideRun = new SideRun
                {
                    Kind = sr.Str("kind"), TrialId = sr["trial"] as string, ConstantsScale = sr.Num("constants_scale"), Baseline = sr.Num("baseline", 0),
                    Universe = sr["universe"] as JsonObject,
                };
            if (a.Has("patterns"))                     // added in version 1 without a migration: absent = none saved
                foreach (JsonObject j in a.Arr("patterns"))
                {
                    var pt = new WeavePattern { Name = j.Str("name"), Knots = j.Int("knots") };
                    foreach (List<object> ch in j.Arr("chains"))
                        pt.Chains.Add(ch.ConvertAll(k => Forms.Parse((string)k)).ToArray());
                    g.Archive.Patterns.Add(pt);
                }
            return g;
        }

        static List<object> Strings(List<string> xs) => xs.ConvertAll(x => (object)x);
        static List<string> StringList(List<object> xs) => xs.ConvertAll(x => (string)x);

        static List<object> Records(List<UniverseRecord> rs) => rs.ConvertAll(r =>
        {
            var j = new JsonObject();
            j["day"] = r.Day; j["meaning"] = r.Meaning; j["w"] = r.W; j["m0"] = r.M0; j["size"] = r.Size;
            j["constants"] = r.Constants; j["shaped"] = r.Shaped; j["fever"] = r.Fever; j["present"] = r.Present;
            j["extinctions"] = r.Extinctions; j["scars"] = r.Scars;
            j["number"] = r.Number; j["new_scars"] = r.NewScars; j["epitaph"] = r.Epitaph;
            if (r.Kind != null) j["kind"] = r.Kind;
            return (object)j;
        });

        static List<UniverseRecord> ReadRecords(List<object> xs) => xs.ConvertAll(x =>
        {
            var j = (JsonObject)x;
            return new UniverseRecord
            {
                Day = j.Num("day"), Meaning = j.Num("meaning"), W = j.Num("w"), M0 = j.Num("m0"), Size = j.Num("size"),
                Constants = j.Num("constants"), Shaped = j.Bool("shaped"), Fever = j.Bool("fever"), Present = j.Bool("present"),
                Extinctions = j.Int("extinctions"), Scars = j.Int("scars"),
                // added in version 1 without a migration: absent in older saves
                Number = j.Has("number") ? j.Int("number") : 0, NewScars = j.Has("new_scars") ? j.Int("new_scars") : 0,
                Epitaph = j.Has("epitaph") ? j["epitaph"] as string : null,
                Kind = j.Has("kind") ? j["kind"] as string : null,
            };
        });
    }
}
