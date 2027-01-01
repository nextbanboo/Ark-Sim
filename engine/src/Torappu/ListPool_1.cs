using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ListPool<T>
{
    public ListPool<T>.Options m_options;
    public Torappu.ObjectPool.ObjectPool<ReusableList<T>> m_objectPool;

    public int allLoadedCnt
    {
        get { throw new NoImpl(0x0); }
    }
    public int availableUnusedCnt
    {
        get { throw new NoImpl(0x0); }
    }
    public ListPool(ListPool<T>.Options options) { throw new NoImpl(0x0); }
    public ReusableList<T> Allocate() { return m_objectPool.Allocate(); }
    public void Recycle(ReusableList<T> list) { m_objectPool.Recycle(list); }
    public void Reset() { throw new NoImpl(0x0); }
    public void ClearUsingLinksOnly() { throw new NoImpl(0x0); }
    public ReusableList<T> _NewList() { return new ReusableList<T>(m_options.initListCapacity, this); }
    protected ListPool() { } // Placeholder: for subclasses and for loading snapshots

    public partial struct Options
    {
        public int preloadSize;
        public int initListCapacity;

    }
}
