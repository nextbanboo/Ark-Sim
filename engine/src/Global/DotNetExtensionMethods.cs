using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static partial class DotNetExtensionMethods
{
    [Rva(0x6a3ef10)] public static float GetFloat(Dictionary<string, object> param, string key, float defaultValue) { throw new NoImpl(0x6a3ef10); }
    [Rva(0x6a3f490)] public static string GetString(Dictionary<string, object> param, string key, string defaultValue) { throw new NoImpl(0x6a3f490); }
    [Rva(0x6a3efe0)] public static int GetInt(Dictionary<string, object> param, string key, int defaultValue) { throw new NoImpl(0x6a3efe0); }
    [Rva(0x6a3ebf0)] public static bool GetBool(Dictionary<string, object> param, string key, bool defaultValue) { throw new NoImpl(0x6a3ebf0); }
    [Rva(0x6a3f560)] public static Vector2 GetVector2(Dictionary<string, object> param, string key) { throw new NoImpl(0x6a3f560); }
    [Rva(0x6a3f650)] public static Vector3 GetVector3(Dictionary<string, object> param, string key) { throw new NoImpl(0x6a3f650); }
    [Rva(0x6a3f760)] public static Vector4 GetVector4(Dictionary<string, object> param, string key) { throw new NoImpl(0x6a3f760); }
    [Rva(0x6a3ecc0)] public static List<float> GetFloatList(Dictionary<string, object> param, string key) { throw new NoImpl(0x6a3ecc0); }
    [Rva(0x6a3f270)] public static List<string> GetStringList(Dictionary<string, object> param, string key) { throw new NoImpl(0x6a3f270); }
    [Rva(0x6a3f0b0)] public static List<object> GetObjectList(Dictionary<string, object> param, string key) { throw new NoImpl(0x6a3f0b0); }
    [Rva(0x6a3f1e0)] public static object GetObject(Dictionary<string, object> param, string key) { throw new NoImpl(0x6a3f1e0); }
    public static T GetEnum<T>(Dictionary<string, object> param, string key, T defaultEnum, bool ignoreCase) { throw new NoImpl(0x0); }
    public static bool TryGetEnum<T>(Dictionary<string, object> param, string key, out T value, bool ignoreCase) { throw new NoImpl(0x0); }
    public static List<T> GetEnumList<T>(Dictionary<string, object> param, string key, T defaultEnum) { throw new NoImpl(0x0); }
    public static void ChangeKey<TKey, TValue>(Dictionary<TKey, TValue> dict, TKey oldKey, TKey newKey) { throw new NoImpl(0x0); }
    public static void Insert<TKey, TValue>(Dictionary<TKey, TValue> dict, TKey keyIndex, bool above, TKey newKey, TValue newValue) { throw new NoImpl(0x0); }
    public static bool ValueEquals<T>(List<T> list, List<T> other) { throw new NoImpl(0x0); }
    public static T Pop<T>(List<T> list) { if(list.Count==0)return default;var result=list[list.Count-1];list.RemoveAt(list.Count-1);return result; }
    public static bool IsIndexValid<T>(T[,] array, int dimension1, int dimension2) { return dimension1 >= 0 && dimension1 < array.GetLength(0) && dimension2 >= 0 && dimension2 < array.GetLength(1); }
    [Rva(0x6a3f8c0)] public static string Replace(string str, string filterStr, string replaceStr, bool ignoreCase) { throw new NoImpl(0x6a3f8c0); }
    [Rva(0x6a3f960)] public static int ToInt32(string str) { throw new NoImpl(0x6a3f960); }
    [Rva(0x6a3f8a0)] public static int LoopMod(int num, int count) { throw new NoImpl(0x6a3f8a0); }
    public static bool IsFlagSet<T>(int flags, T flag) { throw new NoImpl(0x0); }
    public static int FlagSet<T>(int flags, T flag) { throw new NoImpl(0x0); }
    public static int FlagUnset<T>(int flags, T flag) { throw new NoImpl(0x0); }
    [Rva(0x6a3f890)] public static bool IsPOT(int x) { throw new NoImpl(0x6a3f890); }
}
