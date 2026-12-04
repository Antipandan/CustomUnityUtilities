using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BuildTest
{
    public static class BuildCheck
    {
        /// <summary>
        /// Intended to be used when building from terminal. Hard coded to only work for windows64
        /// </summary>
        public static void Build()
        {
            Debug.Log($"building!");
            BuildPlayerOptions buildSettings = new BuildPlayerOptions
            {
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.StrictMode,
                scenes = new[] { "Assets/Scenes/SampleScene.unity" },
                locationPathName = "Build/CustomUtility.exe"
            };

            BuildReport report = BuildPipeline.BuildPlayer(buildSettings);

            if (report.summary.result != BuildResult.Succeeded)
            {
                EditorApplication.Exit(1);
            }
        }
    }
}