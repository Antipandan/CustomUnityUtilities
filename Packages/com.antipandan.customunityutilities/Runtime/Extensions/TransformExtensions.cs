using CustomUtility.CopyComponent;
using UnityEngine;

namespace CustomUtility
{
    public static class TransformExtensions
    {
        public static T WithParent<T>(this T instance, Transform parent = null, bool worldPositionStays = true) where T : MonoBehaviour
        {
            instance.transform.SetParent(parent, worldPositionStays);
            return instance;
        }

        public static T WithTransform<T>(this T instance, Transform parent)
            where T : MonoBehaviour
        {
            instance.transform.CopyTransform(parent);
            return instance;
        }

        public static T WithPosition<T>(this T instance, Vector3 position) where T : MonoBehaviour
        {
            instance.transform.position = position;
            return instance;
        }

        public static T WithLocalPosition<T>(this T instance, Vector3 localPosition) where T : MonoBehaviour
        {
            instance.transform.localPosition = localPosition;
            return instance;
        }

        public static T WithLocalRotation<T>(this T instance, Quaternion localRotation) where T : MonoBehaviour
        {
            instance.transform.localRotation = localRotation;
            return instance;
        }

        public static T WithRotation<T>(this T instance, Quaternion rotation) where T : MonoBehaviour
        {
            instance.transform.rotation = rotation;
            return instance;
        }

        public static T WithLocalRotation<T>(this T instance, Vector3 localEulerAngles) where T : MonoBehaviour
        {
            instance.transform.localEulerAngles = localEulerAngles;
            return instance;
        }

        public static T WithRotation<T>(this T instance, Vector3 eulerAngles) where T : MonoBehaviour
        {
            instance.transform.eulerAngles = eulerAngles;
            return instance;
        }

        public static T WithLocalScale<T>(this T instance, Vector3 scale) where T : MonoBehaviour
        {
            instance.transform.localScale = scale;
            return instance;
        }
    }
}