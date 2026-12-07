using System.Collections.Generic;
using System.Text;
using Entropile.Services.Analytics;
using UnityEngine;

namespace Entropile.Platform
{
    /// <summary>Analytics to the console until the UGS project exists.</summary>
    public sealed class LogAnalyticsSink : IAnalyticsSink
    {
        public void Send(string name, IReadOnlyDictionary<string, object> p)
        {
            var sb = new StringBuilder("Entropile analytics: ").Append(name);
            foreach (var kv in p) sb.Append(' ').Append(kv.Key).Append('=').Append(kv.Value);
            Debug.Log(sb.ToString());
        }
    }
}
