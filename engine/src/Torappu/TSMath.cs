using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public sealed partial class TSMath
{
    public static FP Pi;
    public static FP PiOver2;
    public static FP Epsilon;
    public static FP Deg2Rad;
    public static FP Rad2Deg;

    [Rva(0x6a5e0b0)] public static FP Sqrt(FP number) { throw new NoImpl(0x6a5e0b0); }
    [Rva(0x6a5ddb0)] public static FP Max(FP val1, FP val2) { return val1 <= val2 ? val2 : val1; }
    [Rva(0x6a5de90)] public static FP Min(FP val1, FP val2) { return val2 <= val1 ? val2 : val1; }
    [Rva(0x6a5de10)] public static FP Max(FP val1, FP val2, FP val3) { throw new NoImpl(0x6a5de10); }
    [Rva(0x6a5d940)] public static FP Clamp(FP value, FP min, FP max) { if (value <= max) max=value; return max < min ? min : max; }
    [Rva(0x6a5d400)] public static void Absolute(ref TSMatrix matrix, out TSMatrix result) { throw new NoImpl(0x6a5d400); }
    [Rva(0x6a5dfa0)] public static FP Sin(FP value) { throw new NoImpl(0x6a5dfa0); }
    [Rva(0x6a5d9c0)] public static FP Cos(FP value) { throw new NoImpl(0x6a5d9c0); }
    [Rva(0x6a5e100)] public static FP Tan(FP value) { throw new NoImpl(0x6a5e100); }
    [Rva(0x6a5d530)] public static FP Asin(FP value) { throw new NoImpl(0x6a5d530); }
    [Rva(0x6a5d4e0)] public static FP Acos(FP value) { throw new NoImpl(0x6a5d4e0); }
    [Rva(0x6a5d5e0)] public static FP Atan(FP value) { throw new NoImpl(0x6a5d5e0); }
    [Rva(0x6a5d580)] public static FP Atan2(FP y, FP x) { throw new NoImpl(0x6a5d580); }
    [Rva(0x6a5da70)] public static FP Floor(FP value) { return FP.Floor(value); }
    [Rva(0x154b7d0)] public static FP Ceiling(FP value) { return value; }
    [Rva(0x6a5def0)] public static FP Round(FP value) { throw new NoImpl(0x6a5def0); }
    [Rva(0x6a5df40)] public static int Sign(FP value) { throw new NoImpl(0x6a5df40); }
    [Rva(0x6a5d3b0)] public static FP Abs(FP value) { return FP.Abs(value); }
    [Rva(0x6a5d670)] public static FP Barycentric(FP value1, FP value2, FP value3, FP amount1, FP amount2) { throw new NoImpl(0x6a5d670); }
    [Rva(0x6a5d750)] public static FP CatmullRom(FP value1, FP value2, FP value3, FP value4, FP amount) { throw new NoImpl(0x6a5d750); }
    [Rva(0x6a5da10)] public static FP Distance(FP value1, FP value2) { throw new NoImpl(0x6a5da10); }
    [Rva(0x6a5dac0)] public static FP Hermite(FP value1, FP tangent1, FP value2, FP tangent2, FP amount) { throw new NoImpl(0x6a5dac0); }
    [Rva(0x6a5dd20)] public static FP Lerp(FP value1, FP value2, FP amount) { return value1 + (value2-value1)*amount; }
    [Rva(0x6a5dff0)] public static FP SmoothStep(FP value1, FP value2, FP amount) { throw new NoImpl(0x6a5dff0); }
    [Rva(0x52acc0)] public TSMath() { }
    static TSMath() { } // .cctor 0x6a5e150: static data is imported from original memory
}
