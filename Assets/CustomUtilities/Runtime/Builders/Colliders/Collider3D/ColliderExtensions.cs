using UnityEngine;

namespace CustomUtility
{
    public static class ColliderExtensions
    {
        /// <summary>
        /// Sets the contact offset of a Collider instance using float values via <see cref="Collider.contactOffset" />.
        /// Allows you to control physics contact position programmatically, which is useful for custom collision resolution.
        /// </summary>
        /// <param name="instance">The Collider instance to modify</param>
        /// <param name="offset">The new offset value (meters)</param>
        /// <returns>The modified Collider for fluent method chaining (builder pattern)</returns>
        public static TCollider WithContactOffset<TCollider>(this TCollider instance, float offset) where TCollider : Collider
        {
            instance.contactOffset = offset;
            return instance;
        }

        /// <summary>
        /// Enables or disables collider rendering of a Collider instance using boolean values via <see cref="Collider.enabled" />.
        /// Allows you to control collision visualization programmatically, which is useful for runtime rendering toggles.
        /// </summary>
        /// <param name="instance">The Collider instance to modify</param>
        /// <param name="enabled">If true, the collider is visible in editor; if false, it's hidden.</param>
        /// <returns>The modified Collider for fluent method chaining (builder pattern)</returns>
        public static TCollider WithEnabled<TCollider>(this TCollider instance, bool enabled) where TCollider : Collider
        {
            instance.enabled = enabled;
            return instance;
        }

        /// <summary>
        /// Sets the layer mask for excluded colliding objects using LayerMask values via <see cref="Collider.excludeLayers" />.
        /// Allows you to define collision exclusions programmatically, which is useful for object interaction filtering.
        /// </summary>
        /// <param name="instance">The Collider instance to modify</param>
        /// <param name="excludeLayers">The layer mask of objects to exclude from collisions</param>
        /// <returns>The modified Collider for fluent method chaining (builder pattern)</returns>
        public static TCollider WithExcludeLayers<TCollider>(this TCollider instance, LayerMask excludeLayers) where TCollider : Collider
        {
            instance.excludeLayers = excludeLayers;
            return instance;
        }

        /// <summary>
        /// Sets the modifiable contacts flag of a Collider instance using boolean values via <see cref="Collider.hasModifiableContacts" />.
        /// Allows you to control contact modification behavior programmatically, which is useful for physics simulation control.
        /// </summary>
        /// <param name="instance">The Collider instance to modify</param>
        /// <param name="hasModifiableContacts">If true, contacts can be modified; if false, they're fixed.</param>
        /// <returns>The modified Collider for fluent method chaining (builder pattern)</returns>
        public static TCollider WithHasModifiableContacts<TCollider>(this TCollider instance, bool hasModifiableContacts) where TCollider : Collider
        {
            instance.hasModifiableContacts = hasModifiableContacts;
            return instance;
        }

        /// <summary>
        /// Sets the layer mask for included colliding objects using LayerMask values via <see cref="Collider.includeLayers" />.
        /// Allows you to define collision inclusions programmatically, which is useful for object interaction grouping.
        /// </summary>
        /// <param name="instance">The Collider instance to modify</param>
        /// <param name="includeLayers">The layer mask of objects to include in collisions</param>
        /// <returns>The modified Collider for fluent method chaining (builder pattern)</returns>
        public static TCollider WithIncludeLayers<TCollider>(this TCollider instance, LayerMask includeLayers) where TCollider : Collider
        {
            instance.includeLayers = includeLayers;
            return instance;
        }

        /// <summary>
        /// Enables or disables trigger mode for a Collider instance using boolean values via <see cref="Collider.isTrigger" />.
        /// Allows you to control collision behavior programmatically, which is useful for object interaction systems.
        /// </summary>
        /// <param name="instance">The Collider instance to modify</param>
        /// <param name="isTrigger">If true, the collider doesn't respond to physics; if false, it's dynamic.</param>
        /// <returns>The modified Collider for fluent method chaining (builder pattern)</returns>
        public static TCollider WithIsTrigger<TCollider>(this TCollider instance, bool isTrigger) where TCollider : Collider
        {
            instance.isTrigger = isTrigger;
            return instance;
        }

        /// <summary>
        /// Sets the layer override priority of a Collider instance using int values via <see cref="Collider.layerOverridePriority" />.
        /// Allows you to control object interaction order programmatically, which is useful for collision resolution priority.
        /// </summary>
        /// <param name="instance">The Collider instance to modify</param>
        /// <param name="layerOverridePriority">The new layer override priority value (positive integer)</param>
        /// <returns>The modified Collider for fluent method chaining (builder pattern)</returns>
        public static TCollider WithLayerOverridePriority<TCollider>(this TCollider instance, int layerOverridePriority) where TCollider : Collider
        {
            instance.layerOverridePriority = layerOverridePriority;
            return instance;
        }

        /// <summary>
        /// Sets the material of a Collider instance using PhysicsMaterial reference via <see cref="Collider.material" />.
        /// Allows you to apply collision properties programmatically, which is useful for custom physics objects.
        /// </summary>
        /// <param name="instance">The Collider instance to modify</param>
        /// <param name="material">The new PhysicsMaterial to use or null to remove material</param>
        /// <returns>The modified Collider for fluent method chaining (builder pattern)</returns>
        public static TCollider WithMaterial<TCollider>(this TCollider instance, PhysicsMaterial material) where TCollider : Collider
        {
            instance.material = material;
            return instance;
        }

        /// <summary>
        /// Sets the provides contacts flag of a Collider instance using boolean values via <see cref="Collider.providesContacts" />.
        /// Allows you to control contact generation behavior programmatically, which is useful for physics simulation optimization.
        /// </summary>
        /// <param name="instance">The Collider instance to modify</param>
        /// <param name="providesContacts">If true, the collider provides contacts; if false, it's excluded.</param>
        /// <returns>The modified Collider for fluent method chaining (builder pattern)</returns>
        public static TCollider WithProvidesContacts<TCollider>(this TCollider instance, bool providesContacts) where TCollider : Collider
        {
            instance.providesContacts = providesContacts;
            return instance;
        }

        /// <summary>
        /// Sets the shared material of a Collider instance using PhysicsMaterial reference via <see cref="Collider.sharedMaterial" />.
        /// Allows you to apply collision properties programmatically, which is useful for custom physics objects.
        /// </summary>
        /// <param name="instance">The Collider instance to modify</param>
        /// <param name="material">The new PhysicsMaterial to use or null to remove material</param>
        /// <returns>The modified Collider for fluent method chaining (builder pattern)</returns>
        public static TCollider WithSharedMaterial<TCollider>(this TCollider instance, PhysicsMaterial material) where TCollider : Collider
        {
            instance.sharedMaterial = material;
            return instance;
        }
    }
}