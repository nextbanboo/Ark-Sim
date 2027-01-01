using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class Pool<T> where T : class, new()
{
    public int max;
    public Stack<T> freeObjects;

    public int Count
    {
        get { throw new NoImpl(0x0); }
    }
    public int Peak { get; set; }
    public Pool(int initialCapacity, int max) { freeObjects=new Stack<T>(initialCapacity); this.max=max; }
    public T Obtain() { return freeObjects.Count==0?new T():freeObjects.Pop(); }
    public void Free(T obj) { if(obj==null)throw new ArgumentNullException("obj","obj cannot be null"); if(freeObjects.Count<max){ freeObjects.Push(obj); Peak=Math.Max(Peak,freeObjects.Count);} Reset(obj); }
    public void Clear() { throw new NoImpl(0x0); }
    public void Reset(T obj) { if(obj is IPoolable item)item.Reset(); }
    protected Pool() { } // Placeholder: for subclasses and for loading snapshots

    public partial interface IPoolable
    {
        void Reset();
    }
}
