using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Collections;

public sealed partial class OrderedDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IList<KeyValuePair<TKey, TValue>>
{
    public Dictionary<TKey, int> dictionary;
    public List<TKey> keys;
    public List<TValue> values;
    public int version;
    public const string CollectionModifiedMessage = "Collection was modified; enumeration operation may not execute.";
    public const string EditReadOnlyListMessage = "An attempt was made to edit a read-only list.";
    public const string IndexOutOfRangeMessage = "The index is negative or outside the bounds of the collection.";

    public IEqualityComparer<TKey> Comparer
    {
        get { throw new NoImpl(0x0); }
    }
    public OrderedDictionary<TKey, TValue>.KeyCollection Keys
    {
        get { throw new NoImpl(0x0); }
    }
    public OrderedDictionary<TKey, TValue>.ValueCollection Values
    {
        get { throw new NoImpl(0x0); }
    }
    public TValue this[int index]
    {
        get { throw new NoImpl(0x0); }
        set { throw new NoImpl(0x0); }
    }
    public TValue this[TKey key]
    {
        get { throw new NoImpl(0x0); }
        set { throw new NoImpl(0x0); }
    }
    public int Count
    {
        get { throw new NoImpl(0x0); }
    }
    KeyValuePair<TKey, TValue> IList<KeyValuePair<TKey, TValue>>.this[int index]
    {
        get { throw new NoImpl(0x0); }
        set { throw new NoImpl(0x0); }
    }
    ICollection<TKey> IDictionary<TKey, TValue>.Keys
    {
        get { throw new NoImpl(0x0); }
    }
    ICollection<TValue> IDictionary<TKey, TValue>.Values
    {
        get { throw new NoImpl(0x0); }
    }
    bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly
    {
        get { throw new NoImpl(0x0); }
    }
    public OrderedDictionary() { throw new NoImpl(0x0); }
    public OrderedDictionary(int capacity) { throw new NoImpl(0x0); }
    public OrderedDictionary(IEqualityComparer<TKey> comparer) { throw new NoImpl(0x0); }
    public OrderedDictionary(int capacity, IEqualityComparer<TKey> comparer) { throw new NoImpl(0x0); }
    public void Add(TKey key, TValue value) { throw new NoImpl(0x0); }
    public void Insert(int index, TKey key, TValue value) { throw new NoImpl(0x0); }
    public bool ContainsKey(TKey key) { throw new NoImpl(0x0); }
    public TKey GetKey(int index) { throw new NoImpl(0x0); }
    public int IndexOf(TKey key) { throw new NoImpl(0x0); }
    public bool Remove(TKey key) { throw new NoImpl(0x0); }
    public void RemoveAt(int index) { throw new NoImpl(0x0); }
    public bool TryGetValue(TKey key, out TValue value) { if (dictionary.TryGetValue(key, out int i)) { value = values[i]; return true; } value = default; return false; }
    public void Clear() { throw new NoImpl(0x0); }
    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() { throw new NoImpl(0x0); }
    int IList<KeyValuePair<TKey, TValue>>.IndexOf(KeyValuePair<TKey, TValue> item) { throw new NoImpl(0x0); }
    void IList<KeyValuePair<TKey, TValue>>.Insert(int index, KeyValuePair<TKey, TValue> item) { throw new NoImpl(0x0); }
    void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item) { throw new NoImpl(0x0); }
    bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item) { throw new NoImpl(0x0); }
    void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { throw new NoImpl(0x0); }
    bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item) { throw new NoImpl(0x0); }
    IEnumerator IEnumerable.GetEnumerator() { throw new NoImpl(0x0); }

    public partial class KeyCollection {
    } // Empty shell: not translated

    public partial class ValueCollection {
    } // Empty shell: not translated
}
