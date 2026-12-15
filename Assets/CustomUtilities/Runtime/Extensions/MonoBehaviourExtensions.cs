using UnityEngine;

namespace CustomUtility
{
    public static class MonoBehaviourExtensions 
    {
        public static T WithRunInEditMode<T>(this T instance, bool runInEditMode = true) where T : MonoBehaviour
        {
            instance.runInEditMode = runInEditMode;
            return instance;
        }

        public static T WithUseGUILayout<T>(this T instance, bool useGUILayout = true) where T : MonoBehaviour
        {
            instance.useGUILayout = useGUILayout;
            return instance;
        }
    }
}