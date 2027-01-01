using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class AtlasRegion
{
    public AtlasPage page;
    public string name;
    public int x;
    public int y;
    public int width;
    public int height;
    public float u;
    public float v;
    public float u2;
    public float v2;
    public float offsetX;
    public float offsetY;
    public int originalWidth;
    public int originalHeight;
    public int index;
    public bool rotate;
    public int degrees;
    public int[] splits;
    public int[] pads;

    [Rva(0x642de00)] public AtlasRegion Clone() { throw new NoImpl(0x642de00); }
    [Rva(0x52acc0)] public AtlasRegion() { }
}
