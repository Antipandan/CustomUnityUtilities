using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace CustomUtility.Editor
{
    public sealed class BuildCancel : IPreprocessBuildWithReport
    {
        private static bool stopBuild = false;
        
        public static bool StopBuild
        {
            get => stopBuild;
        }
        
        public int callbackOrder { get => 0; }

        /// <summary>
        /// Manually prevents Unity from building a game.
        /// </summary>
        public static void PreventBuild()
        {
            stopBuild = true;
        }
        
        /// <summary>
        /// Called before Unity begins the build process. Throws BuildFailedException if <see cref="BuildCancel.StopBuild"/>
        /// is set to true.
        /// </summary>
        /// <param name="report">The BuildReport object containing build information</param>
        void IPreprocessBuildWithReport.OnPreprocessBuild(BuildReport report)
        {
            if (stopBuild)
            {
                throw new BuildFailedException("Build Failed Manually");
            }
        }
    }
}