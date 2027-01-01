using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class Misc
{
    public static KeyValuePair<Key, Value> MakePair<Key, Value>(Key key, Value value) { return new KeyValuePair<Key, Value>(key, value); }
    public static void Swap<T>(IList<T> list, int a, int b) { if(a==b)return;var x=list[a];list[a]=list[b];list[b]=x; }
    [Rva(0x6a85ee0)] public static bool CheckMaskByIndex(int mask, int bitIndex) { return (mask & (1 << bitIndex)) > 0; }
    [Rva(0x6385360)] public static bool CheckMaskByValue(int mask, int bitValue) { return (mask & bitValue) != 0; }
    [Rva(0x6a85ed0)] public static int AddMaskBits(int mask, int bitValue) { return mask | bitValue; }
    [Rva(0x6a86970)] public static int RemoveMaskBits(int mask, int bitValue) { return mask & ~bitValue; }
    [Rva(0x6a85f00)] public static int DeltaToIncrement(int delta) { return delta >= 0 ? 1 : -1; }
    public static T GetLifeValue<T>(T value, LifeType type, T infinity) where T : struct { if (type == 0) return default; return (int)type == 2 ? infinity : value; }
    [Rva(0x6a85f90)] public static bool IndexBelongToBinaryMask(int index, int mask) { int b = 1 << index; return (mask & b) == b; }
    [Rva(0x6a85fb0)] public static bool IndexBelongToBinaryMask(int index, long mask) { long b = 1L << index; return (mask & b) == b; }
    [Rva(0x6a85fe0)] public static bool IndexEqualsToBinaryMask(int index, int mask) { return (1 << index) == mask; }
    [Rva(0x6a85fd0)] public static int IndexConvertToBinaryMask(int index) { return 1 << index; }
    public static bool TryParseEnum<T>(string str, bool ignoreCase, out T result) { result = (T)Enum.Parse(typeof(T), str, ignoreCase); return true; /* the original logs an error and returns false when it does not recognise it; handle that if it ever happens */ }
    public static bool TryParseMaskEnum<T>(string str, char[] separator, bool ignoreCase, out T result) { throw new NoImpl(0x0); }
    [Rva(0x6a86980)] public static void Reset(Transform transform) { transform.localPosition=Vector3.zero; transform.localScale=Vector3.one; transform.localRotation=Quaternion.identity; }
    [Rva(0x6a86a80)] public static string SafeValue(string str) { throw new NoImpl(0x6a86a80); }
    [Rva(0x629cfe0)] public static int GenRandomSeed() { throw new NoImpl(0x629cfe0); }
    public static bool CheckAtLeastOneIntersect<T>(IList<T> lhsList, IList<T> rhsList) where T : IComparable { throw new NoImpl(0x0); }
    [Rva(0x6a86770)] public static byte[] ReadAllBytes(System.IO.Stream input, long offset) { throw new NoImpl(0x6a86770); }
    [Rva(0x6a85f30)] public static System.Text.StringBuilder FormatJsonStyleString(System.Text.StringBuilder sb) { throw new NoImpl(0x6a85f30); }
    [Rva(0x6a86470)] public static Rect ParseRect(string rectStr) { throw new NoImpl(0x6a86470); }
    [Rva(0x6a85ff0)] public static Rect ParseRectWithActive(string rectStr, out bool isActive) { throw new NoImpl(0x6a85ff0); }
    [Rva(0x6a85f10)] public static Vector2 FlipXY(Vector2 vector) { throw new NoImpl(0x6a85f10); }
}
