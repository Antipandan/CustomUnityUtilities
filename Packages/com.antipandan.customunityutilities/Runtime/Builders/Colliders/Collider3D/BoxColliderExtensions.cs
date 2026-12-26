using UnityEngine;

namespace CustomUtility
{
    public static class BoxColliderExtensions
    {
        /// <summary>
        /// Sets the center of a BoxCollider instance using Vector3 values via <see cref="BoxCollider.center" />.
        /// Allows you to define collider position programmatically, which is useful for custom collision positioning control.
        /// </summary>
        /// <param name="instance">The BoxCollider instance to modify</param>
        /// <param name="center">The new center value (x, y, z coordinates)</param>
        /// <returns>The modified BoxCollider for fluent method chaining (builder pattern)</returns>
        public static BoxCollider WithCenter(this BoxCollider instance, Vector3 center)
        {
            instance.center = center;
            return instance;
        }

        /// <summary>
        /// Sets the size of a BoxCollider instance using Vector3 values via <see cref="BoxCollider.size" />.
        /// Allows you to define collision dimensions programmatically, which is useful for custom collider sizing control.
        /// </summary>
        /// <param name="instance">The BoxCollider instance to modify</param>
        /// <param name="size">The new size value (x = width, y = height, z = depth)</param>
        /// <returns>The modified BoxCollider for fluent method chaining (builder pattern)</returns>
        public static BoxCollider WithSize(this BoxCollider instance, Vector3 size)
        {
            instance.size = size;
            return instance;
        }
    }
}