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
        /// <param name="enabled">Value for property <see cref="Behaviour.enabled"/></param>
        public static T WithEnabled<T>(this T instance, bool enabled = true) where T : Behaviour
        {
            instance.enabled = enabled;
            return instance;
        }
    }
}