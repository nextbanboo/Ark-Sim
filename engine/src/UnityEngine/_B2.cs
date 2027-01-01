using System; using System.Collections.Generic;
namespace UnityEngine;
// 2D 物理的账本：包围盒树、接触表、碰撞表。照 Box2D 2.3（Erin Catto，zlib 许可）和 Unity 2021.3 的先后次序。
// 只判断碰没碰到用不着这么麻烦，但同一帧碰上好几个时谁先谁后，由这几张表决定，会影响光环、弹道先对谁生效。
public struct _Aabb
{
    public float X0, Y0, X1, Y1;
    public readonly float Edge { get { float w = X1 - X0, h = Y1 - Y0; h += w; return h + h; } }
    public static _Aabb Join(in _Aabb a, in _Aabb b) => new() { X0 = a.X0 < b.X0 ? a.X0 : b.X0, Y0 = a.Y0 < b.Y0 ? a.Y0 : b.Y0, X1 = a.X1 > b.X1 ? a.X1 : b.X1, Y1 = a.Y1 > b.Y1 ? a.Y1 : b.Y1 };
    public static bool Meet(in _Aabb a, in _Aabb b) => !(b.X0 - a.X1 > 0f || b.Y0 - a.Y1 > 0f || a.X0 - b.X1 > 0f || a.Y0 - b.Y1 > 0f);
}
public sealed class _Tree
{
    public struct Node { public _Aabb Box; public int Up, A, B, H; public _Fix Fix; }
    public Node[] N = Array.Empty<Node>(); public int Root = -1, Count, Free = -1;
    public void Room(int cap) { int old = N.Length; Array.Resize(ref N, cap); for (int i = Count; i < cap; i++) { N[i].Up = i + 1 < cap ? i + 1 : -1; N[i].H = -1; } Free = Count; }
    int Take() { if (Free == -1) Room(N.Length == 0 ? 16 : N.Length * 2); int i = Free; ref var n = ref N[i]; Free = n.Up; n.Up = n.A = n.B = -1; n.H = 0; n.Fix = null; Count++; return i; }
    void Give(int i) { ref var n = ref N[i]; n.Up = Free; n.H = -1; n.Fix = null; Free = i; Count--; }
    static void Fat(ref _Aabb b) { b.X0 -= 0.1f; b.Y0 -= 0.1f; b.X1 += 0.1f; b.Y1 += 0.1f; }
    public int Create(_Aabb box, _Fix fix) { int i = Take(); Fat(ref box); N[i].Box = box; N[i].Fix = fix; N[i].H = 0; Insert(i); return i; }
    public void Destroy(int i) { Remove(i); Give(i); }
    /// <summary>盒子还在胖盒里就不动。返回动没动</summary>
    public bool Move(int i, _Aabb box, float dx, float dy)
    {
        ref var f = ref N[i].Box; if (!(box.X0 < f.X0) && !(box.Y0 < f.Y0) && !(f.X1 < box.X1) && !(f.Y1 < box.Y1)) return false; Remove(i); Fat(ref box); dx += dx; dy += dy;
        if (dx < 0f) box.X0 += dx; else box.X1 += dx; if (dy < 0f) box.Y0 += dy; else box.Y1 += dy; N[i].Box = box; Insert(i); return true;
    }
    void Insert(int leaf)
    {
        if (Root == -1) { Root = leaf; N[leaf].Up = -1; return; }
        var box = N[leaf].Box; int i = Root;
        while (N[i].A != -1)
        {
            int a = N[i].A, b = N[i].B; float area = N[i].Box.Edge, all = _Aabb.Join(N[i].Box, box).Edge, cost = all + all, more = all - area; more += more;
            float ca = _Aabb.Join(box, N[a].Box).Edge; if (N[a].A != -1) ca -= N[a].Box.Edge; ca = more + ca; float cb = _Aabb.Join(box, N[b].Box).Edge; if (N[b].A != -1) cb -= N[b].Box.Edge; cb = more + cb;
            if (cost < ca && cost < cb) break; i = ca < cb ? a : b;
        }
        int old = N[i].Up, up = Take(); N[up].Up = old; N[up].Box = _Aabb.Join(box, N[i].Box); N[up].H = N[i].H + 1; if (old != -1) { if (N[old].A == i) N[old].A = up; else N[old].B = up; } else Root = up;
        N[up].A = i; N[up].B = leaf; N[i].Up = up; N[leaf].Up = up; Fix(up);
    }
    void Fix(int i) { while (i != -1) { i = Balance(i); int a = N[i].A, b = N[i].B; N[i].H = 1 + Math.Max(N[a].H, N[b].H); N[i].Box = _Aabb.Join(N[a].Box, N[b].Box); i = N[i].Up; } }
    void Remove(int leaf)
    {
        if (leaf == Root) { Root = -1; return; } int p = N[leaf].Up, g = N[p].Up, s = N[p].A == leaf ? N[p].B : N[p].A;
        if (g != -1) { if (N[g].A == p) N[g].A = s; else N[g].B = s; N[s].Up = g; Give(p); Fix(g); } else { Root = s; N[s].Up = -1; Give(p); }
    }
    void Swap(int a, int up) { N[up].Up = N[a].Up; N[a].Up = up; int p = N[up].Up; if (p != -1) { if (N[p].A == a) N[p].A = up; else N[p].B = up; } else Root = up; }
    int Balance(int a)
    {
        if (N[a].A == -1 || N[a].H < 2) return a; int b = N[a].A, c = N[a].B, d = N[c].H - N[b].H;
        if (d > 1)
        {
            int f = N[c].A, g = N[c].B; N[c].A = a; Swap(a, c); if (N[f].H > N[g].H) { N[c].B = f; N[a].B = g; N[g].Up = a; } else { N[c].B = g; N[a].B = f; N[f].Up = a; (f, g) = (g, f); }
            N[a].Box = _Aabb.Join(N[b].Box, N[g].Box); N[c].Box = _Aabb.Join(N[a].Box, N[f].Box); N[a].H = 1 + Math.Max(N[b].H, N[g].H); N[c].H = 1 + Math.Max(N[a].H, N[f].H); return c;
        }
        if (d < -1)
        {
            int f = N[b].A, g = N[b].B; N[b].A = a; Swap(a, b); if (N[f].H > N[g].H) { N[b].B = f; N[a].A = g; N[g].Up = a; } else { N[b].B = g; N[a].A = f; N[f].Up = a; (f, g) = (g, f); }
            N[a].Box = _Aabb.Join(N[c].Box, N[g].Box); N[b].Box = _Aabb.Join(N[a].Box, N[f].Box); N[a].H = 1 + Math.Max(N[c].H, N[g].H); N[b].H = 1 + Math.Max(N[a].H, N[f].H); return b;
        }
        return a;
    }
    int[] stack = new int[256];
    public void Query(in _Aabb box, List<int> to)
    {
        if (Root == -1) return; var all = N; var s = stack; int n = 0; s[n++] = Root; while (n > 0) { int i = s[--n]; ref var x = ref all[i]; if (!_Aabb.Meet(x.Box, box)) continue; if (x.A == -1) { to.Add(i); continue; } if (n + 2 > s.Length) { Array.Resize(ref stack, s.Length * 2); s = stack; } s[n++] = x.A; s[n++] = x.B; }
    }
}
public sealed class _Fix { public Collider2D Col; public _Body Body; public int Proxy = -1; public _Shape Shape = new(); public float[] Rel; internal _Trs.Half Half; public int Seen = -1, Round, Cnt; /* 身上有几个接触 */ public bool Solid; /* 算重量时算没算它 */ public bool Sensor => Col._trigger; }
/// <summary>Type 照 Box2D：0 不动，1 只听安排，2 受力</summary>
public sealed class _Body { public Rigidbody2D Rb; public int Type, At = -1; public bool Awake, Listed; public float Sleep; public _Xf X; public float Angle; public Vector2 C, C0, Local, V; /* 质心：世界里的、这一步开头的、相对刚体的（b2Sweep）；V 是算的时候用的速度 */ public float A0, Alpha, Inv, Ax, Ay; /* 质量的倒数；哪根轴冻住了是 0 */ public bool Bullet, Isle; public Vector3 Pos; public Quaternion Rot; public int Round, Stir; /* 身上的形状上次挪动、重做的钟点 */ public int Seen = -1, Kept = -1, UpAt = -1; public _Body Up; /* 上层最近的刚体，UpAt 等于 Tops 才作数 */ public int Set = -1; /* 转角写回后没变的编号 */ public _Xf KeptX; public int KeptA; public bool Calm; /* 上次写回时什么都没变 */ public readonly List<_Fix> Fixes = new(); /* 后挂的在前，这里倒着存 */ }
public sealed class _Contact { public _Fix A, B; public _Body Ba, Bb; /* 就是 A.Body、B.Body，少绕一层 */ public bool Touch, Filter, Sensor, On = true, Fast, Isle, Timed; public int At, Tries, Look = -1; /* 上次判重叠的钟点 */ public float When, Grip, Bounce; public _Mani M; public _Xf Xa, Xb; public Vector2[] Pa, Pb; /* 上次判重叠时两边的位置和形状 */ public _Contact Prev, Next; public _Hit Hit; }
/// <summary>一对碰撞体。State：1 刚碰上，4 一直碰着，2 刚分开，3 这一步里碰上又分开</summary>
public sealed class _Hit { public Collider2D A, B; public Rigidbody2D Ra, Rb; public int State, Count; public bool Trigger, Redo, Deaf; public int Asked = -1; /* 两边都没人听“还碰着”，就不用叫 */ }
/// <summary>物理那一半的世界。游戏自己在 OnTick 里叫 Simulate</summary>
public static partial class _World2D
{
    public static _Tree T = new(); public static readonly List<int> Moved = new(); public static bool Fresh, Ready; public static readonly List<_Contact> Arr = new(); public static _Contact Head; public static readonly List<_Hit> Hits = new(); public static readonly Dictionary<(Collider2D, Collider2D), _Hit> byPair = new(); public static readonly List<_Body> Bodies = new(); /* 不动的不在里面 */ public static readonly HashSet<_Body> Still = new(); public static _Body Ground = new() { X = new _Xf { c = 1f } };
    public static readonly int[] Layers = new int[32]; /* 层与层碰不碰，开局从原版拿 */ public static Action<Collider2D, Collider2D, Rigidbody2D, int> Tell; // 谁（和他的刚体）、碰到谁、1 进 4 留 2 出
    public static int Edits, synced, Floor = 1; /* 编号比它小时算的都不作数 */ public static Action<Transform> LogEdit; public static Action<string> LogFind; public static bool Dirty; /* 上次同步以后，有没有动过底下挂着碰撞体、刚体的东西 */ public static int Tops; /* 刚体的上下级变没变 */ public static void Edit(Transform t) { Edits++; if (t is not null) { t._ver = Edits; if (t._phys) Touch(t); if (t._spot) Spots++; } else { Dirty = Many = true; Spots++; } LogEdit?.Invoke(t); }
    // 动过的那几个物体。不多的时候只看它们底下，不用把所有刚体、碰撞体翻一遍
    static readonly List<Transform> touched = new(); static bool Many = true; public static int Spots; /* 记着位置的东西（格子）有没有挪过 */
    static void Touch(Transform t) { Dirty = true; if (Many) return; int n = touched.Count; for (int i = n; i-- > 0;) if (ReferenceEquals(touched[i], t)) return; if (n >= 12) { Many = true; touched.Clear(); return; } touched.Add(t); }
    static int round; static void Under(Transform t, bool bodies)
    {
        var l = t._go._components; for (int i = 0; i < l.Count; i++) if (bodies) { if (l[i] is Rigidbody2D { _b: { } b } && b.Round != round) { b.Round = round; Went(b); } } else if (l[i] is Collider2D { _fix: { } f } && f.Round != round) { f.Round = round; Look(f); }
        var k = t._children; if (k != null) for (int i = 0; i < k.Count; i++) if (k[i]._phys) Under(k[i], bodies);
    }
    /// <summary>记住 t 的位置的人要知道它动没动</summary>
    internal static void Spot(Transform t) { for (; t is not null && !t._spot; t = t._parent) t._spot = true; }
    static void Mark(Transform t) { for (; t is not null && !t._phys; t = t._parent) t._phys = true; }
    /// <summary>刚换了父物体</summary>
    internal static void Hung(Transform t) { if (t._spot) { Spot(t._parent); Spots++; } if (!t._phys) return; Mark(t._parent); Touch(t); Tops++; }
    /// <summary>几张表是从快照装进来的：把记着的东西重算一遍</summary>
    public static void Forget() { Floor = ++Edits; _Trs.Epoch++; } // 位置、矩阵记着的都不算数
    public static void Index() { synced = Floor = ++Edits; _Trs.Epoch++; Tops++; Spots++; Dirty = Many = true; Ears++; touched.Clear(); known.Clear(); foreach (var n in T.N) if (n.Fix != null) { n.Fix.Cnt = 0; n.Fix.Solid = !n.Fix.Sensor; n.Fix.Col._hits = 0; } foreach (var h in Hits) h.A._hits = h.B._hits = 0; foreach (var h in Hits) { h.A._hits++; h.B._hits++; } for (var c = Head; c != null; c = c.Next) { known.Add(Key(c.A, c.B)); c.A.Cnt++; c.B.Cnt++; c.Ba = c.A.Body; c.Bb = c.B.Body; } Left = 1; lvAt = -1; foreach (var b in Bodies) Mark(b.Rb._go._transform); foreach (var b in Still) Mark(b.Rb._go._transform); foreach (var n in T.N) if (n.Fix != null) Mark(n.Fix.Col._go._transform); }
    static readonly HashSet<long> known = new(); static long Key(_Fix a, _Fix b) => a.Proxy < b.Proxy ? (long)a.Proxy << 32 | (uint)b.Proxy : (long)b.Proxy << 32 | (uint)a.Proxy; // 已经有接触的对子
    /// <summary>从 t 到根，seen 之后有没有谁动过。没动过，换算出来的还是上次那个，不用再算</summary>
    internal static bool Since(Transform t, int seen) { for (; t is not null; t = t._parent) if (t._ver > seen) return true; return false; } public static Action<string, _Fix> Log; // 有没有东西挪过
    // ---------- 刚体、形状的来去 ----------
    static bool Live(Component c) => c is not null && Object._Alive(c) && c._go is { _inHierarchy: true };
    static _Body BodyOf(Collider2D c) { var r = Collider2D._BodyOf(c._go._transform); return r is null ? Ground : Make(r); }
    static _Body Make(Rigidbody2D r)
    {
        if (r._b != null) return r._b; if (!r._phys) r._Default(); var b = r._b = new _Body { Rb = r, Type = 2 - r._type, Awake = r._type != 2 && r._sleepMode != 2, Bullet = r._fast }; if (b.Type != 0) { b.At = Bodies.Count; Bodies.Add(b); } else Still.Add(b); Pose(b); Mark(r._go._transform); Tops++; Touch(r._go._transform); return b;
    }
    public static void Pose(_Body b) { var t = b.Rb._go._transform; b.Pos = t.position; b.Rot = t.rotation; b.X = At(b.Rb, out b.Angle); b.C = b.C0 = b.X.Mul(b.Local); b.A0 = b.Angle; }
    /// <summary>b2Body::ResetMassData（0xb7e080）：挂着的形状多了少了就重算质心。只有动态刚体有，触发器不算重量</summary>
    static void Weigh(_Body b, bool solid) { if (solid) { Weigh(b); return; } if (b.Rb is null) return; /* 来去的是触发器：重心还是那个，只把位置重放一遍 */ b.C = b.C0 = b.X.Mul(b.Local); b.A0 = b.Angle; b.Rb._center = b.Local; }
    public static void Weigh(_Body b)
    {
        if (b.Rb is null) return; b.Local = default; if (b.Type == 2) { float sum = 0f, x = 0f, y = 0f; for (int i = b.Fixes.Count; i-- > 0;) { var f = b.Fixes[i]; if (f.Sensor) continue; f.Shape.Weigh(out float m, out var c); sum += m; x += c.x * m; y += c.y * m; } if (sum > 0f) { sum = 1f / sum; b.Local = new Vector2 { x = x * sum, y = y * sum }; } }
        b.C = b.C0 = b.X.Mul(b.Local); b.A0 = b.Angle; b.Rb._center = b.Local;
    }
    public static _Xf At(Rigidbody2D r) => At(r, out _);
    public static _Xf At(Rigidbody2D r, out float a) { var t = r._go._transform; var p = t.position; var q = t.rotation; float z = q.z, w = q.w; if (0f > w) { z = -z; w = -w; } a = _Crt.Atan2f(z, w); a += a; return new _Xf { px = p.x, py = p.y, s = _Crt.Sinf(a), c = _Crt.Cosf(a) }; }
    static _Aabb BoxOf(_Shape s, in _Xf x)
    {
        var p = x.Mul(s.P[0]); if (s.Circle) return new _Aabb { X0 = p.x - s.R, Y0 = p.y - s.R, X1 = p.x + s.R, Y1 = p.y + s.R }; float x0 = p.x, y0 = p.y, x1 = x0, y1 = y0;
        for (int i = 1; i < s.N; i++) { p = x.Mul(s.P[i]); x0 = x0 < p.x ? x0 : p.x; y0 = y0 < p.y ? y0 : p.y; x1 = x1 > p.x ? x1 : p.x; y1 = y1 > p.y ? y1 : p.y; } return new _Aabb { X0 = x0 - s.R, Y0 = y0 - s.R, X1 = x1 + s.R, Y1 = y1 + s.R };
    }
    /// <summary>碰撞体开了（或者物体激活了）：做形状，挂到刚体上</summary>
    public static void Open(Collider2D c) => Open(c, null, null);
    static void Open(Collider2D c, _Body had, _Trs.Half half)
    {
        if (!Ready || c._fix != null || !c._enabled || !Live(c)) return; if (!c._phys) { _Life.Log?.Invoke($"碰撞体 {c._go._name} {c.GetType().Name} 没有数据"); return; } var f = new _Fix { Col = c, Body = BodyOf(c), Solid = !c._trigger }; if (ReferenceEquals(f.Body, had)) f.Half = half; /* 挂的还是同一个刚体，算过的转角接着用 */ Links(f); if (!c._Build(f.Shape, f.Rel)) return; c._fix = f; f.Shape.X = f.Body.X; f.Proxy = T.Create(BoxOf(f.Shape, f.Body.X), f); Moved.Add(f.Proxy); f.Body.Fixes.Add(f); f.Body.Stir = ++Clock; Weigh(f.Body, f.Solid); Mark(c._go._transform); Touch(c._go._transform); Fresh = true; Log?.Invoke("开", f);
    }
    public static void Open(Rigidbody2D r) { if (Ready && r._simulated && Live(r)) Make(r); }
    static void Drop(_Fix f)
    {
        Log?.Invoke("撤", f);
        f.Body.Fixes.Remove(f); Weigh(f.Body, f.Solid); for (var c = Head; c != null && f.Cnt > 0;) { var next = c.Next; if (c.A == f || c.B == f) Kill(c); c = next; }
        for (int i = 0; i < Moved.Count;) if (Moved[i] == f.Proxy) { Moved[i] = Moved[^1]; Moved.RemoveAt(Moved.Count - 1); i++; } else i++; T.Destroy(f.Proxy); f.Proxy = -1; f.Col._fix = null;
    }
    /// <summary>碰撞体关掉、物体关掉或销毁：当场发“离开”</summary>
    public static void Close(Collider2D c) { if (c._fix == null) return; Drop(c._fix); Report(c); }
    /// <summary>大小、位置、父级变了，重做形状。正碰着的先记着，这一步还碰得上就当没断过</summary>
    public static void Redo(Collider2D c) => Redo(c, false);
    static void Redo(Collider2D c, bool forget)
    {
        if (c._fix == null) { Open(c); if (c._fix != null) Wake(c._fix.Body); return; } var body = c._fix.Body; var half = c._fix.Half; int left = 0; foreach (var x in body.Fixes) left += x.Cnt; for (var k = Head; k != null && left > 0; k = k.Next) if (k.A.Body == body || k.B.Body == body) { Wake(k.A.Body); Wake(k.B.Body); left--; }
        if (!forget && c._hits > 0) foreach (var h in Hits) if (ReferenceEquals(h.A, c) || ReferenceEquals(h.B, c)) { h.Redo = true; h.State = 4; } Drop(c._fix); if (forget) Forget(c); Open(c, body, half); if (c._fix != null) Wake(c._fix.Body);
    }
    /// <summary>AddComponent 加出来的碰撞体，引擎会做一遍、拆掉、再做一遍（0xb51590）。结果一样，但树里的格子占法不一样</summary>
    public static void Added(Collider2D c) { Open(c); if (c._fix == null) return; Drop(c._fix); Open(c); }
    static void Forget(Collider2D c) { if (c._hits == 0) return; for (int i = 0; i < Hits.Count;) { var h = Hits[i]; if (!ReferenceEquals(h.A, c) && !ReferenceEquals(h.B, c)) { i++; continue; } h.A._hits--; h.B._hits--; byPair.Remove((h.A, h.B)); Hits[i] = Hits[^1]; Hits.RemoveAt(Hits.Count - 1); } }
    /// <summary>换了父物体：底下的碰撞体归别的刚体管了，当场重做（0xb42e40、0xb57950）。原来有刚体的，碰着谁一概忘掉，不发“离开”</summary>
    public static void Moving(Transform t) { if (!Ready) return; foreach (var x in t._go._components) if (x is Collider2D { _fix: not null } c && !ReferenceEquals(Collider2D._BodyOf(t), c._fix.Body.Rb)) Redo(c, c._fix.Body.Rb is not null); if (t._children != null) foreach (var k in t._children) Moving(k); }
    public static void Close(Rigidbody2D r)
    {
        var b = r._b; if (b == null) return; for (int i = b.Fixes.Count; i-- > 0;) { if (i >= b.Fixes.Count) continue; var c = b.Fixes[i].Col; if (Live(c) && r._go._inHierarchy) Redo(c); else Close(c); } if (b.At >= 0) { var last = Bodies[^1]; last.At = b.At; Bodies[b.At] = last; Bodies.RemoveAt(Bodies.Count - 1); } else Still.Remove(b); r._b = null; Tops++;
    }
    public static void Relayer(Collider2D c) { var f = c._fix; if (f == null) return; for (var k = Head; k != null; k = k.Next) if (k.A == f || k.B == f) k.Filter = true; Moved.Add(f.Proxy); Fresh = true; }
    // ---------- 把挪过的东西告诉物理 ----------
    public static bool Links(_Fix f) => _Trs.Rel(f.Col._go._transform, f.Body.Rb?._go._transform, ref f.Rel, ref f.Half);
    static readonly List<int[]> order = new(); static readonly List<_Body> moved = new(); static readonly List<(Collider2D, int[])> remade = new();
    static int[] Path(Transform t) { int n = 0; for (var q = t; q is not null; q = q._parent) n++; var a = new int[n]; for (var q = t; q is not null; q = q._parent) a[--n] = q._parent is null ? q._id : q._parent._children.IndexOf(q); return a; }
    static int Before(int[] a, int[] b) { int n = Math.Min(a.Length, b.Length); for (int i = 0; i < n; i++) if (a[i] != b[i]) return a[i] < b[i] ? -1 : 1; return a.Length - b.Length; }
    /// <summary>SyncTransforms：先是动过的刚体，再是形状变了的碰撞体，都按物体树从上到下的先后</summary>
    public static void Sync()
    {
        if (!Ready || synced == Edits) return; synced = Edits; if (!Dirty) return; bool all = Many; Dirty = Many = false; round++; int hit = touched.Count; moved.Clear(); if (all) { foreach (var b in Bodies) Went(b); foreach (var b in Still) Went(b); } else for (int i = 0; i < hit; i++) Under(touched[i], true);
                if (moved.Count > 1) { order.Clear(); for (int i = 0; i < moved.Count; i++) { var b = moved[i]; var k = Path(b.Rb._go._transform); order.Add(k); int j = i; for (; j > 0 && Before(order[j - 1], k) > 0; j--) { order[j] = order[j - 1]; moved[j] = moved[j - 1]; } order[j] = k; moved[j] = b; } } // 不会有两个一样的，怎么排都是同一个结果
        foreach (var b in moved) { Pose(b); if (b.Fixes.Count > 0) Log?.Invoke("体", b.Fixes[0]); for (int i = b.Fixes.Count; i-- > 0;) Follow(b.Fixes[i], b.X, 0f, 0f, false, default); if (b.Fixes.Count == 0) continue; /* 身上没有形状的不叫醒（0xb69420 开头数碰撞体，0 个就走） */ Wake(b); if (b.Type == 0) for (var k = Head; k != null; k = k.Next) if (k.A.Body == b || k.B.Body == b) { Wake(k.A.Body); Wake(k.B.Body); } /* 挪了“不动”的刚体，和它有接触的都叫醒（0xb69420、0xb5cee0） */ }
        remade.Clear(); if (all) { foreach (var b in Bodies) Look(b); foreach (var b in Still) Look(b); Look(Ground); } else for (int i = 0; i < hit; i++) Under(touched[i], false); touched.Clear(); if (remade.Count > 1) { for (int i = 0; i < remade.Count; i++) remade[i] = (remade[i].Item1, Path(remade[i].Item1._go._transform)); remade.Sort((a, b) => { int k = Before(a.Item2, b.Item2); return k != 0 ? k : a.Item1._go._components.IndexOf(a.Item1) - b.Item1._go._components.IndexOf(b.Item1); }); } foreach (var (c, _) in remade) Redo(c);
    }
    static void Went(_Body b) { var t = b.Rb._go._transform; if (!Since(t, b.Seen)) return; b.Seen = -1; var p = t.position; var q = t.rotation; if (p.x != b.Pos.x || p.y != b.Pos.y || p.z != b.Pos.z || q.x != b.Rot.x || q.y != b.Rot.y || q.z != b.Rot.z || q.w != b.Rot.w) moved.Add(b); else b.Seen = Edits; }
    /// <summary>每帧 Update 之前引擎也会同步一次（为了给刚体做插值），只要插值名单不空。名单是上一步物理走完时列的，不算“不动”的</summary>
    public static void PreUpdate() { foreach (var b in Bodies) if (b.Listed) { Sync(); return; } }
    static void Look(_Body b) { foreach (var f in b.Fixes) Look(f); }
    static void Look(_Fix f) { if (!Since(f.Col._go._transform, f.Seen)) return; if (Links(f)) { f.Seen = -1; remade.Add((f.Col, null)); } else f.Seen = Edits; }
    static void Follow(_Fix f, in _Xf x, float dx, float dy, bool both, in _Xf from) { f.Body.Stir = ++Clock; f.Shape.X = x; var box = BoxOf(f.Shape, x); if (both) box = _Aabb.Join(BoxOf(f.Shape, from), box); if (T.Move(f.Proxy, box, dx, dy)) { Moved.Add(f.Proxy); Log?.Invoke("挪", f); } }
    static void Wake(_Body b) { b.Sleep = 0f; if (b.Type != 0) b.Awake = true; }
    // ---------- 接触 ----------
    static readonly List<int> near = new(); static long[] pairs = new long[64]; // 小号在高位，排出来和按（小号，大号）排一样
    static void Find()
    {
        int n = 0; for (int i = 0; i < Moved.Count; i++) { int id = Moved[i]; near.Clear(); T.Query(T.N[id].Box, near); var f = T.N[id].Fix; foreach (int j in near) { if (j == id) continue; var g = T.N[j].Fix; if (f.Body == g.Body || !(j < id ? May(g, f) : May(f, g))) continue; /* 反正配不成对，不用排 */ if (n == pairs.Length) Array.Resize(ref pairs, n * 2); pairs[n++] = j < id ? (long)j << 32 | (uint)id : (long)id << 32 | (uint)j; } } Moved.Clear();
        if (n > 1) Array.Sort(pairs, 0, n); for (int i = 0; i < n; i++) if ((i == 0 || pairs[i] != pairs[i - 1]) && !known.Contains(pairs[i])) Pair(T.N[(int)(pairs[i] >> 32)].Fix, T.N[(int)pairs[i]].Fix);
    }
    static bool May(_Fix a, _Fix b)
    {
        int x = a.Body.Type, y = b.Body.Type; if (x == 0 && y == 0) return false; if (x != 2 && y != 2 && !(x == 1 && a.Body.Rb._full) && !(y == 1 && b.Body.Rb._full) && !a.Sensor && !b.Sensor) return false; return (Layers[a.Col._go._layer] & (1 << b.Col._go._layer)) != 0;
    }
    static void Pair(_Fix a, _Fix b)
    {
        if (a.Body == b.Body || !May(a, b)) return; known.Add(Key(a, b)); if (a.Shape.Rank > b.Shape.Rank) (a, b) = (b, a);
        Left++; var c = new _Contact { A = a, B = b, Ba = a.Body, Bb = b.Body, Sensor = a.Sensor || b.Sensor, Next = Head }; if (!c.Sensor) { c.Fast = a.Body.Bullet || b.Body.Bullet; Dress(c); } var l = c.Fast ? Fast : Arr; c.At = l.Count; l.Add(c); a.Cnt++; b.Cnt++; if (Head != null) Head.Prev = c; Head = c; if (!a.Sensor && !b.Sensor || a.Sensor && a.Body.Type == 0 || b.Sensor && b.Body.Type == 0) { Wake(a.Body); Wake(b.Body); }
    }
    static void Kill(_Contact c)
    {
        known.Remove(Key(c.A, c.B)); c.A.Cnt--; c.B.Cnt--;         if (c.Touch) { if (!c.Sensor) { Wake(c.A.Body); Wake(c.B.Body); } End(c); } if (c.Prev != null) c.Prev.Next = c.Next; else Head = c.Next; if (c.Next != null) c.Next.Prev = c.Prev; var l = c.Fast ? Fast : Arr; var last = l[^1]; last.At = c.At; l[c.At] = last; l.RemoveAt(l.Count - 1);
    }
    static bool Busy(_Contact c) => c.Ba.Awake && c.Ba.Type != 0 || c.Bb.Awake && c.Bb.Type != 0;
    static void Collide(List<_Contact> l)
    {
        for (int i = 0; i < l.Count;)
        {
            var c = l[i]; if (c.Filter) { if (!May(c.A, c.B)) { Kill(c); continue; } c.Filter = false; } if (Still2(c)) { i++; continue; } if (!Busy(c)) { Left++; i++; continue; } if (!_Aabb.Meet(T.N[c.A.Proxy].Box, T.N[c.B.Proxy].Box)) { Kill(c); continue; } Update(c); c.Look = Clock; /* 只有这一趟查过包围盒，后面那趟不能记 */ i++;
        }
    }
    static int Left; /* 这一步开头那趟过后，还有几个接触没判（两边都睡着的、后来新建的）。0 个、也没东西再动过，第二趟就不用走 */
    static int Clock; // 形状每动一次加一
    /// <summary>触发器的接触，判过以后两边都没动、没重做：包围盒、重叠都还是上次的结果，碰没碰上也不会变</summary>
    static bool Still2(_Contact c) => c.Sensor && c.Look >= c.Ba.Stir && c.Look >= c.Bb.Stir;
    static void Update(_Contact c)
    {
        bool was = c.Touch, sensor = c.Sensor, now = sensor ? Over(c) : Press(c); c.Touch = now; if (now == was) return; if (!sensor) { Wake(c.A.Body); Wake(c.B.Body); } if (now) Begin(c, sensor); else End(c);
    }
    /// <summary>两边的位置、形状和上次判的时候一位不差，答案就还是上次那个。形状重做会换一份新的 P</summary>
    static bool Over(_Contact c)
    {
        var a = c.A.Shape; var b = c.B.Shape; if (ReferenceEquals(a.P, c.Pa) && ReferenceEquals(b.P, c.Pb) && a.X.Same(c.Xa) && b.X.Same(c.Xb)) return c.Touch; c.Pa = a.P; c.Pb = b.P; c.Xa = a.X; c.Xb = b.X; return _Shape.Overlap(a, b);
    }
    static void Begin(_Contact c, bool sensor)
    {
        if (!sensor) Solids++; var a = c.A.Col; var b = c.B.Col; if (a._id > b._id) (a, b) = (b, a); if (byPair.TryGetValue((a, b), out var h)) { h.Count++; h.Trigger = sensor; if (!h.Redo) { if (h.State == 3) h.State = 1; else if (h.State == 2) h.State = 4; } c.Hit = h; return; }
        h = new _Hit { A = a, B = b, Ra = a._fix?.Body.Rb, Rb = b._fix?.Body.Rb, State = 1, Count = 1, Trigger = sensor }; Hits.Add(h); a._hits++; b._hits++; byPair[(a, b)] = h; c.Hit = h;
    }
    static void End(_Contact c) { if (!c.Sensor) Solids--; var h = c.Hit; c.Hit = null; if (--h.Count > 0 || h.Redo) return; if (h.State == 1) h.State = 3; else if (h.State == 4) h.State = 2; }
    // ---------- 发消息 ----------
    static readonly List<(int kind, _Hit h)> mail = new();
    public static int Ears; /* 谁的脚本增减过就加一 */ public static Func<GameObject, bool> Stays = _ => true;
    static void Report(Collider2D only)
    {
        // 开头一串都是“还碰着、没人听”的：什么也不会发生，跳过去。要是整张都是，就完了
        int from = mail.Count, start = 0; if (only is null) { var l = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(Hits); int ears = Ears; while (start < l.Length && l[start] is { State: 4, Redo: false, Deaf: true } q && q.Asked == ears) start++; if (start == l.Length) return; }
        for (int i = start; i < Hits.Count;)
        {
            var h = Hits[i]; if (only is not null && !ReferenceEquals(h.A, only) && !ReferenceEquals(h.B, only)) { i++; continue; } if (h.Redo) { h.Redo = false; if (h.Count == 0) h.State = 2; }
            if (h.State != 4 || h.Ra is not null && h.Ra._b is { Awake: true } || h.Rb is not null && h.Rb._b is { Awake: true }) if (h.Trigger) mail.Add((h.State == 3 ? 1 : h.State, h)); if (h.State == 1) { h.State = 4; i++; continue; } if (h.State == 4) { i++; continue; }
            if (h.State == 3 && h.Trigger) mail.Add((2, h)); h.A._hits--; h.B._hits--; byPair.Remove((h.A, h.B)); Hits[i] = Hits[^1]; Hits.RemoveAt(Hits.Count - 1);
        }
        int to = mail.Count; if (Tell != null) for (int i = from; i < to; i++) { var (k, h) = mail[i]; if (k == 4) { if (h.Asked != Ears) { h.Asked = Ears; h.Deaf = !(Stays(h.A._go) || Stays(h.B._go) || h.Ra is not null && Stays(h.Ra._go) || h.Rb is not null && Stays(h.Rb._go)); } if (h.Deaf) continue; } Tell(h.A, h.B, h.Ra, k); Tell(h.B, h.A, h.Rb, k); } mail.RemoveRange(from, to - from);
    }
    // ---------- 走一步 ----------
    public static Vector2 Gravity = new(0f, -9.81f);
    public static void Step(float dt)
    {
        if (!Ready) return; Sync(); if (Fresh) { Find(); Fresh = false; } Left = 0; Collide(Arr); Collide(Fast); int clock = Clock; Solve(dt); Chase(dt); inv0 = 1f / dt; foreach (var b in Bodies) b.Rb._force = default; if (Left != 0 || clock != Clock) for (var c = Head; c != null; c = c.Next) if (c.Sensor && !Still2(c) && Busy(c)) Update(c); Back(); Report(null);
    }
    static readonly List<_Body> ran = new();
    static void Solve(float dt)
    {
        ran.Clear(); foreach (var b in Bodies) b.Isle = false; if (Solids > 0) for (var c = Head; c != null; c = c.Next) c.Isle = false; foreach (var b in Bodies) { if (b.Isle || !b.Awake || !b.Rb._simulated) continue; Gather(b); Settle(dt); foreach (var o in isle) if (o.Type == 0) o.Isle = false; }
        foreach (var b in Bodies) if (b.Isle) ran.Add(b); foreach (var b in ran) if (b.C.x != b.C0.x || b.C.y != b.C0.y) Drag(b); Find();
    }
    static readonly List<_Body>[] deep = { new(), new(), new(), new(), new(), new(), new(), new() };
    static int lvAt = -1, lvN; /* deep 里按层分好的名单，上下级没变就接着用 */
    static int Deep(_Body b) { int n = 0; while ((b = Above(b)) != null) n++; return n; }
    static _Body Above(_Body b) { if (b.UpAt != Tops) { b.Up = Look4(b); b.UpAt = Tops; } return b.Up; }
    static _Body Look4(_Body b) { for (var t = b.Rb._go._transform._parent; t is not null; t = t._parent) foreach (var c in t._go._components) if (c is Rigidbody2D { _b: not null } r) return r._b; return null; }
    /// <summary>把算好的位置写回物体（0xb44632 起）：上层先写。没有上层刚体的，醒着才写；有上层刚体的，睡着也写；“不动”的只要不在最上层就写。上层醒着的运动学刚体反过来：跟着物体走，并且叫醒（0xb4475b、0xb44812）。世界换局部会再取整一次，所以没动也可能差最后一位</summary>
    static void Back()
    {
        if (lvAt != Tops) { lvAt = Tops; foreach (var l in deep) l.Clear(); foreach (var b in Bodies) deep[Deep(b)].Add(b); foreach (var b in Still) if (Deep(b) is > 0 and var n) deep[n].Add(b); lvN = 0; for (int i = 0; i < deep.Length; i++) if (deep[i].Count > 0) lvN = i + 1; }
        for (int lv = 0; lv < lvN; lv++) foreach (var b in deep[lv])
        {
            b.Calm = false; if (!b.Rb._simulated || lv == 0 && !b.Awake) continue;
            if (b.Type == 1 && Above(b) is { Awake: true }) { Pose(b); for (int i = b.Fixes.Count; i-- > 0;) Follow(b.Fixes[i], b.X, 0f, 0f, false, default); Wake(b); continue; }
            // 上次写完一位没变、这次要写的又一样，就不用再算
            var t = b.Rb._go._transform; bool same = b.KeptA == BitConverter.SingleToInt32Bits(b.Angle); if (same && b.Kept >= Floor && b.KeptX.Same(b.X) && !Since(t, b.Kept)) { b.Calm = true; continue; } var p = t.position; p.x = b.X.px; p.y = b.X.py; int was = Edits;
            if (same && b.Set >= Floor && !_Trs.Spun(t, b.Set)) t._Move(p); else { var r0 = t._lr; t.SetPositionAndRotation(p, Turn(t.rotation, b.Angle)); b.Set = Transform._Same(r0, t._lr) ? Edits : -1; } b.Kept = Edits == was ? was : -1; b.KeptX = b.X; b.KeptA = BitConverter.SingleToInt32Bits(b.Angle);
        }
        for (int lv = 0; lv < lvN; lv++) foreach (var b in deep[lv]) { if (b.Calm || !b.Rb._simulated || lv == 0 && !b.Awake) continue; /* 上次写完就没动过的，Pos、Rot 还是那时记的 */ var t = b.Rb._go._transform; b.Pos = t.position; b.Rot = t.rotation; } foreach (var b in Bodies) b.Listed = true; synced = Edits;
    }
    /// <summary>0xb459b0：换掉绕 z 的那部分旋转</summary>
    static Quaternion Turn(Quaternion q, float a)
    {
        if (0f > q.w) q = new Quaternion(-q.x, -q.y, -q.z, -q.w); float h = _Crt.Atan2f(q.z, q.w); h += h; h *= 0.5f; a *= 0.5f; return new Quaternion(0f, 0f, _Crt.Sinf(a), _Crt.Cosf(a)) * new Quaternion(-0f, -0f, -_Crt.Sinf(h), _Crt.Cosf(h)) * q;
    }
}
