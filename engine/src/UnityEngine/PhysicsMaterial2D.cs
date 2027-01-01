using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class PhysicsMaterial2D : Object
{
    public float bounciness
    {
        [Rva(0x6f394d0)] [Visual] set { }
    }
    public float friction
    {
        [Rva(0x6f39520)] [Visual] set { }
    }
    [Rva(0x6f39460)] [Visual] public PhysicsMaterial2D() { }
    [Rva(0x6f39410)] [Visual] public static void Create_Internal(PhysicsMaterial2D scriptMaterial, string name) { }
}
