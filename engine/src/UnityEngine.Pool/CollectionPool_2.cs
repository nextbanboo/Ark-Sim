using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine.Pool;

public partial class CollectionPool<TCollection, TItem> where TCollection : class, ICollection<TItem>, new()
{
    static readonly bool _reg = UnityEngine._Statics.Reg(typeof(CollectionPool<TCollection, TItem>));
    public static ObjectPool<TCollection> s_Pool;

    public static TCollection Get() { return s_Pool.Get(); }
    public static PooledObject<TCollection> Get(out TCollection value) { return s_Pool.Get(out value); }
    public static void Release(TCollection toRelease) { s_Pool.Release(toRelease); }
    static CollectionPool() { } // .cctor 0x0: static data is imported from original memory
    protected CollectionPool() { } // Placeholder: for subclasses and for loading snapshots

    public sealed partial class __c
    {
        public static __c __9;

        public TCollection __cctor_b__5_0() { return new TCollection(); }
        public void __cctor_b__5_1(TCollection l) { l.Clear(); }
    }
}
