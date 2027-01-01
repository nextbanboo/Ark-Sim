using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ListDict<TKey, TValue> : List<KeyValuePair<TKey, TValue>>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IListDict
{
    public ListDict<TKey, TValue>.Equality m_equals;

    public TValue this[TKey key]
    {
        get { int i=IndexOf(key);return i<0?default:base[i].Value; }
        set { int i=IndexOf(key); var pair=_MakePair(key,value); if(i<0)base.Add(pair);else base[i]=pair; }
    }
    public ICollection<TKey> Keys
    {
        get { throw new NoImpl(0x0); }
    }
    public ICollection<TValue> Values
    {
        get { throw new NoImpl(0x0); }
    }
    public KeyValuePair<TKey, TValue> Get(int index) { return base[index]; }
    public void Set(int index, KeyValuePair<TKey, TValue> value) { base[index]=value; }
    public ListDict() { _SetEquals(null); }
    public ListDict(ListDict<TKey, TValue>.Equality equals) { _SetEquals(equals); }
    public ListDict(ListDict<TKey, TValue> another, ListDict<TKey, TValue>.Equality equals)
    {
        base.AddRange(another);
        _SetEquals(equals);
    }
    public ListDict(IEnumerable<KeyValuePair<TKey, TValue>> collection, ListDict<TKey, TValue>.Equality equals)
    {
        base.AddRange(collection);
        _SetEquals(equals);
    }
    public void Add(KeyValuePair<TKey, TValue> pair) { this[pair.Key]=pair.Value; }
    public void Add(TKey key, TValue value) { this[key]=value; } // Replace it if the key already exists
    public bool ContainsKey(TKey key) { return IndexOf(key)>=0; }
    public bool Remove(TKey key) { int i=IndexOf(key);if(i<0)return false;RemoveAt(i);return true; }
    public bool TryGetValue(TKey key, out TValue value) { int i=IndexOf(key); if(i<0){value=default;return false;} value=base[i].Value;return true; }
    public int IndexOf(TKey key) { for(int i=0;i<Count;i++){var eq=m_equals; var pair=base[i];if(eq(key,pair.Key))return i;}return -1; }
    public bool TryGetAndRemove(TKey key, out TValue value) { int i=IndexOf(key); if(i<0){value=default;return false;} value=base[i].Value;RemoveAt(i);return true; }
    public KeyValuePair<TKey, TValue> _MakePair(TKey key, TValue value) { return new KeyValuePair<TKey,TValue>(key,value); }
    public void _SetEquals(ListDict<TKey, TValue>.Equality equals) { m_equals = equals ?? EqualityComparer<TKey>.Default.Equals; }

    public delegate bool Equality(TKey v1, TKey v2);
}
