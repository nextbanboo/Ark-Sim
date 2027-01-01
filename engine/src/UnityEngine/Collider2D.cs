using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Collider2D : Behaviour
{
    public bool isTrigger
    {
        [Rva(0x6f36a70)] get { _Need(0x6f36a70); return _trigger; }
        [Rva(0x6f36b90)] set { _Need(0x6f36b90); if (_trigger != value) { _trigger = value; _World2D.Redo(this); } }
    }
    public Vector2 offset
    {
        [Rva(0x6f36b00)] get { _Need(0x6f36b00); return _offset; }
        [Rva(0x6f36c30)] set { _Need(0x6f36c30); float x = value.x - _offset.x, y = value.y - _offset.y; if (x * x + y * y <= 1e-5f * 1e-5f) return; _offset = value; _World2D.Redo(this); }
    }
    public Rigidbody2D attachedRigidbody
    {
        [Rva(0x6f36980)] get { _Need(0x6f36980); return _body; }
    }
    public Bounds bounds
    {
        [Rva(0x6f36a10)] get { _Need(0x6f36a10); return _Bounds(); }
    }
    public PhysicsMaterial2D sharedMaterial
    {
        [Rva(0x6f36b50)] get { throw new NoImpl(0x6f36b50); }
        [Rva(0x6f36c70)] set { throw new NoImpl(0x6f36c70); }
    }
    /// <summary>First half of OverlapPoint: fetches the shapes, for asking about many points at once</summary>
    public _Shape _Seen() { _Need(0x6f36940); return _Now(); }
    [Rva(0x6f36940)] public bool OverlapPoint(Vector2 point) { _Need(0x6f36940); var s = _Now(); return s != null && s.Has(point); }
    [Rva(0x6f36880)] public int OverlapCollider(ContactFilter2D contactFilter, List<Collider2D> results) { throw new NoImpl(0x6f36880); }
    [Rva(0x52c1c0)] public Collider2D() { }
}
