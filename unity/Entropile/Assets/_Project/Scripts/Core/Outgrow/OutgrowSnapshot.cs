using System;
using System.Collections.Generic;
using Entropile.Core.Json;
using Entropile.Core.Util;

namespace Entropile.Core.Outgrow
{
    /// <summary>
    /// A running universe to JSON and back, so a phone that kills the app mid-universe gets it back.
    /// Kept: every body, its motion, the economy, the counters, the shockwaves in flight and the chain
    /// novae due. Not kept: comet tails, the events not yet read, what a finger was holding.
    /// The random generator restarts from the seed and the clock, so a restored universe is a faithful
    /// continuation but not bit-identical to one that never stopped.
    /// </summary>
    public sealed partial class OutgrowSim
    {
        public JsonObject ToJson()
        {
            var o = new JsonObject();
            o["seed"] = Seed;
            o["law"] = Law?.Id;
            o["bonus"] = Bonus;
            o["t"] = T; o["fuel"] = Fuel; o["light"] = Light; o["burn"] = Burn;
            o["log_lives"] = double.IsNegativeInfinity(LogLives) ? -1.0 : LogLives;
            o["levels"] = new List<object> { (double)Levels[0], (double)Levels[1], (double)Levels[2], (double)Levels[3] };
            o["counts"] = new List<object> { (double)Ignited, (double)Novae, (double)BestChain, (double)WorldsMade, (double)Minds, (double)Merges, (double)Ejections };
            o["life_on"] = LifeOn; o["ended"] = Ended; o["last_light"] = LastLightShown; o["ended_for"] = EndedFor;
            o["next_id"] = (double)_nextId;
            o["timers"] = new List<object> { _nebT, _cometT, _watchT, double.IsNegativeInfinity(_lastEject) ? -1e9 : _lastEject };
            o["seen"] = new List<object> { _binarySeen, _threeSeen };
            o["generation"] = (double)Generation;
            o["banged"] = Banged; o["bang_charge"] = BangCharge; o["bang_strength"] = BangStrength;
            o["focus"] = new List<object> { FocusX, FocusY };
            var regions = new List<object>();
            foreach (var (rx, ry) in SortedRegions()) { regions.Add((double)rx); regions.Add((double)ry); }
            o["regions"] = regions;

            var neb = new List<object>();
            foreach (var n in Nebulae) { var j = Bod(n); j["r"] = n.Radius; j["born"] = n.Born; j["sd"] = n.Seed; j["m"] = n.Mass; j["z"] = (double)n.Z; neb.Add(j); }
            o["nebulae"] = neb;
            var stars = new List<object>();
            foreach (var s in Stars)
            {
                var j = Bod(s);
                j["age"] = s.Age; j["life"] = s.Life; j["m"] = s.Mass; j["pair"] = s.Paired; j["crowd"] = s.Crowded;
                j["kind"] = (double)(int)s.Kind; j["z"] = (double)s.Z; j["phase"] = s.PhaseT;
                stars.Add(j);
            }
            o["stars"] = stars;
            var civs = new List<object>();
            foreach (var c in Civs) civs.Add(new JsonObject { ["name"] = c.Name, ["lp"] = c.Lp, ["peak"] = c.Peak, ["mind"] = c.Mind });
            o["civs"] = civs;
            var worlds = new List<object>();
            foreach (var w in Worlds)
            {
                var j = Bod(w);
                j["host"] = (double)Stars.IndexOf(w.Host);
                j["cap"] = (double)Stars.IndexOf(w.LastCapture);
                j["civ"] = (double)Civs.IndexOf(w.Life);
                j["kept"] = w.Kept; j["free"] = w.Free; j["sd"] = w.Seed;
                worlds.Add(j);
            }
            o["worlds"] = worlds;
            var comets = new List<object>();
            foreach (var c in Comets) { var j = Bod(c); j["age"] = c.Age; comets.Add(j); }
            o["comets"] = comets;
            var shocks = new List<object>();
            foreach (var sh in Shocks)
            {
                var ids = new List<int>();
                foreach (var b in sh.Hit) if (Alive(b)) ids.Add(b.Id);     // a body that is gone needs no memory of the shock
                ids.Sort();                                     // a set has no order of its own: sorted, a save reads the same after a load
                var hit = new List<object>();
                foreach (var id in ids) hit.Add((double)id);
                shocks.Add(new JsonObject { ["x"] = sh.X, ["y"] = sh.Y, ["r"] = sh.R, ["max"] = sh.Max, ["chain"] = (double)sh.Chain, ["hit"] = hit });
            }
            o["shocks"] = shocks;
            var due = new List<object>();
            foreach (var (at, star, chain) in _pendingNovae) due.Add(new JsonObject { ["at"] = at, ["star"] = (double)Stars.IndexOf(star), ["chain"] = (double)chain });
            o["due"] = due;
            return o;
        }

        static JsonObject Bod(Body b) => new JsonObject { ["id"] = (double)b.Id, ["x"] = b.X, ["y"] = b.Y, ["vx"] = b.Vx, ["vy"] = b.Vy };

        static T Load<T>(JsonObject j, T b) where T : Body
        {
            b.Id = j.Int("id"); b.X = j.Num("x"); b.Y = j.Num("y"); b.Vx = j.Num("vx"); b.Vy = j.Num("vy");
            return b;
        }

        bool Alive(Body b) => b is Star s ? Stars.Contains(s) : b is Nebula n ? Nebulae.Contains(n) : b is World w ? Worlds.Contains(w) : b is Comet c && Comets.Contains(c);

        List<(int x, int y)> SortedRegions()
        {
            var l = new List<(int x, int y)>(Regions);
            l.Sort((a, b) => a.y != b.y ? a.y.CompareTo(b.y) : a.x.CompareTo(b.x));
            return l;
        }

        static double At(List<object> a, int i) => Convert.ToDouble(a[i], System.Globalization.CultureInfo.InvariantCulture);

        /// <summary>The universe a <see cref="ToJson"/> wrote.</summary>
        public static OutgrowSim FromJson(OutgrowParams p, JsonObject o)
        {
            var sim = new OutgrowSim(p, (long)o.Num("seed"), o["law"] is string id ? Law.Find(id) : null, o.Num("bonus", 1), waitForBang: true);
            sim.Banged = o.Bool("banged", true);
            sim.Generation = (int)o.Num("generation", 1);                  // saves from before the Big Bang existed had banged
            sim.BangCharge = o.Num("bang_charge", 0); sim.BangStrength = o.Num("bang_strength", p.BangDefault);
            sim.T = o.Num("t"); sim.Fuel = o.Num("fuel"); sim.Light = o.Num("light"); sim.Burn = o.Num("burn", 1);
            double ll = o.Num("log_lives");
            sim.LogLives = ll < 0 ? double.NegativeInfinity : ll;
            var lv = o.Arr("levels");
            for (int i = 0; i < 4; i++) sim.Levels[i] = (int)At(lv, i);
            var ct = o.Arr("counts");
            sim.Ignited = (int)At(ct, 0); sim.Novae = (int)At(ct, 1); sim.BestChain = (int)At(ct, 2); sim.WorldsMade = (int)At(ct, 3);
            sim.Minds = (int)At(ct, 4); sim.Merges = (int)At(ct, 5); sim.Ejections = (int)At(ct, 6);
            sim.LifeOn = o.Bool("life_on"); sim.Ended = o.Bool("ended"); sim.LastLightShown = o.Bool("last_light"); sim.EndedFor = o.Num("ended_for", 0);
            sim._nextId = o.Int("next_id");
            var tm = o.Arr("timers");
            sim._nebT = At(tm, 0); sim._cometT = At(tm, 1); sim._watchT = At(tm, 2); sim._lastEject = At(tm, 3);
            var seen = o.Arr("seen");
            sim._binarySeen = (bool)seen[0]; sim._threeSeen = (bool)seen[1];
            if (o.Has("focus") && o["focus"] is List<object> fo) { sim.FocusX = At(fo, 0); sim.FocusY = At(fo, 1); }
            else { sim.FocusX = sim.CenterX; sim.FocusY = sim.CenterY; }
            if (o.Has("regions") && o["regions"] is List<object> rg) for (int i = 0; i + 1 < rg.Count; i += 2) sim.Regions.Add(((int)At(rg, i), (int)At(rg, i + 1)));
            else if (sim.Endless && sim.Banged)
            {
                // a save from the sky with edges: its whole sky counts as seen
                var (ax, ay) = sim.RegionOf(0, 0); var (bx, by) = sim.RegionOf(p.Width - 1e-6, p.Height - 1e-6);
                for (int ry = ay; ry <= by; ry++) for (int rx = ax; rx <= bx; rx++) sim.Regions.Add((rx, ry));
            }
            sim._rng = new PyRandom(sim.Seed * 7919 + (long)(sim.T * 1000));

            foreach (JsonObject j in o.Arr("nebulae"))
                sim.Nebulae.Add(Load(j, new Nebula { Radius = j.Num("r"), Born = j.Num("born"), Seed = j.Num("sd"), Mass = j.Num("m", 1), Z = (int)j.Num("z", 0) }));
            foreach (JsonObject j in o.Arr("stars"))
                sim.Stars.Add(Load(j, new Star
                {
                    Age = j.Num("age"), Life = j.Num("life"), Mass = j.Num("m"), Paired = j.Num("pair"), Crowded = j.Num("crowd"),
                    Kind = (StarKind)(int)j.Num("kind", 1), Z = (int)j.Num("z", 0), PhaseT = j.Num("phase", 0),
                }));
            foreach (JsonObject j in o.Arr("civs"))
                sim.Civs.Add(new Civ { Name = j.Str("name"), Lp = j.Num("lp"), Peak = j.Num("peak"), Mind = j.Bool("mind") });
            foreach (JsonObject j in o.Arr("worlds"))
            {
                int h = j.Int("host"), c = j.Int("cap"), l = j.Int("civ");
                sim.Worlds.Add(Load(j, new World
                {
                    Host = h >= 0 && h < sim.Stars.Count ? sim.Stars[h] : null,
                    LastCapture = c >= 0 && c < sim.Stars.Count ? sim.Stars[c] : null,
                    Life = l >= 0 && l < sim.Civs.Count ? sim.Civs[l] : null,
                    Kept = j.Bool("kept"), Free = j.Num("free"), Seed = j.Num("sd"),
                }));
            }
            foreach (JsonObject j in o.Arr("comets")) sim.Comets.Add(Load(j, new Comet { Age = j.Num("age", 0) }));
            var byId = new Dictionary<int, Body>();
            foreach (var b in sim.Nebulae) byId[b.Id] = b;
            foreach (var b in sim.Stars) byId[b.Id] = b;
            foreach (var b in sim.Worlds) byId[b.Id] = b;
            foreach (var b in sim.Comets) byId[b.Id] = b;
            if (o.Has("shocks"))
                foreach (JsonObject j in o.Arr("shocks"))
                {
                    var sh = new Shock { X = j.Num("x"), Y = j.Num("y"), R = j.Num("r"), Max = j.Num("max"), Chain = j.Int("chain") };
                    foreach (var hid in j.Arr("hit")) if (byId.TryGetValue((int)Convert.ToDouble(hid, System.Globalization.CultureInfo.InvariantCulture), out var b)) sh.Hit.Add(b);
                    sim.Shocks.Add(sh);
                }
            if (o.Has("due"))
                foreach (JsonObject j in o.Arr("due"))
                {
                    int k = j.Int("star");
                    if (k >= 0 && k < sim.Stars.Count) sim._pendingNovae.Add((j.Num("at"), sim.Stars[k], j.Int("chain")));
                }
            return sim;
        }
    }
}
