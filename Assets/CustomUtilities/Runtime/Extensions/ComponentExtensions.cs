using UnityEngine;

namespace CustomUtility
{
    public static class ComponentExtensions
    {
        public static T WithTag<T>(this T instance, string tag) where T : MonoBehaviour
        {
            instance.tag = tag;
            return instance;
        }
    }
}