using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using V = System.Runtime.Intrinsics.Vector128<float>;

namespace UnityEngine;

// Follows the vector code of UnityPlayer.dll 2021.3.39f1; the order of multiplications and additions must not change (results must be bit-identical)
internal static class _Trs
{
    static readonly V ConjSign = Vector128.Create(0x80000000u, 0x80000000u, 0x80000000u, 0u).AsSingle();
    static readonly V SignBits = Vector128.Create(0x80000000u).AsSingle(), AbsBits = Vector128.Create(0x7fffffffu).AsSingle();
    static readonly V Zpp = Vector128.Create(-2f, 2f, 2f, 0f), Npn = Vector128.Create(-2f, 2f, -2f, 0f), Pnp = Vector128.Create(2f, -2f, 2f, 0f), Nnp = Vector128.Create(-2f, -2f, 2f, 0f), Pnn = Vector128.Create(2f, -2f, -2f, 0f), Ppn = Vector128.Create(2f, 2f, -2f, 0f);
    static readonly V E0 = Vector128.Create(1f, 0f, 0f, 0f), E1 = Vector128.Create(0f, 1f, 0f, 0f), E2 = Vector128.Create(0f, 0f, 1f, 0f);
    internal struct Mat { public V a, b, c; }

    public static V Of(in Vector3 v) => Vector128.Create(v.x, v.y, v.z, 0f);
    public static V Of(in Quaternion q) => Vector128.Create(q.x, q.y, q.z, q.w);
    public static Vector3 V3(V v) => new Vector3 { x = v[0], y = v[1], z = v[2] };
    public static Quaternion Q(V v) => new Quaternion { x = v[0], y = v[1], z = v[2], w = v[3] };
    static V X(V v) => Sse.Shuffle(v, v, 0x00);
    static V Y(V v) => Sse.Shuffle(v, v, 0x55);
    static V Z(V v) => Sse.Shuffle(v, v, 0xaa);
    public static V Conj(V q) => Sse.Xor(q, ConjSign);

    /// <summary>Quaternion product a*b (as written in 0xfbf50)</summary>
    public static V Mul(V a, V b)
    {
        V t = a * Sse.Shuffle(b, b, 0xd2), u = a * Sse.Shuffle(b, b, 0x88), v = Sse.Shuffle(a, a, 0xaf) * b, w = Sse.MoveLowToHigh(a, a) * Sse.Shuffle(b, b, 0xf5);
        t -= Sse.Shuffle(u, u, 0x1e); t -= Sse.Shuffle(v, v, 0x8d); t -= Sse.Shuffle(w, w, 0x63);
        return Sse.Xor(Sse.Shuffle(t, t, 0xd2), ConjSign);
    }
    /// <summary>With negative scale, the xyz of the rotation changes sign accordingly</summary>
    static V Flip(V q, V scale)
    {
        V s = Sse.Xor(Vector128.Create(1f), Sse.And(SignBits, scale)), m = Sse.Shuffle(s, s, 0x41) * Sse.Shuffle(s, s, 0x9a);
        return Sse.Xor(q, Sse.And(Sse.And(m, SignBits), Vector128.Create(~0u, ~0u, ~0u, 0u).AsSingle()));
    }
    public static V WorldRot(Transform t)
    {
        V q = Of(t._lr);
        for (t = t._parent; t is not null; t = t._parent) q = Mul(Of(t._lr), Flip(q, Of(t._ls)));
        return q;
    }
    /// <summary>World rotation to local rotation under t (0xfe0a0)</summary>
    public static V RotDown(Transform t, V q)
    {
        if (t is null) return q;
        return Flip(Mul(Conj(Of(t._lr)), RotDown(t._parent, q)), Of(t._ls));
    }
    static V Bits(uint x) => Vector128.Create(x).AsSingle();
    static V Sum(V v) { v = Sse.AndNot(Vector128.Create(0u, 0u, 0u, ~0u).AsSingle(), v * v); v = Sse.Shuffle(v, v, 0x39) + v; return Sse.Shuffle(v, v, 0x4e) + v; }
    /// <summary>Local rotation after turning rad radians around a world axis (0x547fd0). The approximate reciprocal square root instruction can differ in the last bits between CPU vendors; the same is true of the original</summary>
    public static V Turn(Transform t, V axis, float rad)
    {
        V w = Vector128.Create(0u, 0u, 0u, ~0u).AsSingle(), half = Vector128.Create(0.5f), n = Sum(axis), r = Sse.Min(Bits(0x3f7ffffd) * Sse.ReciprocalSqrt(n), Vector128.Create(float.MaxValue)), v = Sse.And(Sse.CompareLessThan(Bits(0x0da24260), n), (Bits(0x40400001) - r * n * r) * (half * r) * axis * Vector128.Create(rad));
        V len = Sse.Sqrt(Sum(v)), a = Bits(0x3e22f983) * (half * len) + Vector128.Create(-0.25f, -0.25f, -0.25f, 0f), k = Vector128.Create(0.25f) - Sse.And(AbsBits, a - Sse2.ConvertToVector128Single(Sse2.ConvertToVector128Int32(a))), s = k * k, s2 = s * s;
        V sc = ((Bits(0xc2992322) * s + Bits(0x42a33422)) * s2 + (Bits(0xc2255ddc) * s + Bits(0x40c90fda)) + s2 * s2 * Bits(0x421ea0cd)) * k; // Compute sin (first three lanes) and cos (fourth lane) at once
        V q = Sse.Or(Sse.AndNot(w, X(sc) * v / len), Sse.And(w, Sse.Shuffle(sc, sc, 0xff))), zero = Sse.CompareEqual(V.Zero, len); q = Sse.Or(Sse.AndNot(zero, q), Sse.And(zero, Vector128.Create(0f, 0f, 0f, 1f))); return Norm(RotDown(t._parent, Mul(q, WorldRot(t)))); // Normalised when written (0xff480)
    }
    /// <summary>1/s: approximate reciprocal plus two iterations; returns 0 when the absolute value is below 1e-9</summary>
    static V Rcp(V s)
    {
        V r = Sse.Reciprocal(s), x = (Vector128.Create(0x40000002u).AsSingle() - r * s) * r; x *= Vector128.Create(2f) - x * s;
        V ok = Sse.CompareEqual(x, x); x = Sse.Or(Sse.And(ok, x), Sse.AndNot(ok, r));
        return Sse.AndNot(Sse.CompareLessThan(Sse.And(AbsBits, s), Vector128.Create(1e-9f)), x);
    }
    /// <summary>World position to local position under t (first half of 0xfdde0)</summary>
    public static V PosDown(Transform t, V p)
    {
        if (t is null) return p;
        p = PosDown(t._parent, p); V d = p - Of(t._lp), q = Conj(Of(t._lr)), s71 = Sse.Shuffle(q, q, 0x71), s8e = Sse.Shuffle(q, q, 0x8e), sdb = Sse.Shuffle(q, q, 0xdb);
        V a = Y(q) * Npn * s71 - Z(q) * Pnn * s8e, b = Z(q) * Nnp * sdb - X(q) * Npn * s71, c = Pnn * X(q) * s8e - Y(q) * Nnp * sdb;
        return (a * X(d) + d + (b * Y(d) + c * Z(d))) * Rcp(Of(t._ls));
    }
    static Mat Rot(V q)
    {
        V s71 = Sse.Shuffle(q, q, 0x71), s8e = Sse.Shuffle(q, q, 0x8e), sdb = Sse.Shuffle(q, q, 0xdb);
        return new Mat { a = Npn * Y(q) * s71 + Zpp * Z(q) * s8e + E0, b = Nnp * Z(q) * sdb + Pnp * X(q) * s71 + E1, c = Pnn * X(q) * s8e + Ppn * Y(q) * sdb + E2 };
    }
    static V Apply(in Mat m, V v) => m.a * X(v) + (m.b * Y(v) + m.c * Z(v));
    static Mat Mul(in Mat m, in Mat n) => new Mat { a = Apply(m, n.a), b = Apply(m, n.b), c = Apply(m, n.c) };
    public static int Epoch = 1; // Something changed a batch of Transforms directly, bypassing the properties (loading a snapshot): increment, and every cached matrix becomes invalid
    static ref readonly Mat Local(Transform t) { if (t._mok != Epoch) { ref Mat m = ref t._m; m = Rot(Of(t._lr)); V s = Of(t._ls); m.a *= X(s); m.b *= Y(s); m.c *= Z(s); t._mok = Epoch; } return ref t._m; }
    /// <summary>World matrix of rotation and scale (0x34de70)</summary>
    static Mat World(Transform t) { Mat m = Local(t); for (t = t._parent; t is not null; t = t._parent) m = Mul(in Local(t), in m); return m; }
    static V Diag(in Mat m) => Vector128.Create(m.a[0], m.b[1], m.c[2], 0f);

    /// <summary>0x546010: diagonal of the world matrix after removing the world rotation</summary>
    public static Vector3 Lossy(Transform t) => V3(Diag(Mul(Rot(Conj(WorldRot(t))), World(t))));
    /// <summary>0xb51ae0: matrix of a collider relative to its body, four columns of three (only the body's rotation around z is removed); the last three are the body's own scale. A difference below 1e-5 counts as unchanged: keep the old one and return false</summary>
    public static bool Rel(Transform t, Transform body, ref float[] had)
    {
        Mat m = World(t); V at = Of(t._lp); for (var q = t._parent; q is not null; q = q._parent) at = Apply(in Local(q), at) + Of(q._lp); Vector3 size = new Vector3 { x = 1f, y = 1f, z = 1f }; Span<float> n = stackalloc float[12]; bool own = ReferenceEquals(t, body); if (own) at = default;
        for (int i = 0; i < 3; i++) { n[i] = m.a[i]; n[3 + i] = m.b[i]; n[6 + i] = m.c[i]; n[9 + i] = at[i]; }
        if (body is not null)
        {
            V q = WorldRot(body); float z = q[2], w = q[3]; if (0f > w) { z = -z; w = -w; } float a = _Crt.Atan2f(z, w); z = -_Crt.Sinf(a); w = _Crt.Cosf(a); float z2 = z * 2f, k = 1f - z * z2, wz = w * z2, tx = 0f, ty = 0f, tz = 0f; size = Lossy(body);
            if (!own) { var p = Transform._Up(body._parent, body._lp); tx = k * -p.x + -wz * -p.y; ty = k * -p.y + wz * -p.x; tz = -p.z; }
            for (int c = 0; c < 4; c++) { float x = n[3 * c], y = n[3 * c + 1]; if (c < 3) { n[3 * c] = -wz * y + k * x; n[3 * c + 1] = k * y + wz * x; } else { n[9] = -wz * y + k * x + tx; n[10] = k * y + wz * x + ty; n[11] += tz; } }
        }
        if (had != null) { bool diff = false; for (int i = 0; i < 12 && !diff; i++) diff = Far(had[i], n[i]); float x = size.x - had[12], y = size.y - had[13], z = size.z - had[14]; if (!diff && x * x + y * y + z * z <= 1e-5f * 1e-5f) return false; }
        had = new float[15]; n.CopyTo(had); had[12] = size.x; had[13] = size.y; had[14] = size.z; return true;
    }
    /// <summary>The half of Rel that depends only on rotation and scale: computed once and cached until something in the chain rotates or scales</summary>
    internal sealed class Half { public int Seen = -1, Epoch; public Mat M; public float K, Wz; public Vector3 Size; public readonly float[] N = new float[9]; public bool Turned; }
    internal static bool Spun(Transform t, int seen) { for (; t is not null; t = t._parent) if (t._rv > seen) return true; return false; }
    /// <summary>Bit-identical to what Rel computes, only skipping the unchanged half</summary>
    public static bool Rel(Transform t, Transform body, ref float[] had, ref Half h)
    {
        h ??= new(); if (h.Epoch != Epoch || Spun(t, h.Seen)) // The body is the collider itself or something above it, so walking up from the collider covers everything
        {
            Mat m = World(t); h.M = m; var n = h.N; for (int i = 0; i < 3; i++) { n[i] = m.a[i]; n[3 + i] = m.b[i]; n[6 + i] = m.c[i]; } h.Size = new Vector3 { x = 1f, y = 1f, z = 1f };
            if (body is not null)
            {
                V q = WorldRot(body); float z = q[2], w = q[3]; if (0f > w) { z = -z; w = -w; } float a = _Crt.Atan2f(z, w); z = -_Crt.Sinf(a); w = _Crt.Cosf(a); float z2 = z * 2f; h.K = 1f - z * z2; h.Wz = w * z2; h.Size = Lossy(body);
                for (int c = 0; c < 3; c++) { float x = n[3 * c], y = n[3 * c + 1]; n[3 * c] = -h.Wz * y + h.K * x; n[3 * c + 1] = h.K * y + h.Wz * x; }
            }
            h.Seen = _World2D.Edits; h.Epoch = Epoch;
        }
        V at = default; bool own = ReferenceEquals(t, body); if (!own) { at = Of(t._lp); for (var q = t._parent; q is not null; q = q._parent) at = Apply(in Local(q), at) + Of(q._lp); } float p0 = at[0], p1 = at[1], p2 = at[2];
        if (body is not null)
        {
            float k = h.K, wz = h.Wz, tx = 0f, ty = 0f, tz = 0f; if (!own) { var p = Transform._Up(body._parent, body._lp); tx = k * -p.x + -wz * -p.y; ty = k * -p.y + wz * -p.x; tz = -p.z; }
            float x = p0, y = p1; p0 = -wz * y + k * x + tx; p1 = k * y + wz * x + ty; p2 += tz;
        }
        if (had != null) { var o = h.N; bool diff = false; for (int i = 0; i < 9 && !diff; i++) diff = Far(had[i], o[i]); diff = diff || Far(had[9], p0) || Far(had[10], p1) || Far(had[11], p2); float x = h.Size.x - had[12], y = h.Size.y - had[13], z = h.Size.z - had[14]; if (!diff && x * x + y * y + z * z <= 1e-5f * 1e-5f) return false; }
        had = new float[15]; h.N.CopyTo(had, 0); had[9] = p0; had[10] = p1; had[11] = p2; had[12] = h.Size.x; had[13] = h.Size.y; had[14] = h.Size.z; return true;
    }
    static bool Far(float a, float b) => !(Math.Abs(a - b) <= 1e-5f);
    /// <summary>Normalise before writing a local rotation (0xff480); if the squared length is below 1e-30, use identity</summary>
    public static V Norm(V q)
    {
        V d = q * q; d = Sse.Shuffle(d, d, 0x39) + d; d = Sse.Shuffle(d, d, 0x4e) + d;
        return d[0] > 1e-30f ? q / Sse.Sqrt(d) : Vector128.Create(0f, 0f, 0f, 1f);
    }
    /// <summary>SetParent(p, true): remember world position, rotation and scale, switch the parent, then convert back to local (0x5490b0, 0x350eb0)</summary>
    public static void Reparent(Transform t, Transform p, bool stay, Action move)
    {
        if (!stay) { move(); return; }
        V pos = Of(Transform._Up(t._parent, t._lp)), rot = WorldRot(t); Mat rs = Mul(Rot(Conj(rot)), World(t));
        move();
        t._lp = V3(PosDown(p, pos)); t._lr = Q(Norm(RotDown(p, rot))); V s = Diag(rs);
        if (p is not null) s *= Rcp(Diag(Mul(Rot(Conj(rot)), Mul(World(p), Rot(Of(t._lr))))));
        t._ls = V3(s);
    }
}
