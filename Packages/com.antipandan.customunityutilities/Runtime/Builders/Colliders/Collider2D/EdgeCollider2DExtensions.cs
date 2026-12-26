using UnityEngine;

namespace CustomUtility
{
    public static class EdgeCollider2DExtensions
    {
        /// <summary>
        /// Sets the adjacent end point of an EdgeCollider2D instance using Vector2 values via <see cref="EdgeCollider2D.adjacentEndPoint" />.
        /// Allows you to control endpoint configuration programmatically, which is useful for custom edge geometry management.
        /// </summary>
        /// <param name="instance">The EdgeCollider2D instance to modify</param>
        /// <param name="adjacentEndPoint">The new adjacent end point value (x, y coordinates)</param>
        /// <returns>The modified EdgeCollider2D for fluent method chaining (builder pattern)</returns>
        public static EdgeCollider2D WithAdjacentEndPoint(this EdgeCollider2D instance, Vector2 adjacentEndPoint)
        {
            instance.adjacentEndPoint = adjacentEndPoint;
            return instance;
        }

        /// <summary>
        /// Sets the adjacent start point of an EdgeCollider2D instance using Vector2 values via <see cref="EdgeCollider2D.adjacentStartPoint" />.
        /// Allows you to control endpoint configuration programmatically, which is useful for custom edge geometry management.
        /// </summary>
        /// <param name="instance">The EdgeCollider2D instance to modify</param>
        /// <param name="adjacentStartPoint">The new adjacent start point value (x, y coordinates)</param>
        /// <returns>The modified EdgeCollider2D for fluent method chaining (builder pattern)</returns>
        public static EdgeCollider2D WithAdjacentStartPoint(this EdgeCollider2D instance, Vector2 adjacentStartPoint)
        {
            instance.adjacentStartPoint = adjacentStartPoint;
            return instance;
        }

        /// <summary>
        /// Sets the edge radius of an EdgeCollider2D instance using float values via <see cref="EdgeCollider2D.edgeRadius" />.
        /// Allows you to control collision border rounding programmatically, which is useful for smooth collision boundaries.
        /// </summary>
        /// <param name="instance">The EdgeCollider2D instance to modify</param>
        /// <param name="edgeRadius">The new edge radius value (radius of the rounded corners)</param>
        /// <returns>The modified EdgeCollider2D for fluent method chaining (builder pattern)</returns>
        public static EdgeCollider2D WithEdgeRadius(this EdgeCollider2D instance, float edgeRadius)
        {
            instance.edgeRadius = edgeRadius;
            return instance;
        }

        /// <summary>
        /// Sets the points of an EdgeCollider2D instance using Vector2 array values via <see cref="EdgeCollider2D.points" />.
        /// Allows you to define edge vertices programmatically, which is useful for custom edge path configuration.
        /// </summary>
        /// <param name="instance">The EdgeCollider2D instance to modify</param>
        /// <param name="points">The new points array or null to remove points</param>
        /// <returns>The modified EdgeCollider2D for fluent method chaining (builder pattern)</returns>
        public static EdgeCollider2D WithPoints(this EdgeCollider2D instance, Vector2[] points)
        {
            instance.points = points;
            return instance;
        }

        /// <summary>
        /// Sets the use adjacent end point option of an EdgeCollider2D instance using boolean values via <see cref="EdgeCollider2D.useAdjacentEndPoint" />.
        /// Allows you to control endpoint configuration programmatically, which is useful for edge geometry management.
        /// </summary>
        /// <param name="instance">The EdgeCollider2D instance to modify</param>
        /// <param name="useAdjacentEndPoint">If true, use adjacent end point; if false, it's disabled.</param>
        /// <returns>The modified EdgeCollider2D for fluent method chaining (builder pattern)</returns>
        public static EdgeCollider2D WithUseAdjacentEndPoint(this EdgeCollider2D instance, bool useAdjacentEndPoint)
        {
            instance.useAdjacentEndPoint = useAdjacentEndPoint;
            return instance;
        }

        /// <summary>
        /// Sets the use adjacent start point option of an EdgeCollider2D instance using boolean values via <see cref="EdgeCollider2D.useAdjacentStartPoint" />.
        /// Allows you to control endpoint configuration programmatically, which is useful for edge geometry management.
        /// </summary>
        /// <param name="instance">The EdgeCollider2D instance to modify</param>
        /// <param name="useAdjacentStartPoint">If true, use adjacent start point; if false, it's disabled.</param>
        /// <returns>The modified EdgeCollider2D for fluent method chaining (builder pattern)</returns>
        public static EdgeCollider2D WithUseAdjacentStartPoint(this EdgeCollider2D instance, bool useAdjacentStartPoint)
        {
            instance.useAdjacentStartPoint = useAdjacentStartPoint;
            return instance;
        }
    }
}