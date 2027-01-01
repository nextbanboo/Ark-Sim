using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ReusableList<T> : List<T>, Torappu.ObjectPool.IReusable, IDisposable
{
    public ListPool<T> m_parentPool;

    public ReusableList(int capacity, ListPool<T> pool) : base(capacity) { m_parentPool = pool; }
    public ReusableList() {  }
    public void Dispose() { if (m_parentPool != null) m_parentPool.Recycle(this); }
    public void OnAllocate() { Clear(); }
    public void OnRecycle() { }
    public static ReusableList<T> FlagOnly_CreateFakeReusableList() { return new ReusableList<T>(); }
}
