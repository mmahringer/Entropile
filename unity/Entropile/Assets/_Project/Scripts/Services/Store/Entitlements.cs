using System;
using System.Collections.Generic;
using Entropile.Core.Json;

namespace Entropile.Services.Store
{
    public sealed class Product
    {
        public string Id, Type, Name, Line;
        public double PriceEur;
        public bool PostLaunch;
        public List<string> Grants = new List<string>();
    }

    /// <summary>The store catalog (Definitions/products.json).</summary>
    public sealed class Catalog
    {
        public List<Product> Products = new List<Product>();
        public List<string> NeverSold = new List<string>();
        /// <summary>The never-sold list as the Store screen words it (mockup 47).</summary>
        public List<string> NeverSoldText = new List<string>();

        public Product Find(string id) => Products.Find(p => p.Id == id);
        /// <summary>The product that grants a content id (the offer for locked content), or null.</summary>
        public Product Granting(string contentId) => Products.Find(p => p.Grants.Contains(contentId));

        public static Catalog FromJson(string json)
        {
            var o = JsonReader.ParseObject(json);
            var c = new Catalog();
            foreach (var x in o.Arr("never_sold")) c.NeverSold.Add((string)x);
            if (o.Has("never_sold_text")) foreach (var x in o.Arr("never_sold_text")) c.NeverSoldText.Add((string)x);
            foreach (JsonObject p in o.Arr("products"))
            {
                var prod = new Product { Id = p.Str("id"), Type = p.Str("type"), PriceEur = p.Num("price_eur"), PostLaunch = p.Bool("post_launch") };
                prod.Name = p.Has("name") ? p.Str("name") : prod.Id;
                prod.Line = p.Has("line") ? p.Str("line") : "";
                foreach (var g in p.Arr("grants")) prod.Grants.Add((string)g);
                c.Products.Add(prod);
            }
            return c;
        }

        /// <summary>Content ids a product grants that touch what is never sold (empty = fine).</summary>
        public List<string> NeverSoldViolations()
        {
            var bad = new List<string>();
            foreach (var p in Products)
                foreach (var g in p.Grants)
                    foreach (var prefix in NeverSold)
                        if (g.StartsWith(prefix, StringComparison.Ordinal)) bad.Add(p.Id + " → " + g);
            return bad;
        }
    }

    /// <summary>
    /// The only place that unlocks content. Owned products come from the store (Unity IAP, receipts);
    /// a premium build (Steam) owns everything. Refunds remove a product on the next launch.
    /// </summary>
    public sealed class Entitlements
    {
        readonly Catalog _catalog;
        readonly HashSet<string> _owned = new HashSet<string>();
        public bool Premium;

        public Entitlements(Catalog catalog) => _catalog = catalog;

        public void SetOwned(IEnumerable<string> productIds)
        {
            _owned.Clear();
            foreach (var p in productIds) _owned.Add(p);
        }

        public void Grant(string productId) => _owned.Add(productId);
        public void Revoke(string productId) => _owned.Remove(productId);
        public IEnumerable<string> OwnedProducts => _owned;
        public bool Owns(string productId) => Premium || _owned.Contains(productId);

        public bool Has(string contentId)
        {
            if (Premium) return true;
            foreach (var p in _catalog.Products)
                if (_owned.Contains(p.Id) && p.Grants.Contains(contentId)) return true;
            return false;
        }

        /// <summary>The unlock that lets Invariants after Emergence be inscribed (JourneyState.Paid).</summary>
        public bool LongDark => Has("invariant.after_emergence");

        /// <summary>Cosmos II, Ember: Afterlight after the Letting Go (concept 9, a €3.99 expansion).</summary>
        public bool Ember => Has("cosmos.ember");
    }

    /// <summary>
    /// When the unlock offer appears (concept 9): on the Big Bang screen only, once Directed
    /// Self-Organization is affordable and the player has 60 attended minutes or watched a Heat Death.
    /// Never on the return screen.
    /// </summary>
    public static class OfferRule
    {
        public enum Screen { BigBang, Return, Sky, Store }

        public static bool ShouldShow(Screen screen, bool owned, bool directedAffordable, double attendedMinutes,
                                      bool presentAtAHeatDeath, double minAttended = 60)
            => screen == Screen.BigBang && !owned && directedAffordable
               && (attendedMinutes >= minAttended || presentAtAHeatDeath);
    }
}
