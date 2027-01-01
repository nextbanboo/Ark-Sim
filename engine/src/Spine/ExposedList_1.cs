using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class ExposedList<T> : IEnumerable<T>, IEnumerable
{
    static readonly bool _reg = UnityEngine._Statics.Reg(typeof(ExposedList<T>));
    public T[] Items;
    public int Count;
    public const int DefaultCapacity = 4;
    public static T[] EmptyArray;
    public int version;

    public int Capacity
    {
        get { throw new NoImpl(0x0); }
        set { throw new NoImpl(0x0); }
    }
    public ExposedList() { Items=EmptyArray; }
    public ExposedList(IEnumerable<T> collection)
    {
        if (collection == null) throw new ArgumentNullException("collection");
        if (collection is ICollection<T> source)
        {
            Items = new T[source.Count];
            AddCollection(source);
        }
        else
        {
            Items = EmptyArray;
            AddEnumerable(collection);
        }
    }
    public ExposedList(int capacity) { if(capacity<0)throw new ArgumentOutOfRangeException("capacity"); Items=new T[capacity]; }
    public ExposedList(T[] data, int size) { Items = data; Count = size; }
    public void Add(T item) { if(Count==Items.Length)GrowIfNeeded(1); Items[Count++]=item; version++; }
    public void GrowIfNeeded(int addedCount)
    {
        int needed = Count + addedCount;
        if (needed > Items.Length) Array.Resize(ref Items, Math.Max(Math.Max(Items.Length * 2, DefaultCapacity), needed));
    }
    public ExposedList<T> Resize(int newSize) { int capacity=Items.Length; if(newSize>capacity)Array.Resize(ref Items,newSize);else for(int i=newSize;i<capacity;i++)Items[i]=default(T); Count=newSize; return this; }
    public void EnsureCapacity(int min) { throw new NoImpl(0x0); }
    public void CheckRange(int index, int count) { throw new NoImpl(0x0); }
    public void AddCollection(ICollection<T> collection)
    {
        int count = collection.Count;
        if (count == 0) return;
        GrowIfNeeded(count);
        collection.CopyTo(Items, Count);
        Count += count;
    }
    public void AddEnumerable(IEnumerable<T> enumerable) { foreach (T item in enumerable) Add(item); }
    public void AddRange(ExposedList<T> list) { throw new NoImpl(0x0); }
    public void AddRange(IEnumerable<T> collection) { throw new NoImpl(0x0); }
    public int BinarySearch(T item) { throw new NoImpl(0x0); }
    public int BinarySearch(T item, IComparer<T> comparer) { throw new NoImpl(0x0); }
    public int BinarySearch(int index, int count, T item, IComparer<T> comparer) { throw new NoImpl(0x0); }
    public void Clear(bool clearArray) { if(clearArray) Array.Clear(Items,0,Items.Length); version++; Count=0; }
    public bool Contains(T item) { throw new NoImpl(0x0); }
    public ExposedList<TOutput> ConvertAll<TOutput>(Converter<T, TOutput> converter) { throw new NoImpl(0x0); }
    public void CopyTo(T[] array) { throw new NoImpl(0x0); }
    public void CopyTo(T[] array, int arrayIndex) { throw new NoImpl(0x0); }
    public void CopyTo(int index, T[] array, int arrayIndex, int count) { throw new NoImpl(0x0); }
    public bool Exists(Predicate<T> match) { throw new NoImpl(0x0); }
    public T Find(Predicate<T> match) { throw new NoImpl(0x0); }
    public static void CheckMatch(Predicate<T> match) { throw new NoImpl(0x0); }
    public ExposedList<T> FindAll(Predicate<T> match) { throw new NoImpl(0x0); }
    public ExposedList<T> FindAllList(Predicate<T> match) { throw new NoImpl(0x0); }
    public int FindIndex(Predicate<T> match) { throw new NoImpl(0x0); }
    public int FindIndex(int startIndex, Predicate<T> match) { throw new NoImpl(0x0); }
    public int FindIndex(int startIndex, int count, Predicate<T> match) { throw new NoImpl(0x0); }
    public int GetIndex(int startIndex, int count, Predicate<T> match) { throw new NoImpl(0x0); }
    public T FindLast(Predicate<T> match) { throw new NoImpl(0x0); }
    public int FindLastIndex(Predicate<T> match) { throw new NoImpl(0x0); }
    public int FindLastIndex(int startIndex, Predicate<T> match) { throw new NoImpl(0x0); }
    public int FindLastIndex(int startIndex, int count, Predicate<T> match) { throw new NoImpl(0x0); }
    public int GetLastIndex(int startIndex, int count, Predicate<T> match) { throw new NoImpl(0x0); }
    public void ForEach(Action<T> action) { throw new NoImpl(0x0); }
    public ExposedList<T>.Enumerator GetEnumerator() { throw new NoImpl(0x0); }
    public ExposedList<T> GetRange(int index, int count) { throw new NoImpl(0x0); }
    public int IndexOf(T item) { throw new NoImpl(0x0); }
    public int IndexOf(T item, int index) { throw new NoImpl(0x0); }
    public int IndexOf(T item, int index, int count) { throw new NoImpl(0x0); }
    public void Shift(int start, int delta) { throw new NoImpl(0x0); }
    public void CheckIndex(int index) { throw new NoImpl(0x0); }
    public void Insert(int index, T item) { throw new NoImpl(0x0); }
    public void CheckCollection(IEnumerable<T> collection) { throw new NoImpl(0x0); }
    public void InsertRange(int index, IEnumerable<T> collection) { throw new NoImpl(0x0); }
    public void InsertCollection(int index, ICollection<T> collection) { throw new NoImpl(0x0); }
    public void InsertEnumeration(int index, IEnumerable<T> enumerable) { throw new NoImpl(0x0); }
    public int LastIndexOf(T item) { throw new NoImpl(0x0); }
    public int LastIndexOf(T item, int index) { throw new NoImpl(0x0); }
    public int LastIndexOf(T item, int index, int count) { throw new NoImpl(0x0); }
    public bool Remove(T item) { throw new NoImpl(0x0); }
    public int RemoveAll(Predicate<T> match) { throw new NoImpl(0x0); }
    public void RemoveAt(int index) { throw new NoImpl(0x0); }
    public T Pop() { throw new NoImpl(0x0); }
    public void RemoveRange(int index, int count) { throw new NoImpl(0x0); }
    public void Reverse() { throw new NoImpl(0x0); }
    public void Reverse(int index, int count) { throw new NoImpl(0x0); }
    public void Sort() { throw new NoImpl(0x0); }
    public void Sort(IComparer<T> comparer) { throw new NoImpl(0x0); }
    public void Sort(Comparison<T> comparison) { throw new NoImpl(0x0); }
    public void Sort(int index, int count, IComparer<T> comparer) { throw new NoImpl(0x0); }
    public T[] ToArray() { throw new NoImpl(0x0); }
    public void TrimExcess() { Capacity=Count; }
    public bool TrueForAll(Predicate<T> match) { throw new NoImpl(0x0); }
    IEnumerator<T> IEnumerable<T>.GetEnumerator() { throw new NoImpl(0x0); }
    IEnumerator IEnumerable.GetEnumerator() { throw new NoImpl(0x0); }
    static ExposedList() { } // .cctor 0x0: static data is imported from original memory

    public partial struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
    {
        public ExposedList<T> l;
        public int next;
        public int ver;
        public T current;

        public T Current
        {
            get { throw new NoImpl(0x0); }
        }
        object IEnumerator.Current
        {
            get { throw new NoImpl(0x0); }
        }
        public Enumerator(ExposedList<T> l) : this() { throw new NoImpl(0x0); }
        public void Dispose() { }
        public void VerifyState() { throw new NoImpl(0x0); }
        public bool MoveNext() { throw new NoImpl(0x0); }
        void IEnumerator.Reset() { throw new NoImpl(0x0); }
    }
}
