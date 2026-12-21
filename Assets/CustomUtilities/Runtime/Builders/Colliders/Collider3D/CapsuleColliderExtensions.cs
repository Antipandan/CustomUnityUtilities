using UnityEngine;

namespace CustomUtility
{
    public static class CapsuleColliderExtensions
    {
        /// <summary>
        /// Sets the center of a CapsuleCollider instance using Vector3 values via <see cref="CapsuleCollider.center" />.
        /// Allows you to define collider position programmatically, which is useful for custom collision positioning control.
        /// </summary>
        /// <param name="instance">The CapsuleCollider instance to modify</param>
        /// <param name="center">The new center value (x, y, z coordinates)</param>
        /// <returns>The modified CapsuleCollider for fluent method chaining (builder pattern)</returns>
        public static CapsuleCollider WithCenter(this CapsuleCollider instance, Vector3 center)
        {
            instance.center = center;
            return instance;
        }

        /// <summary>
        /// Sets the direction of a CapsuleCollider instance using int values via <see cref="CapsuleCollider.direction" />.
        /// Allows you to control orientation programmatically, which is useful for directional collision configuration.
        /// </summary>
        /// <param name="instance">The CapsuleCollider instance to modify</param>
        /// <param name="direction">The new capsule direction value (-1 = forward, 0 = up, 1 = backward)</param>
        /// <returns>The modified CapsuleCollider for fluent method chaining (builder pattern)</returns>
        public static CapsuleCollider WithDirection(this CapsuleCollider instance, int direction)
        {
            instance.direction = direction;
            return instance;
        }

        /// <summary>
        /// Sets the height of a CapsuleCollider instance using float values via <see cref="CapsuleCollider.height" />.
        /// Allows you to define vertical dimensions programmatically, which is useful for custom collider sizing control.
        /// </summary>
        /// <param name="instance">The CapsuleCollider instance to modify</param>
        /// <param name="height">The new height value (top to bottom distance)</param>
        /// <returns>The modified CapsuleCollider for fluent method chaining (builder pattern)</returns>
        public static CapsuleCollider WithHeight(this CapsuleCollider instance, float height)
        {
            instance.height = height;
            return instance;
        }

        /// <summary>
        /// Sets the radius of a CapsuleCollider instance using float values via <see cref="CapsuleCollider.radius" />.
        /// Allows you to define side diameter programmatically, which is useful for custom collider configuration.
        /// </summary>
        /// <param name="instance">The CapsuleCollider instance to modify</param>
        /// <param name="radius">The new radius value (distance from center to edge)</param>
        /// <returns>The modified CapsuleCollider for fluent method chaining (builder pattern)</returns>
        public static CapsuleCollider WithRadius(this CapsuleCollider instance, float radius)
        {
            instance.radius = radius;
            return instance;
        }
    }
}