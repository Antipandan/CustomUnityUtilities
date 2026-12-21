using UnityEngine.Tilemaps;

namespace CustomUtility
{
    public static class TilemapCollider2DExtensions
    {
        /// <summary>
        /// Sets the extrusion factor of a TilemapCollider2D instance using float values via <see cref="TilemapCollider2D.extrusionFactor" />.
        /// Allows you to control tile height configuration programmatically, which is useful for 3D tile-based collision management.
        /// </summary>
        /// <param name="instance">The TilemapCollider2D instance to modify</param>
        /// <param name="extrusionFactor">The new extrusion factor value (affects vertical depth)</param>
        /// <returns>The modified TilemapCollider2D for fluent method chaining (builder pattern)</returns>
        public static TilemapCollider2D WithExtrusionFactor(this TilemapCollider2D instance, float extrusionFactor)
        {
            instance.extrusionFactor = extrusionFactor;
            return instance;
        }

        /// <summary>
        /// Sets the maximum tile change count of a TilemapCollider2D instance using uint values via <see cref="TilemapCollider2D.maximumTileChangeCount" />.
        /// Allows you to control collision regeneration limit programmatically, which is useful for tile change optimization.
        /// </summary>
        /// <param name="instance">The TilemapCollider2D instance to modify</param>
        /// <param name="maximumTileChangeCount">The new maximum tile change count value (0 = unlimited)</param>
        /// <returns>The modified TilemapCollider2D for fluent method chaining (builder pattern)</returns>
        public static TilemapCollider2D WithMaximumTileChangeCount(this TilemapCollider2D instance,
            uint maximumTileChangeCount)
        {
            instance.maximumTileChangeCount = maximumTileChangeCount;
            return instance;
        }

        /// <summary>
        /// Sets the use Delaunay mesh option of a TilemapCollider2D instance using boolean values via <see cref="TilemapCollider2D.useDelaunayMesh" />.
        /// Allows you to control mesh generation algorithm programmatically, which is useful for triangle optimization in tile collision systems.
        /// </summary>
        /// <param name="instance">The TilemapCollider2D instance to modify</param>
        /// <param name="useDelaunayMesh">If true, Delaunay triangulation is enabled; if false, it's disabled.</param>
        /// <returns>The modified TilemapCollider2D for fluent method chaining (builder pattern)</returns>
        public static TilemapCollider2D WithUseDelaunayMesh(this TilemapCollider2D instance, bool useDelaunayMesh)
        {
            instance.useDelaunayMesh = useDelaunayMesh;
            return instance;
        }
    }
}