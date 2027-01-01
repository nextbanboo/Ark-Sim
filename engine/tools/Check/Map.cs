// Original type to C# type. Flatten each class into "leaves", then generate code to fill and compare them
using System.Reflection; using System.Reflection.Emit; using System.Runtime.CompilerServices; using System.Text;
namespace Check;

public unsafe delegate void Fill(object o, byte* raw, Heap h); public unsafe delegate void Cmp(object o, byte* raw, Heap h);
public unsafe delegate void SFill(ref byte o, byte* raw, Heap h); public unsafe delegate void SCmp(ref byte o, byte* raw, Heap h);
public sealed class Leaf { public FieldInfo[] Path; public int Off, Size, Kind; public NCls Cls; public string Name; } // Kind: 0 number (copied by size), 1 reference, 2 unused, 3 delegate or reference whose type was not captured
public sealed class Leaves { public List<Leaf> L = new(); public List<string> Skipped = new(); }
public sealed class Map
{
    readonly GrabFile g; readonly Dictionary<(string, int), Type> index = new(); readonly Dictionary<string, Type> byName = new(); static readonly Assembly Eng = typeof(NoImpl).Assembly;
    const BindingFlags Own = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    static readonly Dictionary<string, Type> Sys = new()
    {
        ["List`1"] = typeof(List<>), ["Dictionary`2"] = typeof(Dictionary<,>), ["HashSet`1"] = typeof(Torappu.HashSet<>), ["Queue`1"] = typeof(Queue<>), ["Stack`1"] = typeof(Stack<>), ["LinkedList`1"] = typeof(LinkedList<>), ["LinkedListNode`1"] = typeof(LinkedListNode<>), ["KeyValuePair`2"] = typeof(KeyValuePair<,>),
        ["SortedList`2"] = typeof(SortedList<,>), ["SortedDictionary`2"] = typeof(SortedDictionary<,>), ["SortedSet`1"] = typeof(SortedSet<>), ["IList`1"] = typeof(IList<>), ["IEnumerable`1"] = typeof(IEnumerable<>), ["IEnumerator`1"] = typeof(IEnumerator<>), ["ICollection`1"] = typeof(ICollection<>), ["IReadOnlyList`1"] = typeof(IReadOnlyList<>), ["IDictionary`2"] = typeof(IDictionary<,>), ["IComparer`1"] = typeof(IComparer<>), ["IEqualityComparer`1"] = typeof(IEqualityComparer<>),
    };
    public Map(GrabFile f)
    {
        g = f; foreach (var t in Eng.GetTypes()) { var key = (Dotted(t), t.GetGenericArguments().Length); index.TryAdd(key, t); }
        index[("System.Nullable", 1)] = typeof(Nullable<>); foreach (var (k, t) in Sys) index[("System.Collections.Generic." + k.Split('`')[0], t.GetGenericArguments().Length)] = t;
    }
    static string Dotted(Type t) { var s = t.Name.Split('`')[0]; for (var o = t.DeclaringType; o != null; o = o.DeclaringType) s = o.Name.Split('`')[0] + "." + s; for (; t.DeclaringType != null; t = t.DeclaringType) { } return string.IsNullOrEmpty(t.Namespace) ? s : t.Namespace + "." + s; }
    public static string San(string s) { var b = new StringBuilder(s.Length); foreach (char c in s) b.Append(char.IsAsciiLetterOrDigit(c) || c == '_' ? c : '_'); return b.ToString(); }
    static string SanDots(string s) { var b = new StringBuilder(s.Length); foreach (char c in s) b.Append(char.IsAsciiLetterOrDigit(c) || c is '_' or '.' ? c : '_'); return b.ToString(); }
    /// <summary>il2cpp type notation (dotted full name, generics in angle brackets) to C# type; null when missing from the skeleton</summary>
    public Type ByName(string n)
    {
        if (byName.TryGetValue(n, out var t)) return t; byName[n] = null; t = Resolve(n); byName[n] = t; return t;
    }
    Type Resolve(string n)
    {
        n = n.Trim(); if (n.EndsWith("&")) return ByName(n[..^1]); if (n.EndsWith("[]")) return ByName(n[..^2])?.MakeArrayType(); if (n.EndsWith("[,]")) return ByName(n[..^3])?.MakeArrayType(2);
        int i = n.EndsWith(">") ? Open(n) : -1;
        if (i < 0) { if (index.TryGetValue((SanDots(n), 0), out var a)) return a; return n.StartsWith("System.") ? Type.GetType(n) : null; }
        var args = Split(n[(i + 1)..^1]).Select(ByName).ToArray(); if (args.Any(x => x == null)) return null; var b = n[..i];
        if (index.TryGetValue((SanDots(b), args.Length), out var d) || (b.StartsWith("System.") && (d = Type.GetType(b + "`" + args.Length)) != null)) try { return d.MakeGenericType(args); } catch (ArgumentException) { return null; }
        return null;
    }
    static int Open(string n) { int d = 0; for (int i = n.Length - 1; i >= 0; i--) { if (n[i] == '>') d++; else if (n[i] == '<' && --d == 0) return i > 0 && n[i - 1] != '.' ? i : -1; } return -1; }
    static List<string> Split(string s) { var r = new List<string>(); int d = 0, k = 0; for (int i = 0; i < s.Length; i++) { char c = s[i]; if (c is '<' or '[') d++; else if (c is '>' or ']') d--; else if (c == ',' && d == 0) { r.Add(s[k..i]); k = i + 1; } } r.Add(s[k..]); return r; }
    public Type Clr(NCls c)
    {
        if (c == null) return null; if (c.Mapped) return c.T; c.Mapped = true;
        if (c.Kind is 3 or 4) { var e = Clr(g.Classes[(int)c.Elem]); return c.T = e == null ? null : c.Kind == 3 ? e.MakeArrayType() : e.MakeArrayType(2); }
        if (c.Kind == 5) return c.T = typeof(string);
        if (c.CName.StartsWith("System.Collections.Generic.") && c.CName.Contains('+')) return c.T = Inner(c);
        return c.T = ByName(c.Name);
    }
    Type Inner(NCls c) // Cases like Dictionary`2+Entry: same arguments as the outer type
    {
        var p = c.CName["System.Collections.Generic.".Length..].Split('+'); if (!Sys.TryGetValue(p[0], out var o)) return null; int i = Open(c.Name); if (i < 0) return null; var a = Split(c.Name[(i + 1)..^1]).Select(ByName).ToArray(); if (a.Any(x => x == null)) return null; var t = o.GetNestedType(p[1], Own); return t?.MakeGenericType(a);
    }
    /// <summary>Nearest base class that exists in the skeleton</summary>
    public Type Nearest(NCls c) { for (; c != null; c = c.Parent == 0 ? null : g.Classes[(int)c.Parent]) { var t = Clr(c); if (t != null && t != typeof(object) && t != typeof(ValueType)) return t; } return typeof(object); }
    public FieldInfo Field(NCls c, NFld f, bool st = false)
    {
        var d = Clr(f.Decl == 0 ? c : g.Classes[(int)f.Decl]); if (d == null) return null; var me = Clr(c); if (!st && me != null && !d.IsAssignableFrom(me)) { Odd((Lang.En ? $"{me} derives from {d} in the original but not in the skeleton" : $"{me} 在原版里是 {d} 的子类，骨架里不是")); return null; } /* writing at the base class layout without an actual inheritance relation would corrupt memory */ return d.GetField(f.Name, Own) ?? d.GetField(San(f.Name), Own);
    }
    public Leaves Of(NCls c, bool st)
    {
        var r = new Leaves(); foreach (var f in st ? c.S : c.F) Add(r, c, f, new List<FieldInfo>(), 0, "", st); return r;
    }
    static int Prim(int c) => c switch { 2 or 4 or 5 => 1, 3 or 6 or 7 => 2, 8 or 9 or 12 => 4, 10 or 11 or 13 or 0x18 or 0x19 => 8, _ => 0 };
    void Add(Leaves r, NCls c, NFld f, List<FieldInfo> path, int off, string pre, bool st = false)
    {
        var name = pre + Nice(f.Name); if (f.Name is "_version" or "version" or "m_version" && (f.Decl == 0 ? c : g.Classes[(int)f.Decl]).CName.StartsWith("System.Collections.Generic.")) return; /* the version number only detects modification during iteration, and the two base libraries increment it differently */ var fi = Field(c, f, st); if (fi == null || fi.IsLiteral) { r.Skipped.Add(name); return; }
        var p = new List<FieldInfo>(path) { fi }; int at = off + f.Off; int z = Prim(f.Code); var t = f.Type == 0 ? null : g.Classes[(int)f.Type]; if (t == null && f.Type != 0) throw new Exception((Lang.En ? $"type {f.Type} of {c.CName}.{f.Name} is not in the file ({g.Classes.Count} in total)" : $"{c.CName}.{f.Name} 的类型 {f.Type} 不在文件里（共 {g.Classes.Count}）"));
        if (z > 0) { r.L.Add(new Leaf { Path = p.ToArray(), Off = at, Size = z, Kind = Math.Min(z, SizeOf(fi.FieldType)) == z && !HasRefs(fi.FieldType) ? 0 : 9, Name = name }); if (HasRefs(fi.FieldType)) Odd((Lang.En ? $"{c.CName}.{f.Name} is a number in the original, {fi.FieldType} in the skeleton" : $"{c.CName}.{f.Name} 原版是数字，骨架里是 {fi.FieldType}")); return; }
        if (f.Code is 0x11 or 0x15 && t.Kind is 1 or 2 && t.Kind != 0)
        {
            if (t.Kind == 2) { r.L.Add(new Leaf { Path = p.ToArray(), Off = at, Size = t.Size, Kind = SizeOf(fi.FieldType) == t.Size && !HasRefs(fi.FieldType) ? 0 : 9, Name = name }); if (r.L[^1].Kind == 9) Odd((Lang.En ? $"enum sizes differ: {c.CName}.{f.Name} original {t.Size} ours {SizeOf(fi.FieldType)}" : $"枚举大小不同：{c.CName}.{f.Name} 原版 {t.Size} 我们 {SizeOf(fi.FieldType)}")); return; }
            if (Clr(t) == null) { r.Skipped.Add(name); return; }
            foreach (var q in t.F) Add(r, t, q, p, at, name + "."); return;
        }
        r.L.Add(new Leaf { Path = p.ToArray(), Off = at, Size = 8, Kind = 1, Cls = t, Name = name });
    }
    public static string Nice(string n) => n.EndsWith(">k__BackingField") ? n[1..n.IndexOf('>')] : n;
    static readonly MethodInfo RefM = typeof(RuntimeHelpers).GetMethod("IsReferenceOrContainsReferences"); static readonly Dictionary<Type, bool> hasRefs = new();
    /// <summary>Whether it contains references: anything with references must never be block-copied from original memory, because those are original addresses</summary>
    public static bool HasRefs(Type t) { if (!t.IsValueType) return true; if (!hasRefs.TryGetValue(t, out bool b)) hasRefs[t] = b = (bool)RefM.MakeGenericMethod(t).Invoke(null, null); return b; }
    static readonly HashSet<string> odd = new(); public static void Odd(string s) { if (Environment.GetEnvironmentVariable("CHECK_LOST") != null && odd.Add(s)) Console.WriteLine((Lang.En ? "skeleton mismatch: " : "和骨架对不上：") + s); }
    static readonly MethodInfo SizeM = typeof(Unsafe).GetMethod("SizeOf"); static readonly Dictionary<Type, int> sizes = new();
    public static int SizeOf(Type t) { if (!t.IsValueType) return 8; if (!sizes.TryGetValue(t, out int n)) sizes[t] = n = (int)SizeM.MakeGenericMethod(t).Invoke(null, null); return n; }

    // ---------- generating code ----------
    static readonly MethodInfo HGet = typeof(Heap).GetMethod("Ref"), HSame = typeof(Heap).GetMethod("Same"), HBad = typeof(Heap).GetMethod("Bad");
    static void Load(ILGenerator il, Leaf l, bool st, bool value)
    {
        int i = 0; if (st) { if (l.Path.Length == 1 && value) { il.Emit(OpCodes.Ldsfld, l.Path[0]); return; } il.Emit(OpCodes.Ldsflda, l.Path[0]); i = 1; } else il.Emit(OpCodes.Ldarg_0);
        for (; i < l.Path.Length; i++) il.Emit(value && i == l.Path.Length - 1 ? OpCodes.Ldfld : OpCodes.Ldflda, l.Path[i]);
    }
    static void At(ILGenerator il, int off, int arg) { il.Emit(arg == 1 ? OpCodes.Ldarg_1 : OpCodes.Ldarg_0); il.Emit(OpCodes.Ldc_I4, off); il.Emit(OpCodes.Conv_I); il.Emit(OpCodes.Add); }
    static OpCode Ld(int z) => z switch { 1 => OpCodes.Ldind_U1, 2 => OpCodes.Ldind_U2, 4 => OpCodes.Ldind_U4, _ => OpCodes.Ldind_I8 };
    static OpCode St(int z) => z switch { 1 => OpCodes.Stind_I1, 2 => OpCodes.Stind_I2, 4 => OpCodes.Stind_I4, _ => OpCodes.Stind_I8 };
    static void Body(ILGenerator il, Leaves v, bool st, bool cmp, int raw, int heap)
    {
        var ha = heap == 2 ? OpCodes.Ldarg_2 : OpCodes.Ldarg_1;
        for (int k = 0; k < v.L.Count; k++)
        {
            var l = v.L[k]; if (l.Kind == 9) continue; var ft = l.Path[^1].FieldType;
            if (l.Kind == 0)
            {
                if (l.Path[^1].IsInitOnly && !cmp && st) continue;
                if (!cmp) { Load(il, l, st, false); At(il, l.Off, raw); il.Emit(Ld(l.Size)); il.Emit(St(l.Size)); }
                else { var ok = il.DefineLabel(); Load(il, l, st, false); il.Emit(Ld(l.Size)); At(il, l.Off, raw); il.Emit(Ld(l.Size)); il.Emit(OpCodes.Beq, ok); il.Emit(ha); il.Emit(OpCodes.Ldc_I4, k); il.Emit(OpCodes.Call, HBad); il.MarkLabel(ok); }
            }
            else if (l.Kind == 1 && !ft.IsValueType)
            {
                if (!cmp) { Load(il, l, st, false); il.Emit(ha); At(il, l.Off, raw); il.Emit(OpCodes.Ldind_I8); il.Emit(OpCodes.Ldtoken, ft); il.Emit(OpCodes.Ldc_I4, k); il.Emit(OpCodes.Call, HGet); il.Emit(OpCodes.Stind_Ref); }
                else { il.Emit(ha); Load(il, l, st, true); At(il, l.Off, raw); il.Emit(OpCodes.Ldind_I8); il.Emit(OpCodes.Ldc_I4, k); il.Emit(OpCodes.Call, HSame); }
            }
        }
        il.Emit(OpCodes.Ret);
    }
    static DynamicMethod Dm(Type first, params Type[] rest) => new("x", typeof(void), new[] { first }.Concat(rest).Where(x => x != null).ToArray(), typeof(Map).Module, true);
    static int Most(Leaves l) => l.L.Count == 0 ? 0 : l.L.Max(x => x.Off + x.Size);
    public void Compile(NCls c)
    {
        if (c.L != null) return; c.L = Of(c, false); c.Need = Most(c.L); bool vt = c.Kind == 1; var root = vt ? typeof(byte).MakeByRefType() : typeof(object); var a = Dm(root, typeof(byte*), typeof(Heap)); Body(a.GetILGenerator(), c.L, false, false, 1, 2); var b = Dm(root, typeof(byte*), typeof(Heap)); Body(b.GetILGenerator(), c.L, false, true, 1, 2);
        if (vt) { c.SFill = a.CreateDelegate<SFill>(); c.SCmp = b.CreateDelegate<SCmp>(); } else { c.Fill = a.CreateDelegate<Fill>(); c.Cmp = b.CreateDelegate<Cmp>(); }
    }
    public void CompileStatic(NCls c)
    {
        if (c.StL != null) return; c.StL = Of(c, true); c.StNeed = Most(c.StL); var t = Clr(c); if (t != null) RuntimeHelpers.RunClassConstructor(t.TypeHandle); var a = Dm(typeof(nint), typeof(Heap)); Body(a.GetILGenerator(), c.StL, true, false, 0, 1); var b = Dm(typeof(nint), typeof(Heap)); Body(b.GetILGenerator(), c.StL, true, true, 0, 1); c.StFill = a.CreateDelegate<Action<nint, Heap>>(); c.StCmp = b.CreateDelegate<Action<nint, Heap>>();
    }
}
