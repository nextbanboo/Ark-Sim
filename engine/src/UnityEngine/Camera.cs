using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class Camera : Behaviour
{
    public static CameraCallback onPreCull;
    public static CameraCallback onPreRender;
    public static CameraCallback onPostRender;

    public float nearClipPlane
    {
        [Rva(0x6e96c90)] [Visual] get { return default; }
        [Rva(0x6e97b80)] [Visual] set { }
    }
    public float farClipPlane
    {
        [Rva(0x6e96b00)] [Visual] get { return default; }
        [Rva(0x6e979c0)] [Visual] set { }
    }
    public float fieldOfView
    {
        [Rva(0x6e96b40)] [Visual] get { return default; }
        [Rva(0x6e97a10)] [Visual] set { }
    }
    public RenderingPath renderingPath
    {
        [Rva(0x6e97f40)] [Visual] set { }
    }
    public RenderingPath actualRenderingPath
    {
        [Rva(0x6e96770)] [Visual] get { return default; }
    }
    public bool allowHDR
    {
        [Rva(0x6e967f0)] [Visual] get { return default; }
        [Rva(0x6e97630)] [Visual] set { }
    }
    public bool allowMSAA
    {
        [Rva(0x6e96830)] [Visual] get { return default; }
        [Rva(0x6e97680)] [Visual] set { }
    }
    public bool scalableRT
    {
        [Rva(0x6e97040)] [Visual] get { return default; }
        [Rva(0x6e97f80)] [Visual] set { }
    }
    public bool depthCopy
    {
        [Rva(0x6e978e0)] [Visual] set { }
    }
    public bool preDepth
    {
        [Rva(0x6e96eb0)] [Visual] get { return default; }
        [Rva(0x6e97db0)] [Visual] set { }
    }
    public bool allowDynamicResolution
    {
        [Rva(0x6e967b0)] [Visual] get { return default; }
    }
    public bool forceIntoRenderTexture
    {
        [Rva(0x6e97a60)] [Visual] set { }
    }
    public float orthographicSize
    {
        [Rva(0x6e96d10)] [Visual] get { return default; }
        [Rva(0x6e97c70)] [Visual] set { }
    }
    public bool orthographic
    {
        [Rva(0x6e96d50)] [Visual] get { return default; }
        [Rva(0x6e97cc0)] [Visual] set { }
    }
    public TransparencySortMode transparencySortMode
    {
        [Rva(0x6e97420)] [Visual] get { return default; }
        [Rva(0x6e981e0)] [Visual] set { }
    }
    public Vector3 transparencySortAxis
    {
        [Rva(0x6e973d0)] [Visual] get { return default; }
        [Rva(0x6e98190)] [Visual] set { }
    }
    public float depth
    {
        [Rva(0x6e96a80)] [Visual] get { return default; }
        [Rva(0x6e97970)] [Visual] set { }
    }
    public float aspect
    {
        [Rva(0x6e96870)] [Visual] get { return default; }
        [Rva(0x6e976d0)] [Visual] set { }
    }
    public Vector3 velocity
    {
        [Rva(0x6e97530)] [Visual] get { return default; }
    }
    public int cullingMask
    {
        [Rva(0x6e969d0)] [Visual] get { return default; }
        [Rva(0x6e97800)] [Visual] set { }
    }
    public int eventMask
    {
        [Rva(0x6e96ac0)] [Visual] get { return default; }
    }
    public CameraType cameraType
    {
        [Rva(0x6e96950)] [Visual] get { return default; }
    }
    public bool useOcclusionCulling
    {
        [Rva(0x6e97460)] [Visual] get { return default; }
        [Rva(0x6e98270)] [Visual] set { }
    }
    public Matrix4x4 cullingMatrix
    {
        [Rva(0x6e97890)] [Visual] set { }
    }
    public Color backgroundColor
    {
        [Rva(0x6e96900)] [Visual] get { return default; }
        [Rva(0x6e97770)] [Visual] set { }
    }
    public CameraClearFlags clearFlags
    {
        [Rva(0x6e96990)] [Visual] get { return default; }
        [Rva(0x6e977c0)] [Visual] set { }
    }
    public DepthTextureMode depthTextureMode
    {
        [Rva(0x6e96a40)] [Visual] get { return default; }
        [Rva(0x6e97930)] [Visual] set { }
    }
    public bool usePhysicalProperties
    {
        [Rva(0x6e974a0)] [Visual] get { return default; }
        [Rva(0x6e982c0)] [Visual] set { }
    }
    public Vector2 sensorSize
    {
        [Rva(0x6e97150)] [Visual] get { return default; }
        [Rva(0x6e98020)] [Visual] set { }
    }
    public Vector2 lensShift
    {
        [Rva(0x6e96c10)] [Visual] get { return default; }
        [Rva(0x6e97b40)] [Visual] set { }
    }
    public GateFitMode gateFit
    {
        [Rva(0x6e96b80)] [Visual] get { return default; }
        [Rva(0x6e97ab0)] [Visual] set { }
    }
    public Rect rect
    {
        [Rva(0x6e96ff0)] [Visual] get { return default; }
        [Rva(0x6e97ef0)] [Visual] set { }
    }
    public Rect pixelRect
    {
        [Rva(0x6e96e20)] [Visual] get { return default; }
        [Rva(0x6e97d60)] [Visual] set { }
    }
    public int pixelWidth
    {
        [Rva(0x6e96e70)] [Visual] get { return default; }
    }
    public int pixelHeight
    {
        [Rva(0x6e96d90)] [Visual] get { return default; }
    }
    public int scaledPixelWidth
    {
        [Rva(0x6e970c0)] [Visual] get { return default; }
    }
    public int scaledPixelHeight
    {
        [Rva(0x6e97080)] [Visual] get { return default; }
    }
    public RenderTexture targetTexture
    {
        [Rva(0x6e97340)] [Visual] get { return default; }
        [Rva(0x6e980f0)] [Visual] set { }
    }
    public RenderTexture nonScalableTargetTexture
    {
        [Rva(0x6e96cd0)] [Visual] get { return default; }
    }
    public Vector2 targetResolusion
    {
        [Rva(0x6e972f0)] [Visual] get { return default; }
        [Rva(0x6e980b0)] [Visual] set { }
    }
    public RenderTexture activeTexture
    {
        [Rva(0x6e96730)] [Visual] get { return default; }
    }
    public int targetDisplay
    {
        [Rva(0x6e97260)] [Visual] get { return default; }
    }
    public Matrix4x4 worldToCameraMatrix
    {
        [Rva(0x6e975d0)] [Visual] get { return default; }
        [Rva(0x6e98360)] [Visual] set { }
    }
    public Matrix4x4 projectionMatrix
    {
        [Rva(0x6e96f40)] [Visual] get { return default; }
        [Rva(0x6e97e50)] [Visual] set { }
    }
    public Matrix4x4 nonJitteredProjectionMatrix
    {
        [Rva(0x6e97c20)] [Visual] set { }
    }
    public bool useJitteredProjectionMatrixForTransparentRendering
    {
        [Rva(0x6e98220)] [Visual] set { }
    }
    public static Camera main
    {
        [Rva(0x6e96c60)] [Visual] get { return default; }
    }
    public static Camera current
    {
        [Rva(0x6e96a10)] [Visual] get { return default; }
    }
    public bool stereoEnabled
    {
        [Rva(0x6e971e0)] [Visual] get { return default; }
    }
    public StereoTargetEyeMask stereoTargetEye
    {
        [Rva(0x6e97220)] [Visual] get { return default; }
    }
    public MonoOrStereoscopicEye stereoActiveEye
    {
        [Rva(0x6e971a0)] [Visual] get { return default; }
    }
    public static int allCamerasCount
    {
        [Rva(0x6e956d0)] [Visual] get { return default; }
    }
    [Rva(0x52c1c0)] [Visual] public Camera() { }
    [Rva(0x6e961a0)] [Visual] public void SetReplacementShader(Shader shader, string replacementTag) { }
    [Rva(0x6e95cb0)] [Visual] public void ResetProjectionMatrix() { }
    [Rva(0x6e954b0)] [Visual] public Matrix4x4 CalculateObliqueMatrix(Vector4 clipPlane) { return default; }
    [Rva(0x6e96550)] public Vector3 WorldToScreenPoint(Vector3 position, MonoOrStereoscopicEye eye) { return _ToScreen(position); }
    [Rva(0x6e966c0)] public Vector3 WorldToViewportPoint(Vector3 position, MonoOrStereoscopicEye eye) { return _ToViewport(position); }
    [Rva(0x6e963e0)] [Visual] public Vector3 ViewportToWorldPoint(Vector3 position, MonoOrStereoscopicEye eye) { return default; }
    [Rva(0x6e960a0)] [Visual] public Vector3 ScreenToWorldPoint(Vector3 position, MonoOrStereoscopicEye eye) { return default; }
    [Rva(0x6e964c0)] public Vector3 WorldToScreenPoint(Vector3 position) { return _ToScreen(position); }
    [Rva(0x6e96630)] public Vector3 WorldToViewportPoint(Vector3 position) { return _ToViewport(position); }
    [Rva(0x6e96350)] [Visual] public Vector3 ViewportToWorldPoint(Vector3 position) { return default; }
    [Rva(0x6e96110)] [Visual] public Vector3 ScreenToWorldPoint(Vector3 position) { return default; }
    [Rva(0x6e95fd0)] [Visual] public Vector3 ScreenToViewportPoint(Vector3 position) { return default; }
    [Rva(0x6e95f00)] [Visual] public Ray ScreenPointToRay(Vector2 pos, MonoOrStereoscopicEye eye) { return default; }
    [Rva(0x6e95e50)] [Visual] public Ray ScreenPointToRay(Vector3 pos, MonoOrStereoscopicEye eye) { return default; }
    [Rva(0x6e95da0)] [Visual] public Ray ScreenPointToRay(Vector3 pos) { return default; }
    [Rva(0x6e952a0)] [Visual] public void CalculateFrustumCornersInternal(Rect viewport, float z, MonoOrStereoscopicEye eye, Vector3[] outCorners) { }
    [Rva(0x6e95310)] [Visual] public void CalculateFrustumCorners(Rect viewport, float z, MonoOrStereoscopicEye eye, Vector3[] outCorners) { }
    [Rva(0x6e95880)] [Visual] public Matrix4x4 GetStereoNonJitteredProjectionMatrix(StereoscopicEye eye) { return default; }
    [Rva(0x6e95a00)] [Visual] public Matrix4x4 GetStereoViewMatrix(StereoscopicEye eye) { return default; }
    [Rva(0x6e95570)] [Visual] public void CopyStereoDeviceProjectionMatrixToNonJittered(StereoscopicEye eye) { }
    [Rva(0x6e95940)] [Visual] public Matrix4x4 GetStereoProjectionMatrix(StereoscopicEye eye) { return default; }
    [Rva(0x6e96250)] [Visual] public void SetStereoProjectionMatrix(StereoscopicEye eye, Matrix4x4 matrix) { }
    [Rva(0x6e95cf0)] [Visual] public void ResetStereoProjectionMatrices() { }
    [Rva(0x6e956d0)] [Visual] public static int GetAllCamerasCount() { return default; }
    [Rva(0x6e95700)] [Visual] public static int GetAllCamerasImpl(Camera[] cam) { return default; }
    [Rva(0x6e95740)] [Visual] public static int GetAllCameras(Camera[] cameras) { return default; }
    [Rva(0x6e95c70)] [Visual] public void Render() { }
    [Rva(0x6e95c10)] [Visual] public void RenderWithShader(Shader shader, string replacementTag) { }
    [Rva(0x6e962a0)] [Visual] public static void SetupCurrent(Camera cur) { }
    [Rva(0x6e95520)] [Visual] public void CopyFrom(Camera other) { }
    [Rva(0x6e95090)] [Visual] public void AddCommandBufferImpl(UnityEngine.Rendering.CameraEvent evt, UnityEngine.Rendering.CommandBuffer buffer) { }
    [Rva(0x6e95a70)] [Visual] public void RemoveCommandBufferImpl(UnityEngine.Rendering.CameraEvent evt, UnityEngine.Rendering.CommandBuffer buffer) { }
    [Rva(0x6e950e0)] [Visual] public void AddCommandBuffer(UnityEngine.Rendering.CameraEvent evt, UnityEngine.Rendering.CommandBuffer buffer) { }
    [Rva(0x6e95ac0)] [Visual] public void RemoveCommandBuffer(UnityEngine.Rendering.CameraEvent evt, UnityEngine.Rendering.CommandBuffer buffer) { }
    [Rva(0x6e95610)] [Visual] public static void FireOnPreCull(Camera cam) { }
    [Rva(0x6e95670)] [Visual] public static void FireOnPreRender(Camera cam) { }
    [Rva(0x6e955b0)] [Visual] public static void FireOnPostRender(Camera cam) { }

    public enum GateFitMode
    {
        Vertical = 1,
        Horizontal = 2,
        Fill = 3,
        Overscan = 4,
        None = 0,
    }

    public enum StereoscopicEye
    {
        Left = 0,
        Right = 1,
    }

    public enum MonoOrStereoscopicEye
    {
        Left = 0,
        Right = 1,
        Mono = 2,
    }

    public delegate void CameraCallback(Camera cam);
}
