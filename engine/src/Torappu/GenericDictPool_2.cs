using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class GenericDictPool<K, V>
{
    static readonly bool _reg = UnityEngine._Statics.Reg(typeof(GenericDictPool<K, V>));
    public static Action<Dictionary<K, V>> s_resetDelegate;

    public static void _ResetDict(Dictionary<K, V> inst) { inst.Clear(); }
    public static Hypergryph.ToolKits.GenericPool<Dictionary<K, V>>.Ref Get() { var r=Hypergryph.ToolKits.GenericPool<Dictionary<K, V>>.GetRef();s_resetDelegate??=_ResetDict;r.resetCallback=s_resetDelegate;return r; }
    public static Hypergryph.ToolKits.GenericPool<Dictionary<K, V>>.Ref Get(out Dictionary<K, V> result) { var r=Get();result=r.inst;return r; }
    public GenericDictPool() { throw new NoImpl(0x0); }
}
