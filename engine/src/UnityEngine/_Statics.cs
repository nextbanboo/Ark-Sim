namespace UnityEngine;
/// <summary>Generic classes with static fields register here: forking must copy statics too, and reflection cannot list which instantiations exist</summary>
public static class _Statics { public static readonly System.Collections.Generic.List<System.Type> Generic = new(); public static bool Reg(System.Type t) { lock (Generic) if (!Generic.Contains(t)) Generic.Add(t); return true; } }
