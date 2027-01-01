using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class UnorderedArray<T> : IEnumerable<T>, IEnumerable
{
    public T[] m_items;
    public Dictionary<T, int> m_itemMap;

    public int count { get; set; }
    public T this[int index]
    {
        get { return m_items[index]; }
    }
    public UnorderedArray(int capacity) { throw new NoImpl(0x0); }
    public void Add(T item) { if (m_itemMap.ContainsKey(item)) return; m_items[count] = item; m_itemMap.Add(item, count++); }
    public bool Remove(T item) { if (!m_itemMap.TryGetValue(item, out int idx)) return false; count--; T tmp = m_items[idx]; m_items[idx] = m_items[count]; m_items[count] = tmp; if (idx != count) m_itemMap[m_items[idx]] = idx; m_itemMap.Remove(item); return true; }
    public bool Contains(T item) { throw new NoImpl(0x0); }
    public UnorderedArray<T>.Enumerator GetEnumerator() { return new Enumerator(m_items, count); }
    IEnumerator<T> IEnumerable<T>.GetEnumerator() { return GetEnumerator(); }
    IEnumerator IEnumerable.GetEnumerator() { return GetEnumerator(); }
    protected UnorderedArray() { } // Placeholder: for subclasses and for loading snapshots

    public partial struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
    {
        public T[] m_items;
        public int m_index;
        public int m_count;

        public T Current
        {
            get { return m_items[m_index]; }
        }
        object IEnumerator.Current
        {
            get { return Current; }
        }
        public Enumerator(T[] items, int count) : this() { m_items = items; m_count = count; m_index = count; }
        public bool MoveNext() { return --m_index >= 0; }
        public void Reset() { throw new NoImpl(0x0); }
        public void Dispose() { }
    }
}
