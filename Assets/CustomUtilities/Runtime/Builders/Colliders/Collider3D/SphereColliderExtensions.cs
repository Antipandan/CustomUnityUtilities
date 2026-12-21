using UnityEngine;

namespace CustomUtility
{
    public static class SphereColliderExtensions
    {
        /// <summary>
        /// Sets the center of a SphereCollider instance using Vector3 values via <see cref="SphereCollider.center" />.
        /// Allows you to define collider position programmatically, which is useful for custom collision positioning control.
        /// </summary>
        /// <param name="sphereCollider">The SphereCollider instance to modify</param>
        /// <param name="center">The new center value (x, y, z coordinates)</param>
        /// <returns>The modified SphereCollider for fluent method chaining (builder pattern)</returns>
        public static SphereCollider WithCenter(this SphereCollider sphereCollider, Vector3 center)
        {
            sphereCollider.center = center;
            return sphereCollider;
        }

        /// <summary>
        /// Sets the radius of a SphereCollider instance using float values via <see cref="SphereCollider.radius" />.
        /// Allows you to define collision size programmatically, which is useful for custom collider configuration.
        /// </summary>
        /// <param name="sphereCollider">The SphereCollider instance to modify</param>
        /// <param name="radius">The new radius value (distance from center to edge)</param>
        /// <returns>The modified SphereCollider for fluent method chaining (builder pattern)</returns>
        public static SphereCollider WithRadius(this SphereCollider sphereCollider, float radius)
        {
            sphereCollider.radius = radius;
            return sphereCollider;
        }
    }
}