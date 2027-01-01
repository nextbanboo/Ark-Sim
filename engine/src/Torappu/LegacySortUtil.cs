using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class LegacySortUtil
{
    public static System.Reflection.FieldInfo s_internalArrayField;

    public static System.Reflection.FieldInfo internalArrayField
    {
        [Rva(0x6a40d50)] get { throw new NoImpl(0x6a40d50); }
    }
    public static void LegacySort<T>(List<T> list)
    {
        if (list == null) throw new ArgumentNullException("Null list for LegacySort!");
        LegacySort(list, 0, list.Count, Comparer<T>.Default);
    }
    public static void LegacySort<T>(List<T> list, IComparer<T> comparer)
    {
        if (list == null) throw new ArgumentNullException("Null list for LegacySort!");
        LegacySort(list, 0, list.Count, comparer);
    }
    public static void LegacySort<T>(List<T> list, int index, int count, IComparer<T> comparer)
    {
        if (list == null) throw new ArgumentNullException("Null list for LegacySort!");
        if (comparer != null)
        {
            _LegacyArraySort<T, T>(list, null, index, count, comparer);
            return;
        }
        // 47ef10c: a null comparer selects the full backing array, starting at 0.
        // 626cab0 / 626bd30: the original array path uses introsort, right partition first.
        T[] a = _GetInternalArray(list);
        int depth = 0;
        for (int n = a.Length; n > 0; n >>= 1) depth += 2;
        var pending = new Stack<(int, int, int)>();
        pending.Push((0, list.Count - 1, depth));
        var order = System.Collections.Comparer.Default;
        while (pending.Count > 0)
        {
            var (lo, hi, levels) = pending.Pop();
            int size = hi - lo + 1;
            if (size <= 1) continue;
            if (size == 2 || size == 3)
            {
                if (order.Compare(a[lo], a[lo + 1]) > 0) swap(a, lo, lo + 1);
                if (size == 3)
                {
                    if (order.Compare(a[lo], a[hi]) > 0) swap(a, lo, hi);
                    if (order.Compare(a[hi - 1], a[hi]) > 0) swap(a, hi - 1, hi);
                }
                continue;
            }
            if (size <= 16)
            {
                for (int k = lo + 1; k <= hi; ++k)
                {
                    T value = a[k];
                    int j = k - 1;
                    while (j >= lo && order.Compare(value, a[j]) < 0)
                    {
                        a[j + 1] = a[j];
                        --j;
                    }
                    a[j + 1] = value;
                }
                continue;
            }
            if (levels == 0)
            {
                // 626c700 / 626c3a0: build the heap, then move the maximum to the end.
                for (int k = size / 2; k > 0 || size > 1; --k)
                {
                    int root = k;
                    if (k <= 0)
                    {
                        swap(a, lo, lo + size - 1);
                        --size;
                        root = 1;
                    }
                    T value = a[lo + root - 1];
                    while (root <= size / 2)
                    {
                        int child = 2 * root;
                        if (child < size && order.Compare(a[lo + child - 1], a[lo + child]) < 0) ++child;
                        if (order.Compare(value, a[lo + child - 1]) >= 0) break;
                        a[lo + root - 1] = a[lo + child - 1];
                        root = child;
                    }
                    a[lo + root - 1] = value;
                }
                continue;
            }
            int mid = lo + (hi - lo) / 2;
            if (order.Compare(a[lo], a[mid]) > 0) swap(a, lo, mid);
            if (order.Compare(a[lo], a[hi]) > 0) swap(a, lo, hi);
            if (order.Compare(a[mid], a[hi]) > 0) swap(a, mid, hi);
            T pivot = a[mid];
            swap(a, mid, hi - 1);
            int left = lo, right = hi - 1;
            while (left < right)
            {
                while (order.Compare(a[++left], pivot) < 0) { }
                while (order.Compare(pivot, a[--right]) < 0) { }
                if (left >= right) break;
                swap(a, left, right);
            }
            swap(a, left, hi - 1);
            pending.Push((lo, left - 1, levels - 1));
            pending.Push((left + 1, hi, levels - 1));
        }
    }
    public static void LegacySort<T>(List<T> list, Comparison<T> comparison) { if (list == null) throw new ArgumentNullException("Null list for LegacySort!"); _LegacyArraySort(list, list.Count, comparison); }
    public static T[] _GetInternalArray<T>(List<T> list)
    {
        return (T[])typeof(List<T>).GetField("_items",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(list);
    }
    public static void _LegacyArraySort<TKey, TValue>(IList<TKey> keys, IList<TValue> items, int index, int length, IComparer<TKey> comparer)
    {
        if (keys == null) throw new ArgumentNullException("keys");
        if (index < 0) throw new ArgumentOutOfRangeException("index");
        if (length < 0) throw new ArgumentOutOfRangeException("length");
        if (keys.Count - index < length || (items != null && index > items.Count - length))
            throw new ArgumentException();
        if (length > 1) qsort(keys, items, index, index + length - 1, comparer);
    }
    public static void _LegacyArraySort<T>(IList<T> array, int length, Comparison<T> comparison) { if (comparison == null) throw new ArgumentNullException("comparison"); if (length <= 1 || array.Count <= 1) return; qsort(array, 0, length - 1, comparison); }
    public static void qsort<T>(IList<T> array, int low0, int high0, Comparison<T> comparison)
    {
        while (low0 < high0)
        {
            int low = low0, high = high0;
            T pivot = array[low0 + (high0 - low0) / 2];
            while (true)
            {
                while (low < high0 && comparison(array[low], pivot) < 0) ++low;
                while (high > low0 && comparison(pivot, array[high]) < 0) --high;
                if (low > high) break;
                swap(array, low, high);
                ++low;
                --high;
            }
            if (low0 < high) qsort(array, low0, high, comparison);
            low0 = low;
        }
    }
    public static void qsort<K, V>(IList<K> keys, IList<V> items, int low0, int high0, IComparer<K> comparer)
    {
        while (low0 < high0)
        {
            int low = low0, high = high0;
            K pivot = keys[low0 + (high0 - low0) / 2];
            while (true)
            {
                while (low < high0 && compare(keys[low], pivot, comparer) < 0) ++low;
                while (high > low0 && compare(pivot, keys[high], comparer) < 0) --high;
                if (low > high) break;
                swap(keys, items, low, high);
                ++low;
                --high;
            }
            if (low0 < high) qsort(keys, items, low0, high, comparer);
            low0 = low;
        }
    }
    public static int compare<T>(T value1, T value2, IComparer<T> comparer)
    {
        if (comparer != null) return comparer.Compare(value1, value2);
        if (value1 is null) return value2 is null ? 0 : -1;
        if (value2 is null) return 1;
        if (value1 is IComparable<T> generic) return generic.CompareTo(value2);
        if (value1 is IComparable comparable) return comparable.CompareTo(value2);
        throw new InvalidOperationException(string.Format("No IComparable or IComparable<{0}> interface found.", typeof(T)));
    }
    public static void swap<T>(IList<T> array, int i, int j) { T tmp = array[i]; array[i] = array[j]; array[j] = tmp; }
    public static void swap<K, V>(IList<K> keys, IList<V> items, int i, int j)
    {
        swap(keys, i, j);
        if (items != null) swap(items, i, j);
    }
}
