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
