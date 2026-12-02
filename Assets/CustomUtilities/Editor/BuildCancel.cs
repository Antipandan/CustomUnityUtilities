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
        /// Prevent Unity form building a game when this method is called
        /// </summary>
        public static void PreventBuild()
        {
            stopBuild = true;
        }
        
        void IPreprocessBuildWithReport.OnPreprocessBuild(BuildReport report)
        {
            if (stopBuild)
            {
                throw new BuildFailedException("Build Failed Manually");
            }
        }
    }
}