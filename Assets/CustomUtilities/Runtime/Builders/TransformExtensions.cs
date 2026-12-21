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
        public static T WithParent<T>(this T instance, Transform parent = null, bool worldPositionStays = true) where T : Component
        {
            instance.transform.WithParent(parent, worldPositionStays);
            return instance;
        }

        /// <summary>
        /// Sets the parent Transform of a GameObject instance using <see cref="Transform.SetParent(UnityEngine.Transform, System.Boolean)" />.
        /// Allows you to configure hierarchy relationships programmatically, which is useful for runtime initialization.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="parent">The new parent Transform or null if becoming a root</param>
        /// <param name="worldPositionStays">If true, world position is preserved when the parent changes.</param>
        /// <returns>The modified GameObject for fluent method chaining (builder pattern)</returns>
        public static GameObject WithParent(this GameObject instance, Transform parent = null,
            bool worldPositionStays = true)
        {
            instance.transform.WithParent(parent, worldPositionStays);
            return instance;
        }

        /// <summary>
        /// Sets the parent Transform using <see cref="Transform.SetParent(UnityEngine.Transform, System.Boolean)" />.
        /// Allows you to configure hierarchy relationships programmatically, which is useful for runtime initialization.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="parent">The new parent Transform or null if becoming a root</param>
        /// <param name="worldPositionStays">If true, world position is preserved when the parent changes.</param>
        /// <returns>The modified Transform for fluent method chaining (builder pattern)</returns>
        public static Transform WithParent(this Transform instance, Transform parent = null,
            bool worldPositionStays = true)
        {
            instance.SetParent(parent, worldPositionStays);
            return instance;
        }

        /// <summary>
        /// Sets the transform properties from a source Transform to this object.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="parent">The source Transform whose position, rotation, and scale will be copied.</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithTransform<T>(this T instance, Transform parent)
            where T : Component
        {
            instance.transform.WithTransform(parent);
            return instance;
        }

        /// <summary>
        /// Sets the transform properties from a source Transform to this GameObject.
        /// Allows you to configure position, rotation, and scale programmatically, which is useful for runtime initialization.
        /// </summary>
        /// <param name="instance">The GameObject instance to modify</param>
        /// <param name="parent">The source Transform whose position, rotation, and scale will be copied.</param>
        /// <returns>The modified GameObject for fluent method chaining (builder pattern)</returns>
        public static GameObject WithTransform(this GameObject instance, Transform parent)
        {
            instance.transform.WithTransform(parent);
            return instance;
        }

        /// <summary>
        /// Copies the transform properties from a source Transform to this Transform instance using <see cref="TransformCopy.CopyTransform" />.
        /// Allows you to configure position, rotation, and scale programmatically, which is useful for runtime initialization.
        /// </summary>
        /// <param name="instance">The Transform instance to modify</param>
        /// <param name="parent">The source Transform whose position, rotation, and scale will be copied.</param>
        /// <returns>The modified Transform for fluent method chaining (builder pattern)</returns>
        public static Transform WithTransform(this Transform instance, Transform parent)
        {
            instance.CopyTransform(parent);
            return instance;
        }

        /// <summary>
        /// Sets the world position of a MonoBehaviour instance using <see cref="Transform.position" />.
        /// Allows you to configure transform positions programmatically, which is useful for runtime positioning.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="position">The new world position in space</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithPosition<T>(this T instance, Vector3 position) where T : Component
        {
            instance.transform.WithPosition(position);
            return instance;
        }

        /// <summary>
        /// Sets the world position of a GameObject instance using <see cref="Transform.position" />.
        /// Allows you to configure transform positions programmatically, which is useful for runtime positioning.
        /// </summary>
        /// <param name="instance">The GameObject instance to modify</param>
        /// <param name="position">The new world position in space</param>
        /// <returns>The modified GameObject for fluent method chaining (builder pattern)</returns>
        public static GameObject WithPosition(this GameObject instance, Vector3 position)
        {
            instance.transform.WithPosition(position);
            return instance;
        }

        /// <summary>
        /// Sets the world position of a Transform instance using <see cref="Transform.position" />.
        /// Allows you to configure transform positions programmatically, which is useful for runtime positioning.
        /// </summary>
        /// <param name="instance">The Transform instance to modify</param>
        /// <param name="position">The new world position in space</param>
        /// <returns>The modified Transform for fluent method chaining (builder pattern)</returns>
        public static Transform WithPosition(this Transform instance, Vector3 position)
        {
            instance.position = position;
            return instance;
        }

        /// <summary>
        /// Sets the local position of a MonoBehaviour instance relative to its parent using <see cref="Transform.localPosition" />.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="localPosition">The new local position in the parent's coordinate space</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithLocalPosition<T>(this T instance, Vector3 localPosition) where T : Component
        {
            instance.transform.WithLocalPosition(localPosition);
            return instance;
        }

        /// <summary>
        /// Sets the local position of a GameObject instance relative to its parent using <see cref="Transform.localPosition" />.
        /// </summary>
        /// <param name="instance">The GameObject instance to modify</param>
        /// <param name="localPosition">The new local position in the parent's coordinate space</param>
        /// <returns>The modified GameObject for fluent method chaining (builder pattern)</returns>
        public static GameObject WithLocalPosition(this GameObject instance, Vector3 localPosition)
        {
            instance.transform.WithLocalPosition(localPosition);
            return instance;
        }

        /// <summary>
        /// Sets the local position of a Transform instance relative to its parent using <see cref="Transform.localPosition" />.
        /// </summary>
        /// <param name="instance">The Transform instance to modify</param>
        /// <param name="localPosition">The new local position in the parent's coordinate space</param>
        /// <returns>The modified Transform for fluent method chaining (builder pattern)</returns>
        public static Transform WithLocalPosition(this Transform instance, Vector3 localPosition)
        {
            instance.localPosition = localPosition;
            return instance;
        }

        /// <summary>
        /// Sets the local rotation of a MonoBehaviour instance using Quaternion values via <see cref="Transform.localRotation" />.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="localRotation">The new local rotation as a quaternion value</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithLocalRotation<T>(this T instance, Quaternion localRotation) where T : Component
        {
            instance.transform.WithLocalRotation(localRotation);
            return instance;
        }

        /// <summary>
        /// Sets the local rotation of a GameObject instance using Quaternion values via <see cref="Transform.localRotation" />.
        /// </summary>
        /// <param name="instance">The GameObject instance to modify</param>
        /// <param name="localRotation">The new local rotation as a quaternion value</param>
        /// <returns>The modified GameObject for fluent method chaining (builder pattern)</returns>
        public static GameObject WithLocalRotation(this GameObject instance, Quaternion localRotation)
        {
            instance.transform.WithLocalRotation(localRotation);
            return instance;
        }

        /// <summary>
        /// Sets the local rotation of a Transform instance using Quaternion values via <see cref="Transform.localRotation" />.
        /// </summary>
        /// <param name="instance">The Transform instance to modify</param>
        /// <param name="localRotation">The new local rotation as a quaternion value</param>
        /// <returns>The modified Transform for fluent method chaining (builder pattern)</returns>
        public static Transform WithLocalRotation(this Transform instance, Quaternion localRotation)
        {
            instance.localRotation = localRotation;
            return instance;
        }

        /// <summary>
        /// Sets the rotation of a MonoBehaviour instance using Quaternion values via <see cref="Transform.rotation" />.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="rotation">The new rotation in world space</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithRotation<T>(this T instance, Quaternion rotation) where T : Component
        {
            instance.transform.WithRotation(rotation);
            return instance;
        }

        /// <summary>
        /// Sets the rotation of a GameObject instance using Quaternion values via <see cref="Transform.rotation" />.
        /// </summary>
        /// <param name="instance">The GameObject instance to modify</param>
        /// <param name="rotation">The new rotation in world space</param>
        /// <returns>The modified GameObject for fluent method chaining (builder pattern)</returns>
        public static GameObject WithRotation(this GameObject instance, Quaternion rotation)
        {
            instance.transform.WithRotation(rotation);
            return instance;
        }

        /// <summary>
        /// Sets the rotation of a Transform instance using Quaternion values via <see cref="Transform.rotation" />.
        /// </summary>
        /// <param name="instance">The Transform instance to modify</param>
        /// <param name="rotation">The new rotation in world space</param>
        /// <returns>The modified Transform for fluent method chaining (builder pattern)</returns>
        public static Transform WithRotation(this Transform instance, Quaternion rotation)
        {
            instance.rotation = rotation;
            return instance;
        }

        /// <summary>
        /// Sets the local rotation of a MonoBehaviour instance using EulerAngles values via <see cref="Transform.localEulerAngles" />.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="localEulerAngles">The new local rotation in degrees relative to the parent's coordinate space</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithLocalRotation<T>(this T instance, Vector3 localEulerAngles) where T : Component
        {
            instance.transform.WithLocalRotation(localEulerAngles);
            return instance;
        }

        /// <summary>
        /// Sets the local rotation of a GameObject instance using EulerAngles values via <see cref="Transform.localEulerAngles" />.
        /// </summary>
        /// <param name="instance">The GameObject instance to modify</param>
        /// <param name="localEulerAngles">The new local rotation in degrees relative to the parent's coordinate space</param>
        /// <returns>The modified GameObject for fluent method chaining (builder pattern)</returns>
        public static GameObject WithLocalRotation(this GameObject instance, Vector3 localEulerAngles)
        {
            instance.transform.WithLocalRotation(localEulerAngles);
            return instance;
        }

        /// <summary>
        /// Sets the local rotation of a Transform instance using EulerAngles values via <see cref="Transform.localEulerAngles" />.
        /// </summary>
        /// <param name="instance">The Transform instance to modify</param>
        /// <param name="localEulerAngles">The new local rotation in degrees relative to the parent's coordinate space</param>
        /// <returns>The modified Transform for fluent method chaining (builder pattern)</returns>
        public static Transform WithLocalRotation(this Transform instance, Vector3 localEulerAngles)
        {
            instance.localEulerAngles = localEulerAngles;
            return instance;
        }

        /// <summary>
        /// Sets the rotation of a MonoBehaviour instance using EulerAngles values via <see cref="Transform.eulerAngles" />.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="eulerAngles">The new rotation in degrees relative to world space</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithRotation<T>(this T instance, Vector3 eulerAngles) where T : Component
        {
            instance.transform.WithRotation(eulerAngles);
            return instance;
        }

        /// <summary>
        /// Sets the rotation of a GameObject instance using EulerAngles values via <see cref="Transform.eulerAngles" />.
        /// </summary>
        /// <param name="instance">The GameObject instance to modify</param>
        /// <param name="eulerAngles">The new rotation in degrees relative to world space</param>
        /// <returns>The modified GameObject for fluent method chaining (builder pattern)</returns>
        public static GameObject WithRotation(this GameObject instance, Vector3 eulerAngles)
        {
            instance.transform.WithRotation(eulerAngles);
            return instance;
        }

        /// <summary>
        /// Sets the rotation of a Transform instance using EulerAngles values via <see cref="Transform.eulerAngles" />.
        /// </summary>
        /// <param name="instance">The Transform instance to modify</param>
        /// <param name="eulerAngles">The new rotation in degrees relative to world space</param>
        /// <returns>The modified Transform for fluent method chaining (builder pattern)</returns>
        public static Transform WithRotation(this Transform instance, Vector3 eulerAngles)
        {
            instance.eulerAngles = eulerAngles;
            return instance;
        }

        /// <summary>
        /// Sets the local scale of a MonoBehaviour instance using <see cref="Transform.localScale" />.
        /// </summary>
        /// <param name="instance">The MonoBehaviour instance to modify</param>
        /// <param name="scale">The new local scale</param>
        /// <returns>The modified <typeparamref name="T"/> for fluent method chaining (builder pattern)</returns>
        public static T WithLocalScale<T>(this T instance, Vector3 scale) where T : Component
        {
            instance.transform.WithLocalScale(scale);
            return instance;
        }

        /// <summary>
        /// Sets the local scale of a GameObject instance using <see cref="Transform.localScale" />.
        /// </summary>
        /// <param name="instance">The GameObject instance to modify</param>
        /// <param name="scale">The new local scale</param>
        /// <returns>The modified GameObject for fluent method chaining (builder pattern)</returns>
        public static GameObject WithLocalScale(this GameObject instance, Vector3 scale)
        {
            instance.transform.WithLocalScale(scale);
            return instance;
        }

        /// <summary>
        /// Sets the local scale of a Transform instance using <see cref="Transform.localScale" />.
        /// </summary>
        /// <param name="instance">The Transform instance to modify</param>
        /// <param name="scale">The new local scale</param>
        /// <returns>The modified Transform for fluent method chaining (builder pattern)</returns>
        public static Transform WithLocalScale(this Transform instance, Vector3 scale)
        {
            instance.localScale = scale;
            return instance;
        }
    }
}