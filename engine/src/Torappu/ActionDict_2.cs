using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActionDict<TKey, TPair> : IDictionary<TKey, ActionArray>, ICollection<KeyValuePair<TKey, ActionArray>>, IEnumerable<KeyValuePair<TKey, ActionArray>>, IEnumerable where TKey : IComparable where TPair : ActionKV<TKey>, new()
{
    public List<TPair> _items;

    public int Count
    {
        get { return _items.Count; }
    }
    public bool IsReadOnly
    {
        get { throw new NoImpl(0x0); }
    }
    public object this[object key]
    {
        get { return this[(TKey)key]; }
        set { throw new NoImpl(0x0); }
    }
    public bool IsSynchronized
    {
        get { throw new NoImpl(0x0); }
    }
    public object SyncRoot
    {
        get { throw new NoImpl(0x0); }
    }
    public bool IsFixedSize
    {
        get { throw new NoImpl(0x0); }
    }
    public ActionArray this[TKey key]
    {
        get { int i = IndexOf(key); return i < 0 ? null : this[i].Value; }
        set { throw new NoImpl(0x0); }
    }
    public KeyValuePair<TKey, ActionArray> this[int index]
    {
        get { if (_items == null) throw new IndexOutOfRangeException(); TPair p = _items[index]; return new KeyValuePair<TKey, ActionArray>(p.key, p.value); }
        set { throw new NoImpl(0x0); }
    }
    public ICollection<TKey> Keys
    {
        get { throw new NoImpl(0x0); }
    }
    public ICollection<ActionArray> Values
    {
        get { throw new NoImpl(0x0); }
    }
    public void CopyTo(Array array, int index) { throw new NoImpl(0x0); }
    public bool Contains(object key) { throw new NoImpl(0x0); }
    public void Remove(object key) { throw new NoImpl(0x0); }
    public void Add(object key, object value) { Add((TKey)key, (ActionArray)value); }
    public bool Contains(KeyValuePair<TKey, ActionArray> kv) { throw new NoImpl(0x0); }
    public void Clear() { throw new NoImpl(0x0); }
    public bool TryGetValue(TKey key, out ActionArray value) { throw new NoImpl(0x0); }
    public int IndexOf(TKey key)
    {
        for (int index = 0; index < Count; ++index)
            if (key.CompareTo(this[index].Key) == 0) return index;
        return -1;
    }
    IEnumerator<KeyValuePair<TKey, ActionArray>> IEnumerable<KeyValuePair<TKey, ActionArray>>.GetEnumerator() { throw new NoImpl(0x0); }
    public IEnumerator GetEnumerator() { throw new NoImpl(0x0); }
    public void CopyTo(KeyValuePair<TKey, ActionArray>[] target, int index) { throw new NoImpl(0x0); }
    public void Add(TKey key, ActionArray value) { var p = new TPair(); p.key = key; p.value = value; _items.Add(p); }
    public void Add(KeyValuePair<TKey, ActionArray> kv) { Add(kv.Key, kv.Value); }
    public bool ContainsKey(TKey key) { throw new NoImpl(0x0); }
    public bool Remove(TKey key) { throw new NoImpl(0x0); }
    public bool Remove(KeyValuePair<TKey, ActionArray> kv) { throw new NoImpl(0x0); }
    public ActionDict() { _items = new List<TPair>(); }
}
