namespace UnityEngine;
/// <summary>带静态变量的泛型类在这里登记自己：分叉要把静态变量也拷走，反射又列不出一共有哪些实例化</summary>
public static class _Statics { public static readonly System.Collections.Generic.List<System.Type> Generic = new(); public static bool Reg(System.Type t) { lock (Generic) if (!Generic.Contains(t)) Generic.Add(t); return true; } }
