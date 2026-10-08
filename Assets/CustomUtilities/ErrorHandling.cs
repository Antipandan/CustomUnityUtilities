using Unity.VisualScripting;
using UnityEditor;

namespace CustomUtility
{
    public static class ErrorHandling
    {
        public static bool DisplayWarning(string warningMessage)
        {
#if UNITY_EDITOR
            return EditorUtility.DisplayDialog("Warning", warningMessage, "OK");
#endif
        }

        public static void PreventEnteringPlayMode(string warningMessage = "Unable to enter play mode")
        {
#if UNITY_EDITOR
            DisplayWarning("error");
            EditorApplication.isPaused = true;
            EditorApplication.delayCall += EditorApplication.ExitPlaymode;
#endif
        }
    }
}