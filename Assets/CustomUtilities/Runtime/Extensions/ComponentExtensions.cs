using UnityEngine;

namespace CustomUtility
{
    public static class ComponentExtensions
    {
        /// <summary>
        /// Modifies tag on a MonoBehaviour child class.
        /// Returns instance to be used with the Builder pattern
        /// </summary>
        /// <param name="instance">Instance to modify</param>
        /// <param name="tag">New value for tag</param>
        public static T WithTag<T>(this T instance, string tag) where T : MonoBehaviour
        {
            instance.tag = tag;
            return instance;
        }
    }
}