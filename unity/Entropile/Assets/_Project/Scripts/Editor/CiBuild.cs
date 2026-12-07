using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Entropile.EditorTools
{
    /// <summary>
    /// Build entry point for CI (game-ci/unity-builder, buildMethod). The game needs no scene content
    /// (GameRoot bootstraps itself), so an empty scene is created if the project has none yet.
    /// Reads -customBuildPath as passed by unity-builder.
    /// </summary>
    public static class CiBuild
    {
        const string ScenePath = "Assets/_Project/Scenes/Main.unity";

        public static void Build()
        {
            string path = Arg("-customBuildPath") ?? Path.Combine("Builds", EditorUserBuildSettings.activeBuildTarget.ToString(), "Entropile");
            EnsureScene();
            PlayerSettings.companyName = "Entropile";
            PlayerSettings.productName = "Entropile";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.entropile.game");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.entropile.game");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            // WebGL: uncompressed, so the downloaded artifact runs from any static file server
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = path,
                target = EditorUserBuildSettings.activeBuildTarget,
                options = BuildOptions.None,
            });
            Debug.Log($"Entropile CI build: {report.summary.result}, {report.summary.totalSize / (1024 * 1024)} MB, {report.summary.totalErrors} errors → {path}");
            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
        }

        static void EnsureScene()
        {
            if (File.Exists(ScenePath)) return;
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        static string Arg(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == name) return args[i + 1];
            return null;
        }
    }
}
