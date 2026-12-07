using System;
using System.Collections.Generic;
using Entropile.Core.Balance;
using Entropile.Core.Json;
using Entropile.Core.Universe;

namespace Entropile.Meta
{
    public sealed class TrialDef
    {
        public string Id, Name, Line;
        public JsonObject Setup;
        public double SealLift;          // seal: Meaning ≥ (1 + lift) × the Trial's unattended Meaning
    }

    public sealed class AtlasWorld { public string Id, Name, Color; }
    public sealed class AtlasPalette { public string Id, Name; public List<string> Colors = new List<string>(); }
    public sealed class AtlasMemory { public string Id, Text; }

    /// <summary>The side slot's content (Resources/Definitions/sideslot.json).</summary>
    public sealed class SideSlotDefs
    {
        public double BriefOrder0 = 120;
        public int PaletteFragments = 3;
        public List<TrialDef> Trials = new List<TrialDef>();
        public List<AtlasWorld> Worlds = new List<AtlasWorld>();
        public List<AtlasPalette> Palettes = new List<AtlasPalette>();
        public List<AtlasMemory> Memories = new List<AtlasMemory>();
        public List<string> BriefEpitaphs = new List<string>();

        public static SideSlotDefs FromJson(string json)
        {
            var j = JsonReader.ParseObject(json);
            var d = new SideSlotDefs
            {
                BriefOrder0 = j.Obj("brief").Num("order0"),
                PaletteFragments = j.Int("palette_fragments"),
            };
            foreach (JsonObject t in j.Arr("trials"))
                d.Trials.Add(new TrialDef { Id = t.Str("id"), Name = t.Str("name"), Line = t.Str("line"), Setup = t.Obj("setup"), SealLift = t.Num("seal_lift") });
            foreach (JsonObject w in j.Arr("worlds"))
                d.Worlds.Add(new AtlasWorld { Id = w.Str("id"), Name = w.Str("name"), Color = w.Str("color") });
            foreach (JsonObject p in j.Arr("palettes"))
            {
                var pal = new AtlasPalette { Id = p.Str("id"), Name = p.Str("name") };
                foreach (var c in p.Arr("colors")) pal.Colors.Add((string)c);
                d.Palettes.Add(pal);
            }
            foreach (JsonObject m in j.Arr("memories"))
                d.Memories.Add(new AtlasMemory { Id = m.Str("id"), Text = m.Str("text") });
            foreach (var e in j.Arr("brief_epitaphs")) d.BriefEpitaphs.Add((string)e);
            return d;
        }

        public TrialDef Trial(string id) => Trials.Find(t => t.Id == id);
    }

    /// <summary>What the side slot has given: permanent, through every reset (concept 5.12).</summary>
    public sealed class AtlasState
    {
        public List<string> Worlds = new List<string>();
        public List<string> Memories = new List<string>();
        public int PaletteFragments;                  // palettes complete at every defs.PaletteFragments
        public List<string> Seals = new List<string>();
        public int Briefs, Trials;                    // how many have ended
    }

    /// <summary>The side universe running now (null when the slot is empty).</summary>
    public sealed class SideRun
    {
        public string Kind;                           // "brief" or "trial"
        public string TrialId;
        public double ConstantsScale;                 // main universe size and Braid at the start: what a Brief pays
        public double Baseline;                       // Meaning of the same setup unattended (Trials: the seal line)
        public JsonObject Universe;                   // snapshot in the save
    }

    /// <summary>What an ended side universe gave.</summary>
    public sealed class SideResult
    {
        public string Kind, TrialId, Epitaph;
        public double Meaning, Constants, RealMin;
        public bool Sealed;
        public string World, Memory, Palette;         // Atlas entries found (null = none new)
        public UniverseRecord Record;
    }

    /// <summary>
    /// The side slot (concept 5.11, mockups 35–38): Brief Universes (10^120, Λ ×1.5, free after the first
    /// Heat Death, on demand, no bank) and Trials (curated Challenge universes, open with Knotwork). A
    /// second <see cref="UniverseSim"/> beside the main chain, never pausing it. Cosmos weight 0: an ended
    /// side universe goes to the Observatory, never onto the Cosmos track. A Brief pays a modest amount of
    /// Constants scaled to the main universe's size, like the journey simulation; Trials pay in seals.
    /// </summary>
    public sealed class SideSlot
    {
        public readonly SideSlotDefs Defs;
        public AtlasState Atlas = new AtlasState();
        public SideRun Run;
        public UniverseSim Current { get; private set; }
        readonly BalanceConfig _balance;
        readonly JourneyRules _rules;

        public SideSlot(BalanceConfig balance, JourneyRules rules, SideSlotDefs defs)
        {
            _balance = balance;
            _rules = rules;
            Defs = defs;
        }

        /// <summary>Brief Universes open after the first Heat Death, never on install day's first universe (v0.8).</summary>
        public static bool BriefOpen(int universesEnded) => universesEnded > 0;

        /// <summary>Trials open with Knotwork (concept 5.11), so they are part of the unlock.</summary>
        public static bool TrialsOpen(JourneyState s) => s.Inscribed.Contains("Knotwork");

        public bool Busy => Current != null;

        /// <summary>Begins a Brief Universe or a Trial at the game clock, with the player at it.</summary>
        public bool Start(string kind, string trialId, JourneyState s, double clock, IUniversePlayer player)
        {
            if (Busy) return false;
            var setup = _rules.BuildSetup(s, out double cmult);
            double size = setup.Order0 / 120.0;
            var b = setup.Clone();
            b.Order0 = Defs.BriefOrder0;
            if (kind == "brief") b.LamMult = _balance.Universe.AnomalyLam;
            else
            {
                var t = Defs.Trial(trialId);
                if (t == null) return false;
                foreach (var k in t.Setup.Keys) b.Set(k, t.Setup[k]);
            }
            Run = new SideRun { Kind = kind, TrialId = trialId, ConstantsScale = size * cmult };
            if (kind == "trial") Run.Baseline = _rules.Ashfall.Get(b, 5.0).Meaning;
            Current = new UniverseSim(_balance.Universe, b, player, clock, 5.0);
            return true;
        }

        /// <summary>Advances the side universe to the game clock; returns what it gave when it ends.</summary>
        public SideResult Play(double clockTarget, JourneyState s, int number)
        {
            if (Current == null) return null;
            while (!Current.Ended && Current.StartTime + Current.T < clockTarget) Current.Step();
            return Current.Ended ? Finish(s, number) : null;
        }

        /// <summary>Lets the side universe go on with someone else (nobody while away, the player on return).</summary>
        public void Hand(IUniversePlayer player)
        {
            if (Current != null && !Current.Ended) Current = UniverseSim.Restore(_balance.Universe, Current.Snapshot(), player);
        }

        SideResult Finish(JourneyState s, int number)
        {
            var r = Current.Result();
            var run = Run;
            var res = new SideResult { Kind = run.Kind, TrialId = run.TrialId, Meaning = r.Meaning, RealMin = r.RealMin };
            int seed = Atlas.Briefs + Atlas.Trials;
            if (run.Kind == "brief")
            {
                Atlas.Briefs++;
                res.Constants = r.Constants * run.ConstantsScale;
                s.Budget += res.Constants;
                res.World = NextWorld(seed);
                res.Memory = NextMemory();
                res.Palette = PaletteFragment();
            }
            else
            {
                Atlas.Trials++;
                var t = Defs.Trial(run.TrialId);
                if (t != null && r.Meaning >= (1 + t.SealLift) * run.Baseline && !Atlas.Seals.Contains(t.Id))
                {
                    Atlas.Seals.Add(t.Id);
                    res.Sealed = true;
                }
                res.World = NextWorld(seed);
            }
            res.Epitaph = Defs.BriefEpitaphs.Count == 0 ? "" : Defs.BriefEpitaphs[(int)((uint)(seed * 2654435761u) % (uint)Defs.BriefEpitaphs.Count)];
            res.Record = new UniverseRecord
            {
                Number = number, Meaning = r.Meaning, Constants = res.Constants, Shaped = r.Shaped, Present = r.Present,
                Fever = r.FeverSeen, Extinctions = r.Extinctions.Count, NewScars = 0, Scars = Current.Setup.Scars,
                Size = Defs.BriefOrder0 / 120.0, W = 0, Kind = run.Kind, Epitaph = res.Epitaph,
            };
            Current = null;
            Run = null;
            return res;
        }

        string NextWorld(int seed)
        {
            int n = Defs.Worlds.Count;
            if (n == 0) return null;
            int start = (int)((uint)(seed * 40503u + 7u) % (uint)n);
            for (int k = 0; k < n; k++)
            {
                var w = Defs.Worlds[(start + k) % n];
                if (!Atlas.Worlds.Contains(w.Id)) { Atlas.Worlds.Add(w.Id); return w.Id; }
            }
            return null;
        }

        string NextMemory()
        {
            foreach (var m in Defs.Memories)
                if (!Atlas.Memories.Contains(m.Id)) { Atlas.Memories.Add(m.Id); return m.Id; }
            return null;
        }

        /// <summary>A palette fragment; returns the palette's id when this fragment completes it.</summary>
        string PaletteFragment()
        {
            int total = Defs.Palettes.Count * Defs.PaletteFragments;
            if (Atlas.PaletteFragments >= total) return null;
            Atlas.PaletteFragments++;
            return Atlas.PaletteFragments % Defs.PaletteFragments == 0 ? Defs.Palettes[Atlas.PaletteFragments / Defs.PaletteFragments - 1].Id : null;
        }

        public int PalettesComplete => Math.Min(Defs.Palettes.Count, Atlas.PaletteFragments / Math.Max(1, Defs.PaletteFragments));

        /// <summary>Atlas count shown in the menu and the Atlas header ("27 of 120 found").</summary>
        public (int found, int total) Found =>
            (Atlas.Worlds.Count + PalettesComplete + Atlas.Memories.Count + Atlas.Seals.Count,
             Defs.Worlds.Count + Defs.Palettes.Count + Defs.Memories.Count + Defs.Trials.Count);

        // ---- save ------------------------------------------------------------------------------

        public void Restore(AtlasState atlas, SideRun run, IUniversePlayer player)
        {
            Atlas = atlas ?? new AtlasState();
            Run = run;
            Current = run?.Universe != null ? UniverseSim.Restore(_balance.Universe, run.Universe, player) : null;
            if (Current == null) Run = null;
        }

        public SideRun Capture()
        {
            if (Current == null || Run == null) return null;
            Run.Universe = Current.Snapshot();
            return Run;
        }
    }
}
