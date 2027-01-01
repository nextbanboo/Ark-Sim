using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct RaycastHit2D
{
    public Vector2 m_Centroid;
    public Vector2 m_Point;
    public Vector2 m_Normal;
    public float m_Distance;
    public float m_Fraction;
    public int m_Collider;

    public Vector2 point
    {
        [Rva(0x6eab9c0)] [Visual] get { return default; }
    }
    public Vector2 normal
    {
        [Rva(0x6f3aab0)] [Visual] get { return default; }
    }
    public float distance
    {
        [Rva(0x6e75910)] [Visual] get { return default; }
    }
    public Collider2D collider
    {
        [Rva(0x6f3a9e0)] [Visual] get { return default; }
    }
    public Rigidbody2D rigidbody
    {
        [Rva(0x6f3aad0)] [Visual] get { return default; }
    }
    public Transform transform
    {
        [Rva(0x6f3ab80)] [Visual] get { return default; }
    }
    [Rva(0x6f3ac60)] [Visual] public static implicit operator bool(RaycastHit2D hit) { return default; }
}
