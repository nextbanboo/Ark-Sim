using System; using System.Collections.Generic;
namespace UnityEngine;
// The half of 2D physics where things bump and push apart: when two solid colliders meet, compute contact points, change velocities, move positions and find the time of impact.
// Follows Box2D 2.3.1 (Erin Catto, zlib license) with Unity 2021.3's changes, keeping the float operation order. Addresses such as 0xb7… in comments are in UnityPlayer.dll.
// All enemies have rotation locked and zero inertia: the distance from the contact point to the centre of mass has no effect, and the two-point block solver is never reached, so neither is written.
public struct _Mp { public Vector2 At; public float N, T; public uint Id; } /* contact point: local coordinates, normal and tangent impulse of the previous step, and which edge meets which corner */
/// <summary>Contact points of a pair of shapes. Type: 0 point to point, 1 edge of A is the reference, 2 edge of B is the reference</summary>
public sealed class _Mani { public _Mp[] P = new _Mp[2]; public Vector2 Normal, At; public int Type, Count; public float Ra, Rb; }
public static class _Clash
{
    struct Cv { public float x, y; public uint Id; }
    /// <summary>Which edge of a separates b the most (0xb75840)</summary>
    static float Apart(out int edge, _Shape a, in _Xf xa, _Shape b, in _Xf xb)
    {
        float s = xa.s * xb.c - xb.s * xa.c, c = xb.s * xa.s + xa.c * xb.c, dx = xa.px - xb.px, dy = xa.py - xb.py, px = xb.s * dy + xb.c * dx, py = xb.c * dy - xb.s * dx, best = -float.MaxValue; edge = 0; var n = a.Normals();
        for (int i = 0; i < a.N; i++)
        {
            var p = a.P[i]; float nx = c * n[i].x - s * n[i].y, ny = s * n[i].x + c * n[i].y, vx = (c * p.x - s * p.y) + px, vy = (s * p.x + c * p.y) + py, low = float.MaxValue;
            for (int j = 0; j < b.N; j++) { float d = (b.P[j].y - vy) * ny + (b.P[j].x - vx) * nx; if (d < low) low = d; } if (low > best) { best = low; edge = i; }
        }
        return best;
    }
    /// <summary>The edge of b that faces the given edge of a (0xb755a0)</summary>
    static void Facing(Span<Cv> o, _Shape a, in _Xf xa, int edge, _Shape b, in _Xf xb)
    {
        var e = a.Normals()[edge]; float wx = xa.c * e.x - xa.s * e.y, wy = xa.s * e.x + xa.c * e.y, nx = xb.s * wy + xb.c * wx, ny = xb.c * wy - xb.s * wx, low = float.MaxValue; var n = b.Normals(); int i = 0;
        for (int k = 0; k < b.N; k++) { float d = ny * n[k].y + nx * n[k].x; if (d < low) { low = d; i = k; } } int j = i + 1 < b.N ? i + 1 : 0;
        var p = xb.Mul(b.P[i]); o[0] = new Cv { x = p.x, y = p.y, Id = (uint)(edge | i << 8 | 1 << 16) }; p = xb.Mul(b.P[j]); o[1] = new Cv { x = p.x, y = p.y, Id = (uint)(edge | j << 8 | 1 << 16) };
    }
    /// <summary>b2ClipSegmentToLine: cut off the part of a segment on the outer side of a line</summary>
    static int Clip(Span<Cv> o, Span<Cv> v, float nx, float ny, float off, int corner)
    {
        int n = 0; float a = nx * v[0].x + ny * v[0].y - off, b = nx * v[1].x + ny * v[1].y - off; if (a <= 0f) o[n++] = v[0]; if (b <= 0f) o[n++] = v[1];
        if (a * b < 0f) { float k = a / (a - b); o[n++] = new Cv { x = (v[1].x - v[0].x) * k + v[0].x, y = (v[1].y - v[0].y) * k + v[0].y, Id = (uint)corner | v[0].Id & 0xff00 | 1u << 24 }; } return n;
    }
    static float Gap(in Cv c, Vector2 v) { float x = c.x - v.x, y = c.y - v.y; return y * y + x * x; }
    /// <summary>Contact points of two polygons (a capsule counts as a two-corner polygon) (0xb74360). Unlike 2.3.1, clipping is not widened by the skin radius, and if clipping yields nothing it uses the nearest pair of corners</summary>
    public static void Collide(_Mani m, _Shape A, in _Xf xa, _Shape B, in _Xf xb)
    {
        m.Count = 0; float r = A.R + B.R, sa = Apart(out int ea, A, xa, B, xb); if (sa > r) return; float sb = Apart(out int eb, B, xb, A, xa); if (sb > r) return;
        bool flip = sb > sa + 0.0005000000237487257f; m.Type = flip ? 2 : 1; var a = flip ? B : A; var b = flip ? A : B; var x1 = flip ? xb : xa; var x2 = flip ? xa : xb; int e1 = flip ? eb : ea, e2 = e1 + 1 < a.N ? e1 + 1 : 0;
        Span<Cv> face = stackalloc Cv[2], once = stackalloc Cv[3], twice = stackalloc Cv[3]; Facing(face, a, x1, e1, b, x2);
        var l1 = a.P[e1]; var l2 = a.P[e2]; var t = new Vector2 { x = l2.x - l1.x, y = l2.y - l1.y }; _Shape.Unit(ref t); float tx = x1.c * t.x - x1.s * t.y, ty = x1.c * t.y + x1.s * t.x; var v1 = x1.Mul(l1); var v2 = x1.Mul(l2);
        if (Clip(once, face, -tx, -ty, -(v1.y * ty + v1.x * tx), e1) == 2 && Clip(twice, once, tx, ty, v2.y * ty + v2.x * tx, e2) == 2)
        {
            float front = v1.y * -tx + v1.x * ty; m.Normal = new Vector2 { x = t.y, y = -t.x }; m.At = new Vector2 { x = (l2.x + l1.x) * 0.5f, y = (l2.y + l1.y) * 0.5f };
            for (int i = 0; i < 2; i++)
            {
                ref var c = ref twice[i]; if (!((-tx * c.y + ty * c.x) - front <= r)) continue; ref var o = ref m.P[m.Count++]; float dx = c.x - x2.px, dy = c.y - x2.py; o.At = new Vector2 { x = x2.s * dy + x2.c * dx, y = x2.c * dy - x2.s * dx };
                uint id = c.Id; o.Id = flip ? id >> 8 & 0xff | (id & 0xff) << 8 | id >> 24 << 16 | (id >> 16 & 0xff) << 24 : id;
            }
            if (m.Count != 0) return;
        }
        float a0 = Gap(face[0], v1), a1 = Gap(face[1], v1), b0 = Gap(face[0], v2), b1 = Gap(face[1], v2), g1 = a0 < a1 ? a0 : a1, g2 = b0 < b1 ? b0 : b1; Vector2 near; int which;
        if (g2 > g1) { if (g1 > r * r) return; near = v1; which = a1 > a0 ? 0 : 1; } else { if (g2 > r * r) return; near = v2; which = b1 > b0 ? 0 : 1; }
        float px = near.x - x1.px, py = near.y - x1.py, qx = face[which].x - x2.px, qy = face[which].y - x2.py; var p = new Vector2 { x = x1.s * py + x1.c * px, y = x1.c * py - x1.s * px }; var q = new Vector2 { x = x2.s * qy + x2.c * qx, y = x2.c * qy - x2.s * qx };
        m.Type = 0; m.Count = 1; m.Normal = default; m.At = flip ? q : p; m.P[0].At = flip ? p : q; m.P[0].Id = 0;
    }
    // ---------- time of impact (0xb75dc0): when two shapes first touch within this step ----------
    struct Cache { public float Metric; public int N; public int A0, A1, A2, B0, B1, B2; }
    struct V { public Vector2 A, B, W; public float a; public int i, j; }
    static float Dot(Vector2 a, Vector2 b) => a.x * b.x + a.y * b.y;
    static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;
    static Vector2 Sub(Vector2 a, Vector2 b) => new Vector2 { x = a.x - b.x, y = a.y - b.y };
    static int Far(_Shape s, Vector2 d) { int best = 0; float v = s.P[0].y * d.y + s.P[0].x * d.x; for (int i = 1; i < s.N; i++) { float t = s.P[i].y * d.y + s.P[i].x * d.x; if (t > v) { best = i; v = t; } } return best; }
    static V Pick(_Shape A, in _Xf xa, _Shape B, in _Xf xb, int i, int j) { V v = default; v.i = i; v.j = j; v.A = xa.Mul(A.P[i]); v.B = xb.Mul(B.P[j]); v.W = Sub(v.B, v.A); return v; }
    static float Size(Span<V> v, int n) { if (n == 2) { var d = Sub(v[0].W, v[1].W); return MathF.Sqrt(d.y * d.y + d.x * d.x); } return n == 3 ? Cross(Sub(v[1].W, v[0].W), Sub(v[2].W, v[0].W)) : 0f; }
    /// <summary>b2Distance (0xb74c20): nearest distance, without skin radius. cache keeps the corners used last time</summary>
    static float Distance(ref Cache k, _Shape A, in _Xf xa, _Shape B, in _Xf xb)
    {
        const float eps = 1.1920928955078125e-07f; Span<V> v = stackalloc V[4]; Span<int> sa = stackalloc int[3], sb = stackalloc int[3]; int n = k.N;
        for (int i = 0; i < n; i++) v[i] = Pick(A, xa, B, xb, i == 0 ? k.A0 : i == 1 ? k.A1 : k.A2, i == 0 ? k.B0 : i == 1 ? k.B1 : k.B2); if (n > 1) { float now = Size(v, n); if (now < 0.5f * k.Metric || k.Metric + k.Metric < now || now < eps) n = 0; } if (n == 0) { v[0] = Pick(A, xa, B, xb, 0, 0); v[0].a = 1f; n = 1; }
        for (int it = 0; it < 20;)
        {
            int was = n; for (int i = 0; i < was; i++) { sa[i] = v[i].i; sb[i] = v[i].j; } if (n == 2) Two(v, ref n); else if (n == 3) Three(v, ref n); if (n == 3) break;
            Vector2 d; if (n == 1) d = new Vector2 { x = -v[0].W.x, y = -v[0].W.y }; else { var e = Sub(v[1].W, v[0].W); float g = Cross(e, new Vector2 { x = -v[0].W.x, y = -v[0].W.y }); d = g > 0f ? new Vector2 { x = -1f * e.y, y = e.x } : new Vector2 { x = e.y, y = -1f * e.x }; } if (d.y * d.y + d.x * d.x < eps * eps) break;
            v[n] = Pick(A, xa, B, xb, Far(A, xa.MulT(new Vector2 { x = -d.x, y = -d.y })), Far(B, xb.MulT(d))); it++; bool again = false; for (int i = 0; i < was; i++) if (v[n].i == sa[i] && v[n].j == sb[i]) { again = true; break; } if (again) break; n++;
        }
        k.N = n; k.Metric = Size(v, n); k.A0 = v[0].i; k.B0 = v[0].j; k.A1 = v[1].i; k.B1 = v[1].j; k.A2 = v[2].i; k.B2 = v[2].j; if (n == 3) return 0f;
        Vector2 pa = v[0].A, pb = v[0].B; if (n == 2) { pa = new Vector2 { x = v[0].a * v[0].A.x + v[1].a * v[1].A.x, y = v[0].a * v[0].A.y + v[1].a * v[1].A.y }; pb = new Vector2 { x = v[0].a * v[0].B.x + v[1].a * v[1].B.x, y = v[0].a * v[0].B.y + v[1].a * v[1].B.y }; } var c = Sub(pa, pb); return MathF.Sqrt(c.y * c.y + c.x * c.x);
    }
    static void Two(Span<V> v, ref int n) { var e = Sub(v[1].W, v[0].W); float q = -Dot(v[0].W, e); if (q <= 0f) { v[0].a = 1f; n = 1; return; } float p = Dot(v[1].W, e); if (p <= 0f) { v[0] = v[1]; v[0].a = 1f; n = 1; return; } float k = 1f / (p + q); v[0].a = p * k; v[1].a = q * k; }
    static void Three(Span<V> v, ref int n)
    {
        var w1 = v[0].W; var w2 = v[1].W; var w3 = v[2].W; var e12 = Sub(w2, w1); float a1 = Dot(w2, e12), a2 = -Dot(w1, e12); var e13 = Sub(w3, w1); float b1 = Dot(w3, e13), b2 = -Dot(w1, e13); var e23 = Sub(w3, w2); float c1 = Dot(w3, e23), c2 = -Dot(w2, e23);
        float all = Cross(e12, e13), d1 = all * Cross(w2, w3), d2 = all * Cross(w3, w1), d3 = all * Cross(w1, w2);
        if (a2 <= 0f && b2 <= 0f) { v[0].a = 1f; n = 1; return; } if (a1 > 0f && a2 > 0f && d3 <= 0f) { float k = 1f / (a1 + a2); v[0].a = a1 * k; v[1].a = a2 * k; n = 2; return; } if (b1 > 0f && b2 > 0f && d2 <= 0f) { float k = 1f / (b1 + b2); v[0].a = b1 * k; v[2].a = b2 * k; n = 2; v[1] = v[2]; return; }
        if (a1 <= 0f && c2 <= 0f) { v[1].a = 1f; n = 1; v[0] = v[1]; return; } if (b1 <= 0f && c1 <= 0f) { v[2].a = 1f; n = 1; v[0] = v[2]; return; } if (c1 > 0f && c2 > 0f && d1 <= 0f) { float k = 1f / (c1 + c2); v[1].a = c1 * k; v[2].a = c2 * k; n = 2; v[0] = v[2]; return; }
        float j = 1f / (d1 + d2 + d3); v[0].a = d1 * j; v[1].a = d2 * j; v[2].a = d3 * j; n = 3;
    }
    /// <summary>b2Sweep: where the centre of mass goes in this step and how much it turns</summary>
    public struct Path { public Vector2 Local, C0, C; public float A0, A, Alpha; public readonly _Xf At(float t) { float k = 1f - t, x = k * C0.x + t * C.x, y = k * C0.y + t * C.y, a = k * A0 + t * A, s = _Crt.Sinf(a), c = _Crt.Cosf(a); return new _Xf { px = x - (c * Local.x - s * Local.y), py = y - (s * Local.x + c * Local.y), s = s, c = c }; } public void Whole() { float d = MathF.Floor(A0 * 0.15915493667125702f) * 6.2831854820251465f; A0 -= d; A -= d; } }
    /// <summary>The axis separating two shapes (b2SeparationFunction, 0xb71a00). Type: 0 point to point, 1 edge of A, 2 edge of B</summary>
    ref struct Axis
    {
        public _Shape A, B; public Path Pa, Pb; public int Type; public Vector2 At, N;
        public Axis(in Cache k, _Shape a, in Path pa, _Shape b, in Path pb, float t)
        {
            A = a; B = b; Pa = pa; Pb = pb; At = default; var xa = pa.At(t); var xb = pb.At(t); if (k.N == 1) { Type = 0; var p = xa.Mul(a.P[k.A0]); var q = xb.Mul(b.P[k.B0]); N = Sub(q, p); _Shape.Unit(ref N); return; }
            bool onB = k.A0 == k.A1; Type = onB ? 2 : 1; var e1 = onB ? b.P[k.B0] : a.P[k.A0]; var e2 = onB ? b.P[k.B1] : a.P[k.A1]; N = new Vector2 { x = e2.y - e1.y, y = (e2.x - e1.x) * -1f }; _Shape.Unit(ref N); At = new Vector2 { x = (e1.x + e2.x) * 0.5f, y = (e1.y + e2.y) * 0.5f };
            var x1 = onB ? xb : xa; var x2 = onB ? xa : xb; float nx = x1.c * N.x - x1.s * N.y, ny = x1.s * N.x + x1.c * N.y; var on = x1.Mul(At); var to = x2.Mul(onB ? a.P[k.A0] : b.P[k.B0]); if ((to.x - on.x) * nx + (to.y - on.y) * ny < 0f) { N.x = -N.x; N.y = -N.y; }
        }
        /// <summary>The nearest pair of corners at this moment (0xb71160); returns the separation</summary>
        public float Least(out int i, out int j, float t)
        {
            var xa = Pa.At(t); var xb = Pb.At(t); if (Type == 0) { i = Far(A, xa.MulT(N)); j = Far(B, xb.MulT(new Vector2 { x = -N.x, y = -N.y })); return Apart(xa, xb, i, j); }
            var x1 = Type == 1 ? xa : xb; float nx = x1.c * N.x - x1.s * N.y, ny = x1.s * N.x + x1.c * N.y; var back = new Vector2 { x = -nx, y = -ny }; if (Type == 1) { i = -1; j = Far(B, xb.MulT(back)); } else { j = -1; i = Far(A, xa.MulT(back)); } return Apart(xa, xb, i, j);
        }
        public float Value(int i, int j, float t) => Apart(Pa.At(t), Pb.At(t), i, j); /* 0xb70d60 */
        float Apart(in _Xf xa, in _Xf xb, int i, int j)
        {
            if (Type == 0) { var p = xa.Mul(A.P[i]); var q = xb.Mul(B.P[j]); return (q.x - p.x) * N.x + (q.y - p.y) * N.y; }
            var x1 = Type == 1 ? xa : xb; float nx = x1.c * N.x - x1.s * N.y, ny = x1.s * N.x + x1.c * N.y; var on = x1.Mul(At); var to = Type == 1 ? xb.Mul(B.P[j]) : xa.Mul(A.P[i]); return (to.x - on.x) * nx + (to.y - on.y) * ny;
        }
    }
    /// <summary>Returns 1 not solved, 2 overlapping from the start, 3 touching at t, 4 not touching in this step. If 8 pushes are not enough, start another round from there (0xb76301)</summary>
    public static int Impact(_Shape A, float ra, Path pa, _Shape B, float rb, Path pb, out float t)
    {
        t = 1f; pa.Whole(); pb.Whole(); float goal = (rb + ra) - 0.014999999664723873f; if (!(goal > 0.004999999888241291f)) goal = 0.004999999888241291f; const float slack = 0.0012499999720603228f; float t1 = 0f; Cache k = default;
        for (int round = 0; ;)
        {
            float d = Distance(ref k, A, pa.At(t1), B, pb.At(t1)); if (d <= 0f) { t = 0f; return 2; } if (d < goal + slack) { t = t1; return 3; } var f = new Axis(k, A, pa, B, pb, t1); float t2 = 1f;
            for (int push = 0; push < 8; push++)
            {
                float s2 = f.Least(out int i, out int j, t2); if (s2 > goal + slack) { t = 1f; return 4; } if (s2 > goal - slack) { t1 = t2; break; } float s1 = f.Value(i, j, t1); if (s1 < goal - slack) { t = t1; return 1; } if (s1 <= goal + slack) { t = t1; return 3; }
                float a1 = t1, a2 = t2; for (int n = 0; n < 50;) { float m = (n & 1) != 0 ? (a2 - a1) * (goal - s1) / (s2 - s1) + a1 : (a2 + a1) * 0.5f; n++; float s = f.Value(i, j, m); if (MathF.Abs(s - goal) < slack) { t2 = m; break; } if (s > goal) { a1 = m; s1 = s; } else { a2 = m; s2 = s; } }
            }
            if (++round == 20) { t = t1; return 1; }
        }
    }
}
public static partial class _World2D
{
    public static readonly List<_Contact> Fast = new(); /* solid contacts involving a "continuous" body have their own list; time of impact only looks at that */ public static int Solids; /* number of solid contacts currently pushing */ static float inv0; /* 1/dt of the previous step */
    struct Row { public _Contact C; public _Body A, B; public float nx, ny, N, T, Mass, Bias; }
    static Row[] rows = new Row[8]; static readonly List<_Body> isle = new(); static readonly List<_Contact> hot = new(); static readonly Stack<_Body> next = new();
    static bool Solid(_Contact c) => c.Touch && !c.Sensor && c.On && (c.A.Body.Type == 2 || c.B.Body.Type == 2);
    /// <summary>Friction is the square root of the product; restitution is the larger one</summary>
    public static void Dress(_Contact c) { var a = c.A.Col; var b = c.B.Col; c.M = new() { Ra = c.A.Shape.R, Rb = c.B.Shape.R }; /* time of impact needs it before contact points were ever computed (0xb80cd0) */ c.Grip = MathF.Sqrt(a._friction * b._friction); c.Bounce = a._bounce > b._bounce ? a._bounce : b._bounce; }
    static _Xf Here(_Body b) { var x = b.X; var l = b.Local; x.px = b.C.x - (x.c * l.x - x.s * l.y); x.py = b.C.y - (x.s * l.x + x.c * l.y); return x; }
    /// <summary>Recompute contact points; the same edge/corner pair as in the previous step keeps its impulse (0xb819d0)</summary>
    static bool Press(_Contact c)
    {
        var a = c.A.Shape; var b = c.B.Shape; if (a.Circle || b.Circle) throw new NotSupportedException((Lang.En ? $"solid circle collisions are not implemented: {c.A.Col._go._name} and {c.B.Col._go._name}" : $"圆形的实心碰撞没做：{c.A.Col._go._name} 和 {c.B.Col._go._name}")); if (a.Rank == 0 && b.Rank == 0 && a.R <= 0.009999999776482582f && b.R <= 0.009999999776482582f) throw new NotSupportedException((Lang.En ? $"solid polygon-polygon collisions are not implemented (0xb73ca0): {c.A.Col._go._name} and {c.B.Col._go._name}" : $"两块多边形的实心碰撞没做（0xb73ca0）：{c.A.Col._go._name} 和 {c.B.Col._go._name}"));
        var m = c.M; int n = m.Count; var p0 = m.P[0]; var p1 = m.P[1]; c.On = true; m.Ra = a.R; m.Rb = b.R; _Clash.Collide(m, a, c.A.Body.X, b, c.B.Body.X);
        for (int i = 0; i < m.Count; i++) { ref var p = ref m.P[i]; p.N = p.T = 0f; if (n > 0 && p0.Id == p.Id) { p.N = p0.N; p.T = p0.T; } else if (n > 1 && p1.Id == p.Id) { p.N = p1.N; p.T = p1.T; } } return m.Count > 0;
    }
    /// <summary>Starting from b, collect the bodies pushing on each other into an island (0xb7f271). Static ones are included but not expanded from</summary>
    static void Gather(_Body b)
    {
        isle.Clear(); hot.Clear(); b.Isle = true; next.Push(b); while (next.Count > 0)
        {
            b = next.Pop(); isle.Add(b); if (b.Type == 0) continue; b.Awake = true; if (Solids == 0) continue;
            for (var c = Head; c != null; c = c.Next) { if (c.A.Body != b && c.B.Body != b || c.Isle || !Solid(c)) continue; hot.Add(c); c.Isle = true; var o = c.A.Body == b ? c.B.Body : c.A.Body; if (!o.Isle) { o.Isle = true; next.Push(o); } }
        }
    }
    static void Load(_Body b) { var r = b.Rb; b.V = r is null ? default : r._velocity; b.Inv = b.Type == 2 && r._mass > 0f ? 1f / r._mass : 0f; int f = r is null ? 0 : r._constraints; b.Ax = (f & 1) != 0 ? 0f : 1f; b.Ay = (f & 2) != 0 ? 0f : 1f; }
    /// <summary>One step for an island (0xb7e970): forces, velocities, positions, push overlaps apart, put to sleep what should sleep</summary>
    static void Settle(float h)
    {
        foreach (var b in isle)
        {
            Load(b); b.C0 = b.C; b.A0 = b.Angle; if (b.Type == 2) { var r = b.Rb; float k = 1f / (1f + h * r._drag); b.V.x = (b.V.x + h * (r._gravity * Gravity.x + b.Inv * r._force.x)) * k; b.V.y = (b.V.y + h * (r._gravity * Gravity.y + b.Inv * r._force.y)) * k; } b.V.x *= b.Ax; b.V.y *= b.Ay;
        }
        if (hot.Count > 0) { Rows(inv0 * h, true); Warm(); for (int i = 0; i < 8; i++) Push(); for (int i = 0; i < hot.Count; i++) { ref var p = ref rows[i].C.M.P[0]; p.N = rows[i].N; p.T = rows[i].T; } }
        foreach (var b in isle) { Limit(b, h); b.C.x += b.V.x * b.Ax * h; b.C.y += b.V.y * b.Ay * h; } bool clear = hot.Count == 0; for (int i = 0; i < 3 && !clear; i++) clear = Unstick(0.20000000298023224f, -0.014999999664723873f, null, null);
        float low = float.MaxValue; foreach (var b in isle)
        {
            if (b.Type == 0) continue; var r = b.Rb; b.X = Here(b); r._velocity = b.V; float w = r._angular * 0.017453292f; if (r._sleepMode == 0 || w * w > 0.034906588f * 0.034906588f || b.V.y * b.V.y + b.V.x * b.V.x > 0.01f * 0.01f) { b.Sleep = 0f; low = 0f; } else { b.Sleep = h + b.Sleep; if (b.Sleep < low) low = b.Sleep; }
        }
        if (low >= 0.5f && clear) foreach (var b in isle) { b.Awake = false; b.Sleep = 0f; if (b.Rb is not null) { b.Rb._velocity = default; b.Rb._angular = 0f; } }
    }
    /// <summary>At most 100 units per step</summary>
    static void Limit(_Body b, float h) { float x = b.V.x * h, y = b.V.y * h, d = y * y + x * x; if (d > 10000f) { d = 100f / MathF.Sqrt(d); b.V.x *= d; b.V.y *= d; } }
    /// <summary>Direction, mass and restitution velocity of each contact point (0xb81ff0, 0xb82900)</summary>
    static void Rows(float ratio, bool warm)
    {
        if (rows.Length < hot.Count) rows = new Row[hot.Count * 2]; for (int i = 0; i < hot.Count; i++)
        {
            var c = hot[i]; var m = c.M; ref var r = ref rows[i]; var a = r.A = c.A.Body; var b = r.B = c.B.Body; r.C = c; if (a.Type == 2 && (a.Rb._constraints & 4) == 0 || b.Type == 2 && (b.Rb._constraints & 4) == 0) throw new NotSupportedException((Lang.En ? $"collisions of rotating bodies are not implemented: {c.A.Col._go._name} and {c.B.Col._go._name}" : $"会转的刚体撞上东西没做：{c.A.Col._go._name} 和 {c.B.Col._go._name}")); r.N = warm ? m.P[0].N * ratio : 0f; r.T = warm ? m.P[0].T * ratio : 0f;
            if (m.Type == 0) { var p = Here(a).Mul(m.At); var q = Here(b).Mul(m.P[0].At); float dx = p.x - q.x, dy = p.y - q.y; var n = new Vector2 { x = 1f }; if (dx * dx + dy * dy > 1.1920929e-07f * 1.1920929e-07f) { n = new Vector2 { x = q.x - p.x, y = q.y - p.y }; _Shape.Unit(ref n); } r.nx = n.x; r.ny = n.y; }
            else { var x = m.Type == 1 ? a.X : b.X; var n = m.Normal; r.nx = x.c * n.x - x.s * n.y; r.ny = x.s * n.x + x.c * n.y; if (m.Type == 2) { r.nx = -r.nx; r.ny = -r.ny; } }
            float k = b.Inv + a.Inv, v = (b.V.y - a.V.y) * r.ny + (b.V.x - a.V.x) * r.nx; r.Mass = k > 0f ? 1f / k : 0f; r.Bias = v < -1f ? -c.Bounce * v : 0f;
        }
    }
    static void Hit(in Row r, float x, float y) { var a = r.A; var b = r.B; a.V.x -= x * a.Inv; a.V.y -= y * a.Inv; b.V.x += x * b.Inv; b.V.y += y * b.Inv; }
    static void Pin(in Row r) { var a = r.A; var b = r.B; a.V.x *= a.Ax; a.V.y *= a.Ay; b.V.x *= b.Ax; b.V.y *= b.Ay; }
    /// <summary>Apply the previous step's impulses first (0xb84970)</summary>
    static void Warm() { for (int i = 0; i < hot.Count; i++) { ref var r = ref rows[i]; Hit(r, r.nx * r.N + r.ny * r.T, r.ny * r.N + -r.nx * r.T); Pin(r); } }
    /// <summary>One iteration: friction first, then the normal push (0xb83b10)</summary>
    static void Push()
    {
        for (int i = 0; i < hot.Count; i++)
        {
            ref var r = ref rows[i]; var a = r.A; var b = r.B; float t = -((b.V.y - a.V.y) * -r.nx + (b.V.x - a.V.x) * r.ny) * r.Mass + r.T, most = r.C.Grip * r.N; if (!(t < most)) t = most; if (-most > t) t = -most; float d = t - r.T; r.T = t; Hit(r, r.ny * d, -r.nx * d);
            float n = (((b.V.y - a.V.y) * r.ny + (b.V.x - a.V.x) * r.nx) - r.Bias) * -r.Mass + r.N; if (!(n > 0f)) n = 0f; d = n - r.N; r.N = n; Hit(r, r.nx * d, r.ny * d); Pin(r);
        }
    }
    /// <summary>Push overlaps apart a little (0xb83050; for time of impact 0xb83590, moving only the two that collided). Returns true when it is enough</summary>
    static bool Unstick(float rate, float enough, _Body one, _Body two)
    {
        float worst = 0f; foreach (var c in hot)
        {
            var a = c.A.Body; var b = c.B.Body; var m = c.M; bool all = one is null; float ma = all || a == one || a == two ? a.Inv : 0f, mb = all || b == one || b == two ? b.Inv : 0f, k = mb + ma;
            for (int i = 0; i < m.Count; i++)
            {
                var xa = Here(a); var xb = Here(b); Vector2 n; float dx, dy; if (m.Type == 0) { var p = xa.Mul(m.At); var q = xb.Mul(m.P[0].At); dx = q.x - p.x; dy = q.y - p.y; n = new Vector2 { x = dx, y = dy }; _Shape.Unit(ref n); }
                else { bool f = m.Type == 1; var x = f ? xa : xb; var l = m.Normal; n = new Vector2 { x = x.c * l.x - x.s * l.y, y = x.s * l.x + x.c * l.y }; var on = x.Mul(m.At); var p = (f ? xb : xa).Mul(m.P[i].At); dx = p.x - on.x; dy = p.y - on.y; }
                float gap = dy * n.y + dx * n.x - m.Ra - m.Rb; if (m.Type == 2) { n.x = -n.x; n.y = -n.y; } if (!(gap > worst)) worst = gap; float e = 0f; if (k > 0f) { e = (gap + 0.004999999888241291f) * rate; if (!(e < 0f)) e = 0f; if (-0.20000000298023224f > e) e = -0.20000000298023224f; e = -e / k; }
                float x1 = n.x * e, y1 = n.y * e; a.C.x -= a.Ax * (x1 * ma); a.C.y -= a.Ay * (y1 * ma); b.C.x += b.Ax * (x1 * mb); b.C.y += b.Ay * (y1 * mb);
            }
        }
        return worst >= enough;
    }
    // ---------- time of impact ----------
    static void Go(_Body b, float t) { float k = (t - b.Alpha) / (1f - b.Alpha); b.C0.x = (b.C.x - b.C0.x) * k + b.C0.x; b.C0.y = (b.C.y - b.C0.y) * k + b.C0.y; b.A0 = (b.Angle - b.A0) * k + b.A0; b.Alpha = t; }
    static void Turn(_Body b) { b.X.s = _Crt.Sinf(b.Angle); b.X.c = _Crt.Cosf(b.Angle); b.X = Here(b); }
    static void Jump(_Body b, float t) { Go(b, t); b.C = b.C0; b.Angle = b.A0; Turn(b); }
    static (Vector2, Vector2, float, float, float) Keep(_Body b) => (b.C0, b.C, b.A0, b.Angle, b.Alpha);
    static void Undo(_Body b, in (Vector2, Vector2, float, float, float) k) { (b.C0, b.C, b.A0, b.Angle, b.Alpha) = k; Turn(b); }
    static bool Live(_Body b) => b.Awake && b.Type != 0;
    /// <summary>Whether fast bodies would pass through (b2World::SolveTOI, 0xb7f9d0): repeatedly take the earliest impact, stop there, and redo the remaining time</summary>
    static void Chase(float dt)
    {
        if (Fast.Count == 0) return; foreach (var b in Bodies) { b.Alpha = 0f; b.Isle = false; } foreach (var b in Still) { b.Alpha = 0f; b.Isle = false; } Ground.Alpha = 0f; Ground.Isle = false; foreach (var c in Fast) { c.Isle = c.Timed = false; c.Tries = 0; c.When = 1f; }
        while (true)
        {
            _Contact hit = null; float at = 1f; foreach (var c in Fast)
            {
                if (!c.On || c.Tries > 8) continue; float t = 1f; if (c.Timed) t = c.When;
                else
                {
                    var p = c.A.Body; var q = c.B.Body; if (c.Sensor || !Live(p) && !Live(q) || !p.Bullet && !q.Bullet) continue; float from = p.Alpha; if (q.Alpha > from) { from = q.Alpha; Go(p, from); } else if (p.Alpha > q.Alpha) Go(q, from);
                    if (_Clash.Impact(c.A.Shape, c.M.Ra, Way(p), c.B.Shape, c.M.Rb, Way(q), out float when) == 3) { t = (1f - from) * when + from; if (!(t < 1f)) t = 1f; } c.When = t; c.Timed = true;
                }
                if (t < at) { hit = c; at = t; }
            }
            if (hit == null || at > 0.9999988079071045f) break; var a = hit.A.Body; var b = hit.B.Body; var ka = Keep(a); var kb = Keep(b); Jump(a, at); Jump(b, at); Update(hit); hit.Timed = false; hit.Tries++; if (!hit.On || !hit.Touch) { hit.On = false; Undo(a, ka); Undo(b, kb); continue; }
            Wake(a); Wake(b); isle.Clear(); hot.Clear(); isle.Add(a); isle.Add(b); hot.Add(hit); a.Isle = b.Isle = hit.Isle = true;
            foreach (var o in new[] { a, b }) if (o.Type == 2) for (var c = Head; c != null; c = c.Next)
            {
                if (c.A.Body != o && c.B.Body != o) continue; if (isle.Count == 64 || hot.Count == 32) break; if (c.Isle) continue; var x = c.A.Body == o ? c.B.Body : c.A.Body; if (x.Type == 2 && !o.Bullet && !x.Bullet || c.Sensor) continue;
                var k = Keep(x); if (!x.Isle) Jump(x, at); Update(c); if (!c.On || !c.Touch) { Undo(x, k); continue; } c.Isle = true; hot.Add(c); if (x.Isle) continue; x.Isle = true; if (x.Type != 0) Wake(x); isle.Add(x);
            }
            foreach (var o in isle) Load(o); for (int i = 0; i < 20; i++) if (Unstick(0.75f, -0.007499999832361937f, a, b)) break; a.C0 = a.C; a.A0 = a.Angle; b.C0 = b.C; b.A0 = b.Angle; Rows(0f, false); for (int i = 0; i < 8; i++) Push(); float h = (1f - at) * dt;
            foreach (var o in isle) { Limit(o, h); o.C.x += o.V.x * h; o.C.y += o.V.y * h; if (o.Rb is not null) o.Rb._velocity = o.V; Turn(o); }
            foreach (var o in isle) { o.Isle = false; if (o.Type != 2) continue; Drag(o); for (var c = Head; c != null; c = c.Next) if (c.A.Body == o || c.B.Body == o) c.Timed = c.Isle = false; } Find();
        }
    }
    static _Clash.Path Way(_Body b) => new() { Local = b.Local, C0 = b.C0, C = b.C, A0 = b.A0, A = b.Angle, Alpha = b.Alpha };
    /// <summary>Shapes follow the body, and the box must cover everywhere it went in this step (b2Body::SynchronizeFixtures, 0xb80be0)</summary>
    static void Drag(_Body b)
    {
        var x = new _Xf { s = _Crt.Sinf(b.A0), c = _Crt.Cosf(b.A0) }; var l = b.Local; x.px = b.C0.x - (x.c * l.x - x.s * l.y); x.py = b.C0.y - (x.s * l.x + x.c * l.y); for (int i = b.Fixes.Count; i-- > 0;) Follow(b.Fixes[i], b.X, b.X.px - x.px, b.X.py - x.py, true, x);
    }
}
