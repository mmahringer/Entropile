using System;
using System.Collections.Generic;

namespace Entropile.Services.Store
{
    /// <summary>The store as the game sees it: Unity IAP in soft launch, a fake door before.</summary>
    public interface IStoreGateway
    {
        bool IsFakeDoor { get; }
        void Purchase(string productId, Action<bool> done);
        void Restore(Action<IEnumerable<string>> done);
    }

    /// <summary>
    /// Closed test (concept 9): the offer screen is real, the purchase is "coming soon — tell me when".
    /// Taps are counted (analytics offer_tapped) and nothing is granted.
    /// </summary>
    public sealed class FakeDoorStore : IStoreGateway
    {
        public int Taps { get; private set; }
        public bool IsFakeDoor => true;
        public void Purchase(string productId, Action<bool> done) { Taps++; done?.Invoke(false); }
        public void Restore(Action<IEnumerable<string>> done) => done?.Invoke(new string[0]);
    }
}

namespace Entropile.Services.Store
{
    /// <summary>
    /// PROVISIONAL, until Unity IAP is in: every purchase succeeds at once and costs nothing, so the gates
    /// (The Long Dark, Cosmos II) can be played through. Owned products are kept by the caller (the
    /// presentation keeps them outside the save, as a real store would, so Start over keeps them).
    /// Swap for <see cref="FakeDoorStore"/> in the closed test, for Unity IAP in soft launch.
    /// </summary>
    public sealed class StubStore : IStoreGateway
    {
        readonly HashSet<string> _bought = new HashSet<string>();
        public StubStore(IEnumerable<string> owned = null) { if (owned != null) foreach (var p in owned) _bought.Add(p); }
        public bool IsFakeDoor => false;
        public IEnumerable<string> Bought => _bought;
        public void Purchase(string productId, Action<bool> done) { _bought.Add(productId); done?.Invoke(true); }
        public void Restore(Action<IEnumerable<string>> done) => done?.Invoke(new List<string>(_bought));
    }
}
