using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class DoubleBufferedList<T> : IEnumerable<T>, IEnumerable
{
    public List<T> m_internalList;
    public List<T> m_cachedBuffer;
    public ushort m_eCounter;
    public Stack<DoubleBufferedList<T>.ForwardEnumerator> m_forwardEnumeratorPool;
    public Stack<DoubleBufferedList<T>.BackwardEnumerator> m_backwardEnumeratorPool;

    public int count
    {
        get { return m_internalList.Count; }
    }
    public bool isEmpty
    {
        get { throw new NoImpl(0x0); }
    }
    public bool isInLoop
    {
        get { return m_eCounter>0; }
    }
    public DoubleBufferedList() { m_forwardEnumeratorPool=new();m_backwardEnumeratorPool=new();m_internalList=new();m_cachedBuffer=new(); }
    public DoubleBufferedList(int capacity) { m_forwardEnumeratorPool=new();m_backwardEnumeratorPool=new();m_internalList=new(capacity);m_cachedBuffer=new(capacity); }
    public virtual void Add(T element) { m_internalList.Add(element); }
    public bool Remove(T element) { return m_internalList.Remove(element); }
    public void Clear() { m_internalList.Clear(); }
    IEnumerator<T> IEnumerable<T>.GetEnumerator() { return GetEnumerator(); }
    public ForwardEnumerator GetEnumerator() { if(unchecked(m_eCounter++)==0)_Copy();if(m_forwardEnumeratorPool.Count==0)return new ForwardEnumerator(m_cachedBuffer,_ForwardEnumeratorOnDispose);var e=m_forwardEnumeratorPool.Pop();e.Reset(m_cachedBuffer);return e; }
    internal void _Copy() { var c = m_cachedBuffer; var l = m_internalList; int n = l.Count; if (n == c.Count) { System.Runtime.InteropServices.CollectionsMarshal.AsSpan(l).CopyTo(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(c)); return; } if (c.Count > 0) c.Clear(); if (n > 16 || n > c.Capacity) c.AddRange(l); else for (int i = 0; i < n; i++) c.Add(l[i]); }
    public bool Contains(T item) { return m_internalList.Contains(item); }
    public BackwardEnumerator GetInversedEnumerator() { if(unchecked(m_eCounter++)==0)_Copy();if(m_backwardEnumeratorPool.Count==0)return new BackwardEnumerator(m_cachedBuffer,_BackwardEnumeratorOnDispose);var e=m_backwardEnumeratorPool.Pop();e.Reset(m_cachedBuffer);return e; }
    IEnumerator IEnumerable.GetEnumerator() { return GetEnumerator(); }
    public void _ForwardEnumeratorOnDispose(DoubleBufferedList<T>.ForwardEnumerator enumerator) { unchecked{m_eCounter--;}m_forwardEnumeratorPool.Push(enumerator); }
    public void _BackwardEnumeratorOnDispose(DoubleBufferedList<T>.BackwardEnumerator enumerator) { unchecked{m_eCounter--;}m_backwardEnumeratorPool.Push(enumerator); }

    public partial class ForwardEnumerator : IEnumerator<T>, IEnumerator, IDisposable
    {
        public IList<T> m_items;
        public int m_cursor;
        public bool m_disposed;
        public Action<DoubleBufferedList<T>.ForwardEnumerator> m_onDisposed;

        public T Current
        {
            get { return System.Runtime.CompilerServices.Unsafe.As<List<T>>(m_items)[m_cursor]; /* everything in it is m_cachedBuffer */ }
        }
        object IEnumerator.Current
        {
            get { return Current; }
        }
        public ForwardEnumerator(IList<T> items, Action<DoubleBufferedList<T>.ForwardEnumerator> onDisposed) { m_cursor=-1;m_items=items;m_disposed=false;m_onDisposed=onDisposed; }
        public bool MoveNext() { return ++m_cursor<System.Runtime.CompilerServices.Unsafe.As<List<T>>(m_items).Count; }
        public void Reset() { m_cursor=-1;m_disposed=false; }
        public void Reset(IList<T> items) { m_cursor=-1;m_items=items;m_disposed=false; }
        public void Dispose() { if(m_disposed)UnityEngine.DLog.LogError("ForwardEnumerator is already disposed!");if(m_onDisposed!=null&&!m_disposed){m_disposed=true;m_onDisposed(this);} }
        protected ForwardEnumerator() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class BackwardEnumerator : IEnumerator<T>, IEnumerator, IDisposable
    {
        public IList<T> m_items;
        public int m_cursor;
        public bool m_disposed;
        public Action<DoubleBufferedList<T>.BackwardEnumerator> m_onDisposed;

        public T Current
        {
            get { return System.Runtime.CompilerServices.Unsafe.As<List<T>>(m_items)[m_cursor]; /* everything in it is m_cachedBuffer */ }
        }
        object IEnumerator.Current
        {
            get { return Current; }
        }
        public BackwardEnumerator(IList<T> items, Action<DoubleBufferedList<T>.BackwardEnumerator> onDisposed) { m_cursor=items.Count;m_items=items;m_disposed=false;m_onDisposed=onDisposed; }
        public bool MoveNext() { return --m_cursor>=0; }
        public void Reset() { m_cursor=m_items.Count;m_disposed=false; }
        public void Reset(IList<T> items) { m_cursor=m_items.Count;m_items=items;m_disposed=false; }
        public void Dispose() { if(m_disposed)UnityEngine.DLog.LogError("BackwardEnumerator is already disposed!");if(m_onDisposed!=null&&!m_disposed){m_disposed=true;m_onDisposed(this);} }
        protected BackwardEnumerator() { } // Placeholder: for subclasses and for loading snapshots
    }
}
