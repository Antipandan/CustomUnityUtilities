using UnityEngine;

namespace CustomUtility
{
    public static class AnimatorExtensions
    {
        /// <summary>
        /// Sets the animation physics state of an Animator instance using boolean values via <see cref="Animator.animatePhysics" />.
        /// Allows you to control physics simulation programmatically, which is useful for realistic movement optimization.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="animatePhysics">If true, physics animation is enabled; if false, it's disabled.</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithAnimatePhysics<TAnimator>(this TAnimator instance, bool animatePhysics) where TAnimator : Animator
        {
            instance.animatePhysics = animatePhysics;
            return instance;
        }

        /// <summary>
        /// Sets the root motion application state of an Animator instance using boolean values via <see cref="Animator.applyRootMotion" />.
        /// Allows you to control root motion simulation programmatically, which is useful for character movement implementation.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="applyRootMotion">If true, root motion is applied; if false, it's disabled.</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithApplyRootMotion<TAnimator>(this TAnimator instance, bool applyRootMotion) where TAnimator : Animator
        {
            instance.applyRootMotion = applyRootMotion;
            return instance;
        }

        /// <summary>
        /// Sets the avatar reference of an Animator instance using Avatar values via <see cref="Animator.avatar" />.
        /// Allows you to specify the character skeleton programmatically, which is useful for rig management.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="avatar">The new Avatar reference or null to remove</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithAvatar<TAnimator>(this TAnimator instance, Avatar avatar) where TAnimator : Animator
        {
            instance.avatar = avatar;
            return instance;
        }

        /// <summary>
        /// Sets the body position of an Animator instance using Vector3 values via <see cref="Animator.bodyPosition" />.
        /// Allows you to define character offset programmatically, which is useful for positional adjustments.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="position">The new body position value (x, y, z coordinates)</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithBodyPosition<TAnimator>(this TAnimator instance, Vector3 position) where TAnimator : Animator
        {
            instance.bodyPosition = position;
            return instance;
        }

        /// <summary>
        /// Sets the body rotation of an Animator instance using Quaternion values via <see cref="Animator.bodyRotation" />.
        /// Allows you to define character orientation programmatically, which is useful for rotational adjustments.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="rotation">The new body rotation value (quaternion representation)</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithBodyRotation<TAnimator>(this TAnimator instance, Quaternion rotation) where TAnimator : Animator
        {
            instance.bodyRotation = rotation;
            return instance;
        }

        /// <summary>
        /// Sets the body rotation of an Animator instance using Vector3 values via <see cref="Quaternion.Euler" />.
        /// Allows you to define character orientation programmatically with Euler angles, which is useful for ease of use.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="rotation">The new body rotation value (x, y, z in radians)</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithBodyRotation<TAnimator>(this TAnimator instance, Vector3 rotation) where TAnimator : Animator
        {
            instance.bodyRotation = Quaternion.Euler(rotation);
            return instance;
        }

        /// <summary>
        /// Sets the culling mode of an Animator instance using AnimatorCullingMode values via <see cref="Animator.cullingMode" />.
        /// Allows you to control culling behavior programmatically, which is useful for performance optimization.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="cullingMode">The new culling mode value (None or Layers)</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithCullingMode<TAnimator>(this TAnimator instance, AnimatorCullingMode cullingMode) where TAnimator : Animator
        {
            instance.cullingMode = cullingMode;
            return instance;
        }

        /// <summary>
        /// Sets the feet pivot active state of an Animator instance using float values via <see cref="Animator.feetPivotActive" />.
        /// Allows you to control foot positioning programmatically, which is useful for character animation optimization.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="feetPivotActive">If true, feet pivot is enabled; if false, it's disabled.</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithFeetPivotActive<TAnimator>(this TAnimator instance, float feetPivotActive) where TAnimator : Animator
        {
            instance.feetPivotActive = feetPivotActive;
            return instance;
        }

        /// <summary>
        /// Sets the keep animator state on disable of an Animator instance using boolean values via <see cref="Animator.keepAnimatorStateOnDisable" />.
        /// Allows you to preserve animation state programmatically, which is useful for session continuity.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="keepAnimatorStateOnDisable">If true, state is preserved; if false, it's reset.</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithKeepAnimatorStateOnDisable<TAnimator>(this TAnimator instance, bool keepAnimatorStateOnDisable) where TAnimator : Animator
        {
            instance.keepAnimatorStateOnDisable = keepAnimatorStateOnDisable;
            return instance;
        }

        /// <summary>
        /// Sets the layer affect mass center state of an Animator instance using boolean values via <see cref="Animator.layersAffectMassCenter" />.
        /// Allows you to control physics calculation programmatically, which is useful for character rig simulation.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="layerAffectMassCenter">If true, layers affect mass center; if false, they don't.</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithLayerAffectMassCenter<TAnimator>(this TAnimator instance, bool layerAffectMassCenter) where TAnimator : Animator
        {
            instance.layersAffectMassCenter = layerAffectMassCenter;
            return instance;
        }

        /// <summary>
        /// Sets the playback time of an Animator instance using float values via <see cref="Animator.playbackTime" />.
        /// Allows you to control animation position programmatically, which is useful for precise timing control.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="playbackTime">The new playback time value (seconds)</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithPlaybackTime<TAnimator>(this TAnimator instance, float playbackTime) where TAnimator : Animator
        {
            instance.playbackTime = playbackTime;
            return instance;
        }

        /// <summary>
        /// Sets the recorder start time of an Animator instance using float values via <see cref="Animator.recorderStartTime" />.
        /// Allows you to define animation recording offset programmatically, which is useful for timeline management.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="recordedTime">The new recorder start time value (seconds)</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithRecorderStartTime<TAnimator>(this TAnimator instance, float recordedTime) where TAnimator : Animator
        {
            instance.recorderStartTime = recordedTime;
            return instance;
        }

        /// <summary>
        /// Sets the recorder stop time of an Animator instance using float values via <see cref="Animator.recorderStopTime" />.
        /// Allows you to define animation recording duration programmatically, which is useful for clip management.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="recorderStopTime">The new recorder stop time value (seconds)</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithRecorderStopTime<TAnimator>(this TAnimator instance, float recorderStopTime) where TAnimator :  Animator
        {
            instance.recorderStopTime = recorderStopTime;
            return instance;
        }

        /// <summary>
        /// Sets the root position of an Animator instance using Vector3 values via <see cref="Animator.rootPosition" />.
        /// Allows you to define reference point programmatically, which is useful for coordinate system alignment.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="rootPosition">The new root position value (x, y, z coordinates)</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithRootPosition<TAnimator>(this TAnimator instance, Vector3 rootPosition) where TAnimator :  Animator
        {
            instance.rootPosition = rootPosition;
            return instance;
        }

        /// <summary>
        /// Sets the root rotation of an Animator instance using Quaternion values via <see cref="Animator.rootRotation" />.
        /// Allows you to define reference orientation programmatically, which is useful for rotational alignment.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="rootRotation">The new root rotation value (quaternion representation)</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithRootRotation<TAnimator>(this TAnimator instance, Quaternion rootRotation) where TAnimator : Animator
        {
            instance.rootRotation = rootRotation;
            return instance;
        }

        /// <summary>
        /// Sets the root rotation of an Animator instance using Vector3 values via <see cref="Quaternion.Euler" />.
        /// Allows you to define reference orientation programmatically with Euler angles, which is useful for ease of use.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="rootRotation">The new root rotation value (x, y, z in radians)</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithRootRotation<TAnimator>(this TAnimator instance, Vector3 rootRotation) where TAnimator : Animator
        {
            instance.rootRotation = Quaternion.Euler(rootRotation);
            return instance;
        }

        /// <summary>
        /// Sets the runtime animator controller of an Animator instance using RuntimeAnimatorController values via <see cref="Animator.runtimeAnimatorController" />.
        /// Allows you to specify animation controller programmatically, which is useful for state management.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="runtimeAnimatorController">The new RuntimeAnimatorController reference or null to remove</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithRuntimeAnimatorController<TAnimator>(this TAnimator instance, RuntimeAnimatorController runtimeAnimatorController) where TAnimator : Animator
        {
            instance.runtimeAnimatorController = runtimeAnimatorController;
            return instance;
        }

        /// <summary>
        /// Sets the speed of an Animator instance using float values via <see cref="Animator.speed" />.
        /// Allows you to control playback rate programmatically, which is useful for animation timing adjustment.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="speed">The new speed value (1 = normal, 0 = paused)</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithSpeed<TAnimator>(this TAnimator instance, float speed) where TAnimator : Animator
        {
            instance.speed = speed;
            return instance;
        }

        /// <summary>
        /// Sets the stabilize feet state of an Animator instance using boolean values via <see cref="Animator.stabilizeFeet" />.
        /// Allows you to control foot stabilization programmatically, which is useful for animation smoothness.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="stabilizeFeet">If true, feet stabilization is enabled; if false, it's disabled.</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithStabilizeFeet<TAnimator>(this TAnimator instance, bool stabilizeFeet) where TAnimator : Animator
        {
            instance.stabilizeFeet = stabilizeFeet;
            return instance;
        }

        /// <summary>
        /// Sets the update mode of an Animator instance using AnimatorUpdateMode values via <see cref="Animator.updateMode" />.
        /// Allows you to control update frequency programmatically, which is useful for performance optimization.
        /// </summary>
        /// <param name="instance">The Animator instance to modify</param>
        /// <param name="updateMode">The new update mode value (Automatic or Onecore)</param>
        /// <returns>The modified Animator for fluent method chaining (builder pattern)</returns>
        public static TAnimator WithUpdateMode<TAnimator>(this TAnimator instance, AnimatorUpdateMode updateMode) where TAnimator : Animator
        {
            instance.updateMode = updateMode;
            return instance;
        }
    }
}