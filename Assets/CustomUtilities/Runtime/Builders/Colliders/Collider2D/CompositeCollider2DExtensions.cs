using UnityEngine;

namespace CustomUtility
{
    public static class CompositeCollider2DExtensions
    {
        /// <summary>
        /// Sets the edge radius of a CompositeCollider2D instance using float values via <see cref="CompositeCollider2D.edgeRadius" />.
        /// Allows you to control collision border rounding programmatically, which is useful for smooth collision boundaries.
        /// </summary>
        /// <param name="instance">The CompositeCollider2D instance to modify</param>
        /// <param name="edgeRadius">The new edge radius value (radius of the rounded corners)</param>
        /// <returns>The modified CompositeCollider2D for fluent method chaining (builder pattern)</returns>
        public static CompositeCollider2D WithEdgeRadius(this CompositeCollider2D instance, float edgeRadius)
        {
            instance.edgeRadius = edgeRadius;
            return instance;
        }

        /// <summary>
        /// Sets the generation type of CompositeCollider2D instance using CompositeCollider2D.GenerationType enum values via <see cref="CompositeCollider2D.generationType" />.
        /// Allows you to control collision generation behavior programmatically, which is useful for custom collider creation.
        /// </summary>
        /// <param name="instance">The CompositeCollider2D instance to modify</param>
        /// <param name="generationType">The new generation type value (Auto, Manual, or None)</param>
        /// <returns>The modified CompositeCollider2D for fluent method chaining (builder pattern)</returns>
        public static CompositeCollider2D WithGenerationType(this CompositeCollider2D instance,
            CompositeCollider2D.GenerationType generationType)
        {
            instance.generationType = generationType;
            return instance;
        }

        /// <summary>
        /// Sets the geometry type of CompositeCollider2D instance using CompositeCollider2D.GeometryType enum values via <see cref="CompositeCollider2D.geometryType" />.
        /// Allows you to control shape configuration programmatically, which is useful for custom collider geometry management.
        /// </summary>
        /// <param name="instance">The CompositeCollider2D instance to modify</param>
        /// <param name="geometryType">The new geometry type value (Polygon or Convex)</param>
        /// <returns>The modified CompositeCollider2D for fluent method chaining (builder pattern)</returns>
        public static CompositeCollider2D WithGeometryType(this CompositeCollider2D instance,
            CompositeCollider2D.GeometryType geometryType)
        {
            instance.geometryType = geometryType;
            return instance;
        }

        /// <summary>
        /// Sets the offset distance of a CompositeCollider2D instance using float values via <see cref="CompositeCollider2D.offsetDistance" />.
        /// Allows you to control collision positioning programmatically, which is useful for custom collider alignment.
        /// </summary>
        /// <param name="instance">The CompositeCollider2D instance to modify</param>
        /// <param name="offsetDistance">The new offset distance value (distance from center)</param>
        /// <returns>The modified CompositeCollider2D for fluent method chaining (builder pattern)</returns>
        public static CompositeCollider2D WithOffsetDistance(this CompositeCollider2D instance, float offsetDistance)
        {
            instance.offsetDistance = offsetDistance;
            return instance;
        }

        /// <summary>
        /// Sets the use Delaunay mesh option of a CompositeCollider2D instance using boolean values via <see cref="CompositeCollider2D.useDelaunayMesh" />.
        /// Allows you to control mesh generation algorithm programmatically, which is useful for triangle optimization.
        /// </summary>
        /// <param name="instance">The CompositeCollider2D instance to modify</param>
        /// <param name="useDelaunayMesh">If true, Delaunay triangulation is enabled; if false, it's disabled.</param>
        /// <returns>The modified CompositeCollider2D for fluent method chaining (builder pattern)</returns>
        public static CompositeCollider2D WithUseDelaunayMesh(this CompositeCollider2D instance, bool useDelaunayMesh)
        {
            instance.useDelaunayMesh = useDelaunayMesh;
            return instance;
        }

        /// <summary>
        /// Sets the vertex distance of a CompositeCollider2D instance using float values via <see cref="CompositeCollider2D.vertexDistance" />.
        /// Allows you to control mesh resolution programmatically, which is useful for collider detail optimization.
        /// </summary>
        /// <param name="instance">The CompositeCollider2D instance to modify</param>
        /// <param name="vertexDistance">The new vertex distance value (distance between vertices)</param>
        /// <returns>The modified CompositeCollider2D for fluent method chaining (builder pattern)</returns>
        public static CompositeCollider2D WithVertexDistance(this CompositeCollider2D instance, float vertexDistance)
        {
            instance.vertexDistance = vertexDistance;
            return instance;
        }
    }
}