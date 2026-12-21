using UnityEngine;

namespace CustomUtility
{
    public static class AnimationExtensions
    {
        /// <summary>
        /// Sets the animation physics state of an Animation instance using boolean values via <see cref="Animation.animatePhysics" />.
        /// Allows you to control physics simulation programmatically, which is useful for realistic movement implementation.
        /// </summary>
        /// <param name="instance">The Animation instance to modify</param>
        /// <param name="AnimatePhysics">If true, physics animation is enabled; if false, it's disabled.</param>
        /// <returns>The modified Animation for fluent method chaining (builder pattern)</returns>
        public static Animation WithAnimatePhysics(this Animation instance, bool AnimatePhysics)
        {
            instance.animatePhysics = AnimatePhysics;
            return instance;
        }

        /// <summary>
        /// Sets the animation clip of an Animation instance using AnimationClip values via <see cref="Animation.clip" />.
        /// Allows you to specify the animation sequence programmatically, which is useful for playback control.
        /// </summary>
        /// <param name="instance">The Animation instance to modify</param>
        /// <param name="clip">The new AnimationClip reference or null to remove</param>
        /// <returns>The modified Animation for fluent method chaining (builder pattern)</returns>
        public static Animation WithClip(this Animation instance, AnimationClip clip)
        {
            instance.clip = clip;
            return instance;
        }

        /// <summary>
        /// Sets the culling type of an Animation instance using AnimationCullingType values via <see cref="Animation.cullingType" />.
        /// Allows you to control culling behavior programmatically, which is useful for performance optimization.
        /// </summary>
        /// <param name="instance">The Animation instance to modify</param>
        /// <param name="cullingType">The new culling type value (None or Layers)</param>
        /// <returns>The modified Animation for fluent method chaining (builder pattern)</returns>
        public static Animation WithCullingType(this Animation instance, AnimationCullingType cullingType)
        {
            instance.cullingType = cullingType;
            return instance;
        }

        /// <summary>
        /// Sets the local bounds of an Animation instance using Bounds values via <see cref="Animation.localBounds" />.
        /// Allows you to define animation range programmatically, which is useful for spatial management.
        /// </summary>
        /// <param name="instance">The Animation instance to modify</param>
        /// <param name="localBounds">The new bounds value (center and radius)</param>
        /// <returns>The modified Animation for fluent method chaining (builder pattern)</returns>
        public static Animation WithLocalBounds(this Animation instance, Bounds localBounds)
        {
            instance.localBounds = localBounds;
            return instance;
        }

        /// <summary>
        /// Sets the play automatically state of an Animation instance using boolean values via <see cref="Animation.playAutomatically" />.
        /// Allows you to control initial playback programmatically, which is useful for startup configuration.
        /// </summary>
        /// <param name="instance">The Animation instance to modify</param>
        /// <param name="playAutomatically">If true, animation plays on start; if false, it's paused.</param>
        /// <returns>The modified Animation for fluent method chaining (builder pattern)</returns>
        public static Animation WithPlayAutomatically(this Animation instance, bool playAutomatically)
        {
            instance.playAutomatically = playAutomatically;
            return instance;
        }

        /// <summary>
        /// Sets the update mode of an Animation instance using AnimationUpdateMode values via <see cref="Animation.updateMode" />.
        /// Allows you to control update frequency programmatically, which is useful for performance optimization.
        /// </summary>
        /// <param name="instance">The Animation instance to modify</param>
        /// <param name="updateMode">The new update mode value (None or Automatic)</param>
        /// <returns>The modified Animation for fluent method chaining (builder pattern)</returns>
        public static Animation WithUpdateMode(this Animation instance, AnimationUpdateMode updateMode)
        {
            instance.updateMode = updateMode;
            return instance;
        }

        /// <summary>
        /// Sets the wrap mode of an Animation instance using WrapMode values via <see cref="Animation.wrapMode" />.
        /// Allows you to control looping behavior programmatically, which is useful for continuous playback management.
        /// </summary>
        /// <param name="instance">The Animation instance to modify</param>
        /// <param name="wrapMode">The new wrap mode value (None or Loop/Once)</param>
        /// <returns>The modified Animation for fluent method chaining (builder pattern)</returns>
        public static Animation WithWrapMode(this Animation instance, WrapMode wrapMode)
        {
            instance.wrapMode = wrapMode;
            return instance;
        }
    }
}