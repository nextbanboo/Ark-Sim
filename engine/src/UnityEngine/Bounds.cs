using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct Bounds : IEquatable<Bounds>, IFormattable
{
    public Vector3 m_Center;
    public Vector3 m_Extents;

    public Vector3 center
    {
        [Rva(0x6e75950)] get { return m_Center; }
        [Rva(0x75f420)] set { m_Center=value; }
    }
    public Vector3 size
    {
        [Rva(0x6e94be0)] get { return m_Extents*2f; }
        [Rva(0x6e94eb0)] set { m_Extents=value*0.5f; }
    }
    public Vector3 extents
    {
        [Rva(0x6e75930)] get { return m_Extents; }
        [Rva(0x75f430)] set { m_Extents=value; }
    }
    public Vector3 min
    {
        [Rva(0x6e94ba0)] get { return m_Center-m_Extents; }
        [Rva(0x6e94e20)] set { SetMinMax(value,max); }
    }
    public Vector3 max
    {
        [Rva(0x6e94b60)] get { return m_Extents+m_Center; }
        [Rva(0x6e94d80)] set { SetMinMax(min,value); }
    }
    [Rva(0x6e94b10)] public Bounds(Vector3 center, Vector3 size) : this() { m_Center=center; m_Extents=size*0.5f; }
    [Rva(0x6e944e0)] public override int GetHashCode() { return m_Center.GetHashCode() ^ (m_Extents.GetHashCode()<<2); }
    [Rva(0x6e94320)] public override bool Equals(object other) { return other is Bounds v && Equals(v); }
    [Rva(0x6e94290)] public bool Equals(Bounds other) { return m_Center.Equals(other.m_Center) && m_Extents.Equals(other.m_Extents); }
    [Rva(0x6e94c20)] public static bool operator ==(Bounds lhs, Bounds rhs) { return lhs.m_Center==rhs.m_Center && lhs.m_Extents==rhs.m_Extents; }
    [Rva(0x6e94cc0)] public static bool operator !=(Bounds lhs, Bounds rhs) { return !(lhs==rhs); }
    [Rva(0x6e94810)] public void SetMinMax(Vector3 min, Vector3 max) { m_Extents=(max-min)*0.5f; m_Center=m_Extents+min; }
    [Rva(0x6e940c0)] public void Encapsulate(Vector3 point) { SetMinMax(Vector3.Min(min, point), Vector3.Max(max, point)); }
    [Rva(0x6e941c0)] public void Encapsulate(Bounds bounds) { Encapsulate(bounds.center - bounds.extents); Encapsulate(bounds.center + bounds.extents); }
    [Rva(0x6e944a0)] public void Expand(float amount) { float t=amount*0.5f; m_Extents=new Vector3(t+m_Extents.x,t+m_Extents.y,t+m_Extents.z); }
    [Rva(0x6e94440)] public void Expand(Vector3 amount) { m_Extents=amount*0.5f+m_Extents; }
    [Rva(0x6e94750)] public bool Intersects(Bounds bounds) { return min.x <= bounds.max.x && max.x >= bounds.min.x && min.y <= bounds.max.y && max.y >= bounds.min.y && min.z <= bounds.max.z && max.z >= bounds.min.z; }
    [Rva(0x6e94670)] public bool IntersectRay(Ray ray) { throw new NoImpl(0x6e94670); }
    [Rva(0x6e946e0)] public bool IntersectRay(Ray ray, out float distance) { throw new NoImpl(0x6e946e0); }
    [Rva(0x6e94af0)] public override string ToString() { return ToString(null,null); }
    [Rva(0x6e94b00)] public string ToString(string format) { return ToString(format,null); }
    [Rva(0x6e94930)] public string ToString(string format, IFormatProvider formatProvider) { if (string.IsNullOrEmpty(format)) format="F2"; formatProvider ??= System.Globalization.CultureInfo.InvariantCulture.NumberFormat; return string.Format("Center: {0}, Extents: {1}",m_Center.ToString(format,formatProvider),m_Extents.ToString(format,formatProvider)); }
    [Rva(0x6e94070)] public bool Contains(Vector3 point) { throw new NoImpl(0x6e94070); }
    [Rva(0x6e948e0)] public float SqrDistance(Vector3 point) { throw new NoImpl(0x6e948e0); }
    [Rva(0x6e94610)] public static bool IntersectRayAABB(Ray ray, Bounds bounds, out float dist) { throw new NoImpl(0x6e94610); }
    [Rva(0x6e93fc0)] public Vector3 ClosestPoint(Vector3 point) { throw new NoImpl(0x6e93fc0); }
}
