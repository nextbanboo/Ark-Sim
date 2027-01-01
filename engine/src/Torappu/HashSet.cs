using System;
using System.Collections;
using System.Collections.Generic;

namespace Torappu;

/// <summary>A set written after the original System.Core algorithm. It differs from the .NET 8 one in a single way: once emptied it starts placing from the beginning again, so the iteration order differs after adding more.
/// It lives in the Torappu namespace, so HashSet in Torappu.* code refers to this one.</summary>
public class HashSet<T> : ISet<T>, IReadOnlyCollection<T>
{
    public struct Slot { public int hashCode, next; public T value; }
    public int[] _buckets; public Slot[] _slots; public int _count, _lastIndex, _freeList = -1, _version; public IEqualityComparer<T> _comparer;
    public HashSet() : this((IEqualityComparer<T>)null) { }
    public HashSet(int capacity) : this((IEqualityComparer<T>)null) { if (capacity > 0) Initialize(capacity); }
    public HashSet(IEqualityComparer<T> comparer) { _comparer = comparer ?? EqualityComparer<T>.Default; }
    public HashSet(IEnumerable<T> collection) : this(collection, null) { }
    public HashSet(IEnumerable<T> collection, IEqualityComparer<T> comparer) : this(comparer)
    {
        if (collection is HashSet<T> o && Equals(o._comparer, _comparer)) { CopyFrom(o); return; }
        Initialize(collection is ICollection<T> c ? c.Count : 0); UnionWith(collection); if (_count > 0 && _slots.Length / _count > 3) TrimExcess();
    }
    public int Count => _count;
    public IEqualityComparer<T> Comparer => _comparer;
    public bool IsReadOnly => false;
    static readonly int[] Primes = { 3, 7, 11, 17, 23, 29, 37, 47, 59, 71, 89, 107, 131, 163, 197, 239, 293, 353, 431, 521, 631, 761, 919, 1103, 1327, 1597, 1931, 2333, 2801, 3371, 4049, 4861, 5839, 7013, 8419, 10103, 12143, 14591, 17519, 21023, 25229, 30293, 36353, 43627, 52361, 62851, 75431, 90523, 108631, 130363, 156437, 187751, 225307, 270371, 324449, 389357, 467237, 560689, 672827, 807403, 968897, 1162687, 1395263 };
    static int GetPrime(int min) { foreach (int p in Primes) if (p >= min) return p; throw new InvalidOperationException(); }
    int Initialize(int capacity) { int n = GetPrime(capacity); _buckets = new int[n]; _slots = new Slot[n]; return n; }
    int Hash(T v) => v == null ? 0 : _comparer.GetHashCode(v) & 0x7FFFFFFF;
    void CopyFrom(HashSet<T> o)
    {
        int count = o._count; if (count == 0) return;
        if (GetPrime((count + 1) * 2) >= o._buckets.Length) { _buckets = (int[])o._buckets.Clone(); _slots = (Slot[])o._slots.Clone(); _lastIndex = o._lastIndex; _freeList = o._freeList; }
        else { Initialize(count); int k = 0; for (int i = 0; i < o._lastIndex; i++) if (o._slots[i].hashCode >= 0) { Put(k, o._slots[i].hashCode, o._slots[i].value); k++; } _lastIndex = k; }
        _count = count;
    }
    void Put(int i, int h, T v) { int b = h % _buckets.Length; _slots[i].hashCode = h; _slots[i].value = v; _slots[i].next = _buckets[b] - 1; _buckets[b] = i + 1; }
    int Find(T item) { if (_buckets == null) return -1; int h = Hash(item); for (int i = _buckets[h % _buckets.Length] - 1; i >= 0; i = _slots[i].next) if (_slots[i].hashCode == h && _comparer.Equals(_slots[i].value, item)) return i; return -1; }
    public bool Contains(T item) => Find(item) >= 0;
    public bool TryGetValue(T equalValue, out T actualValue) { int i = Find(equalValue); actualValue = i >= 0 ? _slots[i].value : default; return i >= 0; }
    void ICollection<T>.Add(T item) => Add(item);
    public bool Add(T value)
    {
        if (_buckets == null) Initialize(0);
        if (Find(value) >= 0) return false;
        int h = Hash(value), index;
        if (_freeList >= 0) { index = _freeList; _freeList = _slots[index].next; }
        else { if (_lastIndex == _slots.Length) Resize(GetPrime(_count * 2)); index = _lastIndex++; }
        Put(index, h, value); _count++; _version++; return true;
    }
    void Resize(int n)
    {
        var s = new Slot[n]; if (_slots != null) Array.Copy(_slots, s, _lastIndex); _slots = s; _buckets = new int[n];
        for (int i = 0; i < _lastIndex; i++) { int b = s[i].hashCode % n; s[i].next = _buckets[b] - 1; _buckets[b] = i + 1; }
    }
    public bool Remove(T item)
    {
        if (_buckets == null) return false;
        int h = Hash(item), b = h % _buckets.Length, last = -1;
        for (int i = _buckets[b] - 1; i >= 0; last = i, i = _slots[i].next)
            if (_slots[i].hashCode == h && _comparer.Equals(_slots[i].value, item))
            {
                if (last < 0) _buckets[b] = _slots[i].next + 1; else _slots[last].next = _slots[i].next;
                _slots[i].hashCode = -1; _slots[i].value = default; _slots[i].next = _freeList; _count--; _version++;
                if (_count == 0) { _lastIndex = 0; _freeList = -1; } else _freeList = i;
                return true;
            }
        return false;
    }
    public void Clear() { if (_lastIndex > 0) { Array.Clear(_slots, 0, _lastIndex); Array.Clear(_buckets, 0, _buckets.Length); _lastIndex = 0; _count = 0; _freeList = -1; } _version++; }
    public int RemoveWhere(Predicate<T> match) { int n = 0; for (int i = 0; i < _lastIndex; i++) if (_slots[i].hashCode >= 0) { T v = _slots[i].value; if (match(v) && Remove(v)) n++; } return n; }
    public void TrimExcess()
    {
        if (_count == 0) { _buckets = null; _slots = null; _version++; return; }
        int n = GetPrime(_count), k = 0; var s = new Slot[n]; var b = new int[n];
        for (int i = 0; i < _lastIndex; i++) if (_slots[i].hashCode >= 0) { s[k] = _slots[i]; int q = s[k].hashCode % n; s[k].next = b[q] - 1; b[q] = k + 1; k++; }
        _lastIndex = k; _slots = s; _buckets = b; _freeList = -1;
    }
    public void UnionWith(IEnumerable<T> other) { foreach (T x in other) Add(x); }
    public void ExceptWith(IEnumerable<T> other) { if (_count == 0) return; if (other == this) { Clear(); return; } foreach (T x in other) Remove(x); }
    public void IntersectWith(IEnumerable<T> other)
    {
        if (_count == 0 || other == this) return;
        var keep = other as HashSet<T> ?? new HashSet<T>(other, _comparer); for (int i = 0; i < _lastIndex; i++) if (_slots[i].hashCode >= 0 && !keep.Contains(_slots[i].value)) Remove(_slots[i].value);
    }
    public void SymmetricExceptWith(IEnumerable<T> other) { if (_count == 0) { UnionWith(other); return; } if (other == this) { Clear(); return; } foreach (T x in new HashSet<T>(other, _comparer)) if (!Remove(x)) Add(x); }
    public bool Overlaps(IEnumerable<T> other) { if (_count == 0) return false; foreach (T x in other) if (Contains(x)) return true; return false; }
    public bool IsSubsetOf(IEnumerable<T> other) { var o = other as HashSet<T> ?? new HashSet<T>(other, _comparer); foreach (T x in this) if (!o.Contains(x)) return false; return true; }
    public bool IsSupersetOf(IEnumerable<T> other) { foreach (T x in other) if (!Contains(x)) return false; return true; }
    public bool IsProperSubsetOf(IEnumerable<T> other) { var o = other as HashSet<T> ?? new HashSet<T>(other, _comparer); return o._count > _count && IsSubsetOf(o); }
    public bool IsProperSupersetOf(IEnumerable<T> other) { var o = other as HashSet<T> ?? new HashSet<T>(other, _comparer); return _count > o._count && IsSupersetOf(o); }
    public bool SetEquals(IEnumerable<T> other) { var o = other as HashSet<T> ?? new HashSet<T>(other, _comparer); return o._count == _count && IsSupersetOf(o); }
    public void CopyTo(T[] array) => CopyTo(array, 0, _count);
    public void CopyTo(T[] array, int at) => CopyTo(array, at, _count);
    public void CopyTo(T[] array, int at, int count) { int n = 0; for (int i = 0; i < _lastIndex && n < count; i++) if (_slots[i].hashCode >= 0) array[at + n++] = _slots[i].value; }
    public Enumerator GetEnumerator() => new Enumerator(this);
    IEnumerator<T> IEnumerable<T>.GetEnumerator() => new Enumerator(this);
    IEnumerator IEnumerable.GetEnumerator() => new Enumerator(this);
    public struct Enumerator : IEnumerator<T>
    {
        public HashSet<T> _set; public int _index, _version; public T _current;
        internal Enumerator(HashSet<T> set) { _set = set; _index = 0; _version = set._version; _current = default; }
        public T Current => _current;
        object IEnumerator.Current => _current;
        public void Dispose() { }
        public void Reset() { _index = 0; _current = default; }
        public bool MoveNext()
        {
            if (_version != _set._version) throw new InvalidOperationException((Lang.En ? "set modified while iterating" : "遍历时集合被改了"));
            while (_index < _set._lastIndex) { if (_set._slots[_index].hashCode >= 0) { _current = _set._slots[_index].value; _index++; return true; } _index++; }
            _index = _set._lastIndex + 1; _current = default; return false;
        }
    }
}
