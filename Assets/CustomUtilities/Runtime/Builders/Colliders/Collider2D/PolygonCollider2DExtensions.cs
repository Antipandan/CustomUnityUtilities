using UnityEngine;

namespace CustomUtility
{
    public static class PolygonCollider2DExtensions
    {
        /// <summary>
        /// Sets the auto tiling of a <see cref="PolygonCollider2D" /> instance using boolean values via <see cref="PolygonCollider2D.autoTiling" />.
        /// 
        /// Allows you to control mesh subdivision behavior programmatically, which is useful for custom collider generation and optimization.
        /// </summary>
        /// <param name="instance">The <see cref="PolygonCollider2D" /> instance to modify</param>
        /// <param name="autoTilling">The new auto tiling value (true = automatic, false = manual)</param>
        /// <returns>The modified <see cref="PolygonCollider2D" /> for fluent method chaining (builder pattern)</returns>
        public static PolygonCollider2D WithAutoTilling(this PolygonCollider2D instance, bool autoTilling)
        {
            instance.autoTiling = autoTilling;
            return instance;
        }

        /// <summary>
        /// Sets the vertices of a <see cref="PolygonCollider2D" /> instance using Vector2 array values via <see cref="PolygonCollider2D.points" />.
        /// 
        /// Allows you to define collider geometry programmatically, which is useful for custom shape configuration and collision masking.
        /// </summary>
        /// <param name="instance">The <see cref="PolygonCollider2D" /> instance to modify</param>
        /// <param name="points">The new vertex array defining the polygon shape</param>
        /// <returns>The modified <see cref="PolygonCollider2D" /> for fluent method chaining (builder pattern)</returns>
        public static PolygonCollider2D WithPoints(this PolygonCollider2D instance, Vector2[] points)
        {
            instance.points = points;
            return instance;
        }

        /// <summary>
        /// Sets the path count of a <see cref="PolygonCollider2D" /> instance using integer values via <see cref="PolygonCollider2D.pathCount" />.
        /// 
        /// Allows you to define subdivision level programmatically, which is useful for collider mesh precision control.
        /// </summary>
        /// <param name="instance">The <see cref="PolygonCollider2D" /> instance to modify</param>
        /// <param name="pathCount">The new path count value (positive integer)</param>
        /// <returns>The modified <see cref="PolygonCollider2D" /> for fluent method chaining (builder pattern)</returns>
        public static PolygonCollider2D WithPathCount(this PolygonCollider2D instance, int pathCount)
        {
            instance.pathCount = pathCount;
            return instance;
        }

        /// <summary>
        /// Sets the Delaunay mesh usage of a <see cref="PolygonCollider2D" /> instance using boolean values via <see cref="PolygonCollider2D.useDelaunayMesh" />.
        /// 
        /// Allows you to control mesh optimization behavior programmatically, which is useful for collision resolution accuracy and performance tuning.
        /// </summary>
        /// <param name="instance">The <see cref="PolygonCollider2D" /> instance to modify</param>
        /// <param name="useDelaunayMesh">The new Delaunay mesh usage value (true = enabled, false = disabled)</param>
        /// <returns>The modified <see cref="PolygonCollider2D" /> for fluent method chaining (builder pattern)</returns>
        public static PolygonCollider2D WithUseDelaunayMesh(this PolygonCollider2D instance, bool useDelaunayMesh)
        {
            instance.useDelaunayMesh = useDelaunayMesh;
            return instance;
        }
    }
}