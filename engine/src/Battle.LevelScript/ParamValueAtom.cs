using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial struct ParamValueAtom : IEquatable<ParamValueAtom>
{
    public long valueBit64;
    public string valueString;

    public int valueInt
    {
        [Rva(0x875bb0)] get { return unchecked((int)valueBit64); }
        [Rva(0xd7c3b0)] set { valueBit64 = value; }
    }
    public float valueFloat
    {
        [Rva(0xcd0e50)] get { throw new NoImpl(0xcd0e50); }
        [Rva(0xd7c3a0)] set { throw new NoImpl(0xd7c3a0); }
    }
    public ulong valueULong
    {
        [Rva(0x706310)] get { throw new NoImpl(0x706310); }
        [Rva(0x691d50)] set { valueBit64 = unchecked((long)value); }
    }
    public bool valueBool
    {
        [Rva(0xd7c290)] get { throw new NoImpl(0xd7c290); }
        [Rva(0xd7c390)] set { throw new NoImpl(0xd7c390); }
    }
    public long valueInt64
    {
        [Rva(0x706310)] get { throw new NoImpl(0x706310); }
        [Rva(0x691d50)] set { valueBit64 = unchecked((long)value); }
    }
    [Rva(0xd7c270)] public ParamValueAtom(bool value) : this() { throw new NoImpl(0xd7c270); }
    [Rva(0xd7c1f0)] public ParamValueAtom(int value) : this() { throw new NoImpl(0xd7c1f0); }
    [Rva(0xd7c230)] public ParamValueAtom(float value) : this() { throw new NoImpl(0xd7c230); }
    [Rva(0xd7c210)] public ParamValueAtom(string value) : this() { throw new NoImpl(0xd7c210); }
    [Rva(0xd7c250)] public ParamValueAtom(long value) : this() { throw new NoImpl(0xd7c250); }
    [Rva(0xd7c020)] public void Clear() { throw new NoImpl(0xd7c020); }
    [Rva(0xd7c040)] public bool Equals(ParamValueAtom other) { throw new NoImpl(0xd7c040); }
    [Rva(0xd7c0b0)] public override bool Equals(object obj) { throw new NoImpl(0xd7c0b0); }
    [Rva(0xd7c180)] public override int GetHashCode() { throw new NoImpl(0xd7c180); }
    [Rva(0xd7c2a0)] public static bool operator ==(ParamValueAtom left, ParamValueAtom right) { throw new NoImpl(0xd7c2a0); }
    [Rva(0xd7c310)] public static bool operator !=(ParamValueAtom left, ParamValueAtom right) { throw new NoImpl(0xd7c310); }
}
