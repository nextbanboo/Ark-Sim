// Memory of both sides: Img is how it looks in the original, Cs holds the objects loaded into C# classes. Handles loading, changing and comparing.
using System.Reflection; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Text;
namespace Check;

sealed class RawBox { public byte Data; }
public sealed unsafe class Heap
{
    public readonly Dictionary<ulong, Obj> Img = new(1 << 20); readonly Dictionary<object, ulong> addr = new(1 << 20, ReferenceEqualityComparer.Instance); public readonly GrabFile G; public readonly Map M; readonly Queue<Obj> todo = new(); readonly List<Obj> boxes = new();
    readonly Dictionary<uint, byte[]> stat = new(); readonly HashSet<uint> staleStat = new(); readonly List<Obj> stale = new(); public readonly List<Obj> Changed = new(); public int Epoch; public Rva Fn; public Func<NCls, bool> IsQuiet, IsData;
    public Heap(GrabFile g) { G = g; M = new Map(g); Fn = new Rva(this); }
    // ---------- callbacks while reading the file ----------
    Obj At(ulong a, NCls c) { if (!Img.TryGetValue(a, out var o)) Img[a] = o = new Obj { Addr = a, C = c }; else if (o.C != c) { if (o.Cs != null) addr.Remove(o.Cs); o.C = c; o.Cs = null; } Mark(o); return o; }
    void Mark(Obj o) { if (!o.Stale) { o.Stale = true; stale.Add(o); } if (!o.Known) { o.Known = true; Changed.Add(o); } if (o.Owner is { Stale: false }) { o.Owner.Stale = true; stale.Add(o.Owner); if (!o.Owner.Known) { o.Owner.Known = true; Changed.Add(o.Owner); } } }
    public void OnObject(ulong a, NCls c, byte[] raw) { var o = At(a, c); if (o.Raw != null && o.Raw.Length != raw.Length && o.Cs != null) { addr.Remove(o.Cs); o.Cs = null; } o.Raw = raw; }
    public void OnBounds(ulong a, int r, int c) { var o = Img[a]; o.Rows = r; o.Cols = c; }
    public void OnDelegate(ulong a, NCls c, (ulong, uint)[] v) { var o = At(a, c); o.Del = v; if (o.Cs != null) { addr.Remove(o.Cs); o.Cs = null; } }
    public void OnOpaque(ulong a, NCls c) => At(a, c);
    public void OnStatic(NCls c, byte[] raw) { stat[c.Id] = raw; staleStat.Add(c.Id); }
    public Obj Unity(ulong a) { var o = Img[a]; Mark(o); return o; }
    // ---------- creating objects ----------
    static readonly object None = new(); public readonly Dictionary<string, int> Lost = new(); public readonly SortedDictionary<string, string> NoKeys = new(); // NoKeys: GetHashCode / Equals of the key is not translated yet, so these dictionaries must stay empty
    // Lost: classes missing from the skeleton, treated as empty shells
    public object Get(ulong a)
    {
        if (a == 0) return null; if (!Img.TryGetValue(a, out var o)) return null; if (o.Cs != null) return ReferenceEquals(o.Cs, None) ? null : o.Cs;
        if (o.Nm != null && o.C.CName is "System.Reflection.MonoField" or "System.Reflection.RuntimeFieldInfo" or "System.Reflection.RtFieldInfo" && o.Nm.Contains("::")) { int cut = o.Nm.IndexOf("::"); object fi = M.ByName(o.Nm[..cut])?.GetField(o.Nm[(cut + 2)..], BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic); o.Cs = fi ?? None; o.Stale = false; return fi; } // Fields obtained through reflection
        var c = o.C; object v; if (c.CName is "System.RuntimeType" or "System.MonoType") { v = (o.Nm == null ? null : M.ByName(o.Nm)) ?? NoType.Of(o.Nm ?? "unnamed type " + a.ToString("x")); if (LostTypes != null && v is NoType && LostTypes.Add(((Type)v).Name)) Console.WriteLine((Lang.En ? "type not in the skeleton " : "骨架里没有类型 ") + v); o.Cs = v; o.Stale = false; return v; } if (o.Nm != null && c.CName.EndsWith("FieldInfo") || o.Nm != null && c.CName.EndsWith("MonoField")) { int q = o.Nm.IndexOf("::"); v = M.ByName(o.Nm[..q])?.GetField(Map.San(o.Nm[(q + 2)..]), BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static); o.Cs = v ?? None; o.Stale = false; return v; }
        switch (c.Kind)
        {
            case 5: { int n = BitConverter.ToInt32(o.Raw, 16); fixed (byte* p = o.Raw) v = new string((char*)(p + 20), 0, n); o.Cs = v; o.Stale = false; return v; }
            case 3: { var t = M.Clr(c); if (t == null || o.Raw == null) { Miss(c); o.Cs = None; return null; } v = Array.CreateInstance(t.GetElementType(), BitConverter.ToInt32(o.Raw, 24)); break; }
            case 4: { var t = M.Clr(c); if (t == null || o.Raw == null) { Miss(c); o.Cs = None; return null; } v = Array.CreateInstance(t.GetElementType(), o.Rows, o.Cols); break; }
            case 6: v = Fn.Make(o); if (v == null) { o.Cs = None; return null; } break;
            default:
            {
                var t = M.Clr(c); if (t == null || o.Raw == null) { Miss(c); t = M.Nearest(c); } if (t.IsAbstract || t.IsInterface || t.ContainsGenericParameters || t == typeof(ValueType)) { Miss(c); o.Cs = None; return null; }
                if (Box(c, t) is { } b) { v = b.New(o, this); } else v = RuntimeHelpers.GetUninitializedObject(t); break;
            }
        }
        o.Cs = v; addr[v] = a; born.Add(o); if (v is Torappu.Battle.Buff.BuffContainer bc) Lists.Add(bc); if (o.Raw != null || o.UKind != 0) { o.Stale = true; todo.Enqueue(o); } return v;
    }
    static readonly HashSet<string> LostTypes = Environment.GetEnvironmentVariable("CHECK_LOST") != null ? new() : null;
    /// <summary>The class itself, or its nearest existing base class when missing from the skeleton</summary>
    NCls Known(NCls c) { for (; c != null; c = c.Parent == 0 ? null : G.Classes[(int)c.Parent]) if (M.Clr(c) is { } t) return t == typeof(object) ? null : c; return null; }
    void Miss(NCls c) { Lost[c.CName] = Lost.GetValueOrDefault(c.CName) + 1; }
    static IBox Box(NCls c, Type t)
    {
        if (c.Box != null) return c.Box; if (!t.IsGenericType) return null; var d = t.GetGenericTypeDefinition(); var k = d == typeof(Dictionary<,>) ? typeof(DictBox<,>) : d == typeof(Torappu.HashSet<>) ? typeof(SetBox<>) : null; return k == null ? null : c.Box = (IBox)Activator.CreateInstance(k.MakeGenericType(t.GetGenericArguments()));
    }
    public static object Ref(Heap h, long a, RuntimeTypeHandle want, int leaf) { var o = h.Get((ulong)a); if (o != null && !Type.GetTypeFromHandle(want).IsInstanceOfType(o)) { h.Lost[(Lang.En ? "type does not fit the field: " : "类型装不进字段：") + o.GetType().Name + " → " + Type.GetTypeFromHandle(want).Name] = 1; return null; } return o; }
    // ---------- loading ----------
    void FillOne(Obj o)
    {
        if (!o.Stale) return; o.Stale = false; var c = o.C; if (o.Cs == null || ReferenceEquals(o.Cs, None)) return; if (o.UKind != 0 || o.UStale) FillUnity(o); if (o.Raw == null) return;
        fixed (byte* p = o.Raw)
            switch (c.Kind)
            {
                case 0: if (c.Box != null) { boxes.Add(o); return; } if (Known(c) is not { } kc) return; M.Compile(kc); Long(o, kc.Need); kc.Fill(o.Cs, p, this); return;
                case 1: case 2: { ref byte q = ref Unsafe.As<RawBox>(o.Cs).Data; if (c.Kind == 2) { Unsafe.CopyBlockUnaligned(ref q, ref p[16], (uint)c.Size); return; } if (c.F.Length == 0) { int z = Map.SizeOf(o.Cs.GetType()); if (Map.HasRefs(o.Cs.GetType())) Map.Odd(c.CName + (Lang.En ? " boxed" : " 装箱")); else if (o.Raw.Length >= 16 + z) Unsafe.CopyBlockUnaligned(ref q, ref p[16], (uint)z); return; } M.Compile(c); Long(o, 16 + c.Need); c.SFill(ref q, p + 16, this); return; }
                case 3: case 4: Array_(o, p, false); return;
            }
    }
    /// <summary>If the recorded content is too short, say so; never read past the array</summary>
    static void Long(Obj o, long need) { if (o.Raw.Length < need) throw new Exception((Lang.En ? $"{o.C.CName} holds only {o.Raw.Length} bytes, {need} needed" : $"{o.C.CName} 的内容只有 {o.Raw.Length} 字节，要读到 {need}")); }
    void Array_(Obj o, byte* p, bool cmp)
    {
        var a = (Array)o.Cs; int n = a.Length; var e = G.Classes[(int)o.C.Elem]; int w = o.C.Size; ref byte d = ref MemoryMarshal.GetArrayDataReference(a); var et = a.GetType().GetElementType(); elem = -1; Long(o, 32 + (long)n * (et.IsValueType ? w : 8));
        if (!et.IsValueType) { var r = (object[])(a.Rank == 1 ? a : null); for (int i = 0; i < n; i++) { ulong x = *(ulong*)(p + 32 + (long)i * 8); elem = i; if (cmp) Same(this, r != null ? r[i] : a.GetValue(i / o.Cols, i % o.Cols), (long)x, -1); else { var v = Get(x); if (v != null && !et.IsInstanceOfType(v)) v = null; if (r != null) r[i] = v; else a.SetValue(v, i / o.Cols, i % o.Cols); } } elem = -1; return; }
        int z = Map.SizeOf(et); if (e.Kind == 1 && !e.Follow && z != w) return; // Structs that were not captured
        if (e.Kind != 1 || e.F.Length == 0 || e.F.Length == 1 && e.F[0].Name == "m_value") { if (z != w) throw new Exception((Lang.En ? $"array element sizes differ {et} {z} {w}" : $"数组元素大小不同 {et} {z} {w}")); if (Map.HasRefs(et)) { Map.Odd((Lang.En ? $"{e.CName}[] elements contain references" : $"{e.CName}[] 元素里有引用")); return; } if (!cmp) Unsafe.CopyBlockUnaligned(ref d, ref p[32], (uint)(n * z)); else if (!new ReadOnlySpan<byte>(p + 32, n * z).SequenceEqual(MemoryMarshal.CreateReadOnlySpan(ref d, n * z))) for (int i = 0; i < n; i++) if (!new ReadOnlySpan<byte>(p + 32 + i * z, z).SequenceEqual(MemoryMarshal.CreateReadOnlySpan(ref Unsafe.Add(ref d, i * z), z))) { elem = i; Bad(this, -1); } elem = -1; return; }
        M.Compile(e); for (int i = 0; i < n; i++) { elem = i; if (cmp) e.SCmp(ref Unsafe.Add(ref d, i * z), p + 32 + (long)i * w, this); else e.SFill(ref Unsafe.Add(ref d, i * z), p + 32 + (long)i * w, this); } elem = -1;
    }
    void FillUnity(Obj o)
    {
        o.UStale = false; if (o.UId != 0 && o.Cs is UnityEngine.Object ided) ided._id = o.UId; if (o.Nm != null && o.Cs is UnityEngine.Object named) named._name = o.Nm; if (o.Cs is UnityEngine.Object uo && uo.m_CachedPtr == 0 && o.Raw is { Length: >= 24 }) uo.m_CachedPtr = (nint)BitConverter.ToInt64(o.Raw, 16); /* ones where only the pointer was recorded and not the content; liveness must still be known */
        if (o.Cs is UnityEngine.GameObject g) { if (o.UKind == 1) { g._active = o.UA != 0; g._inHierarchy = o.UB != 0; g._layer = o.ULayer; g._transform = Get(o.UParent) as UnityEngine.Transform; if (o.UComps != null) g._components = o.UComps.Select(x => Get(x) as UnityEngine.Component).Where(x => x is not null).ToList(); } }
        else if (o.Cs is UnityEngine.Transform t) { if (o.UKind == 2) { t._go = Get(o.UGo) as UnityEngine.GameObject; t._parent = Get(o.UParent) as UnityEngine.Transform; t._children = o.UComps.Length == 0 ? null : o.UComps.Select(x => Get(x) as UnityEngine.Transform).Where(x => x is not null).ToList(); var f = o.UF; t._lp = new UnityEngine.Vector3 { x = f[0], y = f[1], z = f[2] }; t._lr = new UnityEngine.Quaternion { x = f[3], y = f[4], z = f[5], w = f[6] }; t._ls = new UnityEngine.Vector3 { x = f[7], y = f[8], z = f[9] }; } }
        if (o.UClips != null && o.Cs is UnityEngine.Animation an) an._Setup(o.UClips); if (o.UCam != null && o.Cs is UnityEngine.Camera cam) cam._Setup(o.UCam); if (o.UPhys != null) if (o.Cs is UnityEngine.Collider2D col) col._Setup(o.UPhys, Get); else if (o.Cs is UnityEngine.Rigidbody2D body) body._Setup(o.UPhys, Get);
        if (o.Cs is UnityEngine.GameObject || o.Cs is UnityEngine.Transform) { }
        else if (o.Cs is UnityEngine.Component k && o.UKind == 3) { k._go = Get(o.UGo) as UnityEngine.GameObject; if (k is UnityEngine.Behaviour b) b._enabled = o.UA != 0; else if (k is UnityEngine.Renderer rd) rd._enabled = true; /* not recorded */ }
    }
    /// <summary>Load everything that changed on the original side</summary>
    public readonly List<Torappu.Battle.Buff.BuffContainer> Lists = new();
    /// <summary>After loading memory, everything the engine caches for speed is invalid</summary>
    public void Forget() { UnityEngine._World2D.Forget(); foreach (var l in Lists) l._Forget(); }
    public void Sync()
    {
        foreach (var id in staleStat) { var c = G.Classes[(int)id]; if (M.Clr(c) == null || M.Clr(c).ContainsGenericParameters) continue; M.CompileStatic(c); if (stat[id].Length < c.StNeed) throw new Exception((Lang.En ? $"static area of {c.CName} has only {stat[id].Length} bytes, {c.StNeed} needed" : $"{c.CName} 的静态区只有 {stat[id].Length} 字节，要读到 {c.StNeed}")); fixed (byte* p = stat[id]) c.StFill((nint)p, this); } staleStat.Clear();
        foreach (var o in stale) if (o.Stale) { if (o.Cs == null) { o.Stale = false; continue; } if (o.C.Kind == 5) { o.Cs = null; o.Stale = false; continue; } todo.Enqueue(o); } stale.Clear(); int done = 0;
        while (true) { while (todo.TryDequeue(out var o)) FillOne(o); if (done == boxes.Count) break; for (; done < boxes.Count; done++) boxes[done].C.Box.Read(boxes[done], this); }
        foreach (var o in boxes) try { o.C.Box.Load(o, this); } catch (NoImpl e) { NoKeys[o.C.Name] = $"0x{e.Rva:x}"; } boxes.Clear(); foreach (var o in Changed) o.Known = false; Changed.Clear();
    }
    /// <summary>Load only the objects newly requested by Get and touch nothing else (used when fetching assets from the sample mid-run)</summary>
    public void Fresh() { int done = 0; while (true) { while (todo.TryDequeue(out var o)) FillOne(o); if (done == boxes.Count) break; for (; done < boxes.Count; done++) boxes[done].C.Box.Read(boxes[done], this); } foreach (var o in boxes) o.C.Box.Load(o, this); boxes.Clear(); }
    /// <summary>The C# side was messed up: reload everything from the original side</summary>
    public int Repairs; public bool KeepBound; /* full run: once a new object is matched, it stays matched */ public int AliveN => alive.Count; public double RepairMs, CompareMs;
    /// <summary>Reload everything: setting up a sample can touch unused pool entries that static fields cannot reach</summary>
    public void RepairAll() { foreach (var o in Img.Values) if (o.Cs != null && !ReferenceEquals(o.Cs, None) && !o.Stale && o.C.Kind != 5 && !Quiet(o.C)) { o.Stale = true; stale.Add(o); } Repair(); }
    public void Repair() { var t = System.Diagnostics.Stopwatch.GetTimestamp(); Repairs++; Repair0(); RepairMs += System.Diagnostics.Stopwatch.GetElapsedTime(t).TotalMilliseconds; }
    void Repair0()
    {
        if (!KeepBound) foreach (var o in bound) { addr.Remove(o.Cs); o.Cs = null; } else born.AddRange(bound); bound.Clear(); if (Epoch - liveAt > 400 || liveAt == 0) Alive();
        foreach (var l in new[] { alive, born }) foreach (var o in l) if (o.Cs != null && !ReferenceEquals(o.Cs, None) && !o.Stale && o.C.Kind != 5) { o.Stale = true; stale.Add(o); } foreach (var k in stat.Keys) staleStat.Add(k); Sync();
    }
    readonly List<Obj> alive = new(), born = new(); int liveAt, mark; /* born: created after the "alive" set was computed */ static readonly System.Text.RegularExpressions.Regex Table = new(@"(DB|Database|Table)$");
    // Data tables (hundreds of thousands of objects) are never changed by battle logic; skip them when reloading after an error
    void Alive()
    {
        liveAt = Math.Max(1, Epoch); alive.Clear(); mark++; var q = new Queue<Obj>(); void Add(ulong a) { if (a != 0 && Img.TryGetValue(a, out var o) && o.Mark != mark) { o.Mark = mark; if (o.C.Kind == 5) return; if (Quiet(o.C)) return; alive.Add(o); if (!IsDataOf(o.C)) q.Enqueue(o); } }
        void Refs(NCls c, byte[] raw, int off) { foreach (var f in c.F) { if (f.Code is 0x0e or 0x12 or 0x1c or 0x1d or 0x14 || f.Code == 0x15 && f.Type != 0 && G.Classes[(int)f.Type].Kind is 0 or 3 or 4 or 5 or 6) { if (off + f.Off + 8 <= raw.Length) Add(BitConverter.ToUInt64(raw, off + f.Off)); } else if (f.Code is 0x11 or 0x15 && f.Type != 0 && G.Classes[(int)f.Type].Kind == 1 && G.Classes[(int)f.Type] != c) Refs(G.Classes[(int)f.Type], raw, off + f.Off); } }
        foreach (var (id, raw) in stat) { var c = G.Classes[(int)id]; if (Table.IsMatch(c.CName.Split('`')[0].Split('.')[^1]) || c.Name.Contains("DB>")) continue; foreach (var f in c.S) if (f.Off + 8 <= raw.Length) { if (f.Code is 0x0e or 0x12 or 0x1c or 0x1d or 0x14 || f.Code == 0x15 && f.Type != 0 && G.Classes[(int)f.Type].Kind != 1 && G.Classes[(int)f.Type].Kind != 2) Add(BitConverter.ToUInt64(raw, f.Off)); else if (f.Code is 0x11 or 0x15 && f.Type != 0 && G.Classes[(int)f.Type].Kind == 1) Refs(G.Classes[(int)f.Type], raw, f.Off); } }
        while (q.TryDequeue(out var o))
        {
            if (o.UKind != 0) { Add(o.UGo); Add(o.UParent); if (o.UComps != null) foreach (var a in o.UComps) Add(a); } if (o.Del != null) foreach (var (t, _) in o.Del) Add(t); if (o.Raw == null) continue; var c = o.C;
            if (c.Kind is 3 or 4) { var e = G.Classes[(int)c.Elem]; int n = (o.Raw.Length - 32) / Math.Max(1, c.Size); if (e.Kind == 1) { if (e.F.Length > 0) for (int i = 0; i < n; i++) Refs(e, o.Raw, 32 + i * c.Size); } else if (e.Kind != 2) for (int i = 0; i < n; i++) Add(BitConverter.ToUInt64(o.Raw, 32 + i * 8)); }
            else if (c.Kind == 0) Refs(c, o.Raw, 0); else if (c.Kind == 1) Refs(c, o.Raw, 16);
        }
        born.RemoveAll(o => o.Mark == mark || o.C.Kind == 5 || IsDataOf(o.C) || Quiet(o.C));
        if (Environment.GetEnvironmentVariable("CHECK_ALIVE") != null) foreach (var g in alive.GroupBy(x => x.C.Name).OrderByDescending(x => x.Count()).Take(60)) Console.Error.WriteLine((Lang.En ? $"alive {g.Count()} {g.Key}" : $"活 {g.Count()} {g.Key}"));
    }
    // ---------- comparing ----------
    (long, long)? note; int elem = -1; Obj cur; readonly Queue<Obj> look = new(); readonly List<Obj> bound = new(); public readonly List<string> Diffs = new(); public int Compared; string where = ""; NCls curStatic; public string Root(string s) => where = s;
    public readonly List<(ulong a, ulong b)> Inner = new(); // Where a by-reference struct lives in the original: we pass a copy, so that part of the object is not compared
    bool InInner(int leaf)
    {
        if (Inner.Count == 0 || cur == null) return false; long off = 0; var c = cur.C; var l = c.Kind is 3 or 4 ? G.Classes[(int)c.Elem].L : c.L; if (c.Kind is 3 or 4) off = 32 + (long)Math.Max(elem, 0) * c.Size; else if (c.Kind == 1) off = 16; if (leaf >= 0 && l != null && leaf < l.L.Count) off += l.L[leaf].Off; ulong x = cur.Addr + (ulong)off; foreach (var (a, b) in Inner) if (x >= a && x < b) return true; return false;
    }
    public static int Most = 2000; public static void Bad(Heap h, int leaf) { if (h.InInner(leaf)) return; if (h.Diffs.Count < Most) h.Diffs.Add(h.Describe(leaf)); else if (h.Diffs.Count == Most) h.Diffs.Add((Lang.En ? "… more follow" : "……后面还有")); }
    public static void Same(Heap h, object cs, long a, int leaf)
    {
        if (a == 0) { if (cs != null) { if (Environment.GetEnvironmentVariable("CHECK_BODY") != null) Console.WriteLine((Lang.En ? $"original is null, ours {(cs as UnityEngine.Component)?._go?._name}#{(cs as UnityEngine.Object)?._id}" : $"原版是空，我们 {(cs as UnityEngine.Component)?._go?._name}#{(cs as UnityEngine.Object)?._id}")); Bad(h, leaf); } return; }
        if (!h.Img.TryGetValue((ulong)a, out var o)) return; var c = o.C;
        if (cs == null) { if (ReferenceEquals(o.Cs, None) || h.Quiet(c) || h.M.Clr(c) is not { } w || h.LeafType(leaf) is { } ft && !ft.IsAssignableFrom(w)) return; if (Environment.GetEnvironmentVariable("CHECK_BODY") != null) Console.WriteLine((Lang.En ? $"ours is null, original {a:x} {c.CName} paired with {(o.Cs as UnityEngine.Component)?._go?._name}#{(o.Cs as UnityEngine.Object)?._id}" : $"我们是空，原版 {a:x} {c.CName} 配着 {(o.Cs as UnityEngine.Component)?._go?._name}#{(o.Cs as UnityEngine.Object)?._id}")); Bad(h, leaf); return; }
        if (c.Kind == 5) { if (cs is not string s || s.Length != BitConverter.ToInt32(o.Raw, 16) || !MemoryMarshal.AsBytes(s.AsSpan()).SequenceEqual(o.Raw.AsSpan(20, s.Length * 2))) Bad(h, leaf); return; }
        if (c.Kind == 0 && c.CName.StartsWith("System.Collections.Generic.") && c.CName.Contains("EqualityComparer") && h.M.Clr(c) == cs.GetType()) return; // stateless framework singletons, one per side
        if (c.Kind == 6) { if (cs is not Delegate d || !h.Fn.Equal(o, d)) Bad(h, leaf); return; }
        if (cs is Torappu.Battle.MountPoint && !ReferenceEquals(o.Cs, cs) && h.M.Clr(c) == cs.GetType() && (o.Cs != null || h.addr.ContainsKey(cs))) { var (keep, cur, el, from, fl, fs) = (o.Cs, h.cur, h.elem, o.From, o.FromLeaf, o.FromStatic); o.Cs = cs; o.From = cur; o.FromLeaf = el >= 0 ? -10 - el : leaf; o.FromStatic = cur == null ? h.curStatic : null; h.CmpOne(o); (o.Cs, h.cur, h.elem, o.From, o.FromLeaf, o.FromStatic) = (keep, cur, el, from, fl, fs); return; } // Mount points are small objects created on demand, also by visual code, so the two sides may not share the same one; the content (whose, which point) must match
        if (c.Kind == 3 && cs is Array { Length: 0 } && BitConverter.ToInt32(o.Raw, 24) == 0) return; // Each side has its own shared instance of the empty array
        if (o.Cs == null || ReferenceEquals(o.Cs, None)) { if (h.addr.ContainsKey(cs) || h.M.Clr(c) is { } t && t != cs.GetType() || c.Kind == 3 && cs is Array { Rank: 1 } arr && arr.Length != BitConverter.ToInt32(o.Raw, 24)) { if (Environment.GetEnvironmentVariable("CHECK_BODY") != null) Console.WriteLine($"{Lang.T("new in the original: ", "原版是新的：")}{a:x} {c.CName} {Lang.T("in", "内")} {(o.C.Kind == 0 && o.UGo != 0 && h.Img.TryGetValue(o.UGo, out var g8) ? g8.UId.ToString() : "")}, {Lang.T("ours", "我们")} {(cs as UnityEngine.Component)?._go?._name}#{(cs as UnityEngine.Object)?._id} uid {(cs as Torappu.Battle.Entity)?.instanceUid} {Lang.T("paired with", "配着")} {(h.addr.TryGetValue(cs, out var a9) ? a9.ToString("x") + " " + (h.Img.TryGetValue(a9, out var o9) ? h.Path(o9) : "") : Lang.T("none", "无"))}"); Bad(h, leaf); return; } o.Cs = cs; h.addr[cs] = (ulong)a; h.bound.Add(o); }
        else if (!ReferenceEquals(o.Cs, cs)) { if (c.Kind is 1 or 2 && cs.GetType() == o.Cs.GetType()) { var keep = o.Cs; o.Cs = cs; h.CmpOne(o); o.Cs = keep; return; } if (Environment.GetEnvironmentVariable("CHECK_BODY") != null) Console.WriteLine($"{Lang.T("different targets: original", "指的不是同一个：原版")} {a:x} {c.CName} {h.Path(o)} {Lang.T("paired with", "配着")} {(o.Cs as UnityEngine.Component)?._go?._name}#{(o.Cs as UnityEngine.Object)?._id} uid {(o.Cs as Torappu.Battle.Entity)?.instanceUid}, {Lang.T("ours", "我们")} {(cs as UnityEngine.Component)?._go?._name}#{(cs as UnityEngine.Object)?._id} uid {(cs as Torappu.Battle.Entity)?.instanceUid} {Lang.T("paired with", "配着")} {(h.addr.TryGetValue(cs, out var a9) ? a9.ToString("x") + " " + (h.Img.TryGetValue(a9, out var o9) ? h.Path(o9) : "") : Lang.T("none", "无"))}"); Bad(h, leaf); return; }
        if (o.Seen == h.Epoch || h.Quiet(c) || h.IsDataOf(c) && !o.Known) return; o.Seen = h.Epoch; o.From = h.cur; o.FromLeaf = leaf; o.FromStatic = h.cur == null ? h.curStatic : null; if (h.elem >= 0) o.FromLeaf = -10 - h.elem; h.look.Enqueue(o);
    }
    public Type want; Type LeafType(int leaf) { if (want != null) return want; if (leaf < 0) return cur != null && cur.C.Kind is 3 or 4 && cur.Cs != null ? cur.Cs.GetType().GetElementType() : null; var l = cur == null ? curStatic?.StL : cur.C.Kind is 3 or 4 ? G.Classes[(int)cur.C.Elem].L : cur.C.L; return leaf >= 0 && l != null && leaf < l.L.Count ? l.L[leaf].Path[^1].FieldType : null; }
    /// <summary>Unity objects created during the battle are numbered separately on each side (ours go down from -1 billion): they count as the same as long as they map one to one</summary>
    readonly Dictionary<int, int> ids = new(), idsBack = new(); public bool SameId(int mine, int his) { if (Environment.GetEnvironmentVariable("CHECK_BODY") != null) Console.WriteLine($"{Lang.T("id", "编号")} {Lang.T("ours", "我们")} {mine} {Lang.T("original", "原版")} {his} {Lang.T("recorded", "记着")} {(ids.TryGetValue(mine, out int y) ? y : 0)} {Lang.T("reverse", "反")} {(idsBack.TryGetValue(his, out int z) ? z : 0)}"); if (mine > -1000000000 || his > -1000 && his < 0 || his == 0) return false; if (ids.TryGetValue(mine, out int x)) return x == his; if (!idsBack.TryAdd(his, mine)) return false; ids[mine] = his; return true; }
    bool Quiet(NCls c) { if (!c.Looked) { c.Looked = true; c.Quiet = IsQuiet(c); c.Data = IsData(c); } return c.Quiet; }
    bool IsDataOf(NCls c) { Quiet(c); return c.Data; }
    void CmpOne(Obj o)
    {
        cur = o; elem = -1; Compared++; if (o.Raw == null) return; var c = o.C; if (M.Clr(c) == null && c.Kind != 0) return;
        fixed (byte* p = o.Raw)
            switch (c.Kind)
            {
                case 0: if (M.Clr(c) != null && Box(c, M.Clr(c)) is { } b) { b.Same(o, this); return; } if (Known(c) is not { } kc) return; M.Compile(kc); Long(o, kc.Need); kc.Cmp(o.Cs, p, this); CmpUnity(o); return;
                case 1: { M.Compile(c); Long(o, 16 + c.Need); c.SCmp(ref Unsafe.As<RawBox>(o.Cs).Data, p + 16, this); return; }
                case 2: if (!new ReadOnlySpan<byte>(p + 16, c.Size).SequenceEqual(MemoryMarshal.CreateReadOnlySpan(ref Unsafe.As<RawBox>(o.Cs).Data, c.Size))) Bad(this, -1); return;
                case 3: case 4: Array_(o, p, true); return;
            }
    }
    void CmpUnity(Obj o)
    {
        void No(string what, object a, object b) { if (Diffs.Count < Most) Diffs.Add((Lang.En ? $"{Path(o)}.{what} original {a}, ours {b}" : $"{Path(o)}.{what} 原版 {a}，我们 {b}")); }
        if (o.UKind == 2 && o.Cs is UnityEngine.Transform t)
        {
            if (KeepBound && t._go is not null && t._go._components.Exists(c => c is Spine.Unity.BoneFollower)) return; /* points that follow bones; poses are not computed */ var f = o.UF; if (f[0] != t._lp.x || f[1] != t._lp.y || f[2] != t._lp.z) No("localPosition", $"({f[0]:R},{f[1]:R},{f[2]:R})", $"({t._lp.x:R},{t._lp.y:R},{t._lp.z:R})"); if (f[3] != t._lr.x || f[4] != t._lr.y || f[5] != t._lr.z || f[6] != t._lr.w) No("localRotation", $"({f[3]:R},{f[4]:R},{f[5]:R},{f[6]:R})", $"({t._lr.x:R},{t._lr.y:R},{t._lr.z:R},{t._lr.w:R})"); if (f[7] != t._ls.x || f[8] != t._ls.y || f[9] != t._ls.z) No("localScale", $"({f[7]:R},{f[8]:R},{f[9]:R})", $"({t._ls.x:R},{t._ls.y:R},{t._ls.z:R})");
            if (Img.TryGetValue(o.UParent, out var q) && (q.Cs == null || ReferenceEquals(q.Cs, None)) && t._parent is not null && !addr.ContainsKey(t._parent)) { q.Cs = t._parent; addr[t._parent] = o.UParent; bound.Add(q); } /* a parent that only appeared during the battle; pair it on first sight */
            if (!ReferenceEquals(q?.Cs, t._parent) && o.UParent != 0) No("parent", Way(q?.Cs as UnityEngine.Transform), Way(t._parent));
        }
        else if (o.UKind == 1 && o.Cs is UnityEngine.GameObject g) { if (o.UA != 0 != g._active) No("activeSelf", o.UA != 0, g._active); else if (o.UB != 0 != g._inHierarchy) No("activeInHierarchy", o.UB != 0, g._inHierarchy); }
        else if (o.UKind == 3 && o.Cs is UnityEngine.Behaviour b && o.UA != 0 != b._enabled) No("enabled", o.UA != 0, b._enabled);
        if (KeepBound && o.UKind == 3 && o.Cs is Torappu.Battle.BObject { _go: not null } e) Body(e._go, o.UGo, 0);
    }
    /// <summary>The object of an entity or projectile, and its children with colliders: position, facing and active state are compared too, otherwise a wrong turn would go unnoticed</summary>
    void Body(UnityEngine.GameObject g, ulong a, int deep)
    {
        if (a == 0 || g is null || !Img.TryGetValue(a, out var o) || o.UKind != 1) return; Same(this, g, (long)a, -1); if (!ReferenceEquals(o.Cs, g)) { if (Environment.GetEnvironmentVariable("CHECK_BODY") != null) Console.WriteLine($"{Lang.T("object mismatch", "物体对不上")} {Path(cur)}: {Lang.T("original", "原版")} {a:x} {Lang.T("paired with", "配着")} {(o.Cs as UnityEngine.GameObject)?.name}#{(o.Cs as UnityEngine.Object)?.GetInstanceID()}, {Lang.T("ours", "我们")} {g.name}#{g.GetInstanceID()} {Lang.T("paired with", "配着")} {(addr.TryGetValue(g, out var q9) ? q9.ToString("x") : Lang.T("none", "无"))}"); return; } if (o.UParent != 0) Same(this, g._transform, (long)o.UParent, -1);
        if (o.UComps != null && o.UComps.Length == g._components.Count) for (int i = 0; i < o.UComps.Length; i++) if (g._components[i] is UnityEngine.Collider2D or UnityEngine.Rigidbody2D) { int was = Diffs.Count; Same(this, g._components[i], (long)o.UComps[i], -1); if (Diffs.Count > was && Environment.GetEnvironmentVariable("CHECK_BODY") != null) { Img.TryGetValue(o.UComps[i], out var q8); Console.WriteLine($"{Lang.T("component mismatch", "部件对不上")} {Path(cur)} #{i}: {Lang.T("original", "原版")} {o.UComps[i]:x} {q8?.C.CName} {Lang.T("paired with", "配着")} {(q8?.Cs as UnityEngine.Object)?.GetInstanceID()}, {Lang.T("ours", "我们")} {g._components[i].GetType().Name} {g._components[i].GetInstanceID()} {Lang.T("paired with", "配着")} {(addr.TryGetValue(g._components[i], out var q9) ? q9.ToString("x") + " " + (Img.TryGetValue(q9, out var q7) ? q7.C.CName + " " + Path(q7) : "") : Lang.T("none", "无"))}"); } }
        if (deep > 3 || g._transform?._children == null || !Img.TryGetValue(o.UParent, out var t) || t.UComps == null || t.UComps.Length != g._transform._children.Count) return;
        for (int i = 0; i < t.UComps.Length; i++) { var c = g._transform._children[i]; if (Solid(c, 0) && Img.TryGetValue(t.UComps[i], out var q)) Body(c._go, q.UGo, deep + 1); }
    }
    static bool Solid(UnityEngine.Transform t, int deep) { if (t?._go == null) return false; foreach (var c in t._go._components) if (c is UnityEngine.Collider2D) return true; if (deep < 3 && t._children != null) foreach (var c in t._children) if (Solid(c, deep + 1)) return true; return false; }
    /// <summary>Walk both sides starting from static fields, arguments and return values</summary>
    public void Compare(Action roots, bool everything) { var t = System.Diagnostics.Stopwatch.GetTimestamp(); Compare0(roots, everything); CompareMs += System.Diagnostics.Stopwatch.GetElapsedTime(t).TotalMilliseconds; }
    List<Obj> deep; static readonly System.Text.RegularExpressions.Regex DeepRe = new(Environment.GetEnvironmentVariable("CHECK_DEEP") ?? @"BackwardEnumerator"); int deepAt;
    /// <summary>Some objects are changed and then changed back, which does not show on the original side. These small kinds are compared separately every time</summary>
    void Deep() { if (deep == null || deepAt != Img.Count) { deepAt = Img.Count; deep = Img.Values.Where(o => o.C.Kind == 0 && DeepRe.IsMatch(o.C.Name)).ToList(); } where = (Lang.En ? "pool" : "池子"); foreach (var o in deep) if (o.Cs != null && !ReferenceEquals(o.Cs, None) && !o.Stale) CmpOne(o); }
    void Compare0(Action roots, bool everything)
    {
        Epoch++; Diffs.Clear(); Compared = 0; look.Clear(); bound.Clear(); cur = null; elem = -1; roots(); where = (Lang.En ? "static" : "静态"); if (everything) { var keep = IsData; } foreach (var (id, raw) in stat) { var c = G.Classes[(int)id]; if (M.Clr(c) == null || M.Clr(c).ContainsGenericParameters || Quiet(c) || c.CName == "Torappu.GlobalTemp" /* a temporarily borrowed array; GetAttachedColliders sorts by memory address, so it cannot be used to match new objects */) continue; M.CompileStatic(c); if (raw.Length < c.StNeed) throw new Exception((Lang.En ? $"static area of {c.CName} is too short" : $"{c.CName} 的静态区不够长")); curStatic = c; cur = null; fixed (byte* p = raw) c.StCmp((nint)p, this); curStatic = null; }
        while (look.TryDequeue(out var o)) CmpOne(o); if (Diffs.Count == 0) Deep(); while (look.TryDequeue(out var o2)) CmpOne(o2); if (Diffs.Count == 0) bound.Clear();
    }
    public string PathOf(Obj o) => Path(o); public void Elem(int i) => elem = i;
    string Path(Obj o)
    {
        var s = ""; int n = 0; while (o != null && n++ < 60) { int l = o.FromLeaf; if (o.From == null) return (o.FromStatic is { } q && l >= 0 ? Short(q.CName) + "." + q.StL.L[l].Name : rootOf.GetValueOrDefault(o, "?")) + s; var f = o.From; s = (l <= -10 ? $"[{-10 - l}]" : f.C.L != null && l >= 0 && l < f.C.L.L.Count ? "." + f.C.L.L[l].Name : l == -1 ? "[?]" : "." + l) + s; o = f; } return "…" + s;
    }
    readonly Dictionary<Obj, string> rootOf = new(); public void RootObj(ulong a, string s) { if (Img.TryGetValue(a, out var o)) rootOf[o] = s; }
    string Describe(int leaf)
    {
        var nt = note; note = null; var e = elem >= 0 ? $"[{elem}]" : ""; if (cur == null) { if (curStatic != null && leaf >= 0) { var l = curStatic.StL.L[leaf]; return $"{curStatic.CName}.{l.Name} " + Values(curStatic, l, stat[curStatic.Id], null, 0, nt); } return where + e + (nt is { } q ? (Lang.En ? $" original {q.Item1} ours {q.Item2}" : $" 原版 {q.Item1} 我们 {q.Item2}") : (Lang.En ? " differs" : " 不同")); }
        var c = cur.C; string name = Path(cur) + e; Leaf lf = null; NCls lc = c.Kind == 0 ? Known(c) ?? c : c; int off = 0; object holder = cur.Cs; if (c.Kind is 3 or 4) { lc = G.Classes[(int)c.Elem]; off = 32 + elem * c.Size; } if (leaf >= 0 && lc.L != null && leaf < lc.L.L.Count) { lf = lc.L.L[leaf]; name += "." + lf.Name; }
        return $"{name} ({Short(c.CName)})" + (lf != null ? Values(lc, lf, cur.Raw, c.Kind is 3 or 4 ? ((Array)cur.Cs).GetValue(((Array)cur.Cs).Rank == 1 ? new[] { elem } : new[] { elem / cur.Cols, elem % cur.Cols }) : holder, off, nt) : nt is { } w ? (Lang.En ? $" original {w.Item1} ours {w.Item2}" : $" 原版 {w.Item1} 我们 {w.Item2}") : c.Kind is 3 or 4 && elem >= 0 && lc.Kind is not (1 or 2) ? Item(c, elem) : (Lang.En ? " content differs" : " 内容不同"));
    }
    string Item(NCls c, int i) { ulong a = BitConverter.ToUInt64(cur.Raw, 32 + i * 8); var arr = (Array)cur.Cs; return $" {Lang.T("original", "原版")} {(a == 0 ? "null" : Img.TryGetValue(a, out var x) ? Short(x.C.CName) + "@" + (x.Cs == null ? Lang.T("new", "新") : Path(x)) : "?")}, {Lang.T("ours", "我们")} {Show(arr.Rank == 1 ? arr.GetValue(i) : arr.GetValue(i / cur.Cols, i % cur.Cols))}"; }
    static string Short(string s) => s.Replace("Torappu.Battle.", "").Replace("Torappu.", "").Replace("System.Collections.Generic.", "");
    string Values(NCls c, Leaf l, byte[] raw, object o, int off, (long, long)? nt)
    {
        object v = o; foreach (var f in l.Path) { if (v == null && !f.IsStatic) break; try { v = f.GetValue(f.IsStatic ? null : v); } catch (NotSupportedException) { return (Lang.En ? " field " : " 字段 ") + f.DeclaringType + "." + f.Name + Lang.T(" (", "（") + f.FieldType + (Lang.En ? ") is unreadable" : "）读不出来"); } } string mine = Show(v), his; if (c.Kind is 1 && off == 0 && l.Path.Length > 0 && raw.Length > 16) off = 16; if (c.Kind == 0) off = 0; var ft = l.Path[^1].FieldType;
        if (l.Kind == 1) { ulong a = BitConverter.ToUInt64(raw, off + l.Off); his = a == 0 ? "null" : Img.TryGetValue(a, out var x) ? x.C.Kind == 5 ? "\"" + Encoding.Unicode.GetString(x.Raw, 20, BitConverter.ToInt32(x.Raw, 16) * 2) + "\"" : x.C.Kind == 6 ? (Lang.En ? "delegate " : "委托 ") + Fn.Text(x) : Short(x.C.CName) + "@" + (x.Cs == null ? (Lang.En ? "new" : "新") : Path(x)) : "?"; }
        else if (nt is { } q) { his = ft == typeof(Torappu.FP) ? (q.Item1 / 4294967296.0).ToString("R") : q.Item1.ToString(); }
        else fixed (byte* p = &raw[off + l.Off]) { object b = RuntimeHelpers.GetUninitializedObject(ft.IsEnum || ft.IsPrimitive ? ft : l.Size switch { 1 => typeof(byte), 2 => typeof(short), 4 => typeof(int), _ => typeof(long) }); Unsafe.CopyBlockUnaligned(ref Unsafe.As<RawBox>(b).Data, ref *p, (uint)l.Size); his = Show(b); if (l.Path.Length > 1 && l.Path[^2].FieldType == typeof(Torappu.FP)) { his = (BitConverter.ToInt64(raw, off + l.Off) / 4294967296.0).ToString("R"); mine = ((long)v / 4294967296.0).ToString("R"); } }
        return (Lang.En ? $" original {his}, ours {mine}" : $" 原版 {his}，我们 {mine}");
    }
    static string Way(UnityEngine.Transform t) { if (t is null) return "null"; string s = ""; for (int i = 0; i < 4 && t is not null; i++, t = t._parent) s = t._go?._name + "#" + t._id + "/" + s; return s; }
    string Show(object v) => v switch { null => "null", string s => "\"" + s + "\"", float f => f.ToString("R"), double f => f.ToString("R"), Torappu.FP f => (f._serializedValue / 4294967296.0).ToString("R"), Delegate d => (Lang.En ? "delegate " : "委托 ") + d.Method.Name, _ => v.GetType().IsPrimitive || v.GetType().IsEnum ? v.ToString() : Short(v.GetType().FullName) + (addr.TryGetValue(v, out var a) ? "@" + Path(Img[a]) : (Lang.En ? "@new" : "@新")) };
    // ---------- single values ----------
    public object Boxed(Type t, byte* p, byte code, NCls c)
    {
        if (code is 0x0e or 0x12 or 0x1c or 0x1d or 0x14 || c != null && c.Kind is 0 or 3 or 4 or 5 or 6 && code is 0x15 or 0x12) return Get(*(ulong*)p); if (t == null || !t.IsValueType) return null;
        var o = RuntimeHelpers.GetUninitializedObject(Nullable.GetUnderlyingType(t) != null ? t : t); ref byte q = ref Unsafe.As<RawBox>(o).Data; if (c.Kind == 1 && c.F.Length > 0 && !(c.F.Length == 1 && c.F[0].Name == "m_value")) { M.Compile(c); c.SFill(ref q, p, this); } else if (Map.HasRefs(t)) Map.Odd(t + (Lang.En ? " argument" : " 参数")); else Unsafe.CopyBlockUnaligned(ref q, ref *p, (uint)Map.SizeOf(t)); return o;
    }
    public void CmpBoxed(string root, object mine, byte* p, byte code, NCls c)
    {
        where = root; cur = null; elem = -1; if (code is 0x0e or 0x12 or 0x1c or 0x1d or 0x14 || c.Kind is 0 or 3 or 4 or 5 or 6) { RootObj(*(ulong*)p, root); int n0 = Diffs.Count; Same(this, mine, *(long*)p, -1); if (Diffs.Count > n0) { ulong x = *(ulong*)p; Diffs[n0] = $"{root} {Lang.T("original", "原版")} {(x == 0 ? "null" : Img.TryGetValue(x, out var q0) ? q0.C.Kind == 5 ? "\"" + Encoding.Unicode.GetString(q0.Raw, 20, BitConverter.ToInt32(q0.Raw, 16) * 2) + "\"" : Short(q0.C.CName) + "@" + (q0.Cs == null ? Lang.T("new", "新") : Path(q0)) : "?")}, {Lang.T("ours", "我们")} {Show(mine)}"; } return; }
        if (mine == null) { Diffs.Add(root + (Lang.En ? " is null" : " 是空的")); return; } ref byte q = ref Unsafe.As<RawBox>(mine).Data; int n = Diffs.Count; if (c.Kind == 1 && c.F.Length > 0 && !(c.F.Length == 1 && c.F[0].Name == "m_value")) { M.Compile(c); c.SCmp(ref q, p, this); } else { int z = Map.SizeOf(mine.GetType()); if (!new ReadOnlySpan<byte>(p, z).SequenceEqual(MemoryMarshal.CreateReadOnlySpan(ref q, z))) Diffs.Add(root + (Lang.En ? " differs" : " 不同")); }
        if (Diffs.Count > n) { var his = Boxed(mine.GetType(), p, code, c); Diffs[n] = (Lang.En ? $"{root} original {Full(his)}, ours {Full(mine)}" : $"{root} 原版 {Full(his)}，我们 {Full(mine)}"); }
    }
    string Full(object v) { if (v == null) return "null"; var t = v.GetType(); if (t.IsPrimitive || t.IsEnum || v is Torappu.FP) return Show(v); return t.Name + "{" + string.Join(" ", t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Take(12).Select(f => f.Name + "=" + Show(f.GetValue(v)))) + "}"; }
}
public interface IBox { object New(Obj o, Heap h); void Read(Obj o, Heap h); void Load(Obj o, Heap h); void Same(Obj o, Heap h); }
public sealed unsafe class Val<T>
{
    readonly NFld f; readonly NCls c; readonly bool raw, refs; public Val(NFld f, Heap h) { this.f = f; c = f.Type == 0 ? null : h.G.Classes[(int)f.Type]; refs = !typeof(T).IsValueType; raw = !refs && (c == null || c.Kind != 1); if (!raw && !refs) h.M.Compile(c); }
    public T Read(byte* p, Heap h) { p += f.Off; if (refs) { var o = h.Get(*(ulong*)p); return o is T t ? t : default; } if (raw) { if (RuntimeHelpers.IsReferenceOrContainsReferences<T>()) { Map.Odd(typeof(T) + (Lang.En ? " container elements" : " 容器元素")); return default; } return Unsafe.ReadUnaligned<T>(p); } T v = default; c.SFill(ref Unsafe.As<T, byte>(ref v), p, h); return v; }
    public void Same(T v, byte* p, Heap h) { p += f.Off; if (refs) { h.want = typeof(T); Heap.Same(h, v, *(long*)p, -1); h.want = null; return; } if (v is int id && *(int*)p != id && h.SameId(id, *(int*)p)) return; if (raw) { if (!new ReadOnlySpan<byte>(p, Unsafe.SizeOf<T>()).SequenceEqual(MemoryMarshal.CreateReadOnlySpan(ref Unsafe.As<T, byte>(ref v), Unsafe.SizeOf<T>()))) Heap.Bad(h, -1); return; } c.SCmp(ref Unsafe.As<T, byte>(ref v), p, h); }
}
public sealed unsafe class DictBox<K, V> : IBox
{
    int oE = -1, oC, oF, oN; NCls ent, arr; NFld hash, next; Val<K> key; Val<V> val; sealed class Tmp { public K[] k; public V[] v; public bool[] live; public List<int> free; } readonly ConditionalWeakTable<Obj, Tmp> tmp = new();
    static int Off(NCls c, params string[] n) { foreach (var f in c.F) if (n.Contains(f.Name)) return f.Off; throw new Exception(c.Name + (Lang.En ? " has no " : " 没有 ") + n[0]); }
    byte[] Entries(Obj o, Heap h, out int count) { if (oE < 0) { var c = o.C; oE = Off(c, "_entries", "entries"); oC = Off(c, "_count", "count"); oF = Off(c, "_freeList", "freeList"); oN = Off(c, "_freeCount", "freeCount"); } if (o.Raw.Length < oC + 4) throw new Exception((Lang.En ? $"{o.C.Name} has only {o.Raw.Length} bytes, {oC} needed: " : $"{o.C.Name} 只有 {o.Raw.Length} 字节，要读 {oC}：") + string.Join(" ", o.C.F.Select(f => f.Name + "@" + f.Off))); count = BitConverter.ToInt32(o.Raw, oC); ulong a = BitConverter.ToUInt64(o.Raw, oE); if (a == 0 || !h.Img.TryGetValue(a, out var e)) { count = 0; return null; } e.Owner = o; if (ent == null) { arr = e.C; ent = h.G.Classes[(int)e.C.Elem]; hash = ent.F.First(x => x.Name == "hashCode"); next = ent.F.First(x => x.Name == "next"); key = new Val<K>(ent.F.First(x => x.Name == "key"), h); val = new Val<V>(ent.F.First(x => x.Name == "value"), h); } return e.Raw; }
    public object New(Obj o, Heap h) { var r = Entries(o, h, out _); return new Dictionary<K, V>(r == null ? 0 : BitConverter.ToInt32(r, 24), typeof(K) == typeof(string) && IgnoreCase(o, h) ? (IEqualityComparer<K>)(object)StringComparer.OrdinalIgnoreCase : null); }
    static bool IgnoreCase(Obj o, Heap h) { int k = Off(o.C, "_comparer", "comparer"); return o.Raw.Length >= k + 8 && h.Img.TryGetValue(BitConverter.ToUInt64(o.Raw, k), out var c) && c.C.CName == "System.OrdinalIgnoreCaseComparer"; }
    public void Read(Obj o, Heap h)
    {
        var r = Entries(o, h, out int n); var t = new Tmp { k = new K[n], v = new V[n], live = new bool[n], free = new() }; tmp.AddOrUpdate(o, t); if (r == null) return;
        fixed (byte* b = r) { for (int i = 0; i < n; i++) { byte* p = b + 32 + (long)i * arr.Size; if (*(int*)(p + hash.Off) < 0) continue; t.live[i] = true; t.k[i] = key.Read(p, h); t.v[i] = val.Read(p, h); } for (int i = BitConverter.ToInt32(o.Raw, oF), z = BitConverter.ToInt32(o.Raw, oN); z > 0 && i >= 0 && i < n; z--) { t.free.Add(i); i = *(int*)(b + 32 + (long)i * arr.Size + next.Off); } }
    }
    static Type solid;
    static K Hole(int i, Dictionary<K, V> d)
    {
        if (typeof(K) == typeof(string)) return (K)(object)("\u0001slot" + i); if (!typeof(K).IsValueType) return (K)RuntimeHelpers.GetUninitializedObject(solid ??= typeof(K) == typeof(object) ? typeof(object) : !typeof(K).IsAbstract && !typeof(K).IsInterface ? typeof(K) : typeof(NoImpl).Assembly.GetTypes().First(t => t.IsClass && !t.IsAbstract && !t.ContainsGenericParameters && typeof(K).IsAssignableFrom(t)));
        var ints = typeof(K).IsPrimitive || typeof(K).IsEnum ? null : typeof(K).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Where(f => f.FieldType == typeof(int) || f.FieldType == typeof(uint)).ToArray();
        if (ints is { Length: > 0 }) for (int x = 0x7a000000 + i, z = 0; z < 100000; x += 7919, z++) { object b = default(K); foreach (var f in ints) f.SetValue(b, f.FieldType == typeof(int) ? x : (object)(uint)x); if (!d.ContainsKey((K)b)) return (K)b; }
        K k = default; for (int x = 0x7a000000 + i, z = 0; ; x += 7919) { if (++z > 100000) throw new Exception((Lang.En ? "cannot make an empty-slot key: " : "造不出空位键：") + typeof(K)); switch (Unsafe.SizeOf<K>()) { case 1: Unsafe.As<K, byte>(ref k) = (byte)(x >> 0 & 255 ^ 0x5a); break; case 2: case 3: Unsafe.As<K, short>(ref k) = (short)x; break; default: Unsafe.As<K, int>(ref Unsafe.AddByteOffset(ref k, (nint)(Unsafe.SizeOf<K>() - 4))) = x; break; } if (!d.ContainsKey(k)) return k; }
    }
    public void Load(Obj o, Heap h)
    {
        var d = (Dictionary<K, V>)o.Cs; d.Clear(); if (!tmp.TryGetValue(o, out var t)) return; int n = t.k.Length; bool holes = t.free.Count > 0; var made = holes ? new K[n] : null;
        for (int i = 0; i < n; i++) if (t.live[i]) { if (t.k[i] != null) d.TryAdd(t.k[i], t.v[i]); } else if (holes) { made[i] = Hole(i, d); d.Add(made[i], default); } if (holes) for (int i = t.free.Count - 1; i >= 0; i--) d.Remove(made[t.free[i]]); tmp.Remove(o);
    }
    public void Same(Obj o, Heap h)
    {
        if (h.NoKeys.ContainsKey(o.C.Name)) return; var d = (Dictionary<K, V>)o.Cs; var r = Entries(o, h, out int n); int live = 0; if (r != null) fixed (byte* b = r) { var e = d.GetEnumerator(); for (int i = 0; i < n; i++) { byte* p = b + 32 + (long)i * arr.Size; if (*(int*)(p + hash.Off) < 0) continue; if (!e.MoveNext()) { h.Diffs.Add((Lang.En ? $"{h.PathOf(o)} dictionary is missing entries: the original has more than {d.Count}" : $"{h.PathOf(o)} 字典里少了东西：原版不止 {d.Count} 个")); return; } h.Elem(i); int was = h.Diffs.Count; key.Same(e.Current.Key, p, h); val.Same(e.Current.Value, p, h); if (h.Diffs.Count > was && Environment.GetEnvironmentVariable("CHECK_BODY") != null) Console.WriteLine((Lang.En ? $"dictionary {h.PathOf(o)} [{i}] ({n} slots, ours {d.Count}) ours {e.Current.Key} → {e.Current.Value}, original slot {Convert.ToHexString(new ReadOnlySpan<byte>(p, arr.Size))}" : $"字典 {h.PathOf(o)} [{i}]（共 {n} 格，我们 {d.Count} 个） 我们 {e.Current.Key} → {e.Current.Value}，原版那一格 {Convert.ToHexString(new ReadOnlySpan<byte>(p, arr.Size))}")); live++; } h.Elem(-1); }
        if (live != d.Count) h.Diffs.Add((Lang.En ? $"{h.PathOf(o)} dictionary: original {live} entries, ours {d.Count}" : $"{h.PathOf(o)} 字典里原版 {live} 个，我们 {d.Count} 个"));
    }
}
public sealed unsafe class SetBox<T> : IBox
{
    int oS = -1, oC, oL, oF; NCls slot, arr; NFld hash, next; Val<T> val; static int Off(NCls c, params string[] n) { foreach (var f in c.F) if (n.Contains(f.Name)) return f.Off; throw new Exception(c.Name + (Lang.En ? " has no " : " 没有 ") + n[0]); } readonly ConditionalWeakTable<Obj, Torappu.HashSet<T>.Slot[]> tmp = new();
    byte[] Slots(Obj o, Heap h) { if (oS < 0) { oS = Off(o.C, "_slots", "m_slots"); oC = Off(o.C, "_count", "m_count"); oL = Off(o.C, "_lastIndex", "m_lastIndex"); oF = Off(o.C, "_freeList", "m_freeList"); } ulong a = BitConverter.ToUInt64(o.Raw, oS); if (a == 0 || !h.Img.TryGetValue(a, out var e)) return null; e.Owner = o; if (slot == null) { arr = e.C; slot = h.G.Classes[(int)e.C.Elem]; hash = slot.F.First(x => x.Name == "hashCode"); next = slot.F.First(x => x.Name == "next"); val = new Val<T>(slot.F.First(x => x.Name == "value"), h); } return e.Raw; }
    public object New(Obj o, Heap h) => new Torappu.HashSet<T>();
    public void Read(Obj o, Heap h) { var r = Slots(o, h); if (r == null) { tmp.Remove(o); return; } int n = BitConverter.ToInt32(r, 24); var s = new Torappu.HashSet<T>.Slot[n]; fixed (byte* b = r) for (int i = 0; i < n; i++) { byte* p = b + 32 + (long)i * arr.Size; s[i].hashCode = *(int*)(p + hash.Off); s[i].next = *(int*)(p + next.Off); if (s[i].hashCode >= 0) s[i].value = val.Read(p, h); } tmp.AddOrUpdate(o, s); }
    public void Load(Obj o, Heap h)
    {
        var d = (Torappu.HashSet<T>)o.Cs; d._count = BitConverter.ToInt32(o.Raw, oC); d._lastIndex = BitConverter.ToInt32(o.Raw, oL); d._freeList = BitConverter.ToInt32(o.Raw, oF); if (!tmp.TryGetValue(o, out var s)) { d._slots = null; d._buckets = null; return; } d._slots = s; d._buckets = new int[s.Length];
        for (int i = 0; i < d._lastIndex; i++) if (s[i].hashCode >= 0) { int k = s[i].value == null ? 0 : d._comparer.GetHashCode(s[i].value) & 0x7FFFFFFF, b = k % s.Length; s[i].hashCode = k; s[i].next = d._buckets[b] - 1; d._buckets[b] = i + 1; } tmp.Remove(o);
    }
    public void Same(Obj o, Heap h)
    {
        if (h.NoKeys.ContainsKey(o.C.Name)) return; var d = (Torappu.HashSet<T>)o.Cs; var r = Slots(o, h); int n = BitConverter.ToInt32(o.Raw, oC), l = BitConverter.ToInt32(o.Raw, oL), f = BitConverter.ToInt32(o.Raw, oF); if (d._count != n || d._lastIndex != l || d._freeList != f) { h.Diffs.Add((Lang.En ? $"{h.PathOf(o)} set: original {n} (last {l} free {f}), ours {d._count} (last {d._lastIndex} free {d._freeList})" : $"{h.PathOf(o)} 集合：原版 {n} 个（尾 {l} 空位 {f}），我们 {d._count} 个（尾 {d._lastIndex} 空位 {d._freeList}）")); return; }
        if (r != null) fixed (byte* b = r) { for (int i = 0; i < l; i++) { byte* p = b + 32 + (long)i * arr.Size; bool a = *(int*)(p + hash.Off) >= 0; h.Elem(i); if (a != d._slots[i].hashCode >= 0) { h.Diffs.Add((Lang.En ? $"{h.PathOf(o)}[{i}] exists on one side only" : $"{h.PathOf(o)}[{i}] 一边有一边没有")); break; } if (a) val.Same(d._slots[i].value, p, h); } h.Elem(-1); }
    }
}
