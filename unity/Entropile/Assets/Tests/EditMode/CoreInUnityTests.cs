// Compiled only inside its test assembly with the Unity Test Framework installed: the asmdef sets
// ENTROPILE_TEST_FRAMEWORK (versionDefines). If the file ever ends up outside that assembly or the
// package is missing, it compiles to nothing instead of putting the project in Safe Mode.
#if ENTROPILE_TEST_FRAMEWORK
using System.IO;
using Entropile.Core.Balance;
using Entropile.Core.Bots;
using Entropile.Core.Json;
using Entropile.Core.Universe;
using NUnit.Framework;
using UnityEngine;

namespace Entropile.Tests
{
    /// <summary>
    /// The full parity suite runs in .NET (dotnet/Entropile.Core.Tests). This smoke test checks
    /// that the same core, compiled by Unity (Mono/IL2CPP toolchain), still reproduces one Python trace.
    /// </summary>
    public class CoreInUnityTests
    {
        static string RepoRoot => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", ".."));

        [Test]
        public void Active_universe_matches_the_python_trace()
        {
            var balance = BalanceConfig.FromJson(File.ReadAllText(Path.Combine(Application.dataPath, "_Project/Resources/Definitions/balance.json")));
            var fixture = JsonReader.ParseObject(File.ReadAllText(Path.Combine(RepoRoot, "tools/parity/fixtures/active.json")));
            var r = new UniverseSim(balance.Universe, new UniverseSetup(), new BotPlayer(balance.Policies["active"])).Run();
            double py = fixture.Obj("result").Num("meaning");
            Assert.That(r.Meaning, Is.EqualTo(py).Within(0.5).Percent);
        }
    }
}
#endif
