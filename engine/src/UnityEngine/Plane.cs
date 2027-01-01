using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct Plane : IFormattable
{
    public const int size = 16;
    public Vector3 m_Normal;
    public float m_Distance;

    public Vector3 normal
    {
        [Rva(0x6e75950)] get { throw new NoImpl(0x6e75950); }
    }
    public float distance
    {
        [Rva(0x6e8b800)] get { throw new NoImpl(0x6e8b800); }
    }
    [Rva(0x6eaadc0)] public Plane(Vector3 inNormal, Vector3 inPoint) : this() { throw new NoImpl(0x6eaadc0); }
    [Rva(0x6eaae50)] public Plane(Vector3 inNormal, float d) : this() { throw new NoImpl(0x6eaae50); }
    [Rva(0x6eaaeb0)] public Plane(Vector3 a, Vector3 b, Vector3 c) : this() { throw new NoImpl(0x6eaaeb0); }
    [Rva(0x6eaaa80)] public float GetDistanceToPoint(Vector3 point) { throw new NoImpl(0x6eaaa80); }
    [Rva(0x6eaaad0)] public bool Raycast(Ray ray, out float enter) { throw new NoImpl(0x6eaaad0); }
    [Rva(0x6eaadb0)] public override string ToString() { throw new NoImpl(0x6eaadb0); }
    [Rva(0x6eaabf0)] public string ToString(string format, IFormatProvider formatProvider) { throw new NoImpl(0x6eaabf0); }
}
