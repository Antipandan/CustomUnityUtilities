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
        public static Renderer WithAllowOcclusionWhenDynamic(this Renderer instance, bool allowOcclusionWhenDynamic)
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
        public static Renderer WithBounds(this Renderer instance, Bounds bounds)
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
        public static Renderer WithEnabled(this Renderer instance, bool enabled)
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
        public static Renderer WithForceMeshLOD(this Renderer instance, short forceMeshLOD)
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
        public static Renderer WithForceRenderingOff(this Renderer instance, bool forceRenderingOff)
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
        public static Renderer WithLightMapIndex(this Renderer instance, int lightMapIndex)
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
        public static Renderer WithLightMapScaleOffset(this Renderer instance, Vector4 lightMapScaleOffset)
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
        public static Renderer WithLightProbeProxyVolumeOverride(this Renderer instance, GameObject lightProbeProxyVolumeOverride)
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
        public static Renderer WithLightProbeUsage(this Renderer instance, LightProbeUsage lightProbeUsage)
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
        public static Renderer WithLocalBounds(this Renderer instance, Bounds localBounds)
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
        public static Renderer WithMaterial(this Renderer instance, Material material)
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
        public static Renderer WithMeshLODSelectionBias(this Renderer instance, float meshLODSelectionBias)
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
        public static Renderer WithMotionVectorGenerationMode(this Renderer instance, MotionVectorGenerationMode motionVectorGenerationMode)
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
        public static Renderer WithProbeAnchor(this Renderer instance, Transform probeAnchor)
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
        public static Renderer WithRayTracingAccelerationStructureBuildFlags(this Renderer instance, RayTracingAccelerationStructureBuildFlags rayTracingAccelerationStructureBuildFlags)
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
        public static Renderer WithRayTracingAccelerationStructureBuildFlagsOverride(this Renderer instance, bool BuildFlagOverride)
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
        public static Renderer WithRayTracingMode(this Renderer instance, RayTracingMode rayTracingMode)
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
        public static Renderer WithRealTimeLightmapIndex(this Renderer instance, int realTimeLightmapIndex)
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
        public static Renderer WithRealTimeLightmapScaleOffset(this Renderer instance, Vector4 realTimeLightmapScaleOffset)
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
        public static Renderer WithReceiveShadows(this Renderer instance, bool receiveShadows)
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
        public static Renderer WithReflectionProbeUsage(this Renderer instance, ReflectionProbeUsage reflectionProbeUsage)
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
        public static Renderer WithRendererPriority(this Renderer instance, int priority)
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
    public static Renderer WithShadowCastingMode(this Renderer instance, ShadowCastingMode shadowCastingMode)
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
        public static Renderer WithSharedMaterial(this Renderer instance, Material material)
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
        public static Renderer WithShardMaterials(this Renderer instance, Material[] materials)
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
        public static Renderer WithSortingLayerID(this Renderer instance, int sortingLayerID)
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
        public static Renderer WithSortingLayerName(this Renderer instance, string sortingLayerName)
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
        public static Renderer WithSortingOrder(this Renderer instance, int sortingOrder)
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
        public static Renderer WithStaticShadowCaster(this Renderer instance, bool staticShadowCaster)
        {
            instance.staticShadowCaster = staticShadowCaster;
            return instance;
        }
    }
}