using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Hypergryph.ToolKits;

public partial class ObjectPool
{
    public const int DEFAULT_POOL_SIZE = 20;
    public Stack<object> m_Stack;
    public Func<object> m_ActionNew;
    public Action<object> m_ActionOnGet;
    public Action<object> m_ActionOnRelease;
    public int m_poolSize;

    public int countInactive
    {
        [Rva(0x69b4250)] get { return m_Stack.Count; }
    }
    [Rva(0x69b4100)] public ObjectPool(Func<object> actionNew, int poolSize, Action<object> actionOnGet, Action<object> actionOnRelease) { m_Stack=new();m_ActionNew=actionNew;m_ActionOnGet=actionOnGet;m_ActionOnRelease=actionOnRelease;m_poolSize=poolSize<=0?DEFAULT_POOL_SIZE:poolSize;if(m_ActionNew==null)throw new InvalidOperationException("A valid creator (actionNew) must be provided to use the ObjectPool."); }
    [Rva(0x69b3f90)] public object Get() { object element=m_Stack.Count==0?m_ActionNew():m_Stack.Pop();m_ActionOnGet?.Invoke(element);return element; }
    [Rva(0x69b4030)] public void Release(object element) { if(element==null)return;int count=m_Stack.Count;if(count>0&&ReferenceEquals(m_Stack.Peek(),element))return;m_ActionOnRelease?.Invoke(element);if(count<m_poolSize)m_Stack.Push(element); }
    protected ObjectPool() { } // Placeholder: for subclasses and for loading snapshots
}
