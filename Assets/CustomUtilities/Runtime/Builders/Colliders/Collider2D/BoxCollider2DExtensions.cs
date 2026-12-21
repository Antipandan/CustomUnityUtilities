using UnityEngine;

namespace CustomUtility
{
    public static class BoxCollider2DExtensions
    {
        /// <summary>
        /// Sets the auto-tiling state of a BoxCollider2D instance using boolean values via <see cref="BoxCollider2D.autoTiling" />.
        /// Allows you to control tiling behavior programmatically, which is useful for tile-based collision management.
        /// </summary>
        /// <param name="instance">The BoxCollider2D instance to modify</param>
        /// <param name="autoTilling">If true, the collider auto-tiles; if false, it's disabled.</param>
        /// <returns>The modified BoxCollider2D for fluent method chaining (builder pattern)</returns>
        public static BoxCollider2D WithAutoTilling(this BoxCollider2D instance, bool autoTilling)
        {
            instance.autoTiling = autoTilling;
            return instance;
        }

        /// <summary>
        /// Sets the edge radius of a BoxCollider2D instance using float values via <see cref="BoxCollider2D.edgeRadius" />.
        /// Allows you to control collision border rounding programmatically, which is useful for smooth collision boundaries.
        /// </summary>
        /// <param name="instance">The BoxCollider2D instance to modify</param>
        /// <param name="edgeRadius">The new edge radius value (radius of the rounded corners)</param>
        /// <returns>The modified BoxCollider2D for fluent method chaining (builder pattern)</returns>
        public static BoxCollider2D WithEdgeRadius(this BoxCollider2D instance, float edgeRadius)
        {
            instance.edgeRadius = edgeRadius;
            return instance;
        }

        /// <summary>
        /// Sets the size of a BoxCollider2D instance using Vector2 values via <see cref="BoxCollider2D.size" />.
        /// Allows you to define collision dimensions programmatically, which is useful for custom collider sizing control.
        /// </summary>
        /// <param name="instance">The BoxCollider2D instance to modify</param>
        /// <param name="size">The new size value (x = width, y = height)</param>
        /// <returns>The modified BoxCollider2D for fluent method chaining (builder pattern)</returns>
        public static BoxCollider2D WithSize(this BoxCollider2D instance, Vector2 size)
        {
            instance.size = size;
            return instance;
        }
    }
}