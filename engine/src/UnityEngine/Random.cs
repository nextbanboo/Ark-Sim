using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public static partial class Random
{
    public static float value
    {
        [Rva(0x6ec5c00)] get { return _Unit(0x6ec5c00); }
    }
    [Rva(0x6ec5bb0)] public static float Range(float minInclusive, float maxInclusive) { float u = _Unit(0x6ec5bb0), v = 1f - u; return v * maxInclusive + u * minInclusive; }
    [Rva(0x6ec5b70)] public static int Range(int minInclusive, int maxExclusive) { return _Int(minInclusive, maxExclusive); }
    [Rva(0x6ec5b70)] public static int RandomRangeInt(int minInclusive, int maxExclusive) { return _Int(minInclusive, maxExclusive); }
}
