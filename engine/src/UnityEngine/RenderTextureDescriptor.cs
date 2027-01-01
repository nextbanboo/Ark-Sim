using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct RenderTextureDescriptor
{
    public UnityEngine.Experimental.Rendering.GraphicsFormat _graphicsFormat;
    public UnityEngine.Experimental.Rendering.GraphicsFormat _stencilFormat_k__BackingField;
    public RenderTextureCreationFlags _flags;

    public int width { get; set; }
    public int height { get; set; }
    public int msaaSamples { get; set; }
    public int volumeDepth { get; set; }
    public int mipCount { get; set; }
    public UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat
    {
        [Rva(0x5dbabe0)] [Visual] get { return default; }
        [Rva(0x6ec62a0)] [Visual] set { }
    }
    public UnityEngine.Experimental.Rendering.GraphicsFormat depthStencilFormat { get; set; }
    public RenderTextureFormat colorFormat
    {
        [Rva(0x6ec6000)] [Visual] get { return default; }
        [Rva(0x6ec6170)] [Visual] set { }
    }
    public bool sRGB
    {
        [Rva(0x6ec60d0)] [Visual] get { return default; }
        [Rva(0x6ec6360)] [Visual] set { }
    }
    public int depthBufferBits
    {
        [Rva(0x6ec6070)] [Visual] get { return default; }
        [Rva(0x6ec6250)] [Visual] set { }
    }
    public UnityEngine.Rendering.TextureDimension dimension { get; set; }
    public UnityEngine.Rendering.ShadowSamplingMode shadowSamplingMode { get; set; }
    public VRTextureUsage vrUsage { get; set; }
    public RenderTextureMemoryless memoryless { get; set; }
    public bool useMipMap
    {
        [Rva(0x6ec6120)] [Visual] get { return default; }
        [Rva(0x6ec6440)] [Visual] set { }
    }
    public bool autoGenerateMips
    {
        [Rva(0x6ec5ff0)] [Visual] get { return default; }
        [Rva(0x6ec6130)] [Visual] set { }
    }
    public bool enableRandomWrite
    {
        [Rva(0x6ec60c0)] [Visual] get { return default; }
        [Rva(0x6ec6280)] [Visual] set { }
    }
    public bool bindMS
    {
        [Rva(0x6ec6150)] [Visual] set { }
    }
    public bool createdFromScript
    {
        [Rva(0x6ec6230)] [Visual] set { }
    }
    public bool useDynamicScale
    {
        [Rva(0x6ec6420)] [Visual] set { }
    }
    [Rva(0x6ec5c50)] [Visual] public RenderTextureDescriptor(int width, int height) : this() { }
    [Rva(0x6ec5df0)] [Visual] public RenderTextureDescriptor(int width, int height, RenderTextureFormat colorFormat) : this() { }
    [Rva(0x6ec5f40)] [Visual] public RenderTextureDescriptor(int width, int height, RenderTextureFormat colorFormat, int depthBufferBits) : this() { }
    [Rva(0x6ec5d50)] [Visual] public RenderTextureDescriptor(int width, int height, RenderTextureFormat colorFormat, int depthBufferBits, int mipCount) : this() { }
    [Rva(0x6ec5e10)] [Visual] public RenderTextureDescriptor(int width, int height, RenderTextureFormat colorFormat, int depthBufferBits, int mipCount, RenderTextureReadWrite readWrite) : this() { }
    [Rva(0x6ec5c70)] [Visual] public RenderTextureDescriptor(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat, UnityEngine.Experimental.Rendering.GraphicsFormat depthStencilFormat) : this() { }
    [Rva(0x6ec5d80)] [Visual] public RenderTextureDescriptor(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat, UnityEngine.Experimental.Rendering.GraphicsFormat depthStencilFormat, int mipCount) : this() { }
    [Rva(0x6ec5c30)] [Visual] public void SetOrClearRenderTextureCreationFlag(bool value, RenderTextureCreationFlags flag) { }
}
