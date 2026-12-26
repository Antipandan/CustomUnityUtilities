using UnityEngine;

namespace CustomUtility
{
    public static class CircleCollider2DExtensions
    {
        /// <summary>
        /// Sets the radius of a CircleCollider2D instance using float values via <see cref="CircleCollider2D.radius" />.
        /// Allows you to control collision size programmatically, which is useful for custom collider configuration.
        /// </summary>
        /// <param name="instance">The CircleCollider2D instance to modify</param>
        /// <param name="radius">The new radius value (distance from center to edge)</param>
        /// <returns>The modified CircleCollider2D for fluent method chaining (builder pattern)</returns>
        public static CircleCollider2D WithRadius(this CircleCollider2D instance, float radius)
        {
            instance.radius = radius;
            return instance;
        }
    }
}