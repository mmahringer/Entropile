using System;
using System.Collections.Generic;
using System.Globalization;
using Entropile.Services.Store;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// The Store (mockup 47): no ads, one unlock, Cosmos expansions, cosmetics, each owned or with its price,
    /// and the list of what is never sold as part of the screen. Restore purchases (an App Store rule).
    /// While the store is a stub, a purchase is a free test purchase and says so.
    /// </summary>
    public sealed class StoreSheet : Sheet
    {
        public Action<string> Buy;
        public Action Restore;
        readonly Catalog _catalog;
        readonly Entitlements _owned;
        readonly Func<IStoreGateway> _store;

        public StoreSheet(Catalog catalog, Entitlements owned, Func<IStoreGateway> store) : base("Store", full: true)
        {
            _catalog = catalog;
            _owned = owned;
            _store = store;
        }

        public static string Price(Product p) => "€" + p.PriceEur.ToString("0.00", CultureInfo.InvariantCulture);

        public override void Refresh()
        {
            Body.Clear();
            var store = _store();
            foreach (var p in _catalog.Products)
            {
                var prod = p;
                bool owned = _owned.Owns(p.Id);
                var card = El.Box("card", "product");
                card.EnableInClassList("product--hl", p.Id == "cosmos_ember" && !owned);
                var text = El.Box("product-text");
                text.Add(El.Label(p.Name, "product-name"));
                text.Add(El.Label(p.Line, "product-line"));
                VisualElement right = owned
                    ? El.Label("OWNED", "owned")
                    : El.Button(Price(p), () => { Buy?.Invoke(prod.Id); Refresh(); }, "price");
                var row = El.Row(text, right);
                card.Add(row);
                Body.Add(card);
            }
            if (store != null && !store.IsFakeDoor)
                Body.Add(El.Label("test store: a purchase is free and only on this device", "sub", "sub--left"));
            else if (store != null)
                Body.Add(El.Label("purchases are coming. a tap tells us you want them.", "sub", "sub--left"));
            Body.Add(El.Button("restore purchases", () => { Restore?.Invoke(); Refresh(); }, "link"));

            Body.Add(El.Label("NEVER SOLD", "lab", "set-head"));
            Body.Add(El.Label(string.Join(" · ", _catalog.NeverSoldText), "sub", "sub--left"));
        }
    }
}
