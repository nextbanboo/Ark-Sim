using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HashCodeBuilder
{
    public const float FLOAT_MULTIPLIER = 10000f;
    public uint m_curHash;

    [Rva(0x1e4a100)] public void Clear() { throw new NoImpl(0x1e4a100); }
    [Rva(0x5223a0)] public uint GetCombinedHash() { return m_curHash; }
    [Rva(0x1e49ef0)] public void Append(string value) { throw new NoImpl(0x1e49ef0); }
    [Rva(0x1e49d90)] public void Append(int value) { throw new NoImpl(0x1e49d90); }
    [Rva(0x1e49d90)] public void Append(uint value) { throw new NoImpl(0x1e49d90); }
    [Rva(0x1e49ea0)] public void Append(long value) { throw new NoImpl(0x1e49ea0); }
    [Rva(0x1e49dc0)] public void Append(ulong value) { throw new NoImpl(0x1e49dc0); }
    [Rva(0x1e49fd0)] public void Append(char value) { throw new NoImpl(0x1e49fd0); }
    [Rva(0x1e49fa0)] public void Append(byte value) { throw new NoImpl(0x1e49fa0); }
    [Rva(0x1e4a000)] public void Append(float value) { throw new NoImpl(0x1e4a000); }
    [Rva(0x1e49e60)] public void Append(Vector2 pos) { throw new NoImpl(0x1e49e60); }
    [Rva(0x1e49e10)] public void Append(Vector3 pos) { throw new NoImpl(0x1e49e10); }
    [Rva(0x1e49dc0)] public void Append(GridPosition pos) { throw new NoImpl(0x1e49dc0); }
    [Rva(0x1e49d90)] public void _AppendNextHash(uint value) { throw new NoImpl(0x1e49d90); }
    [Rva(0x1e4a110)] public static uint _CombineHash(uint seed, uint append) { throw new NoImpl(0x1e4a110); }
    [Rva(0x1e4a130)] public static uint _ComputeELFHash(string chars) { throw new NoImpl(0x1e4a130); }
    [Rva(0x52acc0)] public HashCodeBuilder() { return; }
}
