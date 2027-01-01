using System; using System.Collections.Generic;
namespace UnityEngine;
// The small part of 2D physics that battles use: collider shapes and body velocity. Data comes from the original at the start; using it without data counts as "waiting"
public partial class Collider2D
{
    public _Fix _fix; public int _hits; /* how many collision list entries belong to it */ public bool _phys, _trigger; public Vector2 _offset, _size; public float _radius, _edge; public Rigidbody2D _body; public Vector2[] _points; public int _dir; /* capsule: 1 vertical, 2 horizontal; 0 not a capsule */ public float _friction = float.NaN, _bounce = float.NaN; /* NaN when the recording does not provide it, so it shows up as soon as something collides */
    public void _Setup(byte[] raw, Func<ulong, object> get)
    {
        float F(int at) => BitConverter.ToSingle(raw, at); _phys = true; _trigger = raw[0] != 0; _offset = new Vector2(F(1), F(5)); _size = new Vector2(F(9), F(13)); _radius = F(9); _edge = F(17); _body = get(BitConverter.ToUInt64(raw, 21)) as Rigidbody2D; int at = 29;
        /* the kind is told from the length: one more byte for a capsule, two more bytes plus eight per point for a polygon */ if (raw.Length % 8 == 6) _dir = raw[at++] + 1; else if (raw.Length % 8 == 7) { _points = new Vector2[BitConverter.ToUInt16(raw, at)]; at += 2; for (int i = 0; i < _points.Length; i++, at += 8) _points[i] = new Vector2(F(at), F(at + 4)); } if (raw.Length > at) { _friction = F(at); _bounce = F(at + 4); }
    }
    protected void _Need(int rva) { if (!_phys) throw new NoImpl(rva); }
}
public sealed partial class Rigidbody2D
{
    public _Body _b; public bool _phys, _simulated, _full, _fast; /* collision detection is "continuous" */ public bool _asleep { get => _b != null ? !_b.Awake : _slept; set { _slept = value; if (_b != null) { _b.Awake = !value && _b.Type != 0; _b.Sleep = 0f; if (value) { _velocity = _force = default; _angular = 0f; } /* b2Body::SetAwake: going to sleep also clears forces not yet applied */ } } } bool _slept; public void _Default() { _phys = _simulated = true; _sleepMode = 1; _mass = 1f; _angularDrag = 0.05f; _gravity = 1f; } public int _type, _sleepMode, _constraints; public Vector2 _velocity, _center; public Vector3 _at; public Quaternion _turn; public float _angular, _mass, _drag, _angularDrag, _gravity, _inertia; public Collider2D[] _attached = Array.Empty<Collider2D>(); public Vector2 _force;
    public void _Setup(byte[] raw, Func<ulong, object> get)
    {
        float F(int at) => BitConverter.ToSingle(raw, at); _phys = true; _type = raw[0]; _sleepMode = raw[1]; _simulated = raw[2] != 0; _asleep = raw[3] != 0; _full = raw[4] != 0; _constraints = BitConverter.ToInt32(raw, 5); _velocity = new Vector2(F(9), F(13)); _angular = F(17); _mass = F(21); _drag = F(25); _angularDrag = F(29); _gravity = F(33); _center = new Vector2(F(37), F(41)); _inertia = F(45);
        _attached = new Collider2D[BitConverter.ToUInt16(raw, 49)]; for (int i = 0; i < _attached.Length; i++) _attached[i] = get(BitConverter.ToUInt64(raw, 51 + 8 * i)) as Collider2D; int at = 51 + 8 * _attached.Length; _fast = raw.Length > at && raw[at] != 0;
    }
    void _Need(int rva) { if (!_phys) throw new NoImpl(rva); }
    /// <summary>Enabled colliders attached to this body: its own and its children's, with no other body in between</summary>
    int _Attached(Collider2D[] to)
    {
        int n = 0; void Go(GameObject g, bool top) { if (!g._active && !top) return; foreach (var c in g._components) if (c is Rigidbody2D && !top) return; foreach (var c in g._components) if (c is Collider2D k && k._enabled && Object._Alive(k) && n < to.Length) to[n++] = k; if (g._transform._children != null) foreach (var t in g._transform._children) Go(t._go, false); }
        if (_go._inHierarchy) Go(_go, true); return n;
    }
}
/// <summary>The old way, used when there are no lists (samples of single functions): check one by one</summary>
public static partial class _World2D
{
    public static readonly List<Collider2D> Colliders = new(); public static void Add(Object o) { if (!Ready && o is Collider2D c) Colliders.Add(c); }
}
