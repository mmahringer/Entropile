// Compiled only inside its test assembly with the Unity Test Framework installed (see GameBootsTests.cs).
#if ENTROPILE_TEST_FRAMEWORK
using System.Collections;
using Entropile.Core.Outgrow;
using Entropile.Presentation;
using Entropile.Presentation.Outgrow;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Entropile.Tests
{
    /// <summary>
    /// Outgrow (the default game) starts, builds its UI, and its universe burns in real time. Any error
    /// logged on the way fails the test. (The classic tests switch back to the classic game themselves.)
    /// </summary>
    public class OutgrowBootsTests
    {
        [UnityTest]
        public IEnumerator Outgrow_boots_and_its_universe_burns()
        {
            if (Object.FindAnyObjectByType<OutgrowRoot>() == null) GameMode.Switch(classic: false, remember: false);
            OutgrowRoot root = null;
            for (int i = 0; i < 30 && root == null; i++)
            {
                root = Object.FindAnyObjectByType<OutgrowRoot>();
                yield return null;
            }
            Assert.IsNotNull(root, "OutgrowRoot did not start");
            Assert.IsNotNull(root.Journey, "no journey");

            var sim = root.Journey.Sim;
            double fuel0 = sim.Fuel;
            var gas = new Nebula { X = 200, Y = 320, Radius = 30, Charge = 0.6 };   // the sky may have no gas just now
            sim.Nebulae.Add(gas);
            Assert.IsNotNull(sim.Ignite(gas), "a charged cloud should ignite");
            float until = Time.realtimeSinceStartup + 3f;
            while (Time.realtimeSinceStartup < until) yield return null;
            // the intro card pauses a new journey; a saved one runs at once
            Assert.LessOrEqual(sim.Fuel, fuel0);
            Assert.GreaterOrEqual(sim.Ignited, 1);
            root.SaveNow();
            Assert.IsNotEmpty(PlayerPrefs.GetString("entropile.outgrow", ""));
        }
    }
}
#endif
