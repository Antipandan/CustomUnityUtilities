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
        /// <remarks>Note that users have to create the tag that is to
        /// be assigned in the Unity Editor inorder for this function to work properly</remarks>>
        public static T WithTag<T>(this T instance, string tag) where T : Component
        {
            instance.tag = tag;
            return instance;
        }

        /// <summary>
        /// Modifies tag on a GameObject instance.
        /// Returns instance to be used with the Builder pattern
        /// </summary>
        /// <param name="instance">Instance to modify</param>
        /// <param name="tag">New value for tag</param>
        /// <remarks>Note that users have to create the tag that is to
        /// be assigned in the Unity Editor inorder for this function to work properly</remarks>>
        public static GameObject WithTag(this GameObject instance, string tag)
        {
            instance.tag = tag;
            return instance;
        }
    }
}