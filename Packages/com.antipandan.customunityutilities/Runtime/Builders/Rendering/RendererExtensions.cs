using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace CustomUtility
{
    public static class RendererExtensions
    {
        /// <summary>
        /// Enables or disables occlusion culling when dynamic rendering is active for a Renderer instance using boolean values via <see cref="Renderer.allowOcclusionWhenDynamic" />.
        /// Allows you to control occlusion behavior programmatically, which is useful for dynamic object rendering optimization.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="allowOcclusionWhenDynamic">If true, occlusion culling is enabled when dynamic; if false, it's disabled.</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithAllowOcclusionWhenDynamic<TRenderer>(this TRenderer instance, bool allowOcclusionWhenDynamic) where TRenderer :  Renderer
        {
            instance.allowOcclusionWhenDynamic = allowOcclusionWhenDynamic;
            return instance;
        }

        /// <summary>
        /// Sets the collision bounds of a Renderer instance using Bounds values via <see cref="Renderer.bounds" />.
        /// Allows you to define rendering culling volume programmatically, which is useful for custom renderer optimization.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="bounds">The new collision bounds (half-extents and center)</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithBounds<TRenderer>(this TRenderer instance, Bounds bounds) where TRenderer : Renderer
        {
            instance.bounds = bounds;
            return instance;
        }

        /// <summary>
        /// Enables or disables rendering of a Renderer instance using boolean values via <see cref="Renderer.enabled" />.
        /// Allows you to control object visibility programmatically, which is useful for runtime rendering toggles.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="enabled">If true, the renderer is visible; if false, it's hidden.</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithEnabled<TRenderer>(this TRenderer instance, bool enabled) where TRenderer :  Renderer
        {
            instance.enabled = enabled;
            return instance;
        }

        /// <summary>
        /// Sets the forced mesh LOD of a Renderer instance using short values via <see cref="Renderer.forceMeshLod" />.
        /// Allows you to control detail level programmatically, which is useful for distance-based rendering control.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="forceMeshLOD">The new forced mesh LOD level (0 = default, 255 = highest detail)</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithForceMeshLOD<TRenderer>(this TRenderer instance, short forceMeshLOD) where TRenderer  : Renderer
        {
            instance.forceMeshLod = forceMeshLOD;
            return instance;
        }

        /// <summary>
        /// Enables or disables forced rendering for a Renderer instance using boolean values via <see cref="Renderer.forceRenderingOff" />.
        /// Allows you to control render state programmatically, which is useful for performance optimization.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="forceRenderingOff">If true, rendering is forced off; if false, it's normal.</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithForceRenderingOff<TRenderer>(this TRenderer instance, bool forceRenderingOff) where TRenderer : Renderer
        {
            instance.forceRenderingOff = forceRenderingOff;
            return instance;
        }

        /// <summary>
        /// Sets the light map index of a Renderer instance using int values via <see cref="Renderer.lightmapIndex" />.
        /// Allows you to configure lighting configuration programmatically, which is useful for texture management.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="lightMapIndex">The new light map index value (0 = default)</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithLightMapIndex<TRenderer>(this TRenderer instance, int lightMapIndex) where TRenderer : Renderer
        {
            instance.lightmapIndex = lightMapIndex;
            return instance;
        }

        /// <summary>
        /// Sets the light map scale offset of a Renderer instance using Vector4 values via <see cref="Renderer.lightmapScaleOffset" />.
        /// Allows you to control lighting resolution programmatically, which is useful for texture optimization.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="lightMapScaleOffset">The new light map scale and offset values (x = min, y = max)</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithLightMapScaleOffset<TRenderer>(this TRenderer instance, Vector4 lightMapScaleOffset) where TRenderer : Renderer
        {
            instance.lightmapScaleOffset = lightMapScaleOffset;
            return instance;
        }

        /// <summary>
        /// Sets the light probe proxy volume override for a Renderer instance using GameObject reference via <see cref="Renderer.lightProbeProxyVolumeOverride" />.
        /// Allows you to control illumination configuration programmatically, which is useful for lighting management.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="lightProbeProxyVolumeOverride">The new light probe volume to override or null to remove</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithLightProbeProxyVolumeOverride<TRenderer>(this TRenderer instance, GameObject lightProbeProxyVolumeOverride) where TRenderer : Renderer
        {
            instance.lightProbeProxyVolumeOverride = lightProbeProxyVolumeOverride;
            return instance;
        }

        /// <summary>
        /// Sets the light probe usage for a Renderer instance using LightProbeUsage enum values via <see cref="Renderer.lightProbeUsage" />.
        /// Allows you to configure illumination behavior programmatically, which is useful for lighting integration.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="lightProbeUsage">The new light probe usage mode (None or Automatic)</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithLightProbeUsage<TRenderer>(this TRenderer instance, LightProbeUsage lightProbeUsage) where TRenderer : Renderer
        {
            instance.lightProbeUsage = lightProbeUsage;
            return instance;
        }

        /// <summary>
        /// Sets the local bounds of a Renderer instance using Bounds values via <see cref="Renderer.localBounds" />.
        /// Allows you to define rendering bounds programmatically, which is useful for culling configuration.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="localBounds">The new local bounds (half-extents and center)</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithLocalBounds<TRenderer>(this TRenderer instance, Bounds localBounds) where TRenderer : Renderer
        {
            instance.localBounds = localBounds;
            return instance;
        }

        /// <summary>
        /// Sets the material of a Renderer instance using Material reference via <see cref="Renderer.material" />.
        /// Allows you to apply shader configuration programmatically, which is useful for rendering customization.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="material">The new Material to use or null to remove material</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithMaterial<TRenderer>(this TRenderer instance, Material material) where TRenderer : Renderer
        {
            instance.material = material;
            return instance;
        }

        /// <summary>
        /// Sets the mesh LOD selection bias of a Renderer instance using float values via <see cref="Renderer.meshLodSelectionBias" />.
        /// Allows you to control detail level resolution programmatically, which is useful for quality management.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="meshLODSelectionBias">The new LOD selection bias value (higher = more detail)</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithMeshLODSelectionBias<TRenderer>(this TRenderer instance,
            float meshLODSelectionBias) where TRenderer : Renderer
        {
            instance.meshLodSelectionBias = meshLODSelectionBias;
            return instance;
        }

        /// <summary>
        /// Sets the motion vector generation mode for a Renderer instance using MotionVectorGenerationMode enum values via <see cref="Renderer.motionVectorGenerationMode" />.
        /// Allows you to control render pass configuration programmatically, which is useful for post-processing integration.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="motionVectorGenerationMode">The new motion vector generation mode (Off or On)</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithMotionVectorGenerationMode<TRenderer>(this TRenderer instance,
            MotionVectorGenerationMode motionVectorGenerationMode) where TRenderer : Renderer
        {
            instance.motionVectorGenerationMode = motionVectorGenerationMode;
            return instance;
        }

        /// <summary>
        /// Sets the light probe anchor transform for a Renderer instance using Transform reference via <see cref="Renderer.probeAnchor" />.
        /// Allows you to control illumination sampling programmatically, which is useful for lighting management.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="probeAnchor">The new transform to anchor light probe rendering or null to remove</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithProbeAnchor<TRenderer>(this TRenderer instance, Transform probeAnchor) where TRenderer : Renderer
        {
            instance.probeAnchor =  probeAnchor;
            return instance;
        }

        /// <summary>
        /// Sets the ray tracing acceleration structure build flags for a Renderer instance using RayTracingAccelerationStructureBuildFlags enum values via <see cref="Renderer.rayTracingAccelerationStructureBuildFlags" />.
        /// Allows you to control rendering optimization programmatically, which is useful for RT performance tuning.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="rayTracingAccelerationStructureBuildFlags">The new build flags configuration (build on/off mode)</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithRayTracingAccelerationStructureBuildFlags<TRenderer>(this TRenderer instance,
            RayTracingAccelerationStructureBuildFlags rayTracingAccelerationStructureBuildFlags) where TRenderer : Renderer
        {
            instance.rayTracingAccelerationStructureBuildFlags = rayTracingAccelerationStructureBuildFlags;
            return instance;
        }

        /// <summary>
        /// Sets the ray tracing acceleration structure build flag override for a Renderer instance using bool values via <see cref="Renderer.rayTracingAccelerationStructureBuildFlagsOverride" />.
        /// Allows you to control RT configuration overrides programmatically, which is useful for rendering performance tuning.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="BuildFlagOverride">If true, build flag override is enabled; if false, it's disabled.</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithRayTracingAccelerationStructureBuildFlagsOverride<TRenderer>(this TRenderer instance, bool BuildFlagOverride) where TRenderer : Renderer
        {
            instance.rayTracingAccelerationStructureBuildFlagsOverride = BuildFlagOverride;
            return instance;
        }

        /// <summary>
        /// Sets the ray tracing mode for a Renderer instance using RayTracingMode enum values via <see cref="Renderer.rayTracingMode" />.
        /// Allows you to configure RT rendering behavior programmatically, which is useful for next-gen graphics.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="rayTracingMode">The new ray tracing mode (Off or On)</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithRayTracingMode<TRenderer>(this TRenderer instance, RayTracingMode rayTracingMode)
            where TRenderer : Renderer
        {
            instance.rayTracingMode = rayTracingMode;
            return instance;
        }

        /// <summary>
        /// Sets the real-time light map index for a Renderer instance using int values via <see cref="Renderer.realtimeLightmapIndex" />.
        /// Allows you to configure dynamic lighting programmatically, which is useful for RT rendering control.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="realTimeLightmapIndex">The new real-time light map index value (0 = default)</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithRealTimeLightmapIndex<TRenderer>(this TRenderer instance, int realTimeLightmapIndex) where TRenderer : Renderer
        {
            instance.realtimeLightmapIndex = realTimeLightmapIndex;
            return instance;
        }

        /// <summary>
        /// Sets the real-time light map scale offset for a Renderer instance using Vector4 values via <see cref="Renderer.realtimeLightmapScaleOffset" />.
        /// Allows you to control RT lighting resolution programmatically, which is useful for texture optimization.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="realTimeLightmapScaleOffset">The new real-time light map scale and offset values (x = min, y = max)</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithRealTimeLightmapScaleOffset<TRenderer>(this TRenderer instance,
            Vector4 realTimeLightmapScaleOffset) where TRenderer : Renderer
        {
            instance.realtimeLightmapScaleOffset = realTimeLightmapScaleOffset;
            return instance;
        }
    
        /// <summary>
        /// Enables or disables shadow reception for a Renderer instance using boolean values via <see cref="Renderer.receiveShadows" />.
        /// Allows you to control lighting behavior programmatically, which is useful for shadow management.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="receiveShadows">If true, the renderer receives shadows; if false, it's disabled.</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithReceiveShadows<TRenderer>(this TRenderer instance,
            bool receiveShadows) where TRenderer : Renderer
        {
            instance.receiveShadows = receiveShadows;
            return instance;
        }

        /// <summary>
        /// Sets the reflection probe usage for a Renderer instance using ReflectionProbeUsage enum values via <see cref="Renderer.reflectionProbeUsage" />.
        /// Allows you to configure illumination configuration programmatically, which is useful for lighting integration.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="reflectionProbeUsage">The new reflection probe usage mode (None or Automatic)</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithReflectionProbeUsage<TRenderer>(this TRenderer instance,
            ReflectionProbeUsage reflectionProbeUsage) where TRenderer : Renderer
        {
            instance.reflectionProbeUsage = reflectionProbeUsage;
            return instance;
        }

        /// <summary>
        /// Sets the renderer priority for a Renderer instance using int values via <see cref="Renderer.rendererPriority" />.
        /// Allows you to control render order programmatically, which is useful for z-packing control.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="priority">The new renderer priority value (higher = drawn later)</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithRendererPriority<TRenderer>(this TRenderer instance, int priority)
            where TRenderer : Renderer
        {
            instance.rendererPriority = priority;
            return instance;
        }

        /// <summary>
        /// Sets the shadow casting mode of a Renderer instance using ShadowCastingMode enum values via <see cref="Renderer.shadowCastingMode" />.
        /// Allows you to control shadow configuration programmatically, which is useful for lighting setup.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="shadowCastingMode">The new shadow casting mode (Off or On)</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithShadowCastingMode<TRenderer>(this TRenderer instance,
                ShadowCastingMode shadowCastingMode) where TRenderer : Renderer
        {
            instance.shadowCastingMode = shadowCastingMode;
            return instance;
        }

        /// <summary>
        /// Sets the shared material of a Renderer instance using Material reference via <see cref="Renderer.sharedMaterial" />.
        /// Allows you to apply shader configuration programmatically, which is useful for rendering customization.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="material">The new Material to use or null to remove material</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithSharedMaterial<TRenderer>(this TRenderer instance,
            Material material) where TRenderer : Renderer
        {
            instance.sharedMaterial = material;
            return instance;
        }

        /// <summary>
        /// Sets the shard materials of a Renderer instance using Material array reference via <see cref="Renderer.sharedMaterials" />.
        /// Allows you to apply material configuration programmatically, which is useful for batch rendering control.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="materials">The new shared materials array or null to remove</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithShardMaterials<TRenderer>(this TRenderer instance, Material[] materials)
            where TRenderer : Renderer
        {
            instance.sharedMaterials = materials;
            return instance;
        }

        /// <summary>
        /// Sets the sorting layer ID of a Renderer instance using int values via <see cref="Renderer.sortingLayerID" />.
        /// Allows you to control render order programmatically, which is useful for UI and game object ordering.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="sortingLayerID">The new sorting layer ID value (0 = default)</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithSortingLayerID<TRenderer>(this TRenderer instance,
            int sortingLayerID) where TRenderer : Renderer
        {
            instance.sortingLayerID = sortingLayerID;
            return instance;
        }

        /// <summary>
        /// Sets the sorting layer name of a Renderer instance using string values via <see cref="Renderer.sortingLayerName" />.
        /// Allows you to control render order programmatically, which is useful for visual clarity.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="sortingLayerName">The new sorting layer name string (e.g., "GameObjects")</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithSortingLayerName<TRenderer>(this TRenderer instance,
            string sortingLayerName) where TRenderer : Renderer
        {
            instance.sortingLayerName = sortingLayerName;
            return instance;
        }

        /// <summary>
        /// Sets the rendering order of a Renderer instance using int values via <see cref="Renderer.sortingOrder" />.
        /// Allows you to control render sequence programmatically, which is useful for layer management.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="sortingOrder">The new sorting order value (0 = default)</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithSortingOrder<TRenderer>(this TRenderer instance,
            int sortingOrder) where TRenderer : Renderer
        {
            instance.sortingOrder = sortingOrder;
            return instance;
        }

        /// <summary>
        /// Enables or disables shadow casting as a static object for a Renderer instance using boolean values via <see cref="Renderer.staticShadowCaster" />.
        /// Allows you to control shadow generation behavior programmatically, which is useful for lighting configuration.
        /// </summary>
        /// <param name="instance">The Renderer instance to modify</param>
        /// <param name="staticShadowCaster">If true, the renderer casts static shadows; if false, it's dynamic.</param>
        /// <returns>The modified Renderer for fluent method chaining (builder pattern)</returns>
        public static TRenderer WithStaticShadowCaster<TRenderer>(this TRenderer instance, bool staticShadowCaster) where TRenderer : Renderer
        {
            instance.staticShadowCaster = staticShadowCaster;
            return instance;
        }
    }
}