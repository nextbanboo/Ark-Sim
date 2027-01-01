using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct Rect : IEquatable<Rect>, IFormattable
{
    public float m_XMin;
    public float m_YMin;
    public float m_Width;
    public float m_Height;

    public static Rect zero
    {
        [Rva(0x6ead730)] get { return default; }
    }
    public float x
    {
        [Rva(0x6ea0520)] get { return m_XMin; }
        [Rva(0xcd0e80)] set { m_XMin=value; }
    }
    public float y
    {
        [Rva(0x6e8a3c0)] get { return m_YMin; }
        [Rva(0xcd0e70)] set { m_YMin=value; }
    }
    public Vector2 position
    {
        [Rva(0x6eab9e0)] get { return new Vector2(m_XMin,m_YMin); }
        [Rva(0x6d1aa40)] set { m_XMin=value.x; m_YMin=value.y; }
    }
    public Vector2 center
    {
        [Rva(0x6ead6a0)] get { return new Vector2(m_Width*0.5f+m_XMin,m_Height*0.5f+m_YMin); }
        [Rva(0x6ead7d0)] set { m_XMin=value.x-m_Width*0.5f;m_YMin=value.y-m_Height*0.5f; }
    }
    public Vector2 min
    {
        [Rva(0x6ead6f0)] get { return new Vector2(m_XMin,m_YMin); }
        [Rva(0x6ead840)] set { xMin=value.x;yMin=value.y; }
    }
    public Vector2 max
    {
        [Rva(0x6ead6d0)] get { return new Vector2(m_Width+m_XMin,m_Height+m_YMin); }
        [Rva(0x6ead810)] set { m_Width=value.x-m_XMin;m_Height=value.y-m_YMin; }
    }
    public float width
    {
        [Rva(0x6ea0500)] get { return m_Width; }
        [Rva(0x915670)] set { m_Width=value; }
    }
    public float height
    {
        [Rva(0x6e8b800)] get { return m_Height; }
        [Rva(0xcd0e60)] set { m_Height=value; }
    }
    public Vector2 size
    {
        [Rva(0x6eab9c0)] get { return new Vector2(m_Width,m_Height); }
        [Rva(0x6d30650)] set { m_Width=value.x;m_Height=value.y; }
    }
    public float xMin
    {
        [Rva(0x6ea0520)] get { return m_XMin; }
        [Rva(0x6ead890)] set { float old=m_Width+m_XMin;m_XMin=value;m_Width=old-value; }
    }
    public float yMin
    {
        [Rva(0x6e8a3c0)] get { return m_YMin; }
        [Rva(0x6ead8c0)] set { float old=m_Height+m_YMin;m_YMin=value;m_Height=old-value; }
    }
    public float xMax
    {
        [Rva(0x6ead710)] get { return m_Width+m_XMin; }
        [Rva(0x6ead880)] set { m_Width=value-m_XMin; }
    }
    public float yMax
    {
        [Rva(0x6ead720)] get { return m_Height+m_YMin; }
        [Rva(0x6ead8b0)] set { m_Height=value-m_YMin; }
    }
    [Rva(0x6d2fb90)] public Rect(float x, float y, float width, float height) : this() { m_XMin=x;m_YMin=y;m_Width=width;m_Height=height; }
    [Rva(0x6d2f9a0)] public Rect(Vector2 position, Vector2 size) : this() { m_XMin=position.x;m_YMin=position.y;m_Width=size.x;m_Height=size.y; }
    [Rva(0x6cdba40)] public Rect(Rect source) : this() { this=source; }
    [Rva(0x6ead1a0)] public static Rect MinMaxRect(float xmin, float ymin, float xmax, float ymax) { return new Rect(xmin, ymin, xmax - xmin, ymax - ymin); }
    [Rva(0x6eacea0)] public bool Contains(Vector2 point) { return point.x >= xMin && point.x < xMax && point.y >= yMin && point.y < yMax; }
    [Rva(0x6eacee0)] public bool Contains(Vector3 point) { return point.x >= xMin && point.x < xMax && point.y >= yMin && point.y < yMax; }
    [Rva(0x6ead1e0)] public static Rect OrderMinMax(Rect rect) { if (rect.xMin > rect.xMax) { float t = rect.xMin; rect.xMin = rect.xMax; rect.xMax = t; } if (rect.yMin > rect.yMax) { float t = rect.yMin; rect.yMin = rect.yMax; rect.yMax = t; } return rect; }
    [Rva(0x6ead3b0)] public bool Overlaps(Rect other) { return other.xMax > xMin && other.xMin < xMax && other.yMax > yMin && other.yMin < yMax; }
    [Rva(0x6ead250)] public bool Overlaps(Rect other, bool allowInverse) { Rect self = this; if (allowInverse) { self = OrderMinMax(self); other = OrderMinMax(other); } return self.Overlaps(other); }
    [Rva(0x6ead780)] public static bool operator !=(Rect lhs, Rect rhs) { return !(lhs == rhs); }
    [Rva(0x6ead740)] public static bool operator ==(Rect lhs, Rect rhs) { return lhs.x == rhs.x && lhs.y == rhs.y && lhs.width == rhs.width && lhs.height == rhs.height; }
    [Rva(0x6ead100)] public override int GetHashCode() { return x.GetHashCode() ^ (width.GetHashCode() << 2) ^ (y.GetHashCode() >> 2) ^ (height.GetHashCode() >> 1); }
    [Rva(0x6eacf20)] public override bool Equals(object other) { return other is Rect r && Equals(r); }
    [Rva(0x6ead050)] public bool Equals(Rect other) { return x.Equals(other.x) && y.Equals(other.y) && width.Equals(other.width) && height.Equals(other.height); }
    [Rva(0x6ead400)] public override string ToString() { return ToString(null,null); }
    [Rva(0x6ead410)] public string ToString(string format, IFormatProvider formatProvider) { if (string.IsNullOrEmpty(format)) format="F2"; formatProvider ??= System.Globalization.CultureInfo.InvariantCulture.NumberFormat; return string.Format("(x:{0}, y:{1}, width:{2}, height:{3})",x.ToString(format,formatProvider),y.ToString(format,formatProvider),width.ToString(format,formatProvider),height.ToString(format,formatProvider)); }
}
