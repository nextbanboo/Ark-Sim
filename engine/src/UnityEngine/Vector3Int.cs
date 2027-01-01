using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct Vector3Int : IEquatable<Vector3Int>, IFormattable
{
    public int m_X;
    public int m_Y;
    public int m_Z;
    public static Vector3Int s_Zero;
    public static Vector3Int s_One;
    public static Vector3Int s_Up;
    public static Vector3Int s_Down;
    public static Vector3Int s_Left;
    public static Vector3Int s_Right;
    public static Vector3Int s_Forward;
    public static Vector3Int s_Back;

    public int x
    {
        [Rva(0x6e752e0)] get { throw new NoImpl(0x6e752e0); }
        [Rva(0x875be0)] set { throw new NoImpl(0x875be0); }
    }
    public int y
    {
        [Rva(0x56b5740)] get { throw new NoImpl(0x56b5740); }
        [Rva(0x875bf0)] set { throw new NoImpl(0x875bf0); }
    }
    public int z
    {
        [Rva(0x53fd5f0)] get { throw new NoImpl(0x53fd5f0); }
        [Rva(0x19da610)] set { throw new NoImpl(0x19da610); }
    }
    public static Vector3Int zero
    {
        [Rva(0x6ec9180)] get { throw new NoImpl(0x6ec9180); }
    }
    [Rva(0x5829cb0)] public Vector3Int(int x, int y, int z) : this() { throw new NoImpl(0x5829cb0); }
    [Rva(0x6ec9230)] public static implicit operator Vector3(Vector3Int v) { throw new NoImpl(0x6ec9230); }
    [Rva(0x6ec91d0)] public static Vector3Int operator +(Vector3Int a, Vector3Int b) { throw new NoImpl(0x6ec91d0); }
    [Rva(0x6ec92f0)] public static Vector3Int operator -(Vector3Int a, Vector3Int b) { throw new NoImpl(0x6ec92f0); }
    [Rva(0x6ec92b0)] public static Vector3Int operator *(Vector3Int a, int b) { throw new NoImpl(0x6ec92b0); }
    [Rva(0x6ec9210)] public static bool operator ==(Vector3Int lhs, Vector3Int rhs) { throw new NoImpl(0x6ec9210); }
    [Rva(0x6ec9260)] public static bool operator !=(Vector3Int lhs, Vector3Int rhs) { throw new NoImpl(0x6ec9260); }
    [Rva(0x6ec8c70)] public override bool Equals(object other) { throw new NoImpl(0x6ec8c70); }
    [Rva(0x6ec8d40)] public bool Equals(Vector3Int other) { throw new NoImpl(0x6ec8d40); }
    [Rva(0x6ec8d90)] public override int GetHashCode() { throw new NoImpl(0x6ec8d90); }
    [Rva(0x6ec8e10)] public override string ToString() { throw new NoImpl(0x6ec8e10); }
    [Rva(0x6ec9020)] public string ToString(string format) { throw new NoImpl(0x6ec9020); }
    [Rva(0x6ec8e20)] public string ToString(string format, IFormatProvider formatProvider) { throw new NoImpl(0x6ec8e20); }
    static Vector3Int() { } // .cctor 0x6ec9030: static data is imported from original memory
}
