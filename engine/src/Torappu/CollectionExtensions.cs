using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class CollectionExtensions
{
    public static bool IsNullOrEmpty<T>(ICollection<T> collection) { return collection == null || collection.Count == 0; }
    public static bool IsNullOrEmpty<T>(Queue<T> collection) { return collection == null || collection.Count == 0; }
    public static T[] ToArrayE<T>(ICollection<T> collection) { throw new NoImpl(0x0); }
    public static List<T> ToListE<T>(ICollection<T> collection) { throw new NoImpl(0x0); }
    public static T FirstE<T>(IEnumerable<T> list) { throw new NoImpl(0x0); }
    public static T First<T>(IList<T> list) { throw new NoImpl(0x0); }
    public static T FirstOfDefault<T>(IList<T> list) { throw new NoImpl(0x0); }
    public static T Last<T>(IList<T> list) { return list[list.Count - 1]; }
    public static T LastOrNull<T>(IList<T> list) { throw new NoImpl(0x0); }
    public static bool ContainsItem<T>(IList<T> list, T item) { return list != null && list.Contains(item); }
    [Rva(0x6a3a970)] public static bool ContainsItem(IList<string> list, string item, bool ignoreCase) { for (int i = 0, n = list?.Count ?? 0; i < n; i++) if (string.Compare(list[i], item, ignoreCase) == 0) return true; return false; }
    public static void Resize<T>(List<T> list, int size) { if (size < list.Count) list.RemoveRange(size, list.Count - size); else if (size > list.Count) { if (size > list.Capacity) list.Capacity = size; int n = size - list.Count; for (int i = 0; i < n; i++) list.Add(default); } }
    public static void Shrink<T>(List<T> list, int size) { if (size < list.Count) Resize(list, size); }
    public static int IndexOf<T>(T[] list, T item) where T : class { return Array.IndexOf(list, item); }
    [Rva(0x6a3aa40)] public static int IndexOf(IList<string> list, string item, bool ignoreCase) { throw new NoImpl(0x6a3aa40); }
    public static int SafeCount<T>(IList<T> list) { return list == null ? 0 : list.Count; }
    public static int SafeDictCount<K, V>(IDictionary<K, V> dict) { return dict == null ? 0 : dict.Count; }
    public static T SafeGet<T>(IList<T> list, int index, T defaultVal) { if (list == null || index < 0 || index >= list.Count) return defaultVal; return list[index]; }
    public static T SafeClampGet<T>(IList<T> list, int index, T defaultVal) { return list == null || list.Count == 0 ? defaultVal : list[Math.Max(0, Math.Min(index, list.Count - 1))]; }
    public static void AddRange<T>(HashSet<T> hashSet, IEnumerable<T> range) { foreach (var x in range) hashSet.Add(x); }
    public static T _ClampInternal<T>(T k, T min, T max) where T : IComparable { throw new NoImpl(0x0); }
    public static bool TrySafeGet<T>(IList<T> list, int index, out T result) { if (!CheckValidIndex(list, index)) { result = default; return false; } result = list[index]; return true; }
    public static Value GetValueOrDefault<Key, Value>(IDictionary<Key, Value> dict, Key key, Value defVal) { throw new NoImpl(0x0); }
    public static Value GetValueOrDefault<Key, Value>(IDictionary<Key?, Value> dict, Key? key, Value defVal) where Key : struct { throw new NoImpl(0x0); }
    public static Value _GetValueOrDefault<Key, Value>(IDictionary<Key, Value> dict, Key key, Value defVal) { throw new NoImpl(0x0); }
    public static TValue EnumKeyGetValueOrDefault<TEnum, TValue>(Dictionary<string, TValue> dict, TEnum key, TValue defVal) where TEnum : struct { throw new NoImpl(0x0); }
    public static bool TryGetValue<TEnum, TValue>(Dictionary<string, TValue> dict, TEnum key, out TValue value) where TEnum : struct { throw new NoImpl(0x0); }
    public static bool CheckValidIndex<T>(IList<T> list, int index) { return list != null && index >= 0 && index < list.Count; }
    public static List<T> DistinctE<T>(IList<T> list) { throw new NoImpl(0x0); }
    public static void RemoveDuplicationsInplace<T>(IList<T> list) { for (int i = 0; i < list.Count; i++) for (int j = i + 1; j < list.Count; j++) if (list[i].Equals(list[j])) { list[j] = list[list.Count - 1]; list.RemoveAt(list.Count - 1); } }
    public static void ResetAllElementAsDefault<T>(IList<T> list) { int n = list.Count; for (int i = 0; i < n; i++) list[i] = default; }
    public static void AddRangeE<T>(ICollection<T> list, IList<T> add) { int n = add.Count; for (int i = 0; i < n; i++) list.Add(add[i]); }
    public static void AddRangeWithoutDup<T>(IList<T> list, IEnumerable<T> add) { throw new NoImpl(0x0); }
    public static void RemoveRange<T>(IList<T> left, IEnumerable<T> right) { throw new NoImpl(0x0); }
    public static bool ContainsAny<T>(IList<T> list, IEnumerable<T> right) { throw new NoImpl(0x0); }
    public static IList<T> ExceptE<T>(IEnumerable<T> first, IEnumerable<T> second) { throw new NoImpl(0x0); }
    public static void ReverseNoGCAlloc<T>(IList<T> list) { throw new NoImpl(0x0); }
    public static void StableBubbleSort<T>(IList<T> list, Comparison<T> compare, int count) { if (count <= 0) count = list.Count; int end = count - 1; for (int i = 0; i < count && end > 0; i++, end--) { bool sorted = true; for (int j = 0; j < end; j++) if (compare(list[j], list[j + 1]) > 0) { T a = list[j + 1]; T b = list[j]; list[j] = a; list[j + 1] = b; sorted = false; } if (sorted) break; } }
    public static T[] CreateOrReuse<T>(T[] reuse, T singleElement) { throw new NoImpl(0x0); }
}
