using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class RenderTexture : Texture
{
    public override int width
    {
        [Rva(0x6eb2510)] [Visual] get { return default; }
        [Rva(0x6eb27d0)] [Visual] set { }
    }
    public override int height
    {
        [Rva(0x6eb2410)] [Visual] get { return default; }
        [Rva(0x6eb26b0)] [Visual] set { }
    }
    public override UnityEngine.Rendering.TextureDimension dimension
    {
        [Rva(0x6eb2260)] [Visual] get { return default; }
        [Rva(0x6eb25e0)] [Visual] set { }
    }
    public UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat
    {
        [Rva(0x6eb23d0)] [Visual] get { return default; }
        [Rva(0x6eb2670)] [Visual] set { }
    }
    public bool useMipMap
    {
        [Rva(0x6eb2740)] [Visual] set { }
    }
    public bool sRGB
    {
        [Rva(0x6eb2450)] [Visual] get { return default; }
    }
    public RenderTextureFormat format
    {
        [Rva(0x6eb22e0)] [Visual] get { return default; }
    }
    public UnityEngine.Experimental.Rendering.GraphicsFormat depthStencilFormat
    {
        [Rva(0x6eb25a0)] [Visual] set { }
    }
    public bool autoGenerateMips
    {
        [Rva(0x6eb2550)] [Visual] set { }
    }
    public int volumeDepth
    {
        [Rva(0x6eb24d0)] [Visual] get { return default; }
        [Rva(0x6eb2790)] [Visual] set { }
    }
    public bool enableRandomWrite
    {
        [Rva(0x6eb22a0)] [Visual] get { return default; }
        [Rva(0x6eb2620)] [Visual] set { }
    }
    public bool useDynamicScale
    {
        [Rva(0x6eb2490)] [Visual] get { return default; }
        [Rva(0x6eb26f0)] [Visual] set { }
    }
    public bool isPowerOfTwo
    {
        [Rva(0x527f60)] [Visual] set { }
    }
    public static RenderTexture active
    {
        [Rva(0x6eaf500)] [Visual] get { return default; }
        [Rva(0x6eb0a30)] [Visual] set { }
    }
    public RenderBuffer colorBuffer
    {
        [Rva(0x6eb20d0)] [Visual] get { return default; }
    }
    public RenderBuffer depthBuffer
    {
        [Rva(0x6eb2130)] [Visual] get { return default; }
    }
    public int depth
    {
        [Rva(0x6eb2190)] [Visual] get { return default; }
    }
    public RenderTextureDescriptor descriptor
    {
        [Rva(0x6eb21d0)] [Visual] get { return default; }
    }
    [Rva(0x6eaf500)] [Visual] public static RenderTexture GetActive() { return default; }
    [Rva(0x6eb0a30)] [Visual] public static void SetActive(RenderTexture rt) { }
    [Rva(0x6eaf580)] [Visual] public RenderBuffer GetColorBuffer() { return default; }
    [Rva(0x6eaf830)] [Visual] public RenderBuffer GetDepthBuffer() { return default; }
    [Rva(0x6eb0a70)] [Visual] public void SetMipMapCount(int count) { }
    [Rva(0x6eaf4a0)] [Visual] public void DiscardContents(bool discardColor, bool discardDepth) { }
    [Rva(0x6eb0970)] [Visual] public void MarkRestoreExpected() { }
    [Rva(0x6eaf460)] [Visual] public void DiscardContents() { }
    [Rva(0x6eaf420)] [Visual] public bool Create() { return default; }
    [Rva(0x6eb09f0)] [Visual] public void Release() { }
    [Rva(0x6eb0930)] [Visual] public bool IsCreated() { return default; }
    [Rva(0x6eb0b50)] [Visual] public void SetSRGBReadWrite(bool srgb) { }
    [Rva(0x6eb08f0)] [Visual] public static void Internal_Create(RenderTexture rt) { }
    [Rva(0x6eb0b00)] [Visual] public void SetRenderTextureDescriptor(RenderTextureDescriptor desc) { }
    [Rva(0x6eaf9e0)] [Visual] public RenderTextureDescriptor GetDescriptor() { return default; }
    [Rva(0x6eafb80)] [Visual] public static RenderTexture GetTemporary_Internal(RenderTextureDescriptor desc) { return default; }
    [Rva(0x6eb09b0)] [Visual] public static void ReleaseTemporary(RenderTexture temp) { }
    [Rva(0x6eb1ca0)] [Visual] public RenderTexture() { }
    [Rva(0x6eb14a0)] [Visual] public RenderTexture(RenderTextureDescriptor desc) { }
    [Rva(0x6eb1e90)] [Visual] public RenderTexture(RenderTexture textureToCopy) { }
    [Rva(0x6eb1ba0)] [Visual] public RenderTexture(int width, int height, int depth, UnityEngine.Experimental.Rendering.DefaultFormat format) { }
    [Rva(0x6eb11d0)] [Visual] public RenderTexture(int width, int height, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat format) { }
    [Rva(0x6eb1820)] [Visual] public RenderTexture(int width, int height, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat format, int mipCount) { }
    [Rva(0x6eb1270)] [Visual] public RenderTexture(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat, UnityEngine.Experimental.Rendering.GraphicsFormat depthStencilFormat, int mipCount) { }
    [Rva(0x6eb1df0)] [Visual] public RenderTexture(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat, UnityEngine.Experimental.Rendering.GraphicsFormat depthStencilFormat) { }
    [Rva(0x6eb1ac0)] [Visual] public RenderTexture(int width, int height, int depth, RenderTextureFormat format, RenderTextureReadWrite readWrite) { }
    [Rva(0x6eb1700)] [Visual] public RenderTexture(int width, int height, int depth, RenderTextureFormat format) { }
    [Rva(0x6eb15e0)] [Visual] public RenderTexture(int width, int height, int depth) { }
    [Rva(0x6eb1d20)] [Visual] public RenderTexture(int width, int height, int depth, RenderTextureFormat format, int mipCount) { }
    [Rva(0x6eb0710)] [Visual] public void Initialize(int width, int height, int depth, RenderTextureFormat format, RenderTextureReadWrite readWrite, int mipCount) { }
    [Rva(0x6eaf910)] [Visual] public static UnityEngine.Experimental.Rendering.GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat) { return default; }
    [Rva(0x6eaf900)] [Visual] public static UnityEngine.Experimental.Rendering.GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, RenderTextureFormat format) { return default; }
    [Rva(0x6eaf900)] [Visual] public static UnityEngine.Experimental.Rendering.GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, UnityEngine.Experimental.Rendering.DefaultFormat format) { return default; }
    [Rva(0x6eaf880)] [Visual] public static UnityEngine.Experimental.Rendering.GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, bool requestedShadowMap) { return default; }
    [Rva(0x6eb0ba0)] [Visual] public static void ValidateRenderTextureDesc(RenderTextureDescriptor desc) { }
    [Rva(0x6eaf780)] [Visual] public static UnityEngine.Experimental.Rendering.GraphicsFormat GetDefaultColorFormat(UnityEngine.Experimental.Rendering.DefaultFormat format) { return default; }
    [Rva(0x6eaf7b0)] [Visual] public static UnityEngine.Experimental.Rendering.GraphicsFormat GetDefaultDepthStencilFormat(UnityEngine.Experimental.Rendering.DefaultFormat format, int depth) { return default; }
    [Rva(0x6eaf5d0)] [Visual] public static UnityEngine.Experimental.Rendering.GraphicsFormat GetCompatibleFormat(RenderTextureFormat renderTextureFormat, RenderTextureReadWrite readWrite) { return default; }
    [Rva(0x6eb03c0)] [Visual] public static RenderTexture GetTemporary(RenderTextureDescriptor desc) { return default; }
    [Rva(0x6eafa40)] [Visual] public static RenderTexture GetTemporaryImpl(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat depthStencilFormat, UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat, int antiAliasing, RenderTextureMemoryless memorylessMode, VRTextureUsage vrUsage, bool useDynamicScale) { return default; }
    [Rva(0x6eb05b0)] [Visual] public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, RenderTextureMemoryless memorylessMode, VRTextureUsage vrUsage, bool useDynamicScale) { return default; }
    [Rva(0x6eaffc0)] [Visual] public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, RenderTextureMemoryless memorylessMode, VRTextureUsage vrUsage) { return default; }
    [Rva(0x6eafd10)] [Visual] public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, RenderTextureMemoryless memorylessMode) { return default; }
    [Rva(0x6eb0120)] [Visual] public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing) { return default; }
    [Rva(0x6eb0270)] [Visual] public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite) { return default; }
    [Rva(0x6eb0460)] [Visual] public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format) { return default; }
    [Rva(0x6eafbc0)] [Visual] public static RenderTexture GetTemporary(int width, int height, int depthBuffer) { return default; }
    [Rva(0x6eafe70)] [Visual] public static RenderTexture GetTemporary(int width, int height) { return default; }
}
