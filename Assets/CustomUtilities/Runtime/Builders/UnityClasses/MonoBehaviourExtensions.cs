using UnityEngine;

namespace CustomUtility
{
    public static class MonoBehaviourExtensions 
    {
        /// <summary>
        /// Enables or disables the <see cref="MonoBehaviour.runInEditMode" /> property.
        /// This allows you to set your MonoBehaviour's edit mode state via an API call,
        /// which is useful for runtime configuration of game objects.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="runInEditMode">If true, the object will run in edit mode; if false, it won't.</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithRunInEditMode<T>(this T instance, bool runInEditMode = true) where T : MonoBehaviour
        {
            #if UNITY_EDITOR
            instance.runInEditMode = runInEditMode;
            #endif
            return instance;
        }

        /// <summary>
        /// Enables or disables the <see cref="MonoBehaviour.useGUILayout" /> property.
        /// This allows you to toggle GUI handling for game objects via an API call,
        /// which is useful for runtime configuration of user interfaces.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="useGUILayout">If true, the object will use GUILayout; if false, it won't.</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithUseGUILayout<T>(this T instance, bool useGUILayout = true) where T : MonoBehaviour
        {
            instance.useGUILayout = useGUILayout;
            return instance;
        }
    }
}