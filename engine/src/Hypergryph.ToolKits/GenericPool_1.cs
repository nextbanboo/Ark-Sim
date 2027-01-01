using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Hypergryph.ToolKits;

public static partial class GenericPool<T> where T : class, new()
{
    static readonly bool _reg = UnityEngine._Statics.Reg(typeof(GenericPool<T>));
    public static ObjectPool s_Pool;

    public static GenericPool<T>.Ref GetRef() { return new Ref(Get()); }
    public static T Get() { return _Pool().Get() as T; }
    public static void Release(T obj) { _Pool().Release(obj); }
    public static int InactiveObjectCount() { throw new NoImpl(0x0); }
    static GenericPool() { } // .cctor 0x4c0d030: static data is imported from original memory
    // Pools that the original had not used at snapshot time are not in memory; create them on first use, as the static constructor does
    static ObjectPool _Pool() { return s_Pool ??= new ObjectPool(new Func<object>((__c.__9 ??= new __c()).__cctor_b__6_0), 0, null, null); }

    public partial struct Ref : IDisposable
    {
        public Action<T> resetCallback;

        public T inst { get; set; }
        public Ref(T inst) : this() { this.inst=inst;resetCallback=null; }
        public void Dispose() { if(inst!=null){resetCallback?.Invoke(inst);GenericPool<T>.Release(inst);}inst=null; }
    }
}
