using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class TrailRenderer : Renderer
{
    public float time
    {
        [Rva(0x6ebae60)] [Visual] get { return default; }
        [Rva(0x6ebafe0)] [Visual] set { }
    }
    public float startWidth
    {
        [Rva(0x6ebae20)] [Visual] get { return default; }
        [Rva(0x6ebaf90)] [Visual] set { }
    }
    public float endWidth
    {
        [Rva(0x6ebada0)] [Visual] get { return default; }
        [Rva(0x6ebaef0)] [Visual] set { }
    }
    public bool emitting
    {
        [Rva(0x6ebaea0)] [Visual] set { }
    }
    public float minVertexDistance
    {
        [Rva(0x6ebade0)] [Visual] get { return default; }
        [Rva(0x6ebaf40)] [Visual] set { }
    }
    [Rva(0x6ebad60)] [Visual] public void Clear() { }
    protected TrailRenderer() { } // Placeholder: for subclasses and for loading snapshots
}
