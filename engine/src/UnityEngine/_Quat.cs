using System;

namespace UnityEngine;

public partial struct Quaternion
{
    /// <summary>LookRotation: z towards forward, y as close to up as possible. Falls back to the shortest rotation when forward and up are parallel</summary>
    static Quaternion _Look(Vector3 f, Vector3 up)
    {
        float m = MathF.Sqrt(f.x * f.x + f.y * f.y + f.z * f.z); if (m < 1E-05f) return new Quaternion(0f, 0f, 0f, 1f);
        var z = new Vector3(f.x / m, f.y / m, f.z / m); var x = Vector3.Cross(up, z); float n = MathF.Sqrt(x.x * x.x + x.y * x.y + x.z * x.z);
        if (n < 1E-05f) return _FromTo(new Vector3(0f, 0f, 1f), z);
        x = new Vector3(x.x / n, x.y / n, x.z / n); var y = Vector3.Cross(z, x);
        return MathF.Abs(y.x * y.x + y.y * y.y + y.z * y.z - 1f) < 1E-06f ? _FromBasis(x, y, z) : _FromTo(new Vector3(0f, 0f, 1f), z);
    }
    /// <summary>Shortest rotation between two unit vectors (0x48b3c0)</summary>
    static Quaternion _FromTo(Vector3 f, Vector3 t)
    {
        var v = Vector3.Cross(f, t); float e = f.x * t.x + f.y * t.y + f.z * t.z;
        if (e > 1f - 1E-06f) return _FromBasis(new Vector3(1f, 0f, 0f), new Vector3(0f, 1f, 0f), new Vector3(0f, 0f, 1f));
        if (e < -1f + 1E-06f)
        {
            var l = new Vector3(0f, f.z, -f.y); if (l.x * l.x + l.y * l.y + l.z * l.z < 1E-06f) l = new Vector3(-f.z, 0f, f.x);
            float i = 1f / MathF.Sqrt(l.x * l.x + l.y * l.y + l.z * l.z); l = new Vector3(l.x * i, l.y * i, l.z * i); var u = Vector3.Cross(l, f);
            float xx = -f.x * f.x + u.x * u.x + -l.x * l.x, xy = -f.x * f.y + u.x * u.y + -l.x * l.y, xz = -f.x * f.z + u.x * u.z + -l.x * l.z, yy = -f.y * f.y + u.y * u.y + -l.y * l.y, yz = -f.y * f.z + u.y * u.z + -l.y * l.z, zz = -f.z * f.z + u.z * u.z + -l.z * l.z;
            return _FromBasis(new Vector3(xx, xy, xz), new Vector3(xy, yy, yz), new Vector3(xz, yz, zz));
        }
        float h = (1f - e) / (v.x * v.x + v.y * v.y + v.z * v.z), hx = h * v.x, hz = h * v.z, hxy = hx * v.y, hxz = hx * v.z, hyz = hz * v.y;
        return _FromBasis(new Vector3(e + hx * v.x, hxy + v.z, hxz - v.y), new Vector3(hxy - v.z, e + h * v.y * v.y, hyz + v.x), new Vector3(hxz + v.y, hyz - v.x, e + hz * v.z));
    }
    static Quaternion _FromToAny(Vector3 f, Vector3 t)
    {
        float a = MathF.Sqrt(f.x * f.x + f.y * f.y + f.z * f.z), b = MathF.Sqrt(t.x * t.x + t.y * t.y + t.z * t.z); if (1E-05f > a || 1E-05f > b) return new Quaternion(0f, 0f, 0f, 1f);
        return _FromTo(new Vector3(f.x / a, f.y / a, f.z / a), new Vector3(t.x / b, t.y / b, t.z / b));
    }
    static Quaternion _FromBasis(Vector3 x, Vector3 y, Vector3 z)
    {
        float t = x.x + y.y + z.z, r; Quaternion q;
        if (t > 0f) { r = MathF.Sqrt(t + 1f); q.w = r * 0.5f; r = 0.5f / r; q.x = (y.z - z.y) * r; q.y = (z.x - x.z) * r; q.z = (x.y - y.x) * r; }
        else if (y.y > x.x ? z.z > y.y : z.z > x.x) { r = MathF.Sqrt(z.z - x.x - y.y + 1f); q.z = r * 0.5f; r = 0.5f / r; q.w = (x.y - y.x) * r; q.x = (z.x + x.z) * r; q.y = (z.y + y.z) * r; }
        else if (y.y > x.x) { r = MathF.Sqrt(y.y - z.z - x.x + 1f); q.y = r * 0.5f; r = 0.5f / r; q.w = (z.x - x.z) * r; q.z = (y.z + z.y) * r; q.x = (y.x + x.y) * r; }
        else { r = MathF.Sqrt(x.x - y.y - z.z + 1f); q.x = r * 0.5f; r = 0.5f / r; q.w = (y.z - z.y) * r; q.y = (x.y + y.x) * r; q.z = (x.z + z.x) * r; }
        r = MathF.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w); return 1E-05f > r ? new Quaternion(0f, 0f, 0f, 1f) : new Quaternion(q.x / r, q.y / r, q.z / r, q.w / r);
    }
    /// <summary>Euler angles in radians (ZXY) to quaternion, UnityPlayer.dll 0x47a6a0</summary>
    static Quaternion _FromEuler(Vector3 e)
    {
        float x = e.x * 0.5f, y = e.y * 0.5f, z = e.z * 0.5f;
        var qx = new Quaternion(_Crt.Sinf(x), 0f, 0f, _Crt.Cosf(x)); var qy = new Quaternion(0f, _Crt.Sinf(y), 0f, _Crt.Cosf(y)); var qz = new Quaternion(0f, 0f, _Crt.Sinf(z), _Crt.Cosf(z));
        return qy * qx * qz;
    }
    /// <summary>Quaternion to Euler angles in radians (ZXY), UnityPlayer.dll 0xfe9c0 to normalise and then 0x47dfe0</summary>
    static Vector3 _ToEuler(Quaternion q)
    {
        float n = MathF.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w); q = 1E-05f > n ? new Quaternion(0f, 0f, 0f, 1f) : new Quaternion(q.x / n, q.y / n, q.z / n, q.w / n);
        float xx = q.x * q.x, yy = q.y * q.y, zz = q.z * q.z, ww = q.w * q.w, xy = q.x * q.y, xz = q.x * q.z, yz = q.y * q.z, xw = q.x * q.w, yw = q.y * q.w, zw = q.z * q.w, a = zw + xy, b = yz - xw, s = b + b, y, z;
        if (0.4999989867210388f > MathF.Abs(b)) { z = _Crt.Atan2f(a + a, yy - zz - xx + ww); float t = yw + xz; y = _Crt.Atan2f(t + t, zz - xx - yy + ww); }
        else { float c = xy - zw, d = yz + xw, e = xw - yz; z = 0f; y = _Crt.Atan2f(c * e + d * a, d * e - c * a); }
        return new Vector3(-_Crt.Asinf(-1f > s ? -1f : 1f < s ? 1f : s), y, z);
    }
}
public partial class Transform
{
    void _SetParent(Transform p, bool stay)
    {
        if (ReferenceEquals(p, _parent)) return; for (var a = p; a is not null; a = a._parent) if (ReferenceEquals(a, this)) return;
        _Trs.Reparent(this, p, stay, () => { _parent?._children.Remove(this); _parent = p; if (p is not null) (p._children ??= new()).Add(this); }); _rv = _ver = _World2D.Edits + 1; _mok = 0; _World2D.Hung(this); /* a new parent does not count as moving, but the next sync must convert again */
        if (_go is { _inHierarchy: true } && (p?._go is null || p._go._inHierarchy)) _World2D.Moving(this);
        _go?._Refresh(p?._go is null || p._go._inHierarchy);
    }
    void _Sibling(int i) { if (_parent is null) return; var c = _parent._children; c.Remove(this); c.Insert(Math.Clamp(i, 0, c.Count), this); }
}
