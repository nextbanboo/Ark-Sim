using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Hypergryph.ToolKits;

public partial class LocalGenericPool<T> where T : class, new()
{
    public const int DEFAULT_LOCAL_POOL_SIZE = 10000000;
    public ObjectPool m_pool;
    public Action<T> m_actionOnRelease;

    public LocalGenericPool(Action<T> actionOnRelease, int poolSize) { throw new NoImpl(0x0); }
    public T Get() { return m_pool.Get() as T; }
    public void Release(T item) { m_pool.Release(item); }
    public void _OnRelease(object obj) { if(obj is T value)m_actionOnRelease?.Invoke(value); }
    protected LocalGenericPool() { } // Placeholder: for subclasses and for loading snapshots
}
