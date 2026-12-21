using UnityEngine;

namespace CustomUtility
{
    public static class GameObjectExtensions
    {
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
        /// Changes static flag of a gameObject instance. Returns instance to be used with builder pattern
        /// </summary>
        /// <param name="instance">Instance to modify</param>
        /// <param name="isStatic">New value of isStatic flag</param>
        public static GameObject WithStatic(this GameObject instance, bool isStatic = true)
        {
            instance.isStatic = isStatic;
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
        /// <param name="layerName">Name of the new layer</param>
        public static GameObject WithLayer(this GameObject instance, string layerName)
        {
            instance.layer = LayerMask.NameToLayer(layerName);
            return instance;
        }

        /// <summary>
        /// Changes the layer of a gameObject instance. Returns instance to be used with builder pattern
        /// </summary>
        /// <param name="instance">Instance to change the layer of</param>
        /// <param name="index">New LayerMask index. The Binary representation
        /// of index will be added to the LayerMask, meaning several
        /// layers may be added at the same time if combined
        /// </param>
        public static T WithLayerIndex<T>(this T instance, int index) where T : MonoBehaviour
        {
            if (index < 0 || index >= 32) return instance;
            instance.gameObject.layer = index;
            return instance;
        }

        /// <summary>
        /// Changes the layer of a gameObject instance. Returns instance to be used with builder pattern
        /// </summary>
        /// <param name="instance">Instance to change the layer of</param>
        /// <param name="index">New LayerMask index. The Binary representation
        /// of index will be added to the LayerMask, meaning several
        /// layers may be added at the same time if combined
        /// </param>
        public static GameObject WithLayerIndex(this GameObject instance, int index)
        {
            if (index < 0 || index >= 32) return instance;
            instance.layer = index;
            return instance;
        }
    }
}