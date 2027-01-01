using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Display
{
    public nint nativeDisplay;
    public static Display[] displays;
    public static Display _mainDisplay;
    public static int m_ActiveEditorGameViewTarget;
    public static DisplaysUpdatedDelegate onDisplaysUpdated;

    public int renderingWidth
    {
        [Rva(0x6e9c940)] [Visual] get { return default; }
    }
    public int renderingHeight
    {
        [Rva(0x6e9c8c0)] [Visual] get { return default; }
    }
    public int systemWidth
    {
        [Rva(0x6e9ca40)] [Visual] get { return default; }
    }
    public int systemHeight
    {
        [Rva(0x6e9c9c0)] [Visual] get { return default; }
    }
    public static Display main
    {
        [Rva(0x6e9c870)] [Visual] get { return default; }
    }
    [Rva(0x6e9c830)] [Visual] public Display() { }
    [Rva(0x5636c80)] [Visual] public Display(nint nativeDisplay) { }
    [Rva(0x6e9c5c0)] [Visual] public static Vector3 RelativeMouseAt(Vector3 inputMouseCoordinates) { return default; }
    [Rva(0x6e9c370)] [Visual] public static void RecreateDisplayList(nint[] nativeDisplay) { }
    [Rva(0x6e9c220)] [Visual] public static void FireDisplaysUpdated() { }
    [Rva(0x6e9c310)] [Visual] public static void GetSystemExtImpl(nint nativeDisplay, out int w, out int h) { w = default; h = default; }
    [Rva(0x6e9c2b0)] [Visual] public static void GetRenderingExtImpl(nint nativeDisplay, out int w, out int h) { w = default; h = default; }
    [Rva(0x6e9c560)] [Visual] public static int RelativeMouseAtImpl(int x, int y, out int rx, out int ry) { rx = default; ry = default; return default; }
    static Display() { } // .cctor 0x6e9c690: static data is imported from original memory

    public delegate void DisplaysUpdatedDelegate();
}
