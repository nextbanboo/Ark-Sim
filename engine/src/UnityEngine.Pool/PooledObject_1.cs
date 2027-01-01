using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine.Pool;

public partial struct PooledObject<T> : IDisposable where T : class
{
    public readonly T m_ToReturn;
    public readonly IObjectPool<T> m_Pool;

    public PooledObject(T value, IObjectPool<T> pool) { m_ToReturn = value; m_Pool = pool; }
    void IDisposable.Dispose() { m_Pool.Release(m_ToReturn); }
}
