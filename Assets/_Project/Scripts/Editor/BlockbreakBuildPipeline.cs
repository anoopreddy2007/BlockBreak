#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Blockbreak.Editor
{
    /// <summary>
    /// One-click Windows (x64) and WebGL build menu items (PRD Week 6).
    /// </summary>
    public static class BlockbreakBuildPipeline
    {
        [MenuItem("Blockbreak/Build/Windows (x64)")]
        public static void BuildWindows()
        {
            BuildTargetPlatform(BuildTarget.StandaloneWindows64, "Builds/Windows/Blockbreak.exe");
        }

        [MenuItem("Blockbreak/Build/WebGL")]
        public static void BuildWebGL()
        {
            BuildTargetPlatform(BuildTarget.WebGL, "Builds/WebGL");
        }

        private static void BuildTargetPlatform(BuildTarget target, string outputPath)
        {
            string[] scenes = EditorBuildSettings.scenes
                .Where(s => s.enabled)
                .Select(s => s.path)
                .ToArray();

            if (scenes.Length == 0)
            {
                Debug.LogError("[Blockbreak] No enabled scenes in Build Settings. Add at least one scene first.");
                return;
            }

            string dir = Path.HasExtension(outputPath) ? Path.GetDirectoryName(outputPath) : outputPath;
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = target,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[Blockbreak] {target} build succeeded -> {outputPath}");
            }
            else
            {
                Debug.LogError($"[Blockbreak] {target} build failed: {report.summary.result}");
            }
        }
    }
}
#endif
