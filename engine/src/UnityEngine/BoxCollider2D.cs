using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class BoxCollider2D : Collider2D
{
    public Vector2 size
    {
        [Rva(0x6f36560)] get { _Need(0x6f36560); return _size; }
        [Rva(0x6f36600)] set { _Need(0x6f36600); float x = value.x - _size.x, y = value.y - _size.y; if (x * x + y * y <= 1e-5f * 1e-5f) return; _size = new Vector2 { x = value.x > 0.0001f ? value.x : 0.0001f, y = value.y > 0.0001f ? value.y : 0.0001f }; _World2D.Redo(this); }
    }
    protected BoxCollider2D() { } // Placeholder: for subclasses and for loading snapshots
}
