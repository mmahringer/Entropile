using System;
using System.Collections.Generic;
using Entropile.Core.Json;
using Entropile.Core.Universe;

namespace Entropile.PresentationLogic
{
    /// <summary>
    /// The steps of the first universe (docs/UX_Gameplay_Improvements.md §8, PROVISIONAL): one goal at a time, each
    /// a thing to do (or, for the two waits, the beat to wait for). Every step also reveals a part of the screen.
    /// </summary>
    public enum PathStep
    {
        BuyStar,
        Stir,
        ThreeStars,
        WaitPlanets,
        BuyPlanet,
        Weave,
        Drift,
        WaitLife,
        BuyLife,
        Meaning,
        Done,
    }

    /// <summary>The parts of the main screen that appear one by one (progressive disclosure).</summary>
    public enum Feature
    {
        /// <summary>Rested / ready marks on the Sky's lights, and tapping a light to stir it.</summary>
        Stir,
        Tension,
        Heat,
        Drift,
        /// <summary>The Meaning number and the lives-lived counter.</summary>
        Meaning,
        /// <summary>The Cascade's extra numbers: the projection line, % per tier, gains, the weakest link.</summary>
        CascadeDetails,
        Crossroads,
        Aims,
    }

    /// <summary>What a goal points at; the root makes that thing glow ("show me").</summary>
    public enum GoalTarget { None, Buy, Stir, Weave, Drift, Crossroads, Cut, Wait }

    /// <summary>The one goal the main screen shows.</summary>
    public struct Goal
    {
        /// <summary>Stable key: the path step ("path.buystar") or the advice ("advice.buy").</summary>
        public string Key;
        /// <summary>What to do, in the imperative, one short line.</summary>
        public string Text;
        /// <summary>Why, one line (the card shows it when tapped, and while teaching).</summary>
        public string Why;
        /// <summary>"1/3", "in 8 s", "6 epochs" or empty.</summary>
        public string Count;
        /// <summary>0..1, or negative for no bar.</summary>
        public double Progress;
        public GoalTarget Target;
        public Form Tier;
        /// <summary>The second light of a Weave target (the ghost path runs Tier → Tier2).</summary>
        public Form Tier2;
        /// <summary>A path step (teaching) rather than advice.</summary>
        public bool Teaching;
        /// <summary>Path step k of n (1-based) while teaching.</summary>
        public int StepNo, Steps;
    }

    /// <summary>What the guide reads from the running universe (and from the root: stirs, guided lights).</summary>
    public struct GoalInput
    {
        public double Epoch, Light, LightRate, Meaning;
        public double FormsS, FormsP, FormsL;
        public double CostS, CostP, CostL;
        public bool CanBuyS, CanBuyP, CanBuyL;
        public bool PlanetsLive, LifeLive, CanWeave;
        public int Threads;
        /// <summary>The player has stirred a light / guided a drifting light (since the path began).</summary>
        public bool Stirred, Guided;
        public double PlanetsIn, ThreadsIn, LifeIn;

        // advice
        public bool CrossroadsOpen, DriftOpen, Hot, TensionFull;
        public Form? Weakest;
        public Form? Best;
        public double BestCost, BestGain;
        public Form? StirReady;
        public NextBeat Beat;

        public static GoalInput From(UniverseSim sim, bool stirred, bool guided)
        {
            var live = sim.LiveTiers();
            var buy = sim.BuyOptions();
            var unlock = sim.Params.Unlock;
            double In(string key)
            {
                foreach (var kv in unlock) if (kv.Key == key) return Math.Max(0, sim.Epoch - kv.Value);
                return 0;
            }
            var v = new GoalInput
            {
                Epoch = sim.Epoch, Light = sim.Light, LightRate = sim.LightRate, Meaning = sim.MeaningSoFar,
                FormsS = sim.FormsOf(Form.S), FormsP = sim.FormsOf(Form.P), FormsL = sim.FormsOf(Form.L),
                CostS = sim.Cost(Form.S), CostP = sim.Cost(Form.P), CostL = sim.Cost(Form.L),
                CanBuyS = buy.Contains(Form.S), CanBuyP = buy.Contains(Form.P), CanBuyL = buy.Contains(Form.L),
                PlanetsLive = live.Contains(Form.P), LifeLive = live.Contains(Form.L),
                CanWeave = sim.Unlocked("threads", sim.Epoch) && live.Count >= 2,
                Threads = sim.Threads.Count,
                Stirred = stirred, Guided = guided,
                PlanetsIn = In("P"), ThreadsIn = In("threads"), LifeIn = In("L"),
                DriftOpen = sim.DriftOpen,
                Hot = sim.Heat >= sim.FeverLine,
                TensionFull = sim.TensionCap > 0 && sim.Tension >= sim.TensionCap,
                Weakest = CascadeAdvice.Weakest(sim),
                Beat = Goals.Next(sim),
            };
            int open = sim.OpenCrossroads();
            v.CrossroadsOpen = open >= 0 && !sim.Decided(open);
            // the best buy: the weakest link if it can be bought and still helps, else the cheapest Form that helps
            foreach (var f in buy)
            {
                double gain = sim.ProductGain(f);
                if (double.IsNaN(gain) || gain < CascadeAdvice.FullBelow) continue;
                double c = sim.Cost(f);
                bool weak = v.Weakest.HasValue && v.Weakest.Value == f;
                if (weak || !v.Best.HasValue || (v.Best != v.Weakest && c < v.BestCost))
                {
                    v.Best = f; v.BestCost = c; v.BestGain = gain;
                }
            }
            foreach (var t in live) if (sim.CanStir(t)) { v.StirReady = t; break; }
            return v;
        }
    }

    /// <summary>
    /// The Path (docs/UX_Gameplay_Improvements.md §8, PROVISIONAL, presentation only): one always-visible goal. Through
    /// the first universe it teaches in ten steps, each revealing a part of the screen, so a newcomer starts with the
    /// falling number, Light, the Stars row and one goal. After that the same card becomes an advisor that names the
    /// single most useful thing to do now. Never the Witness's voice: the Witness observes, the guide explains.
    /// The step lives in the save's Archive settings ("path"); a save from before the Path counts as done.
    /// </summary>
    public sealed class GuidePath
    {
        public const string Key = "path";
        public const int StarsGoal = 3;
        public const double MeaningGoal = 0.03;

        public PathStep Step { get; private set; } = PathStep.Done;
        public bool Teaching => Step != PathStep.Done;

        public static GuidePath From(JsonObject settings, bool newGame)
        {
            var p = new GuidePath();
            if (newGame) p.Step = PathStep.BuyStar;
            else if (settings != null && settings.Has(Key) && settings[Key] is string v && Enum.TryParse<PathStep>(v, true, out var s))
                p.Step = s;
            return p;
        }

        public void WriteTo(JsonObject settings) => settings[Key] = Step.ToString().ToLowerInvariant();

        /// <summary>The menu's "guide": from the first step again (steps already done pass by themselves).</summary>
        public void Restart() => Step = PathStep.BuyStar;

        /// <summary>Skip the teaching (or the universe ended): everything is revealed, the advisor takes over.</summary>
        public void Finish() => Step = PathStep.Done;

        /// <summary>The step at which a feature appears; visible from then on (also once the Path is done).</summary>
        public static PathStep RevealedAt(Feature f)
        {
            switch (f)
            {
                case Feature.Stir: return PathStep.Stir;
                case Feature.Tension: return PathStep.Weave;
                case Feature.Heat: case Feature.Drift: return PathStep.Drift;
                case Feature.Meaning: case Feature.CascadeDetails: return PathStep.Meaning;
                default: return PathStep.Done;
            }
        }

        public bool Shows(Feature f) => Step >= RevealedAt(f);

        /// <summary>The features that appear when the path enters <paramref name="step"/> (for the "new · …" moment).</summary>
        public static List<Feature> RevealedBy(PathStep step)
        {
            var list = new List<Feature>();
            foreach (Feature f in Enum.GetValues(typeof(Feature))) if (RevealedAt(f) == step) list.Add(f);
            return list;
        }

        /// <summary>The line the card flashes when a feature appears.</summary>
        public static string NewLine(Feature f)
        {
            switch (f)
            {
                case Feature.Stir: return "new · tap a light to stir it";
                case Feature.Tension: return "new · tension: each light in a thread costs one";
                case Feature.Heat: return "new · waste heat: shaping warms the sky";
                case Feature.Drift: return "new · drifting lights";
                case Feature.Meaning: return "new · meaning: how much of the fall becomes life";
                case Feature.CascadeDetails: return "new · the cascade shows its numbers";
                case Feature.Crossroads: return "new · crossroads: choose the laws";
                default: return "new · aims for each universe";
            }
        }

        static bool Met(PathStep s, in GoalInput v)
        {
            switch (s)
            {
                case PathStep.BuyStar: return v.FormsS >= 1;
                case PathStep.Stir: return v.Stirred;
                case PathStep.ThreeStars: return v.FormsS >= StarsGoal;
                case PathStep.WaitPlanets: return v.PlanetsLive;
                case PathStep.BuyPlanet: return v.FormsP >= 1;
                case PathStep.Weave: return v.Threads > 0;
                case PathStep.Drift: return v.Guided;
                case PathStep.WaitLife: return v.LifeLive;
                case PathStep.BuyLife: return v.FormsL >= 1;
                case PathStep.Meaning: return v.Meaning >= MeaningGoal;
                default: return false;
            }
        }

        /// <summary>Per frame: steps already met pass at once (a player who is ahead skips them).</summary>
        /// <returns>The steps entered this frame, in order (empty if none).</returns>
        public List<PathStep> Update(in GoalInput v)
        {
            var entered = new List<PathStep>();
            while (Step != PathStep.Done && Met(Step, v))
            {
                Step = Step + 1;
                entered.Add(Step);
            }
            return entered;
        }

        /// <summary>The goal to show now: the path step while teaching, the advice after.</summary>
        public Goal Current(in GoalInput v) => Teaching ? Teach(Step, v) : Advise(v);

        static string Secs(double cost, in GoalInput v)
        {
            if (v.Light >= cost) return "";
            if (v.LightRate <= 1e-12) return "";
            return LightIncome.Label((cost - v.Light) / v.LightRate);
        }

        static double Toward(double cost, double light) => cost <= 0 ? 1 : Math.Max(0, Math.Min(1, light / cost));

        static Goal Teach(PathStep s, in GoalInput v)
        {
            var g = new Goal { Key = "path." + s.ToString().ToLowerInvariant(), Teaching = true, StepNo = (int)s + 1, Steps = (int)PathStep.Done, Progress = -1 };
            switch (s)
            {
                case PathStep.BuyStar:
                    g.Text = "Buy your first Star";
                    g.Why = "The number at the top only falls: that is the clock of this universe. A Star catches some of the fall as Light.";
                    g.Target = GoalTarget.Buy; g.Tier = Form.S;
                    g.Progress = Toward(v.CostS, v.Light); g.Count = Secs(v.CostS, v);
                    break;
                case PathStep.Stir:
                    g.Text = "Tap a glowing Star on the sky";
                    g.Why = "Tapping a light stirs it: a little Light at once. Each light then rests for a while.";
                    g.Target = GoalTarget.Stir; g.Tier = Form.S;
                    break;
                case PathStep.ThreeStars:
                    g.Text = "Own " + StarsGoal + " Stars";
                    g.Why = "Light buys Forms, and more Forms catch more of the fall.";
                    g.Target = GoalTarget.Buy; g.Tier = Form.S;
                    g.Count = Math.Min(StarsGoal, (int)v.FormsS) + "/" + StarsGoal;
                    g.Progress = Math.Min(1, v.FormsS / StarsGoal);
                    break;
                case PathStep.WaitPlanets:
                    g.Text = "Planets are forming";
                    g.Why = "What the Stars let fall settles into Planets. Leave the game alone and time runs twice as fast.";
                    g.Target = GoalTarget.Wait;
                    g.Count = Goals.Distance(v.PlanetsIn);
                    break;
                case PathStep.BuyPlanet:
                    g.Text = "Buy a Planet";
                    g.Why = "Each tier catches only what the tier above lets fall. Feed the thin ones.";
                    g.Target = GoalTarget.Buy; g.Tier = Form.P;
                    g.Progress = Toward(v.CostP, v.Light); g.Count = Secs(v.CostP, v);
                    break;
                case PathStep.Weave:
                    if (!v.CanWeave)
                    {
                        g.Text = "Threads are coming";
                        g.Why = "Soon you can link lights on the sky with your finger.";
                        g.Target = GoalTarget.Wait;
                        g.Count = Goals.Distance(v.ThreadsIn);
                        break;
                    }
                    g.Text = "Drag from a Star to a Planet";
                    g.Why = "A Thread bends the fall toward what it links. Each light in it costs one Tension, the gold dots at the top.";
                    g.Target = GoalTarget.Weave; g.Tier = Form.S; g.Tier2 = Form.P;
                    break;
                case PathStep.Drift:
                    g.Text = v.DriftOpen ? "Drag the drifting light into a Star" : "Watch for a drifting light";
                    g.Why = "Guided into a light, it makes that tier glow for a while, without heat. Threads warm the sky: keep the heat bar low.";
                    g.Target = v.DriftOpen ? GoalTarget.Drift : GoalTarget.Wait;
                    break;
                case PathStep.WaitLife:
                    g.Text = "Life is coming";
                    g.Why = "Keep shaping the fall: buy Forms, weave Threads. Life awakens soon.";
                    g.Target = GoalTarget.Wait;
                    g.Count = Goals.Distance(v.LifeIn);
                    break;
                case PathStep.BuyLife:
                    g.Text = "Buy Life";
                    g.Why = "Life is what this universe is for. How much of the fall becomes life is its Meaning.";
                    g.Target = GoalTarget.Buy; g.Tier = Form.L;
                    g.Progress = Toward(v.CostL, v.Light); g.Count = Secs(v.CostL, v);
                    break;
                case PathStep.Meaning:
                    g.Text = "Raise Meaning to " + (MeaningGoal * 100).ToString("0", System.Globalization.CultureInfo.InvariantCulture) + " %";
                    g.Why = "Meaning only grows. Strengthen the weakest link, and the whole cascade carries more.";
                    if (v.Best.HasValue) { g.Target = GoalTarget.Buy; g.Tier = v.Best.Value; }
                    g.Progress = Math.Min(1, v.Meaning / MeaningGoal);
                    g.Count = (v.Meaning * 100).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " %";
                    break;
            }
            return g;
        }

        /// <summary>
        /// The advisor: the single most useful thing now, in this order: a crossroads to decide, a drifting light to
        /// catch, too much heat, the best buy the Light covers, a full Tension to spend, a light to stir while saving up,
        /// and otherwise the next beat of the universe.
        /// </summary>
        public static Goal Advise(in GoalInput v)
        {
            var g = new Goal { Progress = -1 };
            if (v.CrossroadsOpen)
            {
                g.Key = "advice.crossroads"; g.Target = GoalTarget.Crossroads;
                g.Text = "Choose a law for this universe";
                g.Why = "A crossroads stays open for a few epochs. Both sides help; they help differently.";
                return g;
            }
            if (v.DriftOpen)
            {
                g.Key = "advice.drift"; g.Target = GoalTarget.Drift; g.Tier = v.Weakest ?? Form.S;
                g.Text = "Catch the drifting light" + (v.Weakest.HasValue ? " · into " + Eras.TierName(v.Weakest.Value) : "");
                g.Why = "Guided into a light, it makes that tier glow for a while, without heat.";
                return g;
            }
            if (v.Hot && v.Threads > 0)
            {
                g.Key = "advice.cool"; g.Target = GoalTarget.Cut;
                g.Text = "Too hot · hold a Thread, then pull to cut it";
                g.Why = "Past the Fever line everything captures less. Fewer Threads, less heat.";
                return g;
            }
            if (v.Best.HasValue && v.Light >= v.BestCost)
            {
                bool weak = v.Weakest.HasValue && v.Weakest.Value == v.Best.Value;
                g.Key = "advice.buy"; g.Target = GoalTarget.Buy; g.Tier = v.Best.Value;
                g.Text = "Buy " + Eras.TierName(v.Best.Value) + (weak ? " · the weakest link" : "");
                g.Count = CascadeAdvice.GainLabel(v.BestGain);
                g.Why = weak ? "The weakest tier limits everything below it." : "One more Form carries more of the fall to Life.";
                return g;
            }
            if (v.TensionFull && v.CanWeave)
            {
                g.Key = "advice.weave"; g.Target = GoalTarget.Weave; g.Tier = Form.S; g.Tier2 = v.Weakest ?? Form.P;
                g.Text = "Tension is full · weave a Thread";
                g.Why = "Unused Tension is wasted. A Thread bends the fall toward what it links.";
                return g;
            }
            if (v.Best.HasValue)
            {
                g.Key = "advice.save"; g.Target = GoalTarget.Buy; g.Tier = v.Best.Value;
                g.Text = "Save up for " + Eras.TierName(v.Best.Value) + (v.StirReady.HasValue ? " · tap lights to stir" : "");
                g.Count = Secs(v.BestCost, v);
                g.Progress = Toward(v.BestCost, v.Light);
                g.Why = "Stirring a light gives a little Light at once.";
                return g;
            }
            g.Key = "advice.beat"; g.Target = GoalTarget.Wait;
            var name = v.Beat.Name ?? "heat death";
            g.Text = name.Length > 0 ? char.ToUpperInvariant(name[0]) + name.Substring(1) : name;
            g.Count = Goals.Distance(v.Beat.EpochsLeft);
            g.Progress = v.Beat.Progress;
            g.Why = v.Beat.Key == Goals.HeatDeathKey
                ? "At Epoch 0 this universe ends. Its Meaning becomes Constants, and a new Big Bang begins."
                : "Leave the game alone and time runs twice as fast.";
            return g;
        }
    }
}
