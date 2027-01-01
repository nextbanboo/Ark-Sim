using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class Canvas : Behaviour
{
    public static WillRenderCanvases preWillRenderCanvases;
    public static WillRenderCanvases willRenderCanvases;

    public RenderMode renderMode
    {
        [Rva(0x70e9240)] [Visual] get { return default; }
        [Rva(0x70e98f0)] [Visual] set { }
    }
    public bool isRootCanvas
    {
        [Rva(0x70e90a0)] [Visual] get { return default; }
    }
    public Rect pixelRect
    {
        [Rva(0x70e91b0)] [Visual] get { return default; }
    }
    public float scaleFactor
    {
        [Rva(0x70e93a0)] [Visual] get { return default; }
        [Rva(0x70e9930)] [Visual] set { }
    }
    public float referencePixelsPerUnit
    {
        [Rva(0x70e9200)] [Visual] get { return default; }
        [Rva(0x70e98a0)] [Visual] set { }
    }
    public bool pixelPerfect
    {
        [Rva(0x70e9120)] [Visual] get { return default; }
    }
    public float planeDistance
    {
        [Rva(0x70e9850)] [Visual] set { }
    }
    public int renderOrder
    {
        [Rva(0x70e9280)] [Visual] get { return default; }
    }
    public bool overrideSorting
    {
        [Rva(0x70e90e0)] [Visual] get { return default; }
        [Rva(0x70e9800)] [Visual] set { }
    }
    public int sortingOrder
    {
        [Rva(0x70e9460)] [Visual] get { return default; }
        [Rva(0x70e9a10)] [Visual] set { }
    }
    public int targetDisplay
    {
        [Rva(0x70e94a0)] [Visual] get { return default; }
    }
    public int sortingLayerID
    {
        [Rva(0x70e93e0)] [Visual] get { return default; }
        [Rva(0x70e9980)] [Visual] set { }
    }
    public AdditionalCanvasShaderChannels additionalShaderChannels
    {
        [Rva(0x70e8fa0)] [Visual] get { return default; }
        [Rva(0x70e96a0)] [Visual] set { }
    }
    public string sortingLayerName
    {
        [Rva(0x70e9420)] [Visual] get { return default; }
        [Rva(0x70e99c0)] [Visual] set { }
    }
    public Canvas rootCanvas
    {
        [Rva(0x70e9360)] [Visual] get { return default; }
    }
    public Vector2 renderingDisplaySize
    {
        [Rva(0x70e9310)] [Visual] get { return default; }
    }
    public static Action<int> externBeginRenderOverlays { get; set; }
    public static Action<int, int> externRenderOverlaysBefore { get; set; }
    public static Action<int> externEndRenderOverlays { get; set; }
    public Camera worldCamera
    {
        [Rva(0x70e94e0)] [Visual] get { return default; }
        [Rva(0x70e9a50)] [Visual] set { }
    }
    [Rva(0x70e8de0)] [Visual] public static void SetExternalCanvasEnabled(bool enabled) { }
    [Rva(0x70e8c80)] [Visual] public static Material GetDefaultCanvasMaterial() { return default; }
    [Rva(0x70e8cb0)] [Visual] public static Material GetETC1SupportedCanvasMaterial() { return default; }
    [Rva(0x70e8bf0)] [Visual] public static void ForceUpdateCanvases() { }
    [Rva(0x70e8d40)] [Visual] public static void SendPreWillRenderCanvases() { }
    [Rva(0x70e8d90)] [Visual] public static void SendWillRenderCanvases() { }
    [Rva(0x70e8b30)] [Visual] public static void BeginRenderExtraOverlays(int displayIndex) { }
    [Rva(0x70e8ce0)] [Visual] public static void RenderExtraOverlaysBefore(int displayIndex, int sortingOrder) { }
    [Rva(0x70e8b90)] [Visual] public static void EndRenderExtraOverlays(int displayIndex) { }
    [Rva(0x52c1c0)] [Visual] public Canvas() { }

    public delegate void WillRenderCanvases();
}
