using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class ParamKeyValue : IEquatable<ParamKeyValue>
{
    public string key;
    public ParamValue value;

    public ParamRealType type
    {
        [Rva(0x912620)] get { return value.type; }
        [Rva(0xd79a60)] set { throw new NoImpl(0xd79a60); }
    }
    [Rva(0x52acc0)] public ParamKeyValue() { }
    public static ParamKeyValue New<T>(string key, T value) { throw new NoImpl(0x0); }
    public static ParamKeyValue New<T>(string key, List<T> value) { throw new NoImpl(0x0); }
    public static ParamKeyValue New<T>(string key, ParamRealType type, T value) { throw new NoImpl(0x0); }
    public static ParamKeyValue New<T>(string key, ParamRealType type, List<T> value) { throw new NoImpl(0x0); }
    [Rva(0xd798b0)] public static ParamKeyValue NewEmpty() { throw new NoImpl(0xd798b0); }
    [Rva(0xd797c0)] public static ParamKeyValue NewEmptyInvalid() { throw new NoImpl(0xd797c0); }
    [Rva(0xd79930)] public static ParamKeyValue NewParamKeyValue(string key, ParamValue value) { throw new NoImpl(0xd79930); }
    [Rva(0xd799c0)] public static ParamKeyValue NewParamKeyValue(KeyValuePair<string, ParamValue> pair) { throw new NoImpl(0xd799c0); }
    public static bool TryParse<T>(string key, T value, out ParamKeyValue result) { throw new NoImpl(0x0); }
    [Rva(0xd79510)] public ParamKeyValue Duplicate(bool usePool) { throw new NoImpl(0xd79510); }
    [Rva(0xd794d0)] public ParamKeyValue DeepCopy() { throw new NoImpl(0xd794d0); }
    [Rva(0xd79490)] public void Clear() { throw new NoImpl(0xd79490); }
    [Rva(0xd795d0)] public bool Equals(ParamKeyValue other) { throw new NoImpl(0xd795d0); }
    [Rva(0xd79640)] public override bool Equals(object obj) { throw new NoImpl(0xd79640); }
    [Rva(0xd79750)] public override int GetHashCode() { throw new NoImpl(0xd79750); }
}
