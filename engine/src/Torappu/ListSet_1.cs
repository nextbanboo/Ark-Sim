using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ListSet<TItem> : IEnumerable, IEnumerable<TItem>
{
    public List<TItem> m_items;

    public int count
    {
        get { return m_items.Count; }
    }
    public bool isEmpty
    {
        get { return m_items.Count == 0; }
    }
    public TItem this[int index]
    {
        get { return m_items[index]; }
    }
    public ListSet() { m_items=new List<TItem>(0); }
    public ListSet(int capacity) { m_items = new List<TItem>(capacity); }
    public void Clear() { m_items.Clear(); }
    public bool Contains(TItem item) { for(int i=0;i<m_items.Count;i++)if(m_items[i].Equals(item))return true;return false; }
    public bool Add(TItem item) { if(Contains(item))return false; m_items.Add(item); return true; }
    public void AddRange(IList<TItem> items) { throw new NoImpl(0x0); }
    public void RemoveRange(IEnumerable<TItem> items) { throw new NoImpl(0x0); }
    public bool Remove(TItem item) { return m_items.Remove(item); }
    public void RemoveAt(int index) { m_items.RemoveAt(index); }
    public IEnumerator<TItem> GetEnumerator() { return m_items.GetEnumerator(); }
    public TItem[] ToArray() { throw new NoImpl(0x0); }
    public List<TItem> GetInternalList() { throw new NoImpl(0x0); }
    IEnumerator IEnumerable.GetEnumerator() { return GetEnumerator(); }
}
