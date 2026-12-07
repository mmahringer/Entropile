using System.Collections.Generic;
using Entropile.Core.Universe;

namespace Entropile.Meta
{
    /// <summary>
    /// A saved weave (concept 5.8, mockup 11): the Threads of a moment and its Knots, to be re-applied
    /// in one gesture. Patterns live in the Archive: permanent through every Heat Death and Afterlight
    /// (concept 5.12).
    /// </summary>
    public sealed class WeavePattern
    {
        public string Name;
        public List<Form[]> Chains = new List<Form[]>();
        public int Knots;
    }
}
