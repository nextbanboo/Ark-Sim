using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class GenericHashSetPool<T>
{
    static readonly bool _reg = UnityEngine._Statics.Reg(typeof(GenericHashSetPool<T>));
    public static Action<HashSet<T>> s_resetDelegate;

    public static void _ResetHashSet(HashSet<T> inst) { inst.Clear(); }
    public static Hypergryph.ToolKits.GenericPool<HashSet<T>>.Ref Get() { var r=Hypergryph.ToolKits.GenericPool<HashSet<T>>.GetRef();s_resetDelegate??=_ResetHashSet;r.resetCallback=s_resetDelegate;return r; }
    public static Hypergryph.ToolKits.GenericPool<HashSet<T>>.Ref Get(out HashSet<T> result) { var r=Get();result=r.inst;return r; }
    public GenericHashSetPool() { throw new NoImpl(0x0); }
}
