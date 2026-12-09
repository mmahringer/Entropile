// Compiled only inside its test assembly with the Unity Test Framework installed: the asmdef sets
// ENTROPILE_TEST_FRAMEWORK (versionDefines). If the file ever ends up outside that assembly or the
// package is missing, it compiles to nothing instead of putting the project in Safe Mode.
#if ENTROPILE_TEST_FRAMEWORK
using System.Collections;
using Entropile.Presentation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Entropile.Tests
{
    /// <summary>
    /// The game starts itself in an empty scene, builds its UI, and a universe decays. Any error
    /// logged on the way fails the test (Unity Test Framework treats unhandled error logs as failures).
    /// </summary>
    public class GameBootsTests
    {
        [UnityTest]
        public IEnumerator Game_boots_in_an_empty_scene_and_the_universe_decays()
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
            Assert.IsNotNull(root.Session, "no game session");

            root.TimeScale = 600f;                                  // ten minutes of universe per real second
            double clock0 = root.Session.Clock;
            double order0 = root.Session.Current != null ? root.Session.Current.LogOrder : 120;
            float until = Time.realtimeSinceStartup + 5f;
            while (Time.realtimeSinceStartup < until) yield return null;

            Assert.Greater(root.Session.Clock, clock0, "the journey clock did not move");
            if (root.Session.Current != null)
                Assert.Less(root.Session.Current.LogOrder, order0, "the universe did not decay");
        }
    }
}
#endif
