using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct UIVertex
{
    public Vector3 position;
    public Vector3 normal;
    public Vector4 tangent;
    public Color32 color;
    public Vector4 uv0;
    public Vector4 uv1;
    public Vector4 uv2;
    public Vector4 uv3;
    public static Color32 s_DefaultColor;
    public static Vector4 s_DefaultTangent;
    public static UIVertex simpleVert;

    static UIVertex() { } // .cctor 0x6f7ab90: static data is imported from original memory
}
