using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.TPhysic2D;

public partial struct TCircle
{
    public static TCircle BLOCK_CIRCLE;
    public static TCircle BLOCK_LARGE_CIRCLE;
    public Vector2 center;
    public float radius;

    static TCircle() { } // .cctor 0xbc0e80: static data is imported from original memory
}
