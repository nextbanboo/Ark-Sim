using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct Vector2Int : IEquatable<Vector2Int>, IFormattable
{
    public int m_X;
    public int m_Y;
    public static Vector2Int s_Zero;
    public static Vector2Int s_One;
    public static Vector2Int s_Up;
    public static Vector2Int s_Down;
    public static Vector2Int s_Left;
    public static Vector2Int s_Right;

    public int x
    {
        [Rva(0x6e752e0)] get { return m_X; }
        [Rva(0x875be0)] set { m_X=value; }
    }
    public int y
    {
        [Rva(0x56b5740)] get { return m_Y; }
        [Rva(0x875bf0)] set { m_Y=value; }
    }
    public static Vector2Int zero
    {
        [Rva(0x6ec7af0)] get { return s_Zero; }
    }
    public static Vector2Int one
    {
        [Rva(0x6ec7a30)] get { return s_One; }
    }
    public static Vector2Int up
    {
        [Rva(0x6ec7ab0)] get { return s_Up; }
    }
    public static Vector2Int down
    {
        [Rva(0x6ec79b0)] get { return s_Down; }
    }
    public static Vector2Int left
    {
        [Rva(0x6ec79f0)] get { return s_Left; }
    }
    public static Vector2Int right
    {
        [Rva(0x6ec7a70)] get { return s_Right; }
    }
    [Rva(0x533de0)] public Vector2Int(int x, int y) : this() { m_X=x; m_Y=y; }
    [Rva(0x6ec7b70)] public static implicit operator Vector2(Vector2Int v) { return new Vector2(v.x,v.y); }
    [Rva(0x6ec75a0)] public static Vector2Int FloorToInt(Vector2 v) { return new Vector2Int(unchecked((int)Math.Floor(v.x)),unchecked((int)Math.Floor(v.y))); }
    [Rva(0x6ec7660)] public static Vector2Int RoundToInt(Vector2 v) { return new Vector2Int(unchecked((int)Math.Round((double)v.x,MidpointRounding.ToEven)),unchecked((int)Math.Round((double)v.y,MidpointRounding.ToEven))); }
    [Rva(0x6ec7b30)] public static Vector2Int operator +(Vector2Int a, Vector2Int b) { return new Vector2Int(unchecked(a.x+b.x),unchecked(a.y+b.y)); }
    [Rva(0x6ec7b50)] public static bool operator ==(Vector2Int lhs, Vector2Int rhs) { return lhs.x==rhs.x && lhs.y==rhs.y; }
    [Rva(0x6ec7b90)] public static bool operator !=(Vector2Int lhs, Vector2Int rhs) { return lhs.x!=rhs.x || lhs.y!=rhs.y; }
    [Rva(0x6ec74f0)] public override bool Equals(object other) { return other is Vector2Int v && Equals(v); }
    [Rva(0x6ec74d0)] public bool Equals(Vector2Int other) { return m_X==other.m_X && m_Y==other.m_Y; }
    [Rva(0x4c056f0)] public override int GetHashCode() { return m_X.GetHashCode() ^ (m_Y.GetHashCode()<<2); }
    [Rva(0x6ec78b0)] public override string ToString() { return ToString(null,null); }
    [Rva(0x6ec7710)] public string ToString(string format, IFormatProvider formatProvider) { formatProvider ??= System.Globalization.CultureInfo.InvariantCulture.NumberFormat; return string.Format("({0}, {1})",m_X.ToString(format,formatProvider),m_Y.ToString(format,formatProvider)); }
    static Vector2Int() { } // .cctor 0x6ec78c0: static data is imported from original memory
}
