using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class Screen
{
    public static Action<int, int> onWindowDragResized;

    public static int width
    {
        [Rva(0x6eb4be0)] [Visual] get { return default; }
    }
    public static int height
    {
        [Rva(0x6eb4b80)] [Visual] get { return default; }
    }
    public static float dpi
    {
        [Rva(0x6eb4b20)] [Visual] get { return default; }
    }
    public static ScreenOrientation orientation
    {
        [Rva(0x6eb47a0)] [Visual] get { return default; }
    }
    public static int sleepTimeout
    {
        [Rva(0x6eb4cf0)] [Visual] set { }
    }
    public static Resolution currentResolution
    {
        [Rva(0x6eb4ae0)] [Visual] get { return default; }
    }
    public static bool fullScreen
    {
        [Rva(0x6eb4b50)] [Visual] get { return default; }
    }
    public static bool maximized
    {
        [Rva(0x6eb4bb0)] [Visual] get { return default; }
    }
    [Rva(0x6eb47a0)] [Visual] public static ScreenOrientation GetScreenOrientation() { return default; }
    [Rva(0x6eb4830)] [Visual] public static void SetResolution(int width, int height, FullScreenMode fullscreenMode, int preferredRefreshRate) { }
    [Rva(0x6eb48f0)] [Visual] public static void SetResolution(int width, int height, FullScreenMode fullscreenMode) { }
    [Rva(0x6eb4950)] [Visual] public static void SetResolution(int width, int height, bool fullscreen, int preferredRefreshRate) { }
    [Rva(0x6eb4890)] [Visual] public static void SetResolution(int width, int height, bool fullscreen) { }
    [Rva(0x6eb47d0)] [Visual] public static void InvokeWindowDragResized(int width, int height) { }
    protected Screen() { } // Placeholder: for subclasses and for loading snapshots
}
