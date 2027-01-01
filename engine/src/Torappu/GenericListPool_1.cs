using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class GenericListPool<T>
{
    static readonly bool _reg = UnityEngine._Statics.Reg(typeof(GenericListPool<T>));
    public static Action<List<T>> s_resetDelegate;

    public static void _ResetList(List<T> inst) { inst.Clear(); }
    public static Hypergryph.ToolKits.GenericPool<List<T>>.Ref Get() { var r=Hypergryph.ToolKits.GenericPool<List<T>>.GetRef();s_resetDelegate??=_ResetList;r.resetCallback=s_resetDelegate;return r; }
    public static Hypergryph.ToolKits.GenericPool<List<T>>.Ref Get(out List<T> result) { var r=Get();result=r.inst;return r; }
    public GenericListPool() { throw new NoImpl(0x0); }
}
