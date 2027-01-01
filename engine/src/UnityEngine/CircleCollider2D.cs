using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class CircleCollider2D : Collider2D
{
    public float radius
    {
        [Rva(0x6f367f0)] get { _Need(0x6f367f0); return _radius; }
        [Rva(0x6f36830)] set { _Need(0x6f36830); if (Math.Abs(_radius - value) <= 1e-6f) return; _radius = 0.0001f > value ? 0.0001f : Math.Min(1000000f, value); if (_fix != null) _World2D.Redo(this); }
    }
    protected CircleCollider2D() { } // Placeholder: for subclasses and for loading snapshots
}
