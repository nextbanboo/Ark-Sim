using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct ContactPoint2D
{
    public Vector2 m_Point;
    public Vector2 m_Normal;
    public Vector2 m_RelativeVelocity;
    public float m_Separation;
    public float m_NormalImpulse;
    public float m_TangentImpulse;
    public int m_Collider;
    public int m_OtherCollider;
    public int m_Rigidbody;
    public int m_OtherRigidbody;
    public int m_Enabled;

    public Vector2 point
    {
        [Rva(0x6eab9e0)] [Visual] get { return default; }
    }
}
