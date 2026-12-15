using System;
using UnityEngine;

namespace CustomUtility
{
    public static class ObjectExtensions
    {
        public static T WithName<T>(this T instance, string name) where T : MonoBehaviour
        {
            instance.gameObject.name = name;
            return instance;
        }

        public static T WithHideFlags<T>(this T instance, HideFlags flags) where T : MonoBehaviour
        {
            instance.gameObject.hideFlags = flags;
            return instance;
        }
    }
}