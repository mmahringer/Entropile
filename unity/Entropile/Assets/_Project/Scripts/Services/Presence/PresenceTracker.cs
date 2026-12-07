namespace Entropile.Services.Presence
{
    public enum PresenceState { Present, Away }

    /// <summary>
    /// Present = app in the foreground and an input within <see cref="IdleAfterSeconds"/>; anything
    /// else is Away, including the Sky left on screen as ambient art (concept 5.7, implementation
    /// concept 3.4). Transitions are reported once, so the game turns them into commands at a tick
    /// boundary. A return after more than <see cref="ReturnScreenAfterSeconds"/> shows the return screen.
    /// </summary>
    public sealed class PresenceTracker
    {
        public double IdleAfterSeconds = 60;
        public double ReturnScreenAfterSeconds = 120;      // [G] Q6

        bool _foreground = true;
        double _lastInput, _awaySince;
        public PresenceState State { get; private set; } = PresenceState.Present;

        public PresenceTracker(double now) { _lastInput = now; }

        /// <summary>A touch on the Sky (any gesture, not menus alone).</summary>
        public Transition Input(double now)
        {
            _lastInput = now;
            return Evaluate(now);
        }

        public Transition Foreground(bool foreground, double now)
        {
            _foreground = foreground;
            return Evaluate(now);
        }

        /// <summary>Call every tick.</summary>
        public Transition Evaluate(double now)
        {
            var next = _foreground && now - _lastInput < IdleAfterSeconds ? PresenceState.Present : PresenceState.Away;
            if (next == State) return Transition.None;
            State = next;
            if (next == PresenceState.Away)
            {
                _awaySince = now;
                return Transition.WentAway;
            }
            return now - _awaySince > ReturnScreenAfterSeconds ? Transition.ReturnedShowScreen : Transition.Returned;
        }

        /// <summary>Real seconds the player has been away (0 while present).</summary>
        public double AwayFor(double now) => State == PresenceState.Away ? now - _awaySince : 0;

        public enum Transition { None, WentAway, Returned, ReturnedShowScreen }
    }
}
