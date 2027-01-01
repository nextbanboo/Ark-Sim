using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PriorityQueue<T> : IEnumerable, IEnumerable<T> where T : IComparable<T>
{
    public List<T> m_list;

    public int count
    {
        get { return m_list.Count; }
    }
    public bool isEmpty
    {
        get { return m_list.Count == 0; }
    }
    public T this[int index]
    {
        get { return m_list[index]; }
        set { throw new NoImpl(0x0); }
    }
    public PriorityQueue() { m_list = new List<T>(); }
    public PriorityQueue(int capacity) { m_list = new List<T>(capacity); }
    public PriorityQueue(IList<T> items)
    {
        m_list = new List<T>();
        for (int i = 0; i < items.Count; i++) Add(items[i]);
    }
    public void Add(T item) { int i = 0; while (i < m_list.Count) { if (item.CompareTo(m_list[i]) > 0) { i++; continue; } m_list.Insert(i, item); return; } m_list.Add(item); }
    public bool Remove(T item) { return m_list.Remove(item); }
    public void RemoveLast() { m_list.RemoveAt(m_list.Count - 1); }
    public T Pop() { throw new NoImpl(0x0); }
    public void Clear() { m_list.Clear(); }
    public IEnumerator<T> GetEnumerator() { throw new NoImpl(0x0); }
    IEnumerator IEnumerable.GetEnumerator() { throw new NoImpl(0x0); }
    public T Peek() { throw new NoImpl(0x0); }
    public bool TryPeek(out T head) { throw new NoImpl(0x0); }
}
