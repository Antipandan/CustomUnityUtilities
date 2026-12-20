using System;
using UnityEngine;

namespace CustomUtility
{
    public static class ObjectExtensions
    {
        /// <summary>
        /// Sets the <see cref="GameObject.name" /> property of a MonoBehaviour instance.
        /// This allows you to configure object names programmatically, which is useful for runtime initialization.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="name">The new name to assign to the GameObject</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithName<T>(this T instance, string name) where T : MonoBehaviour
        {
            instance.gameObject.name = name;
            return instance;
        }

        /// <summary>
        /// Sets the <see cref="GameObject.name" /> property of a MonoBehaviour instance.
        /// This allows you to configure object names programmatically, which is useful for runtime initialization.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="name">The new name to assign to the GameObject</param>
        /// <returns>The modified GameObject for fluent method chaining (builder pattern)</returns>
        public static GameObject WithName(this GameObject instance, string name)
        {
            instance.name = name;
            return instance;
        }

        /// <summary>
        /// Sets the <see cref="GameObject.hideFlags" /> property of a MonoBehaviour instance.
        /// This allows you to control visibility flags for runtime initialization, which is useful for asset management.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="flags">The hide flags to set (e.g., HideFlags.HideAndDontSave)</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithHideFlags<T>(this T instance, HideFlags flags) where T : MonoBehaviour
        {
            instance.gameObject.hideFlags = flags;
            return instance;
        }

        /// <summary>
        /// Sets the <see cref="GameObject.hideFlags" /> property of a MonoBehaviour instance.
        /// This allows you to control visibility flags for runtime initialization, which is useful for asset management.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="flags">The hide flags to set (e.g., HideFlags.HideAndDontSave)</param>
        /// <returns>The modified GameObject for fluent method chaining (builder pattern)</returns>
        public static GameObject WithHideFlags(this GameObject instance, HideFlags flags)
        {
            instance.hideFlags = flags;
            return instance;
        }
    }
}