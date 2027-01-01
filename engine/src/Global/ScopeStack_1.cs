using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class ScopeStack<T>
{
    public List<ScopeStack<T>.Scope<T>> m_scopeStack;
    public Action<T> onBeforePop;

    public int Count
    {
        get { return m_scopeStack.Count; }
    }
    public ScopeStack<T>.Scope<T> this[int index]
    {
        get { throw new NoImpl(0x0); }
        set { throw new NoImpl(0x0); }
    }
    public T PeekScopeValue(T defaultValue) { throw new NoImpl(0x0); }
    public T GetScopeValue(int index) { throw new NoImpl(0x0); }
    public bool TryPeekScopeValue(out T result) { throw new NoImpl(0x0); }
    public ScopeStack<T>.Scope<T> PushScopeValue(T value) { var s=new Scope<T>{value=value,stackRef=this};m_scopeStack.Add(s);return s; }
    public void PopScope() { onBeforePop?.Invoke(m_scopeStack[m_scopeStack.Count-1].value);m_scopeStack.RemoveAt(m_scopeStack.Count-1); }
    public ScopeStack() { m_scopeStack=new List<ScopeStack<T>.Scope<T>>(); }

    public partial struct Scope<TValue> : IDisposable
    {
        public TValue value;
        public ScopeStack<TValue> stackRef;

        public void Dispose() { if(stackRef!=null){stackRef.PopScope();stackRef=null;} }
    }
}
