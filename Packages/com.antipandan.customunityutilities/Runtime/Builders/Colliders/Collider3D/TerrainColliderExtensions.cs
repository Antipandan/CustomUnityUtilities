using UnityEngine;

namespace CustomUtility
{
    public static class TerrainColliderExtensions
    {
        /// <summary>
        /// Sets the terrain data of a TerrainCollider instance using TerrainData reference via <see cref="TerrainCollider.terrainData" />.
        /// Allows you to assign terrain configuration programmatically, which is useful for custom terrain collision management.
        /// </summary>
        /// <param name="instance">The TerrainCollider instance to modify</param>
        /// <param name="data">The new TerrainData to use or null to remove the terrain data</param>
        /// <returns>The modified TerrainCollider for fluent method chaining (builder pattern)</returns>
        public static TerrainCollider WithTerrainData(this TerrainCollider instance, TerrainData data)
        {
            instance.terrainData = data;
            return instance;
        }
    }
}