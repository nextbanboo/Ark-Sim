using System;
using System.Collections.Generic;

namespace UnityEngine;

// The engine-side half of Unity objects, stored in plain fields here. Only the parts logic needs.
public partial class Object
{
    public static int s_nextId = -1000000000; public string _name = ""; public int _id;
    /// <summary>Create a new live object</summary>
    public static T _Make<T>(T o) where T : Object { o.m_CachedPtr = 1; o._id = s_nextId--; return o; }
    public static bool _Alive(Object o) => o is not null && o.m_CachedPtr != 0;
    sealed class _Raw { public byte First; }
    // Whether a class is a Unity object is asked once and cached, to avoid walking up the base classes every time
    static readonly long[] _isType = new long[512]; static readonly bool[] _isUnity = new bool[512];
    /// <summary>Null, or a Unity object that was already destroyed</summary>
    public static bool _Gone(object o)
    {
        if (o is null) return true; long k = System.Runtime.CompilerServices.Unsafe.Add(ref System.Runtime.CompilerServices.Unsafe.As<byte, long>(ref System.Runtime.CompilerServices.Unsafe.As<_Raw>(o).First), -1); /* the type pointer in the object header */ int i = (int)(k >> 3 ^ k >> 12) & 511; if (_isType[i] != k) { _isUnity[i] = o is Object; _isType[i] = k; }
        return _isUnity[i] && System.Runtime.CompilerServices.Unsafe.As<Object>(o).m_CachedPtr == 0;
    }
}
public sealed partial class GameObject
{
    public bool _active = true, _inHierarchy = true; public int _layer; public int _ears; /* whether any script receives collision messages: 0 not checked, 8 checked; the low three bits are enter, stay, exit */ public string _tag = "Untagged"; public Transform _transform; public List<Component> _components = new();
    internal void _Refresh(bool parentActive)
    {
        bool now = parentActive && _active; if (now == _inHierarchy) return; _inHierarchy = now; if (_transform?._children != null) foreach (var c in _transform._children) c._go?._Refresh(now); _Life.Active?.Invoke(this, now);
    }
    internal void _Born(string name) { m_CachedPtr = 1; _id = s_nextId--; _name = name; var t = (Transform)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Transform)); t.m_CachedPtr = 1; t._id = s_nextId--; t._ls = new Vector3 { x = 1, y = 1, z = 1 }; t._lr = new Quaternion { w = 1 }; t._go = this; _transform = t; _components.Add(t); }
    public object _Find(Type t) { if (_components != null) foreach (var c in _components) if (t.IsInstanceOfType(c) && _Alive(c)) return c; return null; }
}
public partial class Component { public GameObject _go; }
public partial class Behaviour { public bool _enabled = true; }
public partial class Camera
{
    // UnityPlayer.dll 2021.3.39f1 0x306bd0, 0x2a9de0, 0x2acc40. The matrix is taken from the original at the start; the camera does not move in battle
    float[] _rect, _eye, _clip; int[] _pixel; // Empty when the sample has no camera; using it then counts as "waiting"
    public void _Setup(byte[] raw) { System.Buffer.BlockCopy(raw, 0, _rect = new float[4], 0, 16); System.Buffer.BlockCopy(raw, 16, _pixel = new int[4], 0, 16); System.Buffer.BlockCopy(raw, 32, _eye = new float[16], 0, 64); System.Buffer.BlockCopy(raw, 96, _clip = new float[16], 0, 64); }
    Vector3 _ToScreen(Vector3 p)
    {
        var m = _clip ?? throw new NoImpl(0x6e96630); float x = p.y * m[4] + p.x * m[0] + p.z * m[8] + m[12], y = p.x * m[1] + p.y * m[5] + p.z * m[9] + m[13], w = p.x * m[3] + p.y * m[7] + p.z * m[11] + m[15]; if (!(Math.Abs(w) > 1.0000000116860974e-07f)) return default; float n = 1f / w; x *= n; y *= n;
        var e = _eye; float z = (p.x - e[12]) * -e[8] + (p.y - e[13]) * -e[9] + (p.z - e[14]) * -e[10];
        return new Vector3 { x = _pixel[2] * (x + 1f) * 0.5f + _pixel[0], y = _pixel[3] * (y + 1f) * 0.5f + _pixel[1], z = z };
    }
    Vector3 _ToViewport(Vector3 p) { p = _ToScreen(p); return new Vector3 { x = (p.x - _rect[0]) / _rect[2], y = (p.y - _rect[1]) / _rect[3], z = p.z }; }
}
public partial class Renderer { public bool _enabled = true; }
public partial class Transform
{
    public int _ver; /* id of the last change (_World2D.Edits) */ public int _rv; /* id of the last change to rotation, scale or parent */ internal _Trs.Mat _m; internal int _mok; /* cached Local matrix, valid only while _mok equals _Trs.Epoch */ public bool _spot; /* the position of this or something below it is being remembered */ public bool _phys; /* this or something below it has held a collider or body. Only ever increases */ public Transform _parent; public List<Transform> _children; public Vector3 _lp, _ls = new Vector3 { x = 1, y = 1, z = 1 }; public Quaternion _lr = new Quaternion { w = 1 };
    // UnityPlayer.dll 2021.3.39f1 0x54d6f0: walk up level by level, each scaling, then rotating, then translating, rounding every multiplication to float
    static Vector3 Rot(in Quaternion q, in Vector3 v)
    {
        float x = q.x, y = q.y, z = q.z, w = q.w;
        float ax = (x * 2f * z - y * -2f * w) * v.z, ay = (x * -2f * w - y * -2f * z) * v.z, az = (x * -2f * x - y * 2f * y) * v.z;
        float bx = (z * -2f * w - x * -2f * y) * v.y, by = (z * -2f * z - x * 2f * x) * v.y, bz = (z * 2f * y - x * -2f * w) * v.y;
        float cx = (y * -2f * y - z * 2f * z) * v.x, cy = (y * 2f * x - z * -2f * w) * v.x, cz = (y * -2f * w - z * -2f * x) * v.x;
        return new Vector3 { x = (cx + v.x) + (bx + ax), y = (cy + v.y) + (by + ay), z = (cz + v.z) + (bz + az) };
    }
    static Vector3 Mul(in Vector3 a, in Vector3 b) => new Vector3 { x = a.x * b.x, y = a.y * b.y, z = a.z * b.z };
    static Vector3 Add(in Vector3 a, in Vector3 b) => new Vector3 { x = a.x + b.x, y = a.y + b.y, z = a.z + b.z };
    static Vector3 Sub(in Vector3 a, in Vector3 b) => new Vector3 { x = a.x - b.x, y = a.y - b.y, z = a.z - b.z };
    static float Inv(float s) => Math.Abs(s) > 1.17549435E-38f ? 1f / s : 0f;
    static Quaternion Conj(in Quaternion q) => new Quaternion { x = -q.x, y = -q.y, z = -q.z, w = q.w };
    public static Vector3 _Up(Transform t, Vector3 p) { for (; t is not null; t = t._parent) p = Add(Rot(t._lr, Mul(p, t._ls)), t._lp); return p; }
    public static Vector3 _Down(Transform t, Vector3 p) { if (t is null) return p; p = _Down(t._parent, p); p = Rot(Conj(t._lr), Sub(p, t._lp)); return new Vector3 { x = p.x * Inv(t._ls.x), y = p.y * Inv(t._ls.y), z = p.z * Inv(t._ls.z) }; }
    // 0x54b340, 0x54a950, 0x546a40. Directions are not affected by the size of the scale; they only flip when a parent's scale is negative
    static Vector3 Flip(in Vector3 v, in Vector3 s) => new Vector3 { x = s.x < 0f ? -v.x : v.x, y = s.y < 0f ? -v.y : v.y, z = s.z < 0f ? -v.z : v.z };
    static Vector3 _UpVec(Transform t, Vector3 v) { for (; t is not null; t = t._parent) v = Rot(t._lr, Mul(v, t._ls)); return v; }
    static Vector3 _UpDir(Transform t, Vector3 v) { v = Rot(t._lr, v); for (t = t._parent; t is not null; t = t._parent) v = Rot(t._lr, Flip(v, t._ls)); return v; }
    static Vector3 _DownDir(Transform t, Vector3 v, bool flip) { if (t._parent is not null) v = _DownDir(t._parent, v, true); v = Rot(Conj(t._lr), v); return flip ? Flip(v, t._ls) : v; }
    // Writing a bit-identical value counts as no write: the sync would compute the same thing anyway
    internal static bool _Same(in Vector3 a, in Vector3 b) => BitConverter.SingleToInt32Bits(a.x) == BitConverter.SingleToInt32Bits(b.x) && BitConverter.SingleToInt32Bits(a.y) == BitConverter.SingleToInt32Bits(b.y) && BitConverter.SingleToInt32Bits(a.z) == BitConverter.SingleToInt32Bits(b.z);
    internal static bool _Same(in Quaternion a, in Quaternion b) => BitConverter.SingleToInt32Bits(a.x) == BitConverter.SingleToInt32Bits(b.x) && BitConverter.SingleToInt32Bits(a.y) == BitConverter.SingleToInt32Bits(b.y) && BitConverter.SingleToInt32Bits(a.z) == BitConverter.SingleToInt32Bits(b.z) && BitConverter.SingleToInt32Bits(a.w) == BitConverter.SingleToInt32Bits(b.w);
    Vector3 _wp; int _wseen = -1; // The world position computed last time, and the change id at that point
    Vector3 _World() { if (_parent is null) return _lp; if (_wseen >= _World2D.Floor && !_World2D.Since(this, _wseen)) return _wp; _wp = _Up(_parent, _lp); _wseen = _World2D.Edits; return _wp; }
    void _Lp(Vector3 v) { if (_Same(_lp, v)) return; _World2D.Edit(this); _lp = v; }
    internal void _Move(Vector3 world) => _Lp(_Trs.V3(_Trs.PosDown(_parent, _Trs.Of(world))));
    void _Lr(Quaternion q) { if (_Same(_lr, q)) return; _World2D.Edit(this); _rv = _ver; _mok = 0; _lr = q; }
    public Quaternion _WorldRot() => _Trs.Q(_Trs.WorldRot(this));
}
public partial class Time
{
    public static float _time, _dt, _fdt = 1f / 30f, _scale = 1f, _ftime; public static int _frame;
    public static void Set(float[] v, int frame) { _time = v[0]; _dt = v[1]; _fdt = v[2]; _scale = v[3]; _ftime = v[4]; _frame = frame; }
}
/// <summary>The main loop (host/Loop.cs) plugs in here: toggling objects and scripts, coroutines. Empty when a single function is checked, since there is no main loop</summary>
public static class _Life
{
    public static Action<GameObject, bool> Active; public static Action<Behaviour, bool> Enabled; public static Func<MonoBehaviour, System.Collections.IEnumerator, Coroutine> Start; public static Action<MonoBehaviour, Coroutine> Stop; public static Action<MonoBehaviour, System.Collections.IEnumerator> StopIt; public static Action<MonoBehaviour> StopAll; public static Action<string> Log;
    public static Func<Object, Transform, bool, Vector3?, Quaternion?, Object> Clone; public static Action<Object, float, bool> Destroy; public static Action<GameObject, string, object, bool, SendMessageOptions> Message; public static Func<GameObject, Type, Component> AddComponent;
}
/// <summary>The GetComponent family. Order follows Unity: itself first (in the order added), then children in order; when inactive ones are excluded the whole subtree is skipped</summary>
internal static class _Comp
{
    internal enum Way { Here, Down, Up }
    internal static T[] Arr<T>(List<T> l) => l.Count == 0 ? new T[0] : l.ToArray(); // List.ToArray returns one shared instance when empty
    /// <summary>Fill the caller's list: if it does not fit, switch to an array of exactly the needed length</summary>
    internal static void Fill<T>(GameObject g, Way way, bool inactive, List<T> to) { var r = new List<T>(); All(g, typeof(T), way, inactive, r); to.Clear(); if (to.Capacity < r.Count) to.Capacity = r.Count; to.AddRange(r); }
    // Searching down (0x635570): this level counts whether or not it is active, and children are judged only by their own flag. Searching up (0x6353c0): every level must really be active
    static bool Walk<T>(GameObject g, Type t, Way way, bool inactive, List<T> r, bool one)
    {
        for (; g is not null; g = g._transform?._parent?._go)
        {
            if ((way != Way.Up || inactive || g._inHierarchy) && g._components != null)
                foreach (var c in g._components) if (t.IsInstanceOfType(c) && Object._Alive(c)) { r.Add((T)(object)c); if (one) return true; }
            if (way == Way.Down && g._transform?._children != null)
                foreach (var c in g._transform._children) if ((inactive || c._go._active) && Walk(c._go, t, way, inactive, r, one)) return true;
            if (way != Way.Up) return false;
        }
        return false;
    }
    public static void All<T>(GameObject g, Type t, Way way, bool inactive, List<T> r) { r.Clear(); Walk(g, t, way, inactive, r, false); }
    public static T First<T>(GameObject g, Type t, Way way, bool inactive) { var r = new List<T>(1); Walk(g, t, way, inactive, r, true); return r.Count > 0 ? r[0] : default; }
}
/// <summary>Clip names and lengths live in the engine half and are filled in from the sample or asset table</summary>
public sealed partial class AnimationClip { public float _length; }
public sealed partial class Animation
{
    public AnimationClip[] _clips;
    public void _Setup((string Name, float Len)[] v)
    {
        _clips = new AnimationClip[v.Length];
        for (int i = 0; i < v.Length; i++) { var c = (AnimationClip)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(AnimationClip)); c._name = v[i].Name; c._length = v[i].Len; c.m_CachedPtr = 1; _clips[i] = c; }
    }
}
