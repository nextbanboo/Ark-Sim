using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct GradientColorKey
{
    public Color color;
    public float time;

    [Rva(0x6ebe2a0)] [Visual] public GradientColorKey(Color col, float time) : this() { }
}
