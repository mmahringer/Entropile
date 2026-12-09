// Compiled only inside its test assembly with the Unity Test Framework installed (see GameBootsTests.cs).
#if ENTROPILE_TEST_FRAMEWORK
using System.Collections;
using Entropile.Presentation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Entropile.Tests
{
    /// <summary>Settings → Start over: the old game is gone and a fresh one begins, without errors.</summary>
    public class HardResetTests
    {
        [UnityTest]
        public IEnumerator Hard_reset_begins_a_fresh_game()
        {
            GameRoot root = null;
            // Outgrow is the default game now; these tests drive the classic one (kept as "classic")
            if (Object.FindAnyObjectByType<GameRoot>() == null) GameMode.Switch(classic: true, remember: false);
            for (int i = 0; i < 30 && root == null; i++)
            {
                root = Object.FindAnyObjectByType<GameRoot>();
                yield return null;
            }
            Assert.IsNotNull(root, "GameRoot did not bootstrap itself");

            root.TimeScale = 600f;
            float until = Time.realtimeSinceStartup + 2f;
            while (Time.realtimeSinceStartup < until) yield return null;
            double before = root.Session.Clock;
            Assert.Greater(before, 300, "the journey clock did not move before the reset");

            root.HardReset();
            for (int f = 0; f < 5; f++) yield return null;

            Assert.IsTrue(root == null, "the old GameRoot was not destroyed");
            var roots = Object.FindObjectsByType<GameRoot>(FindObjectsSortMode.None);
            Assert.AreEqual(1, roots.Length, "expected exactly one GameRoot after the reset");
            var fresh = roots[0];
            Assert.IsNotNull(fresh.Session, "no game session after the reset");
            // the journey clock counts from 00:00 of the install day, so a new game starts at InstallT
            Assert.Less(fresh.Session.Clock - fresh.Session.Rules.Config.InstallT, 60, "the new game did not start from zero");
            Assert.AreEqual(0, fresh.Session.State.Universes.Count, "past universes survived the reset");
        }
    }
}
#endif
