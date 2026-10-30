using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.TestTools;

namespace CustomUtility
{
    [InitializeOnLoad]
    public static class LoggingEditor
    {
        static LoggingEditor()
        {
            Debug.Log($"register select runtime callback");
            RegisterRuntimeCallback();
        }
        
        /// <summary>
        /// Throws a Unity build error. Prevents the game from building if a user specified error has occured. 
        /// </summary>
        /// <param name="errorObjectName">Name of object that caused an error</param>
        /// <param name="error">What kind of error occured?</param>
        /// <exception cref="BuildFailedException" href="https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/build/buildfailedexception">Unity Build Failed exception docs</exception>
        private static void ThrowStandardBuildError(string errorObjectName,  ErrorSubject error = ErrorSubject.Reference)
        {
            BuildCancel.preventPlay = true;
        }

        /// <summary>
        /// Subscribes a method in the editor assembly to be run in runtime assembly.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void RegisterRuntimeCallback()
        {
            Debug.Log($"subscribing method!");
            Logging.onBuildFailed -= ThrowStandardBuildError;
            Logging.onBuildFailed += ThrowStandardBuildError;
            ThrowStandardBuildError("meme");
        }
    }
    
}