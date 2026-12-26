using UnityEngine;

namespace CustomUtility
{
    public static class Collider2DExtensions
    {
        /// <summary>
        /// Sets the callback layers of a Collider2D instance using LayerMask values via <see cref="Collider2D.callbackLayers" />.
        /// Allows you to control collision trigger behavior programmatically, which is useful for custom layer assignments.
        /// </summary>
        /// <param name="instance">The Collider2D instance to modify</param>
        /// <param name="layers">The new callback layers mask (positive integer)</param>
        /// <returns>The modified Collider2D for fluent method chaining (builder pattern)</returns>
        public static TCollider2D WithCallbackLayers<TCollider2D>(this TCollider2D instance, LayerMask layers) where TCollider2D : Collider2D
        {
            instance.callbackLayers = layers;
            return instance;
        }

        /// <summary>
        /// Sets the composite operation of a Collider2D instance using CompositeOperation enum values via <see cref="Collider2D.CompositeOperation" />.
        /// Allows you to define collision combination behavior programmatically, which is useful for advanced physics interactions.
        /// </summary>
        /// <param name="instance">The Collider2D instance to modify</param>
        /// <param name="compositeOperation">The new composite operation mode (Additive, Multiplicative, or Exponential)</param>
        /// <returns>The modified Collider2D for fluent method chaining (builder pattern)</returns>
        public static TCollider2D WithCompositeOperation<TCollider2D>(this TCollider2D instance, Collider2D.CompositeOperation compositeOperation) where TCollider2D : Collider2D
        {
            instance.compositeOperation = compositeOperation;
            return instance;
        }

        /// <summary>
        /// Sets the contact capture layers of a Collider2D instance using LayerMask values via <see cref="Collider2D.contactCaptureLayers" />.
        /// Allows you to control physics contact resolution programmatically, which is useful for simulation accuracy.
        /// </summary>
        /// <param name="instance">The Collider2D instance to modify</param>
        /// <param name="layers">The new contact capture layers mask (positive integer)</param>
        /// <returns>The modified Collider2D for fluent method chaining (builder pattern)</returns>
        public static TCollider2D WithContactCaptureLayers<TCollider2D>(this TCollider2D instance, LayerMask layers) where TCollider2D : Collider2D
        {
            instance.contactCaptureLayers = layers;
            return instance;
        }

        /// <summary>
        /// Sets the contact mask of a Collider2D instance using LayerMask values via <see cref="Collider2D.contactMask" />.
        /// Allows you to define collision filtering programmatically, which is useful for object interaction control.
        /// </summary>
        /// <param name="instance">The Collider2D instance to modify</param>
        /// <param name="contactMask">The new contact mask (positive integer)</param>
        /// <returns>The modified Collider2D for fluent method chaining (builder pattern)</returns>
        public static TCollider2D WithContactMask<TCollider2D>(this TCollider2D instance, LayerMask contactMask) where TCollider2D : Collider2D
        {
            instance.contactCaptureLayers = contactMask;
            return instance;
        }

        /// <summary>
        /// Sets the density of a Collider2D instance using float values via <see cref="Collider2D.density" />.
        /// Allows you to define physical mass programmatically, which is useful for object collision simulation.
        /// </summary>
        /// <param name="instance">The Collider2D instance to modify</param>
        /// <param name="density">The new density value (positive float)</param>
        /// <returns>The modified Collider2D for fluent method chaining (builder pattern)</returns>
        public static TCollider2D WithDensity<TCollider2D>(this TCollider2D instance, float density) where TCollider2D : Collider2D
        {
            instance.density = density;
            return instance;
        }

        /// <summary>
        /// Sets the force receive layers of a Collider2D instance using LayerMask values via <see cref="Collider2D.forceReceiveLayers" />.
        /// Allows you to control object interaction programmatically, which is useful for force application systems.
        /// </summary>
        /// <param name="instance">The Collider2D instance to modify</param>
        /// <param name="receiveLayers">The new force receive layers mask (positive integer)</param>
        /// <returns>The modified Collider2D for fluent method chaining (builder pattern)</returns>
        public static TCollider2D WithForceReceiveLayers<TCollider2D>(this TCollider2D instance, LayerMask receiveLayers) where TCollider2D : Collider2D
        {
            instance.forceReceiveLayers = receiveLayers;
            return instance;
        }

        /// <summary>
        /// Sets the force send layers of a Collider2D instance using LayerMask values via <see cref="Collider2D.forceSendLayers" />.
        /// Allows you to control physics force application programmatically, which is useful for object interaction systems.
        /// </summary>
        /// <param name="instance">The Collider2D instance to modify</param>
        /// <param name="sendLayers">The new force send layers mask (positive integer)</param>
        /// <returns>The modified Collider2D for fluent method chaining (builder pattern)</returns>
        public static TCollider2D WithForceSendLayers<TCollider2D>(this TCollider2D instance, LayerMask sendLayers) where TCollider2D : Collider2D
        {
            instance.forceSendLayers = sendLayers;
            return instance;
        }

        /// <summary>
        /// Sets the layer mask for included colliding objects using LayerMask values via <see cref="Collider2D.includeLayers" />.
        /// Allows you to define collision inclusions programmatically, which is useful for object interaction grouping.
        /// </summary>
        /// <param name="instance">The Collider2D instance to modify</param>
        /// <param name="includeLayers">The layer mask of objects to include in collisions</param>
        /// <returns>The modified Collider2D for fluent method chaining (builder pattern)</returns>
        public static TCollider2D WithIncludeLayers<TCollider2D>(this TCollider2D instance, LayerMask includeLayers) where TCollider2D : Collider2D
        {
            instance.includeLayers = includeLayers;
            return instance;
        }

        /// <summary>
        /// Enables or disables trigger mode for a Collider2D instance using boolean values via <see cref="Collider2D.isTrigger" />.
        /// Allows you to control collision behavior programmatically, which is useful for object interaction systems.
        /// </summary>
        /// <param name="instance">The Collider2D instance to modify</param>
        /// <param name="isTrigger">If true, the collider doesn't respond to physics; if false, it's dynamic.</param>
        /// <returns>The modified Collider2D for fluent method chaining (builder pattern)</returns>
        public static TCollider2D WithIsTrigger<TCollider2D>(this TCollider2D instance, bool isTrigger) where TCollider2D : Collider2D
        {
            instance.isTrigger = isTrigger;
            return instance;
        }

        /// <summary>
        /// Sets the layer override priority of a Collider2D instance using int values via <see cref="Collider2D.layerOverridePriority" />.
        /// Allows you to control object interaction order programmatically, which is useful for collision resolution priority.
        /// </summary>
        /// <param name="instance">The Collider2D instance to modify</param>
        /// <param name="overridePriority">The new layer override priority value (positive integer)</param>
        /// <returns>The modified Collider2D for fluent method chaining (builder pattern)</returns>
        public static TCollider2D WithLayerOverridePriority<TCollider2D>(this TCollider2D instance, int overridePriority) where TCollider2D : Collider2D
        {
            instance.layerOverridePriority = overridePriority;
            return instance;
        }

        /// <summary>
        /// Sets the offset of a Collider2D instance using Vector2 values via <see cref="Collider2D.offset" />.
        /// Allows you to define collision center programmatically, which is useful for custom collider positioning.
        /// </summary>
        /// <param name="instance">The Collider2D instance to modify</param>
        /// <param name="offset">The new offset vector relative to transform origin (meters)</param>
        /// <returns>The modified Collider2D for fluent method chaining (builder pattern)</returns>
        public static TCollider2D WithOffset<TCollider2D>(this TCollider2D instance, Vector2 offset) where TCollider2D : Collider2D
        {
            instance.offset = offset;
            return instance;
        }

        /// <summary>
        /// Sets the shared material of a Collider2D instance using PhysicsMaterial2D reference via <see cref="Collider2D.sharedMaterial" />.
        /// Allows you to apply collision properties programmatically, which is useful for custom 2D physics objects.
        /// </summary>
        /// <param name="instance">The Collider2D instance to modify</param>
        /// <param name="material">The new PhysicsMaterial2D to use or null to remove material</param>
        /// <returns>The modified Collider2D for fluent method chaining (builder pattern)</returns>
        public static TCollider2D WithSharedMaterial<TCollider2D>(this TCollider2D instance, PhysicsMaterial2D material) where TCollider2D : Collider2D
        {
            instance.sharedMaterial = material;
            return instance;
        }
        
        /// <summary>
        /// Enables or disables effect coupling for a Collider2D instance using boolean values via <see cref="Collider2D.usedByEffector" />.
        /// Allows you to control physics integration programmatically, which is useful for custom force systems.
        /// </summary>
        /// <param name="instance">The Collider2D instance to modify</param>
        /// <param name="usedByEffector">If true, the collider is used by effects; if false, it's not affected.</param>
        /// <returns>The modified Collider2D for fluent method chaining (builder pattern)</returns>
        public static TCollider2D WithUsedByEffector<TCollider2D>(this TCollider2D instance, bool usedByEffector) where TCollider2D : Collider2D
        {
            instance.usedByEffector = usedByEffector;
            return instance;
        }
    }
}