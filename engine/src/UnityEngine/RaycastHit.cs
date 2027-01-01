using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct RaycastHit
{
    public Vector3 m_Point;
    public Vector3 m_Normal;
    public uint m_FaceID;
    public float m_Distance;
    public Vector2 m_UV;
    public int m_Collider;

    public Collider collider
    {
        [Rva(0x6f40020)] [Visual] get { return default; }
    }
    public Vector3 point
    {
        [Rva(0x6e75950)] [Visual] get { return default; }
        [Rva(0x75f420)] [Visual] set { }
    }
    public Vector3 normal
    {
        [Rva(0x6e75930)] [Visual] get { return default; }
        [Rva(0x75f430)] [Visual] set { }
    }
    public float distance
    {
        [Rva(0x6f2e140)] [Visual] get { return default; }
        [Rva(0x76b7b0)] [Visual] set { }
    }
    public Transform transform
    {
        [Rva(0x6f401a0)] [Visual] get { return default; }
    }
    public Rigidbody rigidbody
    {
        [Rva(0x6f400f0)] [Visual] get { return default; }
    }
}
