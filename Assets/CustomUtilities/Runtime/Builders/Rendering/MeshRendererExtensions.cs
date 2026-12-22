using UnityEngine;

namespace CustomUtility
{
    public static class MeshRendererExtensions
    {
        /// <summary>
        /// Sets the additional vertex stream of a MeshRenderer instance using Mesh reference via <see cref="MeshRenderer.additionalVertexStreams" />.
        /// Allows you to define mesh configuration programmatically, which is useful for custom mesh rendering with additional data.
        /// </summary>
        /// <param name="instance">The MeshRenderer instance to modify</param>
        /// <param name="additionalMesh">The new Mesh to add or null to remove the mesh</param>
        /// <returns>The modified MeshRenderer for fluent method chaining (builder pattern)</returns>
        public static TMeshRenderer WithAdditionalVertexStreams<TMeshRenderer>(this TMeshRenderer instance, Mesh additionalMesh) where TMeshRenderer : MeshRenderer
        {
            instance.additionalVertexStreams = additionalMesh;
            return instance;
        }

        /// <summary>
        /// Sets the enlighten vertex stream of a MeshRenderer instance using Mesh reference via <see cref="MeshRenderer.enlightenVertexStream" />.
        /// Allows you to control vertex shading programmatically, which is useful for lighting and material configuration.
        /// </summary>
        /// <param name="instance">The MeshRenderer instance to modify</param>
        /// <param name="vertexStreams">The new vertex stream Mesh or null to remove</param>
        /// <returns>The modified MeshRenderer for fluent method chaining (builder pattern)</returns>
        public static TMeshRenderer WithEnlightenVertexStreams<TMeshRenderer>(this TMeshRenderer instance, Mesh vertexStreams) where TMeshRenderer : MeshRenderer
        {
            instance.enlightenVertexStream = vertexStreams;
            return instance;
        }

        /// <summary>
        /// Sets the receiveGI state of a MeshRenderer instance using ReceiveGI enum values via <see cref="MeshRenderer.receiveGI" />.
        /// Allows you to control global illumination configuration programmatically, which is useful for lighting integration.
        /// </summary>
        /// <param name="instance">The MeshRenderer instance to modify</param>
        /// <param name="receiveGI">If true, the mesh receives global illumination; if false, it's disabled.</param>
        /// <returns>The modified MeshRenderer for fluent method chaining (builder pattern)</returns>
        public static TMeshRenderer WithReceiveGI<TMeshRenderer>(this TMeshRenderer instance, ReceiveGI receiveGI) where TMeshRenderer : MeshRenderer
        {
            #if UNITY_EDITOR
            instance.receiveGI = receiveGI;
            #endif
            return instance;
        }

        /// <summary>
        /// Sets the scale in light map of a MeshRenderer instance using float values via <see cref="MeshRenderer.scaleInLightmap" />.
        /// Allows you to control lighting resolution programmatically, which is useful for texture optimization.
        /// </summary>
        /// <param name="instance">The MeshRenderer instance to modify</param>
        /// <param name="scaleInLightMap">The new scale value (affects light map detail)</param>
        /// <returns>The modified MeshRenderer for fluent method chaining (builder pattern)</returns>
        public static TMeshRenderer WithScaleInLightMap<TMeshRenderer>(this TMeshRenderer instance, float scaleInLightMap) where TMeshRenderer : MeshRenderer
        {
            #if UNITY_EDITOR
            instance.scaleInLightmap = scaleInLightMap;
            #endif
            return instance;
        }

        /// <summary>
        /// Sets the light map seams stitch option of a MeshRenderer instance using boolean values via <see cref="MeshRenderer.stitchLightmapSeams" />.
        /// Allows you to control seam blending programmatically, which is useful for lighting continuity management.
        /// </summary>
        /// <param name="instance">The MeshRenderer instance to modify</param>
        /// <param name="stitchLightmapSeams">If true, light map seams are stitched together; if false, they're not.</param>
        /// <returns>The modified MeshRenderer for fluent method chaining (builder pattern)</returns>
        public static TMeshRenderer WithLightmapSeems<TMeshRenderer>(this TMeshRenderer instance, bool stitchLightmapSeams) where TMeshRenderer : MeshRenderer
        {
            #if UNITY_EDITOR
            instance.stitchLightmapSeams = stitchLightmapSeams;
            #endif
            return instance;
        }
    }
}