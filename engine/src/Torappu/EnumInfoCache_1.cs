using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class EnumInfoCache<TEnum> where TEnum : struct
{
    public static TEnum[] s_values;
    public static string[] s_strValues;
    public static Dictionary<int, string> s_valueMap;
    public static Dictionary<string, int> s_enumMap;

    public static TEnum[] GetValues() { if (s_values == null) s_values = (TEnum[])Enum.GetValues(typeof(TEnum)); return s_values; }
    public static string[] GetStringValues() { throw new NoImpl(0x0); }
    public static string ConvertToString(TEnum item) { int k = Convert.ToInt32(item); if (s_valueMap == null) s_valueMap = new Dictionary<int, string>(); if (!s_valueMap.TryGetValue(k, out string s)) { s = item.ToString(); s_valueMap[k] = s; } return s; }
    public static TEnum ConvertFromString(string key) { if (string.IsNullOrEmpty(key)) return default; s_enumMap ??= new Dictionary<string, int>(); if (!s_enumMap.TryGetValue(key, out int v)) { v = Convert.ToInt32(Enum.Parse(typeof(TEnum), key)); s_enumMap[key] = v; } return (TEnum)Enum.ToObject(typeof(TEnum), v); }
}
