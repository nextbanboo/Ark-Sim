using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class EnumIntStructDictionary<TKey, TValue> where TKey : struct where TValue : struct
{
    public Hypergryph.ToolKits.LocalGenericPool<StructWrapper<TValue>> m_wrapperPool;
    public Dictionary<int, StructWrapper<TValue>> m_impl;

    public TValue this[TKey key]
    {
        get { throw new NoImpl(0x0); }
        set { throw new NoImpl(0x0); }
    }
    public ICollection<TKey> Keys
    {
        get { throw new NoImpl(0x0); }
    }
    public ICollection<StructWrapper<TValue>> Values
    {
        get { throw new NoImpl(0x0); }
    }
    public int Count
    {
        get { throw new NoImpl(0x0); }
    }
    public EnumIntStructDictionary<TKey, TValue>.KeyValueEnumerator GetEnumerator() { throw new NoImpl(0x0); }
    public void Add(TKey key, TValue value) { throw new NoImpl(0x0); }
    public void Add(KeyValuePair<TKey, TValue> pair) { throw new NoImpl(0x0); }
    public void Clear() { throw new NoImpl(0x0); }
    public bool ContainsKey(TKey key) { throw new NoImpl(0x0); }
    public bool Remove(TKey key) { throw new NoImpl(0x0); }
    public bool TryGetValue(TKey key, out TValue value) { throw new NoImpl(0x0); }
    public EnumIntStructDictionary() { throw new NoImpl(0x0); }

    public partial struct KeyValueEnumerator
    {
        public Dictionary<int, StructWrapper<TValue>>.Enumerator m_enumerator;

        public KeyValuePair<TKey, TValue> Current
        {
            get { throw new NoImpl(0x0); }
        }
        public KeyValueEnumerator(Dictionary<int, StructWrapper<TValue>> dictionary) : this() { throw new NoImpl(0x0); }
        public bool MoveNext() { throw new NoImpl(0x0); }
        public void Dispose() { throw new NoImpl(0x0); }
    }
}
