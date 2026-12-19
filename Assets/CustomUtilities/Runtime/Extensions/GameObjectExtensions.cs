using UnityEngine;

namespace CustomUtility
{
    public static class GameObjectExtensions
    {
        /// <summary>
        /// Adds new component to a gameObject instance. Returns instance to be used with builder pattern
        /// </summary>
        /// <param name="instance">Instance to add component to</param>
        public static T WithComponent<T, TComponent>(this T instance) where T : MonoBehaviour where TComponent : Component
        {
            instance.gameObject.AddComponent<TComponent>();
            return instance;
        }

        /// <summary>
        /// Changes static flag of a gameObject instance. Returns instance to be used with builder pattern
        /// </summary>
        /// <param name="instance">Instance to modify</param>
        /// <param name="isStatic">New value of isStatic flag</param>
        public static T WithStatic<T>(this T instance, bool isStatic = true) where T : MonoBehaviour
        {
            instance.gameObject.isStatic = isStatic;
            return instance;
        }

        /// <summary>
        /// Changes the layer of a gameObject instance. Returns instance to be used with builder pattern
        /// </summary>
        /// <param name="instance">Instance to change the layer of</param>
        /// <param name="layerName">Name of the new layer</param>
        public static T WithLayer<T>(this T instance, string layerName) where T : MonoBehaviour
        {
            instance.gameObject.layer = LayerMask.NameToLayer(layerName);
            return instance;
        }

        /// <summary>
        /// Changes the layer of a gameObject instance. Returns instance to be used with builder pattern
        /// </summary>
        /// <param name="instance">Instance to change the layer of</param>
        /// <param name="mask">New LayerMask value</param>
        public static T WithLayer<T>(this T instance, LayerMask mask) where T : MonoBehaviour
        {
            instance.gameObject.layer = mask;
            return instance;
        }

        /// <summary>
        /// Changes the layer of a gameObject instance. Returns instance to be used with builder pattern
        /// </summary>
        /// <param name="instance">Instance to change the layer of</param>
        /// <param name="value">New LayerMask value. The Binary representation
        /// of value will be added to the LayerMask, meaning several
        /// layers may be added at the same time if combined
        /// </param>
        public static T WithLayer<T>(this T instance, int value) where T : MonoBehaviour
        {
            instance.gameObject.layer = value;
            return instance;
        }

        /// <summary>
        /// Adds a new layer to a gameObject instance. Returns instance to be used with builder pattern
        /// </summary>
        /// <param name="instance">Instance to change the layer of</param>
        /// <param name="layerName">Name of the new layer to be added</param>
        public static T WithAddLayer<T>(this T instance, string layerName) where T : MonoBehaviour
        {
            instance.gameObject.layer = instance.gameObject.layer.AddLayer(LayerMask.NameToLayer(layerName));
            return instance;
        }

        /// <summary>
        /// Adds one or more new layer(s) to a gameObject instance. Returns instance to be used with builder pattern
        /// </summary>
        /// <param name="instance">Instance to change the layer of</param>
        /// <param name="mask">LayerMask to add to the existing LayerMask. Will add the binary representation
        /// of the underlying value to the existing mask, meaning several layers may be added if combined</param>
        public static T WithAddLayer<T>(this T instance, LayerMask mask) where T : MonoBehaviour
        {
            instance.gameObject.layer = instance.gameObject.layer.AddLayer(mask);
            return instance;
        }

        /// <summary>
        /// Adds one or more new layer(s) to a gameObject instance. Returns instance to be used with builder pattern
        /// </summary>
        /// <param name="instance">Instance to change the layer of</param>
        /// <param name="value">LayerMask value to add to the existing LayerMask value. The Binary representation
        /// of value will be added to the LayerMask, meaning several
        /// layers may be added at the same time if combined
        /// </param>
        public static T WithAddLayer<T>(this T instance, int value) where T : MonoBehaviour
        {
            instance.gameObject.layer = instance.gameObject.layer.AddLayer(value);
            return instance;
        }

        /// <summary>
        /// Removes a layer from a gameObject instance. Returns instance to be used with builder pattern
        /// </summary>
        /// <param name="instance">Instance to remove the layer of</param>
        /// <param name="layerName">Name of the layer to remove</param>
        public static T WithRemoveLayer<T>(this T instance, string layerName) where T : MonoBehaviour
        {
            instance.gameObject.layer = instance.gameObject.layer.RemoveLayer(LayerMask.NameToLayer(layerName));
            return instance;
        }

        /// <summary>
        /// Remove one or more layer(s) from a gameObject instance. Returns instance to be used with builder pattern.
        /// The binary representation of the underlying value will be used to remove layers
        /// of the existing layer, meaning several layers may be removed at once
        /// </summary>
        /// <param name="instance">Instance to remove the layer(s) of</param>
        /// <param name="mask">LayerMask value to remove from existing LayerMask</param>
        public static T WithRemoveLayer<T>(this T instance, LayerMask mask) where T : MonoBehaviour
        {
            instance.gameObject.layer = instance.gameObject.layer.RemoveLayer(mask);
            return instance;
        }
        
        /// <summary>
        /// Remove one or more layer(s) from a gameObject instance. Returns instance to be used with builder pattern.
        /// The binary representation of the underlying value will be used to remove layers
        /// of the existing layer, meaning several layers may be removed at once
        /// </summary>
        /// <param name="instance">Instance to remove the layer(s) of</param>
        /// <param name="value">value to remove from existing LayerMask value</param>
        public static T WithRemoveLayer<T>(this T instance, int value) where T : MonoBehaviour
        {
            instance.gameObject.layer = instance.gameObject.layer.RemoveLayer(value);
            return instance;
        }
    }
}