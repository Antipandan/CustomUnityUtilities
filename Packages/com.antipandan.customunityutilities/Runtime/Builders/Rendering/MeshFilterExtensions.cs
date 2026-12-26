using UnityEngine;

namespace CustomUtility
{
    public static class MeshFilterExtensions
    {
        /// <summary>
        /// Sets the mesh of a MeshFilter instance using Mesh reference via <see cref="MeshFilter.mesh" />.
        /// Allows you to assign mesh data programmatically, which is useful for custom mesh configuration and rendering optimization.
        /// </summary>
        /// <param name="instance">The MeshFilter instance to modify</param>
        /// <param name="mesh">The new Mesh to use or null to remove the mesh</param>
        /// <returns>The modified MeshFilter for fluent method chaining (builder pattern)</returns>
        public static MeshFilter WithMesh(this MeshFilter instance, Mesh mesh)
        {
            instance.mesh = mesh;
            return instance;
        }

        /// <summary>
        /// Sets the shared mesh of a MeshFilter instance using Mesh reference via <see cref="MeshFilter.sharedMesh" />.
        /// Allows you to control mesh sharing programmatically, which is useful for batch rendering and memory optimization.
        /// </summary>
        /// <param name="instance">The MeshFilter instance to modify</param>
        /// <param name="sharedMesh">The new shared Mesh to use or null to remove the shared mesh</param>
        /// <returns>The modified MeshFilter for fluent method chaining (builder pattern)</returns>
        public static MeshFilter WithSharedMesh(this MeshFilter instance, Mesh sharedMesh)
        {
            instance.sharedMesh = sharedMesh;
            return instance;
        }
    }
}