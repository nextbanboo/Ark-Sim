using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.TPhysic2D;

public partial struct TAABB
{
    public static TAABB DEFAULT;
    public static TAABB CHAR_COMMON_AABB;
    public static TAABB ENEMY_COMMON_AABB;
    public Vector2 lowerBound;
    public Vector2 upperBound;

    [Rva(0xbc0d10)] public static TAABB GetSquareAABB(Vector2 center, float size) { throw new NoImpl(0xbc0d10); }
    [Rva(0xbc0cc0)] public Vector2 GetCenter() { throw new NoImpl(0xbc0cc0); }
    [Rva(0xbc0cf0)] public float GetPerimeter() { float d = (upperBound.y - lowerBound.y) + (upperBound.x - lowerBound.x); return d + d; }
    [Rva(0xbc0b60)] public void Combine(ref TAABB aabb) { throw new NoImpl(0xbc0b60); }
    [Rva(0xbc0a40)] public void Combine(ref TAABB aabb1, ref TAABB aabT) { lowerBound = MathUtil.Min(aabb1.lowerBound, aabT.lowerBound); upperBound = MathUtil.Max(aabb1.upperBound, aabT.upperBound); }
    [Rva(0xbc0d50)] public void SetPosition(Vector2 position) { throw new NoImpl(0xbc0d50); }
    [Rva(0xbc0c70)] public bool Contains(ref TAABB aabb) { return lowerBound.x <= aabb.lowerBound.x && lowerBound.y <= aabb.lowerBound.y && aabb.upperBound.x <= upperBound.x && aabb.upperBound.y <= upperBound.y; }
    static TAABB() { } // .cctor 0xbc0d90: static data is imported from original memory
}
