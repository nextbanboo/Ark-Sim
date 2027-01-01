// Original method to C# method; creating and comparing delegates
using System.Linq.Expressions; using System.Reflection;
namespace Check;

public sealed class Rva
{
    readonly Heap h; readonly Dictionary<int, List<MethodBase>> by = new(); const BindingFlags Own = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    public Rva(Heap h) { this.h = h; foreach (var t in typeof(NoImpl).Assembly.GetTypes()) foreach (var m in t.GetMethods(Own).Cast<MethodBase>().Concat(t.GetConstructors(Own))) if (m.GetCustomAttribute<RvaAttribute>() is { } a) { if (!by.TryGetValue(a.Rva, out var l)) by[a.Rva] = l = new(); l.Add(m); } }
    public MethodBase Find(NMth m)
    {
        if (m.Looked) return m.M; m.Looked = true; var t = h.M.Clr(h.G.Classes[(int)m.Cls]); if (t == null) return null; var name = Map.San(m.Name); var ps = m.P;
        bool Fits(MethodBase x) { var p = x.GetParameters(); if (p.Length != ps.Length) return false; for (int i = 0; i < p.Length; i++) { var w = h.M.ByName(ps[i]); var q = p[i].ParameterType; if (q.IsByRef) q = q.GetElementType(); if (w != null && w != q && !q.IsGenericParameter && !w.ContainsGenericParameters) return false; } return true; }
        if (m.Rva != 0 && by.TryGetValue((int)m.Rva, out var l)) { var r = l.FirstOrDefault(x => x.DeclaringType == t && (Map.San(x.Name) == name || x.Name.EndsWith("." + m.Name) || m.Name.StartsWith('.'))) ?? l.FirstOrDefault(x => x.DeclaringType == t && Fits(x)); if (r != null) return m.M = r; }
        if (m.Name == ".ctor") return m.M = t.GetConstructors(Own & ~BindingFlags.Static).FirstOrDefault(Fits); return m.M = t.GetMethods(Own).FirstOrDefault(x => (Map.San(x.Name) == name || x.Name.EndsWith("." + m.Name)) && !x.IsGenericMethodDefinition && Fits(x));
    }
    static readonly Dictionary<Type, Delegate> noop = new();
    static Delegate Noop(Type t) { if (noop.TryGetValue(t, out var d)) return d; var i = t.GetMethod("Invoke"); return noop[t] = Expression.Lambda(t, Expression.Default(i.ReturnType), i.GetParameters().Select(p => Expression.Parameter(p.ParameterType)).ToArray()).Compile(); }
    public Delegate Make(Obj o)
    {
        var t = h.M.Clr(o.C); if (t == null || t.ContainsGenericParameters) return null; Delegate all = null;
        if (Environment.GetEnvironmentVariable("CHECK_DEL") is { } dw && o.C.Name.Contains(dw)) Console.WriteLine((Lang.En ? "delegate " : "委托 ") + o.C.Name + " = " + Text(o) + " " + string.Join(";", o.Del.Select(x => x.m == 0 ? "" : h.G.Classes[(int)h.G.Methods[x.m].Cls].Name + "(" + string.Join(",", h.G.Methods[x.m].P) + ")" + Find(h.G.Methods[x.m]))));
        foreach (var (target, mid) in o.Del) { Delegate one = null; if (mid != 0 && Find(h.G.Methods[mid]) is MethodInfo m && !m.ContainsGenericParameters) { var self = m.IsStatic ? null : h.Get(target); if (m.IsStatic || self != null && m.DeclaringType.IsInstanceOfType(self)) one = Delegate.CreateDelegate(t, self, m, false); } else if (mid != 0 && Comparer(h.G.Methods[mid])) { var k = t.GetMethod("Invoke").GetParameters()[0].ParameterType; var e = typeof(EqualityComparer<>).MakeGenericType(k).GetProperty("Default").GetValue(null); one = Delegate.CreateDelegate(t, e, typeof(EqualityComparer<>).MakeGenericType(k).GetMethod("Equals", new[] { k, k }), false); } if (one == null) { var w = (Lang.En ? "cannot bind delegate " : "委托绑不上 ") + (mid == 0 ? (Lang.En ? "no method" : "没有方法") : h.G.Classes[(int)h.G.Methods[mid].Cls].CName + "::" + h.G.Methods[mid].Name); h.Lost[w] = h.Lost.GetValueOrDefault(w) + 1; } all = Delegate.Combine(all, one ?? Noop(t)); }
        return all;
    }
    bool Comparer(NMth m) => m.Name == "Equals" && m.P.Length == 2 && h.G.Classes[(int)m.Cls].CName is var n && (n.Contains("EqualityComparer") || n.EndsWith("InternalStringComparer")); // The comparers that come with the base library; string keys use the second
    public bool Equal(Obj o, Delegate d)
    {
        var l = d.GetInvocationList(); if (l.Length != o.Del.Length) return false;
        for (int i = 0; i < l.Length; i++) { var (target, mid) = o.Del[i]; var m = mid == 0 ? null : Find(h.G.Methods[mid]); if (m == null) { if (mid != 0 && Comparer(h.G.Methods[mid]) && !(l[i].Method.Name == "Equals" && l[i].Target?.GetType().Name.Contains("EqualityComparer") == true)) return false; continue; } if (l[i].Method != m && (l[i].Method.MetadataToken != m.MetadataToken || l[i].Method.Module != m.Module)) return noop.ContainsValue(l[i]); if (!m.IsStatic) Heap.Same(h, l[i].Target, (long)target, -1); }
        return true;
    }
    public string Text(Obj o) => string.Join("+", o.Del.Select(x => x.m == 0 ? "?" : h.G.Classes[(int)h.G.Methods[x.m].Cls].CName.Split('.')[^1] + "." + h.G.Methods[x.m].Name));
}
