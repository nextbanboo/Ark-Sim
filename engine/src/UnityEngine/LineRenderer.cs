using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class LineRenderer : Renderer
{
    public float startWidth
    {
        [Rva(0x6ea2ef0)] [Visual] set { }
    }
    public float endWidth
    {
        [Rva(0x6ea2d70)] [Visual] set { }
    }
    public bool useWorldSpace
    {
        [Rva(0x6ea2c90)] [Visual] get { return default; }
        [Rva(0x6ea2f40)] [Visual] set { }
    }
    public bool loop
    {
        [Rva(0x6ea2c10)] [Visual] get { return default; }
        [Rva(0x6ea2dc0)] [Visual] set { }
    }
    public Color startColor
    {
        [Rva(0x6ea2ea0)] [Visual] set { }
    }
    public Color endColor
    {
        [Rva(0x6ea2d20)] [Visual] set { }
    }
    public int positionCount
    {
        [Rva(0x6ea2c50)] [Visual] get { return default; }
        [Rva(0x6ea2e10)] [Visual] set { }
    }
    [Rva(0x6ea2b90)] [Visual] public void SetWidth(float start, float end) { }
    [Rva(0x6ea2a20)] [Visual] public void SetColors(Color start, Color end) { }
    [Rva(0x6ea2af0)] [Visual] public void SetPosition(int index, Vector3 position) { }
    [Rva(0x6ea29c0)] [Visual] public Vector3 GetPosition(int index) { return default; }
    [Rva(0x6ea2b40)] [Visual] public void SetPositions(Vector3[] positions) { }
    protected LineRenderer() { } // Placeholder: for subclasses and for loading snapshots
}
