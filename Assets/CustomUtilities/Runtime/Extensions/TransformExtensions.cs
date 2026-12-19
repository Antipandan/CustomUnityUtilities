using CustomUtility.CopyComponent;
using UnityEngine;

namespace CustomUtility
{
    public static class TransformExtensions
    {
        /// <summary>
        /// Sets the parent Transform of a MonoBehaviour instance using <see cref="Transform.SetParent(UnityEngine.Transform, System.Boolean)" />.
        /// Allows you to configure hierarchy relationships programmatically, which is useful for runtime initialization.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="parent">The new parent Transform or null if becoming a root</param>
        /// <param name="worldPositionStays">If true, world position is preserved when the parent changes.</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithParent<T>(this T instance, Transform parent = null, bool worldPositionStays = true) where T : MonoBehaviour
        {
            instance.transform.SetParent(parent, worldPositionStays);
            return instance;
        }

        /// <summary>
        /// Copies the transform properties from a source Transform to this object using <see cref="Transform.Copy(UnityEngine.Transform)" />.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="parent">The source Transform whose position, rotation, and scale will be copied.</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithTransform<T>(this T instance, Transform parent)
            where T : MonoBehaviour
        {
            instance.transform.CopyTransform(parent);
            return instance;
        }

        /// <summary>
        /// Sets the world position of a MonoBehaviour instance using <see cref="Transform.position" />.
        /// Allows you to configure transform positions programmatically, which is useful for runtime positioning.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="position">The new world position in space</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithPosition<T>(this T instance, Vector3 position) where T : MonoBehaviour
        {
            instance.transform.position = position;
            return instance;
        }

        /// <summary>
        /// Sets the local position of a MonoBehaviour instance relative to its parent using <see cref="Transform.localPosition" />.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="localPosition">The new local position in the parent's coordinate space</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithLocalPosition<T>(this T instance, Vector3 localPosition) where T : MonoBehaviour
        {
            instance.transform.localPosition = localPosition;
            return instance;
        }

        /// <summary>
        /// Sets the local rotation of a MonoBehaviour instance using Quaternion values via <see cref="Transform.localRotation" />.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="localRotation">The new local rotation as a quaternion value</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithLocalRotation<T>(this T instance, Quaternion localRotation) where T : MonoBehaviour
        {
            instance.transform.localRotation = localRotation;
            return instance;
        }

        /// <summary>
        /// Sets the rotation of a MonoBehaviour instance using Quaternion values via <see cref="Transform.rotation" />.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="rotation">The new rotation in world space</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithRotation<T>(this T instance, Quaternion rotation) where T : MonoBehaviour
        {
            instance.transform.rotation = rotation;
            return instance;
        }

        /// <summary>
        /// Sets the local rotation of a MonoBehaviour instance using EulerAngles values via <see cref="Transform.localEulerAngles" />.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="localEulerAngles">The new local rotation in degrees relative to the parent's coordinate space</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithLocalRotation<T>(this T instance, Vector3 localEulerAngles) where T : MonoBehaviour
        {
            instance.transform.localEulerAngles = localEulerAngles;
            return instance;
        }

        /// <summary>
        /// Sets the rotation of a MonoBehaviour instance using EulerAngles values via <see cref="Transform.eulerAngles" />.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="eulerAngles">The new rotation in degrees relative to world space</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithRotation<T>(this T instance, Vector3 eulerAngles) where T : MonoBehaviour
        {
            instance.transform.eulerAngles = eulerAngles;
            return instance;
        }

        /// <summary>
        /// Sets the local scale of a MonoBehaviour instance using <see cref="Transform.localScale" />.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="scale">The new local scale</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithLocalScale<T>(this T instance, Vector3 scale) where T : MonoBehaviour
        {
            instance.transform.localScale = scale;
            return instance;
        }
    }
}