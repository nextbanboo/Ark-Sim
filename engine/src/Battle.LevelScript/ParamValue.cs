using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class ParamValue : IEquatable<ParamValue>
{
    public ParamRealType type;
    public ParamValueAtom[] valueArray;

    public bool isInvalid
    {
        [Rva(0xd7cb20)] get { throw new NoImpl(0xd7cb20); }
    }
    [Rva(0x52acc0)] public ParamValue() { }
    public static ParamValue New<T>(T param) { throw new NoImpl(0x0); }
    public static ParamValue New<T>(List<T> param) { throw new NoImpl(0x0); }
    [Rva(0xd7c870)] public static ParamValue NewList(IList param) { throw new NoImpl(0xd7c870); }
    [Rva(0xd7c9f0)] public static ParamValue New(ParamRealType type) { throw new NoImpl(0xd7c9f0); }
    [Rva(0xd7c800)] public static ParamValue NewEmpty() { throw new NoImpl(0xd7c800); }
    [Rva(0xd7c7b0)] public int GetListItemLength() { throw new NoImpl(0xd7c7b0); }
    [Rva(0xd7c410)] public ParamValue Duplicate() { throw new NoImpl(0xd7c410); }
    [Rva(0xd7c3f0)] public void Clear() { throw new NoImpl(0xd7c3f0); }
    [Rva(0xd7c3c0)] public void ClearValue() { throw new NoImpl(0xd7c3c0); }
    [Rva(0xd7ca60)] public void ToStringSingle(out string result, bool force) { throw new NoImpl(0xd7ca60); }
    [Rva(0xd7ca00)] public void ToStringList(List<string> result) { throw new NoImpl(0xd7ca00); }
    [Rva(0xd7c4f0)] public bool Equals(ParamValue other) { throw new NoImpl(0xd7c4f0); }
    [Rva(0xd7c660)] public override bool Equals(object obj) { throw new NoImpl(0xd7c660); }
    [Rva(0xd7c740)] public override int GetHashCode() { throw new NoImpl(0xd7c740); }
}
