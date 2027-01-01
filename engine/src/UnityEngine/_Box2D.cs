using System; using System.Collections.Generic;
namespace UnityEngine;
// Collider overlap test. Algorithm from b2Distance / b2TestOverlap in Box2D 2.3 (Erin Catto, zlib license), which Unity uses; the float operation order is the same
public struct _Xf { public float px, py, s, c; static int I(float x) => BitConverter.SingleToInt32Bits(x); public readonly bool Same(in _Xf o) => I(px) == I(o.px) && I(py) == I(o.py) && I(s) == I(o.s) && I(c) == I(o.c); [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)] public Vector2 Mul(Vector2 v) => new Vector2 { x = (c * v.x - s * v.y) + px, y = (s * v.x + c * v.y) + py }; [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)] public Vector2 MulT(Vector2 v) => new Vector2 { x = c * v.x + s * v.y, y = -s * v.x + c * v.y }; }
public sealed class _Shape
{
    public Vector2[] P; public int N; public float R; public _Xf X; public bool Circle; /* order within a pair: polygon, capsule, circle */ public int Rank; Vector2[] nor, norP, boxP; bool stout; /* no edge is too short */ _Xf boxX; float bx0, by0, bx1, by1;
    /// <summary>Outward normal of each edge, computed on demand (b2PolygonShape::Set; a capsule counts as a two-corner polygon, 0xb79c60)</summary>
    public Vector2[] Normals() { if (nor != null && norP == P) return nor; norP = P; stout = true; var a = new Vector2[N]; for (int i = 0; i < N; i++) { if (i == 1 && N == 2) { a[1] = new Vector2 { x = -a[0].x, y = -a[0].y }; break; } var e = Sub(P[i + 1 < N ? i + 1 : 0], P[i]); a[i] = new Vector2 { x = e.y, y = e.x * -1f }; if (Unit(ref a[i]) < 0.02f) stout = false; } return nor = a; }
    int Support(Vector2 d) { int best = 0; float v = P[0].x * d.x + P[0].y * d.y; for (int i = 1; i < N; i++) { float t = P[i].x * d.x + P[i].y * d.y; if (t > v) { best = i; v = t; } } return best; }
    struct V { public Vector2 wA, wB, w; public float a; public int iA, iB; }
    static V Make(_Shape A, _Shape B, int i, int j) { V v = default; v.iA = i; v.iB = j; v.wA = A.X.Mul(A.P[i]); v.wB = B.X.Mul(B.P[j]); v.w = new Vector2 { x = v.wB.x - v.wA.x, y = v.wB.y - v.wA.y }; return v; }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)] static float Dot(Vector2 a, Vector2 b) => a.x * b.x + a.y * b.y;
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)] static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)] static Vector2 Sub(Vector2 a, Vector2 b) => new Vector2 { x = a.x - b.x, y = a.y - b.y };
    public static bool Overlap(_Shape A, _Shape B)
    {
        const float eps = 1.1920928955078125e-07f; if (A.Circle && B.Circle) { // Two circles: the loop below would run only once, so write it out directly
            var ca = A.X.Mul(A.P[0]); var cb = B.X.Mul(B.P[0]); var g = Sub(ca, cb); float len = MathF.Sqrt(g.x * g.x + g.y * g.y), sum = A.R + B.R; len = len > sum && len > eps ? len - sum : 0f; return len < 10f * eps; }
        if (B.Circle && A.N > 2 && A.Rank == 0) // Polygon against circle: decide by distance when clearly away from the boundary; within 0.005 use the loop below
        {
            var n0 = A.Normals(); if (A.stout) { var w = B.X.Mul(B.P[0]); var q = A.X.MulT(new Vector2 { x = w.x - A.X.px, y = w.y - A.X.py }); var ap = A.P; float far = float.MinValue, sum = A.R + B.R; for (int i = 0; i < n0.Length; i++) { float t = n0[i].x * (q.x - ap[i].x) + n0[i].y * (q.y - ap[i].y); if (t > far) far = t; } if (far > sum + 0.005f) return false; if (far < -0.005f) return true;
                float near = float.MaxValue; for (int i = 0; i < ap.Length; i++) { var a = ap[i]; var e = Sub(ap[i + 1 < ap.Length ? i + 1 : 0], a); var f = Sub(q, a); float t = Math.Clamp(Dot(f, e) / Dot(e, e), 0f, 1f); f.x -= e.x * t; f.y -= e.y * t; near = MathF.Min(near, Dot(f, f)); } near = MathF.Sqrt(near); if (near > sum + 0.005f) return false; if (sum > 0.005f && near < sum - 0.005f) return true; }
        }
        Span<V> v = stackalloc V[4]; Span<int> sa = stackalloc int[3], sb = stackalloc int[3]; v[0] = Make(A, B, 0, 0); v[0].a = 1f; int n = 1;
        for (int it = 0; it < 20;)
        {
            int k = n; for (int i = 0; i < k; i++) { sa[i] = v[i].iA; sb[i] = v[i].iB; }
            if (n == 2) Solve2(v, ref n); else if (n == 3) Solve3(v, ref n); if (n == 3) break;
            Vector2 d; if (n == 1) d = new Vector2 { x = -v[0].w.x, y = -v[0].w.y }; else { var e = Sub(v[1].w, v[0].w); float g = Cross(e, new Vector2 { x = -v[0].w.x, y = -v[0].w.y }); d = g > 0f ? new Vector2 { x = -1f * e.y, y = 1f * e.x } : new Vector2 { x = 1f * e.y, y = -1f * e.x }; }
            if (d.x * d.x + d.y * d.y < eps * eps) break;
            v[n] = Make(A, B, A.Support(A.X.MulT(new Vector2 { x = -d.x, y = -d.y })), B.Support(B.X.MulT(d))); it++; bool dup = false; for (int i = 0; i < k; i++) if (v[n].iA == sa[i] && v[n].iB == sb[i]) { dup = true; break; } if (dup) break; n++;
        }
        if (n == 3) return true; Vector2 pa, pb; if (n == 1) { pa = v[0].wA; pb = v[0].wB; } else { pa = new Vector2 { x = v[0].a * v[0].wA.x + v[1].a * v[1].wA.x, y = v[0].a * v[0].wA.y + v[1].a * v[1].wA.y }; pb = new Vector2 { x = v[0].a * v[0].wB.x + v[1].a * v[1].wB.x, y = v[0].a * v[0].wB.y + v[1].a * v[1].wB.y }; }
        var c = Sub(pa, pb); float dist = MathF.Sqrt(c.x * c.x + c.y * c.y), r = A.R + B.R; dist = dist > r && dist > eps ? dist - r : 0f; return dist < 10f * eps;
    }
    static void Solve2(Span<V> v, ref int n)
    {
        var w1 = v[0].w; var w2 = v[1].w; var e = Sub(w2, w1); float d2 = -Dot(w1, e); if (d2 <= 0f) { v[0].a = 1f; n = 1; return; } float d1 = Dot(w2, e); if (d1 <= 0f) { v[1].a = 1f; n = 1; v[0] = v[1]; return; } float inv = 1f / (d1 + d2); v[0].a = d1 * inv; v[1].a = d2 * inv; n = 2;
    }
    static void Solve3(Span<V> v, ref int n)
    {
        var w1 = v[0].w; var w2 = v[1].w; var w3 = v[2].w; var e12 = Sub(w2, w1); float d12_1 = Dot(w2, e12), d12_2 = -Dot(w1, e12); var e13 = Sub(w3, w1); float d13_1 = Dot(w3, e13), d13_2 = -Dot(w1, e13); var e23 = Sub(w3, w2); float d23_1 = Dot(w3, e23), d23_2 = -Dot(w2, e23);
        float n123 = Cross(e12, e13), d123_1 = n123 * Cross(w2, w3), d123_2 = n123 * Cross(w3, w1), d123_3 = n123 * Cross(w1, w2);
        if (d12_2 <= 0f && d13_2 <= 0f) { v[0].a = 1f; n = 1; return; }
        if (d12_1 > 0f && d12_2 > 0f && d123_3 <= 0f) { float i = 1f / (d12_1 + d12_2); v[0].a = d12_1 * i; v[1].a = d12_2 * i; n = 2; return; }
        if (d13_1 > 0f && d13_2 > 0f && d123_2 <= 0f) { float i = 1f / (d13_1 + d13_2); v[0].a = d13_1 * i; v[2].a = d13_2 * i; n = 2; v[1] = v[2]; return; }
        if (d12_1 <= 0f && d23_2 <= 0f) { v[1].a = 1f; n = 1; v[0] = v[1]; return; }
        if (d13_1 <= 0f && d23_1 <= 0f) { v[2].a = 1f; n = 1; v[0] = v[2]; return; }
        if (d23_1 > 0f && d23_2 > 0f && d123_1 <= 0f) { float i = 1f / (d23_1 + d23_2); v[1].a = d23_1 * i; v[2].a = d23_2 * i; n = 2; v[0] = v[2]; return; }
        float j = 1f / (d123_1 + d123_2 + d123_3); v[0].a = d123_1 * j; v[1].a = d123_2 * j; v[2].a = d123_3 * j; n = 3;
    }
    public static float Unit(ref Vector2 v) { float n = MathF.Sqrt(v.x * v.x + v.y * v.y); if (n < 1.1920929e-07f) return 0f; float k = 1f / n; v.x *= k; v.y *= k; return n; }
    /// <summary>Reorder vertices: counter-clockwise from the rightmost (lowest on a tie) one (b2PolygonShape::Set). Which vertex wins a distance tie depends on this order</summary>
    public void Hull()
    {
        int n = N, first = 0; for (int i = 1; i < n; i++) if (P[i].x > P[first].x || P[i].x == P[first].x && P[i].y < P[first].y) first = i; var o = new Vector2[n]; int m = 0, at = first;
        while (m < n) { o[m] = P[at]; int e = 0; for (int j = 1; j < n; j++) { if (e == at) { e = j; continue; } var r = Sub(P[e], o[m]); var v = Sub(P[j], o[m]); float c = Cross(r, v); if (c < 0f || c == 0f && Dot(v, v) > Dot(r, r)) e = j; } m++; at = e; if (e == first) break; } P = o; N = m;
    }
    /// <summary>Mass and centre of mass at density 1: capsule 0xb77410, circle 0xb77590, polygon 0xb77640</summary>
    public void Weigh(out float m, out Vector2 at)
    {
        const float pi = 3.1415927410125732f; if (Circle) { m = R * pi * R; at = P[0]; return; }
        if (Rank == 1)
        {
            float dx = P[1].x - P[0].x, dy = P[1].y - P[0].y, len = MathF.Sqrt(dx * dx + dy * dy), round = R * pi * R, box = R * len; box += box; m = round + box; at = new Vector2 { x = (P[0].x + P[1].x) * 0.5f, y = (P[0].y + P[1].y) * 0.5f }; return;
        }
        float sx = 0f, sy = 0f, area = 0f, ax = 0f, ay = 0f; for (int i = 0; i < N; i++) { sx += P[i].x; sy += P[i].y; } float inv = 1f / N; sx *= inv; sy *= inv;
        for (int i = 0; i < N; i++) { var a = P[i]; var b = P[i + 1 < N ? i + 1 : 0]; float x1 = a.x - sx, y1 = a.y - sy, x2 = b.x - sx, y2 = b.y - sy, t = (y2 * x1 - x2 * y1) * 0.5f; area += t; t *= 0.3333333432674408f; ax += (x2 + x1) * t; ay += (y2 + y1) * t; }
        area = MathF.Abs(area); m = area; inv = 1f / area; at = new Vector2 { x = sx + ax * inv, y = sy + ay * inv };
    }
    /// <summary>Whether a point is inside. Circles use distance; polygons test the outer side of each edge (b2PolygonShape::TestPoint), without skin radius</summary>
    public bool Has(Vector2 at)
    {
        if (Circle) { var o = X.Mul(P[0]); var d = Sub(at, o); return d.x * d.x + d.y * d.y <= R * R; }
        if (boxP != P || !boxX.Same(X)) { boxP = P; boxX = X; bool any = false; Box(ref any, ref bx0, ref by0, ref bx1, ref by1); } if (at.x < bx0 - 0.01f || at.x > bx1 + 0.01f || at.y < by0 - 0.01f || at.y > by1 + 0.01f) return false; // Far away, no detailed test needed
        var l = X.MulT(new Vector2 { x = at.x - X.px, y = at.y - X.py });
        for (int i = 0; i < N; i++) { var a = P[i]; var b = P[i + 1 < N ? i + 1 : 0]; float nx = b.y - a.y, ny = -(b.x - a.x), len = MathF.Sqrt(nx * nx + ny * ny); if (len >= 1.1920928955078125e-07f) { float k = 1f / len; nx *= k; ny *= k; } if (nx * (l.x - a.x) + ny * (l.y - a.y) > 0f) return false; }
        return N > 2;
    }
    /// <summary>Which of several points are inside; same as calling Has on each</summary>
    public void Mark(Vector2[] at, bool[] on, int n)
    {
        if (Circle) { var o = X.Mul(P[0]); float r2 = R * R; for (int i = 0; i < n; i++) { float dx = at[i].x - o.x, dy = at[i].y - o.y; if (dx * dx + dy * dy <= r2) on[i] = true; } return; }
        bool any = false; float x0 = 0, y0 = 0, x1 = 0, y1 = 0; Box(ref any, ref x0, ref y0, ref x1, ref y1); x0 -= 0.01f; y0 -= 0.01f; x1 += 0.01f; y1 += 0.01f; for (int i = 0; i < n; i++) if (!on[i] && at[i].x >= x0 && at[i].x <= x1 && at[i].y >= y0 && at[i].y <= y1 && Has(at[i])) on[i] = true;
    }
    /// <summary>Bounding box. Excludes the polygon skin radius, includes the radius of circles and capsules</summary>
    public void Box(ref bool any, ref float x0, ref float y0, ref float x1, ref float y1)
    {
        var a = X.Mul(P[0]); float lx = a.x, ly = a.y, ux = a.x, uy = a.y; for (int i = 1; i < N; i++) { var b = X.Mul(P[i]); lx = lx < b.x ? lx : b.x; ly = ly < b.y ? ly : b.y; ux = ux > b.x ? ux : b.x; uy = uy > b.y ? uy : b.y; }
        if (Rank != 0) { lx -= R; ly -= R; ux += R; uy += R; } if (!any) { any = true; x0 = lx; y0 = ly; x1 = ux; y1 = uy; } else { x0 = x0 < lx ? x0 : lx; y0 = y0 < ly ? y0 : ly; x1 = x1 > ux ? x1 : ux; y1 = y1 > uy ? y1 : uy; }
    }
}
public partial class Collider2D
{
    const float Skin = 0.009999999776482582f; _Shape _shape; // Objects loaded from a snapshot do not run their initialiser, so create it on demand
    public static Rigidbody2D _BodyOf(Transform t) { for (; t is not null; t = t._parent) foreach (var c in t._go._components) if (c is Rigidbody2D b && b._simulated) return b; return null; }
    /// <summary>The current shape. There is none while disabled or while the object is inactive</summary>
    public _Shape _Now()
    {
        if (_World2D.Ready) { _World2D.Sync(); return _fix?.Shape; }
        if (!_enabled || !_go._inHierarchy || !_Alive(this)) return null; var s = _shape ??= new(); var b = _BodyOf(_go._transform); s.X = b is null ? new _Xf { c = 1f } : _World2D.At(b); float[] rel = null; _Trs.Rel(_go._transform, b?._go._transform, ref rel); return _Build(s, rel) ? s : null;
    }
    /// <summary>Build the shape: circle 0xb585d0, box 0xb67c10. rel is the matrix relative to the body</summary>
    public bool _Build(_Shape s, float[] rel)
    {
        Vector2 Local(float x, float y) => new Vector2 { x = rel[0] * x + rel[3] * y + rel[9], y = rel[1] * x + rel[4] * y + rel[10] };
        if (this is CircleCollider2D) { var z = _Trs.Lossy(_go._transform); float k = Math.Max(Math.Abs(z.x), Math.Abs(z.y)); s.Circle = true; s.Rank = 2; s.N = 1; s.P ??= new Vector2[1]; s.P[0] = Local(_offset.x, _offset.y); s.R = Math.Clamp(k * _radius, 0.0001f, 1000000f); return true; }
        if (_dir > 0)
        { // Capsule 0xb68130: two points and a radius
            float hx = _size.x * 0.5f, hy = _size.y * 0.5f; var a = Local(_offset.x - hx, _offset.y); var b = Local(_offset.x + hx, _offset.y); var c = Local(_offset.x, _offset.y - hy); var d = Local(_offset.x, _offset.y + hy); var u = new Vector2 { x = b.x - a.x, y = b.y - a.y }; var v = new Vector2 { x = d.x - c.x, y = d.y - c.y };
            float w = _Shape.Unit(ref u), h = _Shape.Unit(ref v), near = MathF.Abs(w - h) <= 0.005f ? 0.005f : 0f; if (_dir == 2) { (w, h) = (h, w); (a, b, c, d) = (c, d, a, b); v = u; } // Written for the vertical case below
            s.R = w * 0.5f; if (6.25e-6f > s.R * s.R) return false; if (!(h > w)) w = h - 0.0001f; w = (w + near) * 0.5f; v.x *= w; v.y *= w; s.Rank = 1; s.N = 2; s.P = new[] { new Vector2 { x = v.x + c.x, y = v.y + c.y }, new Vector2 { x = d.x - v.x, y = d.y - v.y } }; return true;
        }
        s.R = Skin + _edge; if (this is BoxCollider2D) { float hx = _size.x * 0.5f, hy = _size.y * 0.5f; s.P = new Vector2[4]; s.P[0] = Local(_offset.x - hx, _offset.y - hy); s.P[1] = Local(_offset.x + hx, _offset.y - hy); s.P[2] = Local(_offset.x + hx, _offset.y + hy); s.P[3] = Local(_offset.x - hx, _offset.y + hy); }
        else { if (_points == null) return false; s.P = new Vector2[_points.Length]; for (int i = 0; i < s.P.Length; i++) s.P[i] = Local(_points[i].x + _offset.x, _points[i].y + _offset.y); } s.N = s.P.Length; s.Hull(); return true;
    }
    protected Bounds _Bounds()
    {
        var p = _go._transform.position; var s = _Now(); if (s == null) return new Bounds { m_Center = p }; bool any = false; float x0 = 0, y0 = 0, x1 = 0, y1 = 0; s.Box(ref any, ref x0, ref y0, ref x1, ref y1); return new Bounds { m_Center = new Vector3 { x = (x1 + x0) * 0.5f, y = (y1 + y0) * 0.5f, z = p.z }, m_Extents = new Vector3 { x = (x1 - x0) * 0.5f, y = (y1 - y0) * 0.5f } };
    }
}
public static partial class _Query
{
    static readonly _Shape ask = new() { P = new Vector2[4] }; static readonly List<int> found = new();
    /// <summary>Colliders overlapping ask. The original insertion-sorts by world z ascending and keeps the found order for equal z</summary>
    static int Run(Collider2D[] to, int mask)
    {
        int n = 0; Span<float> z = stackalloc float[Math.Min(to.Length, 512)]; if (_World2D.Ready)
        {
            _World2D.Sync(); _Aabb box; if (ask.Circle) box = new _Aabb { X0 = ask.P[0].x - ask.R, Y0 = ask.P[0].y - ask.R, X1 = ask.P[0].x + ask.R, Y1 = ask.P[0].y + ask.R }; else { box = new _Aabb { X0 = ask.P[0].x, Y0 = ask.P[0].y, X1 = ask.P[0].x, Y1 = ask.P[0].y }; for (int i = 1; i < ask.N; i++) box = _Aabb.Join(box, new _Aabb { X0 = ask.P[i].x, Y0 = ask.P[i].y, X1 = ask.P[i].x, Y1 = ask.P[i].y }); box.X0 -= ask.R; box.Y0 -= ask.R; box.X1 += ask.R; box.Y1 += ask.R; }
            found.Clear(); _World2D.T.Query(box, found); foreach (int id in found) { if (n >= z.Length) break; var f = _World2D.T.N[id].Fix; if (f == null || (mask & (1 << f.Col._go._layer)) == 0 || !_Shape.Overlap(ask, f.Shape)) continue; float h = f.Col._go._transform.position.z; int j = n++; while (j > 0 && z[j - 1] > h) { z[j] = z[j - 1]; to[j] = to[j - 1]; j--; } z[j] = h; to[j] = f.Col; } if (_World2D.LogFind != null) { string l = ""; for (int i = 0; i < n; i++) l += $" {to[i]._go._name}#{to[i]._id} z{z[i]:R}"; _World2D.LogFind($"({ask.P[0].x:R},{ask.P[0].y:R}) r{ask.R:R} {ask.N} points {n} hits{l}"); } return n;
        }
        var all = _World2D.Colliders;
        for (int i = 0; i < all.Count && n < z.Length; i++) { var c = all[i]; if (!Object._Alive(c)) { all.RemoveAt(i--); continue; } if ((mask & (1 << c._go._layer)) == 0) continue; var s = c._Now(); if (s == null || !_Shape.Overlap(ask, s)) continue; float h = c._go._transform.position.z; int j = n++; while (j > 0 && z[j - 1] > h) { z[j] = z[j - 1]; to[j] = to[j - 1]; j--; } z[j] = h; to[j] = c; }
        return n;
    }
    public static int Circle(Vector2 at, float r, Collider2D[] to, int mask) { ask.Circle = true; ask.X = new _Xf { c = 1f }; ask.N = 1; ask.P[0] = at; ask.R = r < 1e-05f ? 0f : r; return Run(to, mask); }
    public static int Area(Vector2 a, Vector2 b, Collider2D[] to, int mask)
    {
        var c = new Vector2((a.x + b.x) * 0.5f, (a.y + b.y) * 0.5f); float hx = Math.Max(Math.Abs(a.x - b.x) * 0.5f, 9.999999747378752e-05f), hy = Math.Max(Math.Abs(a.y - b.y) * 0.5f, 9.999999747378752e-05f); ask.Circle = false; ask.X = new _Xf { c = 1f }; ask.N = 4; ask.R = 0.009999999776482582f;
        ask.P[0] = new Vector2(-hx + c.x, -hy + c.y); ask.P[1] = new Vector2(hx + c.x, -hy + c.y); ask.P[2] = new Vector2(hx + c.x, hy + c.y); ask.P[3] = new Vector2(-hx + c.x, hy + c.y); return Run(to, mask);
    }
}
