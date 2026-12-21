using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace CustomUtility
{
    public static class CameraExtensions
    {
        /// <summary>
        /// Sets the dynamic resolution allowance of a Camera instance using boolean values via <see cref="Camera.allowDynamicResolution" />.
        /// Allows you to control rendering quality programmatically, which is useful for adaptive resolution management.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="allowDynamicResolution">If true, dynamic resolution scaling is enabled; if false, it's disabled.</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithAllowDynamicResolution(this Camera instance, bool allowDynamicResolution)
        {
            instance.allowDynamicResolution = allowDynamicResolution;
            return instance;
        }

        /// <summary>
        /// Sets the HDR rendering allowance of a Camera instance using boolean values via <see cref="Camera.allowHDR" />.
        /// Allows you to control high dynamic range rendering programmatically, which is useful for realistic lighting simulation.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="allowHdr">If true, HDR rendering is enabled; if false, it's disabled.</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithAllowHDR(this Camera instance, bool allowHdr)
        {
            instance.allowHDR = allowHdr;
            return instance;
        }

        /// <summary>
        /// Sets the multi-sample antialiasing allowance of a Camera instance using boolean values via <see cref="Camera.allowMSAA" />.
        /// Allows you to control antialiasing quality programmatically, which is useful for visual polish optimization.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="allowMSAA">If true, MSAA is enabled; if false, it's disabled.</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithAllowMSAA(this Camera instance, bool allowMSAA)
        {
            instance.allowMSAA = allowMSAA;
            return instance;
        }

        /// <summary>
        /// Sets the anamorphic lens effect of a Camera instance using float values via <see cref="Camera.anamorphism" />.
        /// Allows you to control cinematic blur programmatically, which is useful for film-like visual effects.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="anamorphism">The new anamorphic strength value (higher = more distortion)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithAnamorphism(this Camera instance, float anamorphism)
        {
            instance.anamorphism = anamorphism;
            return instance;
        }

        /// <summary>
        /// Sets the camera aperture size of a Camera instance using float values via <see cref="Camera.aperture" />.
        /// Allows you to control depth of field programmatically, which is useful for realistic optical effects.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="aperture">The new aperture size value (mm diameter)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithAperture(this Camera instance, float aperture)
        {
            instance.aperture = aperture;
            return instance;
        }

        /// <summary>
        /// Sets the aspect ratio of a Camera instance using float values via <see cref="Camera.aspect" />.
        /// Allows you to define screen shape programmatically, which is useful for cinematic composition control.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="aspect">The new aspect ratio value (width divided by height)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithAspect(this Camera instance, float aspect)
        {
            instance.aspect = aspect;
            return instance;
        }

        /// <summary>
        /// Sets the background color of a Camera instance using Color values via <see cref="Camera.backgroundColor" />.
        /// Allows you to define scene tint programmatically, which is useful for visual atmosphere control.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="color">The new background color value (RGBA)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithBackgroundColor(this Camera instance, Color color)
        {
            instance.backgroundColor = color;
            return instance;
        }

        /// <summary>
        /// Sets the barrel clipping amount of a Camera instance using float values via <see cref="Camera.barrelClipping" />.
        /// Allows you to control lens distortion programmatically, which is useful for creative visual effects.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="barrelClipping">The new clipping amount value (higher = more distortion)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithBarrelClipping(this Camera instance, float barrelClipping)
        {
            instance.barrelClipping = barrelClipping;
            return instance;
        }

        /// <summary>
        /// Sets the number of optical blades in a Camera instance using int values via <see cref="Camera.bladeCount" />.
        /// Allows you to control aperture shape programmatically, which is useful for bokeh quality management.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="bladeCount">The new number of blades value (affects blur shape)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithBladeCount(this Camera instance, int bladeCount)
        {
            instance.bladeCount = bladeCount;
            return instance;
        }

        /// <summary>
        /// Sets the camera type of Camera instance using CameraType enum values via <see cref="Camera.cameraType" />.
        /// Allows you to define projection model programmatically, which is useful for realistic perspective control.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="cameraType">The new camera type value (Perspective or Orthographic)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithCameraType(this Camera instance, CameraType cameraType)
        {
            instance.cameraType = cameraType;
            return instance;
        }

        /// <summary>
        /// Sets the clear flags of a Camera instance using CameraClearFlags enum values via <see cref="Camera.clearFlags" />.
        /// Allows you to control screen clearing behavior programmatically, which is useful for post-processing pipeline management.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="cameraClearFlags">The new clear flags configuration (color, depth, stencil)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithClearFlags(this Camera instance, CameraClearFlags cameraClearFlags)
        {
            instance.clearFlags = cameraClearFlags;
            return instance;
        }

        /// <summary>
        /// Sets the stencil clearing after lighting pass option of a Camera instance using boolean values via <see cref="Camera.clearStencilAfterLightingPass" />.
        /// Allows you to control depth/stencil buffer management programmatically, which is useful for compositing operations.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="clearStencilAfterLightingPass">If true, stencil clearing is performed; if false, it's disabled.</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithClearStencilAfterLightingPass(this Camera instance, bool clearStencilAfterLightingPass)
        {
            instance.clearStencilAfterLightingPass = clearStencilAfterLightingPass;
            return instance;
        }

        /// <summary>
        /// Sets the culling mask of a Camera instance using LayerMask values via <see cref="Camera.cullingMask" />.
        /// Allows you to define what objects can be seen programmatically, which is useful for object layer management.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="cullingMask">The new culling mask value (layer combination)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithCullingMask(this Camera instance, LayerMask cullingMask)
        {
            instance.cullingMask = cullingMask;
            return instance;
        }

        /// <summary>
        /// Sets the curvature of a Camera instance using Vector2 values via <see cref="Camera.curvature" />.
        /// Allows you to control field-of-view distortion programmatically, which is useful for creative visual effects.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="curvature">The new curvature value (x = horizontal, y = vertical)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithCurvature(this Camera instance, Vector2 curvature)
        {
            instance.curvature = curvature;
            return instance;
        }

        /// <summary>
        /// Sets the depth scale of a Camera instance using float values via <see cref="Camera.depth" />.
        /// Allows you to control depth buffer scaling programmatically, which is useful for multi-pass rendering control.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="depth">The new depth value (affects rendering precision)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithDepth(this Camera instance, float depth)
        {
            instance.depth = depth;
            return instance;
        }

        /// <summary>
        /// Sets the depth texture mode of a Camera instance using DepthTextureMode enum values via <see cref="Camera.depthTextureMode" />.
        /// Allows you to control depth buffer usage programmatically, which is useful for post-processing integration.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="depthTextureMode">The new depth mode value (None or Automatic)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithDepthTexture(this Camera instance, DepthTextureMode depthTextureMode)
        {
            instance.depthTextureMode = depthTextureMode;
            return instance;
        }

        /// <summary>
        /// Sets the event mask of a Camera instance using LayerMask values via <see cref="Camera.eventMask" />.
        /// Allows you to define input events programmatically, which is useful for game control configuration.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="eventMask">The new event mask value (layer combination)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithEventMask(this Camera instance, LayerMask eventMask)
        {
            instance.eventMask = eventMask;
            return instance;
        }

        /// <summary>
        /// Sets the far clip plane of a Camera instance using float values via <see cref="Camera.farClipPlane" />.
        /// Allows you to define rendering range programmatically, which is useful for visual occlusion control.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="farClipPlane">The new far clip plane value (meters from camera)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithFarClipPlane(this Camera instance, float farClipPlane)
        {
            instance.farClipPlane = farClipPlane;
            return instance;
        }

        /// <summary>
        /// Sets the field of view of a Camera instance using float values via <see cref="Camera.fieldOfView" />.
        /// Allows you to control camera angle programmatically, which is useful for cinematic composition control.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="fieldOfView">The new field of view value (degrees)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithFieldOfView(this Camera instance, float fieldOfView)
        {
            instance.fieldOfView = fieldOfView;
            return instance;
        }

        /// <summary>
        /// Sets the focal length of a Camera instance using float values via <see cref="Camera.focalLength" />.
        /// Allows you to define lens characteristics programmatically, which is useful for optical effects simulation.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="focalLength">The new focal length value (mm)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithFocalLength(this Camera instance, float focalLength)
        {
            instance.focalLength = focalLength;
            return instance;
        }

        /// <summary>
        /// Sets the focus distance of a Camera instance using float values via <see cref="Camera.focusDistance" />.
        /// Allows you to control depth-of-field programmatically, which is useful for visual emphasis management.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="focusDistance">The new focus distance value (meters from camera)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithFocusDistance(this Camera instance, float focusDistance)
        {
            instance.focusDistance = focusDistance;
            return instance;
        }

        /// <summary>
        /// Sets the force into render texture option of a Camera instance using boolean values via <see cref="Camera.forceIntoRenderTexture" />.
        /// Allows you to control rendering target programmatically, which is useful for compositing operations.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="forceIntoRenderTexture">If true, render texture is forced; if false, it's disabled.</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithForceIntoRenderTexture(this Camera instance, bool forceIntoRenderTexture)
        {
            instance.forceIntoRenderTexture = forceIntoRenderTexture;
            return instance;
        }

        /// <summary>
        /// Sets the gate fit mode of a Camera instance using Camera.GateFitMode enum values via <see cref="Camera.gateFit" />.
        /// Allows you to control viewport adjustment programmatically, which is useful for aspect ratio management.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="gateFit">The new gate fit mode value (None or Fill)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithGateFit(this Camera instance, Camera.GateFitMode gateFit)
        {
            instance.gateFit = gateFit;
            return instance;
        }

        /// <summary>
        /// Sets the ISO value of a Camera instance using int values via <see cref="Camera.iso" />.
        /// Allows you to control light sensitivity programmatically, which is useful for exposure management.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="iso">The new ISO value (light sensitivity level)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithIso(this Camera instance, int iso)
        {
            instance.iso = iso;
            return instance;
        }

        /// <summary>
        /// Sets the layer culling distances of a Camera instance using float array values via <see cref="Camera.layerCullDistances" />.
        /// Allows you to control culling optimization programmatically, which is useful for performance tuning.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="layerCullDistances">The new layer distances array or null to remove</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithLayerCullDistances(this Camera instance, float[] layerCullDistances)
        {
            instance.layerCullDistances = layerCullDistances;
            return instance;
        }

        /// <summary>
        /// Sets the spherical culling option of a Camera instance using boolean values via <see cref="Camera.layerCullSpherical" />.
        /// Allows you to control distance-based culling programmatically, which is useful for performance optimization.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="layerCullSpherical">If true, spherical culling is enabled; if false, it's disabled.</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithLayerCullSpherical(this Camera instance, bool layerCullSpherical)
        {
            instance.layerCullSpherical = layerCullSpherical;
            return instance;
        }

        /// <summary>
        /// Sets the lens shift of a Camera instance using Vector2 values via <see cref="Camera.lensShift" />.
        /// Allows you to control camera offset programmatically, which is useful for dynamic positioning.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="lensShift">The new lens shift value (x = horizontal, y = vertical)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithLensShift(this Camera instance, Vector2 lensShift)
        {
            instance.lensShift = lensShift;
            return instance;
        }

        /// <summary>
        /// Sets the near clip plane of a Camera instance using float values via <see cref="Camera.nearClipPlane" />.
        /// Allows you to define rendering near distance programmatically, which is useful for visual depth control.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="nearClipPlane">The new near clip plane value (meters from camera)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithNearClipPlane(this Camera instance, float nearClipPlane)
        {
            instance.nearClipPlane = nearClipPlane;
            return instance;
        }

        /// <summary>
        /// Sets the non-jittered projection matrix option of a Camera instance using Matrix4x4 values via <see cref="Camera.nonJitteredProjectionMatrix" />.
        /// Allows you to control projection precision programmatically, which is useful for visual stability management.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="nonJitteredProjectionMatrix">The new projection matrix or null to remove</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithNonJitteredProjectionMatrix(this Camera instance, Matrix4x4 nonJitteredProjectionMatrix)
        {
            instance.nonJitteredProjectionMatrix = nonJitteredProjectionMatrix;
            return instance;
        }

        /// <summary>
        /// Sets the opaque sort mode of a Camera instance using OpaqueSortMode enum values via <see cref="Camera.opaqueSortMode" />.
        /// Allows you to control rendering order programmatically, which is useful for visual layer management.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="opaqueSortMode">The new sort mode value (Off or On)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithOpaqueSortMode(this Camera instance, OpaqueSortMode opaqueSortMode)
        {
            instance.opaqueSortMode = opaqueSortMode;
            return instance;
        }

        /// <summary>
        /// Sets the orthographic flag of a Camera instance using boolean values via <see cref="Camera.orthographic" />.
        /// Allows you to define projection type programmatically, which is useful for technical drawing control.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="orthographic">If true, orthographic mode is enabled; if false, it's perspective.</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithOrthographic(this Camera instance, bool orthographic)
        {
            instance.orthographic = orthographic;
            return instance;
        }

        /// <summary>
        /// Sets the orthographic size of a Camera instance using float values via <see cref="Camera.orthographicSize" />.
        /// Allows you to define screen scale programmatically, which is useful for view control in orthographic mode.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="orthographicSize">The new orthographic size value (meters)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithOrthographicSize(this Camera instance, float orthographicSize)
        {
            instance.orthographicSize = orthographicSize;
            return instance;
        }

        /// <summary>
        /// Sets the override scene culling mask of a Camera instance using ulong values via <see cref="Camera.overrideSceneCullingMask" />.
        /// Allows you to define custom occlusion programmatically, which is useful for render graph control.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="overrideSceneCullingMask">The new culling mask value (scene visibility)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithOverrideSceneCullingMask(this Camera instance, ulong overrideSceneCullingMask)
        {
            instance.overrideSceneCullingMask = overrideSceneCullingMask;
            return instance;
        }

        /// <summary>
        /// Sets the pixel rect of a Camera instance using Rect values via <see cref="Camera.pixelRect" />.
        /// Allows you to define viewport programmatically, which is useful for screen coordinate control.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="pixelRect">The new pixel rect value (x, y, width, height)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithPixelRect(this Camera instance, Rect pixelRect)
        {
            instance.pixelRect = pixelRect;
            return instance;
        }

        /// <summary>
        /// Sets the projection matrix of a Camera instance using Matrix4x4 values via <see cref="Camera.projectionMatrix" />.
        /// Allows you to define camera transform programmatically, which is useful for custom view projections.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="projectionMatrix">The new projection matrix or null to remove</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithProjectionMatrix(this Camera instance, Matrix4x4 projectionMatrix)
        {
            instance.projectionMatrix = projectionMatrix;
            return instance;
        }

        /// <summary>
        /// Sets the rect of a Camera instance using Rect values via <see cref="Camera.rect" />.
        /// Allows you to define viewport programmatically, which is useful for screen coordinate control.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="rect">The new rect value (x, y, width, height)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithRect(this Camera instance, Rect rect)
        {
            instance.rect = rect;
            return instance;
        }

        /// <summary>
        /// Sets the render clouds in scene view option of a Camera instance using boolean values via <see cref="Camera.renderCloudsInSceneView" />.
        /// Allows you to control post-compositing programmatically, which is useful for atmospheric effects.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="renderCloudsInSceneView">If true, clouds are rendered; if false, it's disabled.</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithRenderCloudsInSceneView(this Camera instance, bool renderCloudsInSceneView)
        {
            instance.renderCloudsInSceneView = renderCloudsInSceneView;
            return instance;
        }

        /// <summary>
        /// Sets the assigned scene of a Camera instance using Scene reference via <see cref="Camera.scene" />.
        /// Allows you to define rendering target programmatically, which is useful for multi-scene management.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="scene">The new Scene to use or null to remove the scene</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithScene(this Camera instance, Scene scene)
        {
            instance.scene = scene;
            return instance;
        }

        /// <summary>
        /// Sets the sensor size of a Camera instance using Vector2 values via <see cref="Camera.sensorSize" />.
        /// Allows you to define field of view programmatically, which is useful for realistic camera simulation.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="sensorSize">The new sensor size value (x = width, y = height in mm)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithSensorSize(this Camera instance, Vector2 sensorSize)
        {
            instance.sensorSize = sensorSize;
            return instance;
        }

        /// <summary>
        /// Sets the shutter speed of a Camera instance using float values via <see cref="Camera.shutterSpeed" />.
        /// Allows you to control exposure time programmatically, which is useful for photographic simulation.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="shutterSpeed">The new shutter speed value (seconds)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithShutterSpeed(this Camera instance, float shutterSpeed)
        {
            instance.shutterSpeed = shutterSpeed;
            return instance;
        }

        /// <summary>
        /// Sets the stereo separation of a Camera instance using float values via <see cref="Camera.stereoSeparation" />.
        /// Allows you to control parallax distance programmatically, which is useful for 3D rendering simulation.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="stereoSeparation">The new stereo separation value (meters)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithStereoSeparation(this Camera instance, float stereoSeparation)
        {
            instance.stereoSeparation = stereoSeparation;
            return instance;
        }

        /// <summary>
        /// Sets the stereo target eye of a Camera instance using StereoTargetEyeMask enum values via <see cref="Camera.stereoTargetEye" />.
        /// Allows you to control multi-view configuration programmatically, which is useful for 3D viewing simulation.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="stereoTargetEye">The new target eye mode value (None or Left/Right)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithStereoTargetEye(this Camera instance, StereoTargetEyeMask stereoTargetEye)
        {
            instance.stereoTargetEye = stereoTargetEye;
            return instance;
        }

        /// <summary>
        /// Sets the target display of a Camera instance using int values via <see cref="Camera.targetDisplay" />.
        /// Allows you to control rendering output programmatically, which is useful for monitor selection.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="targetDisplay">The new target display value (screen identifier)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithTargetDisplay(this Camera instance, int targetDisplay)
        {
            instance.targetDisplay = targetDisplay;
            return instance;
        }

        /// <summary>
        /// Sets the target texture of a Camera instance using RenderTexture reference via <see cref="Camera.targetTexture" />.
        /// Allows you to define render target programmatically, which is useful for post-processing pipeline control.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="targetTexture">The new RenderTexture to use or null to remove the texture</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithTargetTexture(this Camera instance, RenderTexture targetTexture)
        {
            instance.targetTexture = targetTexture;
            return instance;
        }

        /// <summary>
        /// Sets the transparency sort axis of a Camera instance using Vector3 values via <see cref="Camera.transparencySortAxis" />.
        /// Allows you to control sorting direction programmatically, which is useful for depth-based rendering.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="transparencySortAxis">The new sort axis value (x, y, z vector)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithTransparencySortAxis(this Camera instance, Vector3 transparencySortAxis)
        {
            instance.transparencySortAxis = transparencySortAxis;
            return instance;
        }

        /// <summary>
        /// Sets the transparency sort mode of a Camera instance using TransparencySortMode enum values via <see cref="Camera.transparencySortMode" />.
        /// Allows you to control object ordering programmatically, which is useful for visual layer management.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="transparencySortMode">The new sort mode value (Off or On)</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithTransparencySortMode(this Camera instance, TransparencySortMode transparencySortMode)
        {
            instance.transparencySortMode = transparencySortMode;
            return instance;
        }

        /// <summary>
        /// Sets the occlusion culling option of a Camera instance using boolean values via <see cref="Camera.useOcclusionCulling" />.
        /// Allows you to control visibility calculation programmatically, which is useful for performance optimization.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="useOcclusionCulling">If true, occlusion culling is enabled; if false, it's disabled.</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithUseOcclusionCulling(this Camera instance, bool useOcclusionCulling)
        {
            instance.useOcclusionCulling = useOcclusionCulling;
            return instance;
        }

        /// <summary>
        /// Sets the physical properties option of a Camera instance using boolean values via <see cref="Camera.usePhysicalProperties" />.
        /// Allows you to control realistic rendering programmatically, which is useful for optical simulation.
        /// </summary>
        /// <param name="instance">The Camera instance to modify</param>
        /// <param name="usePhysicalProperties">If true, physical properties are enabled; if false, they're disabled.</param>
        /// <returns>The modified Camera for fluent method chaining (builder pattern)</returns>
        public static Camera WithUsePhysicalProperties(this Camera instance, bool usePhysicalProperties)
        {
            instance.usePhysicalProperties = usePhysicalProperties;
            return instance;
        }
    }
}