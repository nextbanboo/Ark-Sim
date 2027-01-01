using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class EnumIntDictionary<TKey, TValue> where TKey : struct where TValue : class
{
    public Dictionary<int, TValue> m_impl;

    public TValue this[TKey key]
    {
        get { throw new NoImpl(0x0); }
        set { throw new NoImpl(0x0); }
    }
    public ICollection<TKey> Keys
    {
        get { throw new NoImpl(0x0); }
    }
    public ICollection<TValue> Values
    {
        get { throw new NoImpl(0x0); }
    }
    public int Count
    {
        get { throw new NoImpl(0x0); }
    }
    public void Add(TKey key, TValue value) { m_impl.Add(UnityEngine._Enum.Int(key), value); }
    public void Add(KeyValuePair<TKey, TValue> item) { Add(item.Key, item.Value); }
    public void Clear() { throw new NoImpl(0x0); }
    public bool Contains(KeyValuePair<TKey, TValue> item) { throw new NoImpl(0x0); }
    public bool ContainsKey(TKey key) { throw new NoImpl(0x0); }
    public EnumIntDictionary<TKey, TValue>.KeyValueEnumerator GetEnumerator() { throw new NoImpl(0x0); }
    public bool Remove(TKey key) { throw new NoImpl(0x0); }
    public bool Remove(KeyValuePair<TKey, TValue> item) { throw new NoImpl(0x0); }
    public bool TryGetValue(TKey key, out TValue value) { return m_impl.TryGetValue(UnityEngine._Enum.Int(key), out value); }
    public EnumIntDictionary() { m_impl = new Dictionary<int, TValue>(); }

    public partial struct KeyValueEnumerator
    {
        public Dictionary<int, TValue>.Enumerator m_enumerator;

        public KeyValuePair<TKey, TValue> Current
        {
            get { throw new NoImpl(0x0); }
        }
        public KeyValueEnumerator(Dictionary<int, TValue> dictionary) : this() { throw new NoImpl(0x0); }
        public bool MoveNext() { throw new NoImpl(0x0); }
        public void Dispose() { throw new NoImpl(0x0); }
    }
}
