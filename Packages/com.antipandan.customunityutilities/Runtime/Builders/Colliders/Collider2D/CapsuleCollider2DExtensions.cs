using UnityEngine;

namespace CustomUtility
{
    public static class CapsuleCollider2DExtensions
    {
        /// <summary>
        /// Sets the direction of a CapsuleCollider2D instance using CapsuleDirection2D enum values via <see cref="CapsuleCollider2D.direction" />.
        /// Allows you to control capsule orientation programmatically, which is useful for directional collision configuration.
        /// </summary>
        /// <param name="instance">The CapsuleCollider2D instance to modify</param>
        /// <param name="direction">The new capsule direction value (Left or Right)</param>
        /// <returns>The modified CapsuleCollider2D for fluent method chaining (builder pattern)</returns>
        public static CapsuleCollider2D WithDirection(this CapsuleCollider2D instance, CapsuleDirection2D direction)
        {
            instance.direction = direction;
            return instance;
        }

        /// <summary>
        /// Sets the size of a CapsuleCollider2D instance using Vector2 values via <see cref="CapsuleCollider2D.size" />.
        /// Allows you to define collision dimensions programmatically, which is useful for custom collider sizing control.
        /// </summary>
        /// <param name="instance">The CapsuleCollider2D instance to modify</param>
        /// <param name="size">The new size value (x = width, y = height)</param>
        /// <returns>The modified CapsuleCollider2D for fluent method chaining (builder pattern)</returns>
        public static CapsuleCollider2D WithSize(this CapsuleCollider2D instance, Vector2 size)
        {
            instance.size = size;
            return instance;
        }
    }
}