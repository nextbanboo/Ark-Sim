using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine.Pool;

/// <summary>Written from machine code (0x5488780, 0x5488a80, 0x5488e80). Release builds do not check for double returns</summary>
public partial class ObjectPool<T> : IDisposable, IObjectPool<T> where T : class
{
    public readonly List<T> m_List;
    public readonly Func<T> m_CreateFunc;
    public readonly Action<T> m_ActionOnGet;
    public readonly Action<T> m_ActionOnRelease;
    public readonly Action<T> m_ActionOnDestroy;
    public readonly int m_MaxSize;
    public bool m_CollectionCheck;

    public int CountAll { get; set; }
    public int CountInactive
    {
        get { return m_List.Count; }
    }
    public ObjectPool(Func<T> createFunc, Action<T> actionOnGet, Action<T> actionOnRelease, Action<T> actionOnDestroy, bool collectionCheck, int defaultCapacity, int maxSize) { throw new NoImpl(0x0); }
    public T Get()
    {
        T val;
        if (m_List.Count == 0) { val = m_CreateFunc(); CountAll++; }
        else { int index = m_List.Count - 1; val = m_List[index]; m_List.RemoveAt(index); }
        m_ActionOnGet?.Invoke(val);
        return val;
    }
    public PooledObject<T> Get(out T v) { return new PooledObject<T>(v = Get(), this); }
    public void Release(T element)
    {
        m_ActionOnRelease?.Invoke(element);
        if (CountInactive < m_MaxSize) m_List.Add(element);
        else { CountAll--; m_ActionOnDestroy?.Invoke(element); }
    }
    public void Clear() { throw new NoImpl(0x0); }
    public void Dispose() { throw new NoImpl(0x0); }
}
