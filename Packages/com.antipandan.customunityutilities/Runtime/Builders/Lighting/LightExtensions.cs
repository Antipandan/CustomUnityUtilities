using UnityEngine;
using UnityEngine.Rendering;

namespace CustomUtility
{
    public static class LightExtensions
    {
        /// <summary>
        /// Sets the area size of a Light instance using Vector2 values via <see cref="Light.areaSize" />.
        /// Allows you to control light spread programmatically, which is useful for spotlight management.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="areaSize">The new area size value (x = horizontal, y = vertical in degrees)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithAreaSize(this Light instance, Vector2 areaSize)
        {
            instance.areaSize = areaSize;
            return instance;
        }

        /// <summary>
        /// Sets the baking output of a Light instance using LightBakingOutput values via <see cref="Light.bakingOutput" />.
        /// Allows you to control light baking configuration programmatically, which is useful for real-time and baked rendering.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="bakingOutput">The new baking output value (None or Realtime)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithBakingOutput(this Light instance, LightBakingOutput bakingOutput)
        {
            instance.bakingOutput = bakingOutput;
            return instance;
        }

        /// <summary>
        /// Sets the bounce intensity of a Light instance using float values via <see cref="Light.bounceIntensity" />.
        /// Allows you to control secondary light emission programmatically, which is useful for soft lighting effects.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="intensity">The new bounce intensity value (0 = no bounce, 1 = full bounce)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithBounceIntensity(this Light instance, float intensity)
        {
            instance.bounceIntensity = intensity;
            return instance;
        }

        /// <summary>
        /// Sets the bounding sphere override of a Light instance using boolean values via <see cref="Light.useBoundingSphereOverride" />.
        /// Allows you to control custom bounds calculation programmatically, which is useful for shadow optimization.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="boundingSphereOverride">If true, bounding sphere is enabled; if false, it's disabled.</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithBoundingSphereOverride(this Light instance, bool boundingSphereOverride)
        {
            instance.useBoundingSphereOverride = boundingSphereOverride;
            return instance;
        }

        /// <summary>
        /// Sets the color of a Light instance using Color values via <see cref="Light.color" />.
        /// Allows you to define light color programmatically, which is useful for RGB lighting control.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="color">The new color value (RGBA)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithColor(this Light instance, Color color)
        {
            instance.color = color;
            return instance;
        }

        /// <summary>
        /// Sets the color temperature of a Light instance using float values via <see cref="Light.colorTemperature" />.
        /// Allows you to control light tint programmatically, which is useful for atmospheric rendering.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="colorTemperature">The new color temperature value (Kelvin scale)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithColorTemperature(this Light instance, float colorTemperature)
        {
            instance.colorTemperature = colorTemperature;
            return instance;
        }

        /// <summary>
        /// Sets the cookie texture of a Light instance using Texture values via <see cref="Light.cookie" />.
        /// Allows you to define light pattern programmatically, which is useful for artistic lighting effects.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="cookie">The new Texture or null to remove the cookie</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithCookie(this Light instance, Texture cookie)
        {
            instance.cookie = cookie;
            return instance;
        }

        /// <summary>
        /// Sets the cookie size of a Light instance using Vector2 values via <see cref="Light.cookieSize2D" />.
        /// Allows you to control pattern scale programmatically, which is useful for detail management.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="cookieSize">The new cookie size value (x = horizontal, y = vertical)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithCookieSize2D(this Light instance, Vector2 cookieSize)
        {
            instance.cookieSize2D = cookieSize;
            return instance;
        }

        /// <summary>
        /// Sets the culling mask of a Light instance using LayerMask values via <see cref="Light.cullingMask" />.
        /// Allows you to define visibility programmatically, which is useful for layer-based control.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="cullingMask">The new culling mask value (layer combination)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithCullingMask(this Light instance, LayerMask cullingMask)
        {
            instance.cullingMask = cullingMask;
            return instance;
        }

        /// <summary>
        /// Sets the enable spot reflection of a Light instance using boolean values via <see cref="Light.enableSpotReflector" />.
        /// Allows you to control specular reflections programmatically, which is useful for glossy surfaces rendering.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="enableSpotReflection">If true, spot reflection is enabled; if false, it's disabled.</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithEnableSpotReflection(this Light instance, bool enableSpotReflection)
        {
            instance.enableSpotReflector = enableSpotReflection;
            return instance;
        }

        /// <summary>
        /// Sets the flare on a Light instance using Flare values via <see cref="Light.flare" />.
        /// Allows you to define light lens effect programmatically, which is useful for cinematic effects.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="flare">The new Flare configuration (size, rotation, color, etc.)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithFlare(this Light instance, Flare flare)
        {
            instance.flare = flare;
            return instance;
        }

        /// <summary>
        /// Sets the force visible state of a Light instance using boolean values via <see cref="Light.forceVisible" />.
        /// Allows you to control visibility regardless of culling programmatically, which is useful for spotlight management.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="forceVisible">If true, light is forced visible; if false, it respects culling.</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithForceVisible(this Light instance, bool forceVisible)
        {
            instance.forceVisible = forceVisible;
            return instance;
        }

        /// <summary>
        /// Sets the inner spot angle of a Light instance using float values via <see cref="Light.innerSpotAngle" />.
        /// Allows you to control soft shadow edge programmatically, which is useful for smooth transition effects.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="innerSpotAngle">The new inner spot angle value (degrees)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithInnerSpotAngle(this Light instance, float innerSpotAngle)
        {
            instance.innerSpotAngle = innerSpotAngle;
            return instance;
        }

        /// <summary>
        /// Sets the intensity of a Light instance using float values via <see cref="Light.intensity" />.
        /// Allows you to control light brightness programmatically, which is useful for exposure management.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="intensity">The new intensity value (0 = off, higher = brighter)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithIntensity(this Light instance, float intensity)
        {
            instance.intensity = intensity;
            return instance;
        }

        /// <summary>
        /// Sets the layer shadow cull distances of a Light instance using float array values via <see cref="Light.layerShadowCullDistances" />.
        /// Allows you to control distance-based culling programmatically, which is useful for performance optimization.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="cullDistances">The new cull distances array or null to remove</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithLayerShadowCullDistances(this Light instance, float[] cullDistances)
        {
            instance.layerShadowCullDistances = cullDistances;
            return instance;
        }

        /// <summary>
        /// Sets the lightmap bake type of Light instance using LightmapBakeType values via <see cref="Light.lightmapBakeType" />.
        /// Allows you to control lightmap calculation programmatically, which is useful for texture baking workflow.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="bakeType">The new bake type value (None or Static)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithLightmapBakeType(this Light instance, LightmapBakeType bakeType)
        {
            #if UNITY_EDITOR
            instance.lightmapBakeType = bakeType;
            #endif
            return instance;
        }

        /// <summary>
        /// Sets the light shadow caster mode of a Light instance using LightShadowCasterMode values via <see cref="Light.lightShadowCasterMode" />.
        /// Allows you to control shadow casting behavior programmatically, which is useful for performance tuning.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="casterMode">The new caster mode value (On or Off)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithLightShadowCasterMode(this Light instance, LightShadowCasterMode casterMode)
        {
            instance.lightShadowCasterMode = casterMode;
            return instance;
        }

        /// <summary>
        /// Sets the light unit of a Light instance using LightUnit values via <see cref="Light.lightUnit" />.
        /// Allows you to define luminous output programmatically, which is useful for exposure calibration.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="lightUnit">The new light unit value (Lumen or LumenPerMeter)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithLightUnit(this Light instance, LightUnit lightUnit)
        {
            instance.lightUnit = lightUnit;
            return instance;
        }

        /// <summary>
        /// Sets the lux at distance of a Light instance using float values via <see cref="Light.luxAtDistance" />.
        /// Allows you to control illuminance at specific distance programmatically, which is useful for realistic lighting simulation.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="distance">The new distance value (meters)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithLuxAtDistance(this Light instance, float distance)
        {
            instance.luxAtDistance = distance;
            return instance;
        }

        /// <summary>
        /// Sets the range of a Light instance using float values via <see cref="Light.range" />.
        /// Allows you to control light reach programmatically, which is useful for visibility limits management.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="range">The new range value (meters)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithRange(this Light instance, float range)
        {
            instance.range = range;
            return instance;
        }

        /// <summary>
        /// Sets the rendering layer mask of a Light instance using RenderingLayerMask values via <see cref="Light.renderingLayerMask" />.
        /// Allows you to control which layers can be rendered by the light programmatically, which is useful for visibility management.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="renderingLayerMask">The new rendering layer mask value (layer combination)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithRenderingLayerMask(this Light instance, RenderingLayerMask renderingLayerMask)
        {
            instance.renderingLayerMask = renderingLayerMask;
            return instance;
        }

        /// <summary>
        /// Sets the render mode of a Light instance using LightRenderMode values via <see cref="Light.renderMode" />.
        /// Allows you to control rendering pipeline programmatically, which is useful for performance optimization.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="renderMode">The new render mode value (Auto or On/Off)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithRenderMode(this Light instance, LightRenderMode renderMode)
        {
            instance.renderMode = renderMode;
            return instance;
        }

        /// <summary>
        /// Sets the shadow angle of a Light instance using float values via <see cref="Light.shadowAngle" />.
        /// Allows you to control shadow softness programmatically, which is useful for cinematic effects.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="angle">The new shadow angle value (degrees)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithShadowAngle(this Light instance, float angle)
        {
            #if UNITY_EDITOR
            instance.shadowAngle = angle;
            #endif
            return instance;
        }

        /// <summary>
        /// Sets the shadow bias of a Light instance using float values via <see cref="Light.shadowBias" />.
        /// Allows you to control self-shadow prevention programmatically, which is useful for contact shadows management.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="shadowBias">The new shadow bias value (higher = less overlap)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithShadowBias(this Light instance, float shadowBias)
        {
            instance.shadowBias = shadowBias;
            return instance;
        }

        /// <summary>
        /// Sets the custom shadow resolution of a Light instance using int values via <see cref="Light.shadowCustomResolution" />.
        /// Allows you to control shadow detail programmatically, which is useful for performance-quality trade-off.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="shadowCustomResolution">The new custom resolution value (pixels)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithShadowCustomResolution(this Light instance, int shadowCustomResolution)
        {
            instance.shadowCustomResolution = shadowCustomResolution;
            return instance;
        }

        /// <summary>
        /// Sets the shadow matrix override of a Light instance using Matrix4x4 values via <see cref="Light.shadowMatrixOverride" />.
        /// Allows you to define custom shadow transform programmatically, which is useful for complex lighting scenarios.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="shadowMatrixOverride">The new projection matrix or null to remove</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithShadowMatrixOverride(this Light instance, Matrix4x4 shadowMatrixOverride)
        {
            instance.shadowMatrixOverride = shadowMatrixOverride;
            return instance;
        }

        /// <summary>
        /// Sets the shadow near plane distance of a Light instance using float values via <see cref="Light.shadowNearPlane" />.
        /// Allows you to control near clipping programmatically, which is useful for depth management.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="shadowNearPlane">The new near plane value (meters)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithShadowNearPlaneDistance(this Light instance, float shadowNearPlane)
        {
            instance.shadowNearPlane = shadowNearPlane;
            return instance;
        }

        /// <summary>
        /// Sets the shadow normal bias of a Light instance using float values via <see cref="Light.shadowNormalBias" />.
        /// Allows you to control contact shadow strength programmatically, which is useful for self-shadow management.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="bias">The new bias value (higher = less overlap)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithShadowNormalBias(this Light instance, float bias)
        {
            instance.shadowNormalBias = bias;
            return instance;
        }

        /// <summary>
        /// Sets the shadow resolution of a Light instance using LightShadowResolution values via <see cref="Light.shadowResolution" />.
        /// Allows you to control shadow quality programmatically, which is useful for visual clarity management.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="shadowResolution">The new resolution value (None or High/Medium)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithShadowResolution(this Light instance, LightShadowResolution shadowResolution)
        {
            instance.shadowResolution = shadowResolution;
            return instance;
        }

        /// <summary>
        /// Sets the shadows configuration of a Light instance using LightShadows values via <see cref="Light.shadows" />.
        /// Allows you to control shadow rendering programmatically, which is useful for performance optimization.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="shadows">The new shadows configuration (cast and receive settings)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithShadows(this Light instance, LightShadows shadows)
        {
            instance.shadows = shadows;
            return instance;
        }

        /// <summary>
        /// Sets the shadow strength of a Light instance using float values via <see cref="Light.shadowStrength" />.
        /// Allows you to control shadow intensity programmatically, which is useful for contrast management.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="shadowStrength">The new shadow strength value (0 = no shadows, 1 = full strength)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithShadowStrength(this Light instance, float shadowStrength)
        {
            instance.shadowStrength = shadowStrength;
            return instance;
        }

        /// <summary>
        /// Sets the shape radius of a Light instance using float values via <see cref="Light.shadowRadius" />.
        /// Allows you to control light spread programmatically, which is useful for area lighting management.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="shadowRadius">The new radius value (meters)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithShadowRadius(this Light instance, float shadowRadius)
        {
            #if UNITY_EDITOR
            instance.shadowRadius = shadowRadius;     
            #endif
            return instance;
        }

        /// <summary>
        /// Sets the spot angle of a Light instance using float values via <see cref="Light.spotAngle" />.
        /// Allows you to control beam width programmatically, which is useful for directional lighting management.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="spotAngle">The new spot angle value (degrees)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithSpotAngle(this Light instance, float spotAngle)
        {
            instance.spotAngle = spotAngle;
            return instance;
        }

        /// <summary>
        /// Sets the light type of Light instance using LightType values via <see cref="Light.type" />.
        /// Allows you to define emission mode programmatically, which is useful for rendering pipeline control.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="type">The new light type value (Directional or Point/Spot)</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithType(this Light instance, LightType type)
        {
            instance.type = type;
            return instance;
        }

        /// <summary>
        /// Sets the use bounding sphere override of a Light instance using boolean values via <see cref="Light.useBoundingSphereOverride" />.
        /// Allows you to control custom bounds calculation programmatically, which is useful for shadow optimization.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="useBoundingSphereOverride">If true, bounding sphere is enabled; if false, it's disabled.</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithUseBoundingSphereOverride(this Light instance, bool useBoundingSphereOverride)
        {
            instance.useBoundingSphereOverride = useBoundingSphereOverride;
            return instance;
        }

        /// <summary>
        /// Sets the use shadow matrix override of a Light instance using boolean values via <see cref="Light.useShadowMatrixOverride" />.
        /// Allows you to control custom shadow transform programmatically, which is useful for complex lighting scenarios.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="useShadowMatrixOverride">If true, shadow matrix override is enabled; if false, it's disabled.</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithUseShadowMatrixOverride(this Light instance, bool useShadowMatrixOverride)
        {
            instance.useShadowMatrixOverride = useShadowMatrixOverride;
            return instance;
        }

        /// <summary>
        /// Sets the use view frustum for shadow caster culling of a Light instance using boolean values via <see cref="Light.useViewFrustumForShadowCasterCull" />.
        /// Allows you to control view-based culling programmatically, which is useful for performance optimization.
        /// </summary>
        /// <param name="instance">The Light instance to modify</param>
        /// <param name="useViewFrustumForShadowCasterCulling">If true, frustum culling is used; if false, it's disabled.</param>
        /// <returns>The modified Light for fluent method chaining (builder pattern)</returns>
        public static Light WithUseFrustumForShadowCasterCulling(this Light instance, bool useViewFrustumForShadowCasterCulling)
        {
            instance.useViewFrustumForShadowCasterCull = useViewFrustumForShadowCasterCulling;
            return instance;
        }
    }
}