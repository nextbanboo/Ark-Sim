// Call a method exactly as is, without virtual dispatch. Samples are often a subclass calling base.Foo(), and a virtual call would run the subclass version
using System.Reflection; using System.Reflection.Emit; using System.Runtime.CompilerServices;
namespace Check;

public static class Call
{
    static readonly Dictionary<MethodInfo, Func<object, object[], object>> made = new();
    /// <summary>Whether the argument type matches (if not, the parameter's class is missing from the skeleton and this sample cannot run); null for a value type becomes zeros</summary>
    public static bool Fit(MethodBase m, object self, object[] a)
    {
        if (!m.IsStatic && !m.DeclaringType.IsInstanceOfType(self)) return false; var ps = m.GetParameters();
        for (int i = 0; i < ps.Length; i++) { var t = ps[i].ParameterType; if (t.IsByRef) t = t.GetElementType(); if (t.IsPointer || t.IsByRefLike) return false; if (a[i] == null) { if (t.IsValueType && Nullable.GetUnderlyingType(t) == null) a[i] = RuntimeHelpers.GetUninitializedObject(t); } else if (!(Nullable.GetUnderlyingType(t) ?? t).IsInstanceOfType(a[i])) return false; }
        return true;
    }
    public static object Do(MethodInfo m, object self, object[] a) { if (!made.TryGetValue(m, out var f)) made[m] = f = Make(m); return f(self, a); }
    static Func<object, object[], object> Make(MethodInfo m)
    {
        var d = new DynamicMethod("call", typeof(object), new[] { typeof(object), typeof(object[]) }, typeof(Call).Module, true); var il = d.GetILGenerator(); var ps = m.GetParameters(); var loc = new LocalBuilder[ps.Length];
        void Arg(int i, Type t) { il.Emit(OpCodes.Ldarg_1); il.Emit(OpCodes.Ldc_I4, i); il.Emit(OpCodes.Ldelem_Ref); il.Emit(OpCodes.Unbox_Any, t); }
        for (int i = 0; i < ps.Length; i++) if (ps[i].ParameterType.IsByRef) { var t = ps[i].ParameterType.GetElementType(); loc[i] = il.DeclareLocal(t); Arg(i, t); il.Emit(OpCodes.Stloc, loc[i]); }
        if (!m.IsStatic) { il.Emit(OpCodes.Ldarg_0); il.Emit(m.DeclaringType.IsValueType ? OpCodes.Unbox : OpCodes.Castclass, m.DeclaringType); }
        for (int i = 0; i < ps.Length; i++) if (loc[i] != null) il.Emit(OpCodes.Ldloca, loc[i]); else Arg(i, ps[i].ParameterType);
        il.Emit(OpCodes.Call, m); var r = il.DeclareLocal(typeof(object)); if (m.ReturnType == typeof(void)) il.Emit(OpCodes.Ldnull); else if (m.ReturnType.IsValueType) il.Emit(OpCodes.Box, m.ReturnType); il.Emit(OpCodes.Stloc, r);
        for (int i = 0; i < ps.Length; i++) if (loc[i] != null) { il.Emit(OpCodes.Ldarg_1); il.Emit(OpCodes.Ldc_I4, i); il.Emit(OpCodes.Ldloc, loc[i]); if (loc[i].LocalType.IsValueType) il.Emit(OpCodes.Box, loc[i].LocalType); il.Emit(OpCodes.Stelem_Ref); }
        il.Emit(OpCodes.Ldloc, r); il.Emit(OpCodes.Ret); return d.CreateDelegate<Func<object, object[], object>>();
    }
}
