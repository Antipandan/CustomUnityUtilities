using UnityEngine;

namespace CustomUtility
{
    public static class MeshColliderExtensions
    {
        /// <summary>
        /// Sets the convex state of a MeshCollider instance using boolean values via <see cref="MeshCollider.convex" />.
        /// Allows you to control collision type programmatically, which is useful for simple triangle mesh configurations.
        /// </summary>
        /// <param name="instance">The MeshCollider instance to modify</param>
        /// <param name="convex">If true, the collider uses convex geometry; if false, it's disabled.</param>
        /// <returns>The modified MeshCollider for fluent method chaining (builder pattern)</returns>
        public static MeshCollider WithConvex(this MeshCollider instance, bool convex = true)
        {
            instance.convex = convex;
            return instance;
        }

        /// <summary>
        /// Sets the cooking options of a MeshCollider instance using MeshColliderCookingOptions enum values via <see cref="MeshCollider.cookingOptions" />.
        /// Allows you to control mesh generation optimization programmatically, which is useful for custom collision efficiency management.
        /// </summary>
        /// <param name="instance">The MeshCollider instance to modify</param>
        /// <param name="cookingOptions">The new cooking options configuration (low memory or optimized)</param>
        /// <returns>The modified MeshCollider for fluent method chaining (builder pattern)</returns>
        public static MeshCollider WithCookingOptions(this MeshCollider instance, MeshColliderCookingOptions cookingOptions)
        {
            instance.cookingOptions = cookingOptions;
            return instance;
        }

        /// <summary>
        /// Sets the shared mesh of a MeshCollider instance using Mesh reference via <see cref="MeshCollider.sharedMesh" />.
        /// Allows you to assign mesh configuration programmatically, which is useful for shared mesh optimization.
        /// </summary>
        /// <param name="instance">The MeshCollider instance to modify</param>
        /// <param name="sharedMesh">The new Mesh to use or null to remove the shared mesh</param>
        /// <returns>The modified MeshCollider for fluent method chaining (builder pattern)</returns>
        public static MeshCollider WithSharedMesh(this MeshCollider instance, Mesh sharedMesh)
        {
            instance.sharedMesh = sharedMesh;
            return instance;
        }
    }
}