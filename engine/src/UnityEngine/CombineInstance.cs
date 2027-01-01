using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct CombineInstance
{
    public int m_MeshInstanceID;
    public int m_SubMeshIndex;
    public Matrix4x4 m_Transform;
    public Vector4 m_LightmapScaleOffset;
    public Vector4 m_RealtimeLightmapScaleOffset;

    public Mesh mesh
    {
        [Rva(0x6e983b0)] [Visual] get { return default; }
        [Rva(0x6e983f0)] [Visual] set { }
    }
    public Matrix4x4 transform
    {
        [Rva(0x6e98480)] [Visual] set { }
    }
}
