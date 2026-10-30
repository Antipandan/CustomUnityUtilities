using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace CustomUtility
{
    public sealed class BuildCancel : IPreprocessBuildWithReport
    {
        public static bool preventPlay = false;
        
        public int callbackOrder { get => 0; }
        
        public void OnPreprocessBuild(BuildReport report)
        {
            throw new BuildFailedException("Build manually failed.");
        }
    }
}