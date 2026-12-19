using UnityEngine;

namespace CustomUtility
{
    public static class BehaviourExtensions
    {
        public static T WithIsActiveAndEnabled<T>(this T instance, bool isActiveAndEnabled = true) where T : MonoBehaviour
        {
            instance.gameObject.SetActive(isActiveAndEnabled);
            return instance;
        }
    }
}