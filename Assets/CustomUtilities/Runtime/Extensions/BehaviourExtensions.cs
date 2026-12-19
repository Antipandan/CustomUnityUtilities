using UnityEngine;

namespace CustomUtility
{
    public static class BehaviourExtensions
    {
        /// <summary>
        /// Modifies property IsActiveAndEnabled on a MonoBehaviour child class.
        /// Returns instance to be used with the Builder pattern
        /// </summary>
        /// <param name="instance">Instance to modify</param>
        /// <param name="isActiveAndEnabled">Value for property IsActiveAndEnabled</param>
        public static T WithIsActiveAndEnabled<T>(this T instance, bool isActiveAndEnabled = true) where T : MonoBehaviour
        {
            instance.gameObject.SetActive(isActiveAndEnabled);
            return instance;
        }
    }
}