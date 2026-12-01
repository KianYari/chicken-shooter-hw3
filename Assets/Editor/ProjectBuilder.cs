using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ChickenShooter.EditorTools
{
    // Menu entry points: regenerate the content and make the players.
    public static class ProjectBuilder
    {
        [MenuItem("Chicken Shooter/Regenerate Data, Prefabs and Scenes")]
        public static void BuildAll()
        {
            if (!Application.isBatchMode && !EditorUtility.DisplayDialog("Regenerate content",
                    "This overwrites all data assets, prefabs and scenes. Hand edits will be lost.", "Regenerate", "Cancel"))
                return;

            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;

            var prefabs = PrefabFactory.Build();
            var data = DataFactory.Build(prefabs);
            SceneFactory.Build(data);
            AssetDatabase.SaveAssets();
            Debug.Log("Chicken Shooter content generated.");
        }

        [MenuItem("Chicken Shooter/Build Windows x86_64")]
        public static void BuildWindows() =>
            Build(BuildTarget.StandaloneWindows64, "Builds/Windows/ChickenShooter.exe", BuildOptions.None);

        [MenuItem("Chicken Shooter/Build macOS")]
        public static void BuildMac() =>
            Build(BuildTarget.StandaloneOSX, "Builds/macOS/ChickenShooter.app", BuildOptions.None);

        static void Build(BuildTarget target, string path, BuildOptions options)
        {
            string[] scenes = System.Array.ConvertAll(EditorBuildSettings.scenes, s => s.path);
            BuildReport report = BuildPipeline.BuildPlayer(scenes, path, target, options);

            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception($"Build failed: {report.summary.result}, {report.summary.totalErrors} errors");

            Debug.Log($"Build succeeded: {path}");
        }
    }
}
