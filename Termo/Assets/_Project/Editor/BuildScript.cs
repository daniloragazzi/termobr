using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RagazziStudios.Termo.Editor
{
    /// <summary>
    /// Configura as cenas no EditorBuildSettings e gera builds Android/iOS
    /// para o Termo BR.
    /// Menu: Build → Ragazzi Studios → 🔧 Configure Scenes
    ///                              → 📦 Build Android (Dev)
    ///                              → 📦 Build Android (Release)
    /// </summary>
    public static class BuildScript
    {
        private const string APP_NAME = "CaCaLetras";   // nome do APK/IPA
        private const string BUILD_FOLDER = "Builds";

        // ────────────────────────────────────────────────────
        //  Configure Scenes
        // ────────────────────────────────────────────────────

        [MenuItem("Build/Ragazzi Studios/\U0001f527 Configure Scenes", priority = 0)]
        public static void ConfigureScenes()
        {
            var paths = new[]
            {
                "Assets/_Project/Scenes/Boot.unity",
                "Assets/_Project/Scenes/MainMenu.unity",
                "Assets/_Project/Scenes/ModeSelect.unity",
                "Assets/_Project/Scenes/Game.unity",
            };

            var editorScenes = paths
                .Select(p => new EditorBuildSettingsScene(p, true))
                .ToArray();

            EditorBuildSettings.scenes = editorScenes;
            Debug.Log("[BuildScript] \u2705 Cenas configuradas no EditorBuildSettings:");
            foreach (var s in paths)
                Debug.Log($"  · {s}");
        }

        // ────────────────────────────────────────────────────
        //  Android — Development Build
        // ────────────────────────────────────────────────────

        [MenuItem("Build/Ragazzi Studios/\U0001f4e6 Build Android (Dev)", priority = 10)]
        public static void BuildAndroidDev()
        {
            ConfigureScenes();
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,
                "com.ragazzistudios.termo");
            PlayerSettings.productName = "Termo BR";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.bundleVersionCode = 1;

            string outputDir = $"{BUILD_FOLDER}/Android";
            System.IO.Directory.CreateDirectory(outputDir);

            var opts = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Select(s => s.path).ToArray(),
                locationPathName = $"{outputDir}/{APP_NAME}_dev.apk",
                target = BuildTarget.Android,
                options = BuildOptions.Development | BuildOptions.AllowDebugging,
            };

            var report = BuildPipeline.BuildPlayer(opts);
            LogBuildResult(report);
        }

        // ────────────────────────────────────────────────────
        //  Android — Release Build
        // ────────────────────────────────────────────────────

        [MenuItem("Build/Ragazzi Studios/\U0001f4e6 Build Android (Release)", priority = 11)]
        public static void BuildAndroidRelease()
        {
            ConfigureScenes();
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,
                "com.ragazzistudios.termo");
            PlayerSettings.productName = "Termo BR";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.bundleVersionCode = 1;

            string outputDir = $"{BUILD_FOLDER}/Android";
            System.IO.Directory.CreateDirectory(outputDir);

            var opts = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Select(s => s.path).ToArray(),
                locationPathName = $"{outputDir}/{APP_NAME}.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None,
            };

            var report = BuildPipeline.BuildPlayer(opts);
            LogBuildResult(report);
        }

        // ────────────────────────────────────────────────────
        //  Helpers
        // ────────────────────────────────────────────────────

        private static void LogBuildResult(BuildReport report)
        {
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[BuildScript] \u2705 Build concluído: {report.summary.outputPath}" +
                          $"  ({report.summary.totalSize / 1024 / 1024} MB)");
            }
            else
            {
                Debug.LogError($"[BuildScript] \u274c Build falhou ({report.summary.result})" +
                               $" — {report.summary.totalErrors} erro(s)");
            }
        }
    }
}
