using UnityEngine;

namespace CustomUtility
{
    public static class GameObjectExtensions
    {
        public static T WithComponent<T, TComponent>(this T instance) where T : MonoBehaviour where TComponent : Component
        {
            instance.gameObject.AddComponent<TComponent>();
            return instance;
        }

        public static T WithStatic<T>(this T instance, bool isStatic = true) where T : MonoBehaviour
        {
            instance.gameObject.isStatic = isStatic;
            return instance;
        }

        public static T WithAddLayer<T>(this T instance, string layerName) where T : MonoBehaviour
        {
            instance.gameObject.layer = LayerMask.NameToLayer(layerName);
            return instance;
        }

        public static T WithAddLayer<T>(this T instance, LayerMask mask) where T : MonoBehaviour
        {
            instance.gameObject.layer = instance.gameObject.layer.AddLayer(mask);
            return instance;
        }

        public static T WithAddLayer<T>(this T instance, int value) where T : MonoBehaviour
        {
            instance.gameObject.layer = instance.gameObject.layer.AddLayer(value);
            return instance;
        }

        public static T WithRemoveLayer<T>(this T instance, string layerName) where T : MonoBehaviour
        {
            instance.gameObject.layer = instance.gameObject.layer.RemoveLayer(LayerMask.NameToLayer(layerName));
            return instance;
        }

        public static T WithRemoveLayer<T>(this T instance, LayerMask mask) where T : MonoBehaviour
        {
            instance.gameObject.layer = instance.gameObject.layer.RemoveLayer(mask);
            return instance;
        }

        public static T WithRemoveLayer<T>(this T instance, int value) where T : MonoBehaviour
        {
            instance.gameObject.layer = instance.gameObject.layer.RemoveLayer(value);
            return instance;
        }
    }
}