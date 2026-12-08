using Entropile.Core.Json;

namespace Entropile.PresentationLogic
{
    /// <summary>The beats of the first universe (mockups 02–05), in order.</summary>
    public enum OnboardingStep
    {
        Order,          // 02: the falling number is the clock
        Form,           // 02/03: buy the first Form in the Cascade (waits for the purchase)
        Light,          // 03: Light is the currency
        WaitPlanets,
        Planets,        // the cascade grows a tier
        WaitThreads,
        Weave,          // 04: guided first Thread, ghost path (waits for a Thread)
        Heat,           // Waste Heat, Haze, Fever
        Away,           // idle accelerates the decay
        WaitLife,
        Life,           // 05: first life, Meaning
        HeatDeath,      // the end is a new Big Bang
        Done,
    }

    /// <summary>Where a hint card sits: high on the Sky, or low, just above the Cascade sheet.</summary>
    public enum HintAnchor { High, Low }

    /// <summary>One hint card. Never the Witness's voice: the Witness observes, the guide explains.</summary>
    public sealed class OnboardingCard
    {
        public OnboardingStep Step;
        public string Label, Text;
        public HintAnchor Anchor;
        /// <summary>The card waits for "next"; otherwise it waits for the player to do the thing.</summary>
        public bool NeedsNext;
        /// <summary>Show the ghost path of a Thread on the Sky (mockup 04).</summary>
        public bool Ghost;
        public string NextText = "next";
    }

    /// <summary>What the guide reads from the running universe each frame.</summary>
    public struct OnboardingView
    {
        public double Epoch;
        public bool BoughtForm;      // any Form bought this universe
        public bool PlanetsLive;
        public bool CanWeave;        // Threads unlocked and two kinds of light on the Sky
        public bool Woven;           // a Thread exists
        public bool LifeLive;
    }

    /// <summary>
    /// The first-run guide (implementation concept 4, screens 02–05: OnboardingDirector). A small state
    /// machine over the first universe: hint cards that wait for "next" or for the player's own action,
    /// skippable at any time. The step lives in the save's Archive settings, so it survives a restart,
    /// starts on a new game (also after a hard reset) and never comes back on its own once done.
    /// </summary>
    public sealed class Onboarding
    {
        public const string Key = "tutorial";
        public OnboardingStep Step { get; private set; } = OnboardingStep.Done;

        public bool Active => Step != OnboardingStep.Done;

        /// <summary>
        /// The guide for a session. A new game starts it; a save that never had one (made before the guide
        /// existed) counts as done, so a player mid-journey is not walked through the first steps again.
        /// </summary>
        public static Onboarding From(JsonObject settings, bool newGame)
        {
            var o = new Onboarding();
            if (newGame) o.Step = OnboardingStep.Order;
            else if (settings != null && settings.Has(Key) && settings[Key] is string v && System.Enum.TryParse<OnboardingStep>(v, true, out var s))
                o.Step = s;
            return o;
        }

        public void WriteTo(JsonObject settings) => settings[Key] = Step.ToString().ToLowerInvariant();

        /// <summary>From the start again (the menu's "guide"); steps already done pass by themselves.</summary>
        public void Restart() => Step = OnboardingStep.Order;

        public void Skip() => Step = OnboardingStep.Done;

        /// <summary>The player pressed "next" on a card that waits for it.</summary>
        public void Next()
        {
            var c = Card;
            if (c != null && c.NeedsNext) Step = Step + 1;
        }

        /// <summary>
        /// Per frame: steps that wait for the universe or for an action move on once it has happened (at
        /// once, if it already had). Cards that wait for "next" never vanish while being read.
        /// </summary>
        /// <returns>True if the step changed.</returns>
        public bool Update(in OnboardingView v)
        {
            var before = Step;
            for (int guard = 0; guard < 16; guard++)
            {
                var s = Step;
                switch (s)
                {
                    case OnboardingStep.Form when v.BoughtForm:
                    case OnboardingStep.WaitPlanets when v.PlanetsLive:
                    case OnboardingStep.WaitThreads when v.CanWeave || v.Woven:
                    case OnboardingStep.Weave when v.Woven:
                    case OnboardingStep.WaitLife when v.LifeLive:
                        Step = s + 1;
                        break;
                }
                if (Step == s) break;
            }
            return Step != before;
        }

        /// <summary>The card for the current step, or null while the guide waits for the universe.</summary>
        public OnboardingCard Card => CardFor(Step);

        public static OnboardingCard CardFor(OnboardingStep step)
        {
            switch (step)
            {
                case OnboardingStep.Order:
                    return new OnboardingCard
                    {
                        Step = step, Label = "ORDER", Anchor = HintAnchor.High, NeedsNext = true,
                        Text = "This number only falls. Each step down is an Epoch: 120 of them, and then the Heat Death. The fall is not a failure. It is the clock.",
                    };
                case OnboardingStep.Form:
                    return new OnboardingCard
                    {
                        Step = step, Label = "CASCADE", Anchor = HintAnchor.Low,
                        Text = "Below is the Cascade: where the falling Order goes. Tap +1 next to Stars to give the fall a Form to pour into.",
                    };
                case OnboardingStep.Light:
                    return new OnboardingCard
                    {
                        Step = step, Label = "LIGHT", Anchor = HintAnchor.Low, NeedsNext = true,
                        Text = "Captured flux glows. That glow is Light, your only currency: spend it on more Forms. It measures how well the universe is shaped, not how big it is.",
                    };
                case OnboardingStep.Planets:
                    return new OnboardingCard
                    {
                        Step = step, Label = "PLANETS", Anchor = HintAnchor.Low, NeedsNext = true,
                        Text = "What the Stars let fall now settles into Planets. Each tier catches only what the tier above passes down, so feed the thin ones.",
                    };
                case OnboardingStep.Weave:
                    return new OnboardingCard
                    {
                        Step = step, Label = "WEAVING", Anchor = HintAnchor.High, Ghost = true,
                        Text = "Press a Stars light, drag through a Planets light, release. A Thread bends the fall toward what it links. Each light costs one Tension (the gold dots).",
                    };
                case OnboardingStep.Heat:
                    return new OnboardingCard
                    {
                        Step = step, Label = "WASTE HEAT", Anchor = HintAnchor.High, NeedsNext = true,
                        Text = "Shaping makes heat: the thin bar under Tension. Past the Haze line the sky dims; past the Fever line everything captures less. Threads that start at Stars speed the fall and run hottest.",
                    };
                case OnboardingStep.Away:
                    return new OnboardingCard
                    {
                        Step = step, Label = "AWAY", Anchor = HintAnchor.High, NeedsNext = true,
                        Text = "You don't have to watch. Leave it alone for a minute, or close the game, and the fall runs twice as fast. Coming back is part of it.",
                    };
                case OnboardingStep.Life:
                    return new OnboardingCard
                    {
                        Step = step, Label = "MEANING", Anchor = HintAnchor.Low, NeedsNext = true,
                        Text = "Life. Meaning counts how much of the fall becomes life, and it only grows. Buying and weaving toward Life is how a universe comes to mean something.",
                    };
                case OnboardingStep.HeatDeath:
                    return new OnboardingCard
                    {
                        Step = step, Label = "HEAT DEATH", Anchor = HintAnchor.Low, NeedsNext = true, NextText = "let it fall",
                        Text = "At Epoch 0 this universe ends. Its Meaning becomes Constants, and a new Big Bang begins with new physics. Nothing is lost: the decay is the progress.",
                    };
                default:
                    return null;
            }
        }
    }
}
