using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct TSVector3
{
    public static FP ZeroEpsilonSq;
    public static TSVector3 InternalZero;
    public static TSVector3 Arbitrary;
    public FP x;
    public FP y;
    public FP z;
    public static TSVector3 zero;
    public static TSVector3 left;
    public static TSVector3 right;
    public static TSVector3 up;
    public static TSVector3 down;
    public static TSVector3 back;
    public static TSVector3 forward;
    public static TSVector3 one;
    public static TSVector3 MinValue;
    public static TSVector3 MaxValue;

    public FP sqrMagnitude
    {
        [Rva(0x6a70260)] get { throw new NoImpl(0x6a70260); }
    }
    public FP magnitude
    {
        [Rva(0x6a700a0)] get { throw new NoImpl(0x6a700a0); }
    }
    public TSVector3 normalized
    {
        [Rva(0x6a701c0)] get { throw new NoImpl(0x6a701c0); }
    }
    static TSVector3() { } // .cctor 0x6a6fb40: static data is imported from original memory
    [Rva(0x6a6ce60)] public static TSVector3 Abs(TSVector3 other) { throw new NoImpl(0x6a6ce60); }
    [Rva(0x6a6d250)] public static TSVector3 ClampMagnitude(TSVector3 vector, FP maxLength) { throw new NoImpl(0x6a6d250); }
    [Rva(0x6a70010)] public TSVector3(int x, int y, int z) : this() { throw new NoImpl(0x6a70010); }
    [Rva(0x6150100)] public TSVector3(FP x, FP y, FP z) : this() { throw new NoImpl(0x6150100); }
    [Rva(0x6a6ecf0)] public void Scale(TSVector3 other) { throw new NoImpl(0x6a6ecf0); }
    [Rva(0x6150100)] public void Set(FP x, FP y, FP z) { throw new NoImpl(0x6150100); }
    [Rva(0x6a70090)] public TSVector3(FP xyz) : this() { throw new NoImpl(0x6a70090); }
    [Rva(0x6a6de70)] public static TSVector3 Lerp(TSVector3 from, TSVector3 to, FP percent) { throw new NoImpl(0x6a6de70); }
    [Rva(0x6a6f120)] public override string ToString() { throw new NoImpl(0x6a6f120); }
    [Rva(0x6a6dbc0)] public override bool Equals(object obj) { throw new NoImpl(0x6a6dbc0); }
    [Rva(0x6a6ee40)] public static TSVector3 Scale(TSVector3 vecA, TSVector3 vecB) { throw new NoImpl(0x6a6ee40); }
    [Rva(0x6a70480)] public static bool operator ==(TSVector3 value1, TSVector3 value2) { throw new NoImpl(0x6a70480); }
    [Rva(0x6a70590)] public static bool operator !=(TSVector3 value1, TSVector3 value2) { throw new NoImpl(0x6a70590); }
    [Rva(0x6a6e3f0)] public static TSVector3 Min(TSVector3 value1, TSVector3 value2) { throw new NoImpl(0x6a6e3f0); }
    [Rva(0x6a6e310)] public static void Min(ref TSVector3 value1, ref TSVector3 value2, out TSVector3 result) { throw new NoImpl(0x6a6e310); }
    [Rva(0x6a6e120)] public static TSVector3 Max(TSVector3 value1, TSVector3 value2) { throw new NoImpl(0x6a6e120); }
    [Rva(0x6a6d710)] public static FP Distance(TSVector3 v1, TSVector3 v2) { throw new NoImpl(0x6a6d710); }
    [Rva(0x6a6e230)] public static void Max(ref TSVector3 value1, ref TSVector3 value2, out TSVector3 result) { throw new NoImpl(0x6a6e230); }
    [Rva(0x6a6e090)] public void MakeZero() { throw new NoImpl(0x6a6e090); }
    [Rva(0x6a6dde0)] public bool IsZero() { throw new NoImpl(0x6a6dde0); }
    [Rva(0x6a6dd50)] public bool IsNearlyZero() { throw new NoImpl(0x6a6dd50); }
    [Rva(0x6a6f6d0)] public static TSVector3 Transform(TSVector3 position, TSMatrix matrix) { throw new NoImpl(0x6a6f6d0); }
    [Rva(0x6a6f2e0)] public static void Transform(ref TSVector3 position, ref TSMatrix matrix, out TSVector3 result) { throw new NoImpl(0x6a6f2e0); }
    [Rva(0x6a6f750)] public static void TransposedTransform(ref TSVector3 position, ref TSMatrix matrix, out TSVector3 result) { throw new NoImpl(0x6a6f750); }
    [Rva(0x6a6da40)] public static FP Dot(TSVector3 vector1, TSVector3 vector2) { throw new NoImpl(0x6a6da40); }
    [Rva(0x6a6daa0)] public static FP Dot(ref TSVector3 vector1, ref TSVector3 vector2) { throw new NoImpl(0x6a6daa0); }
    [Rva(0x6a6cf30)] public static TSVector3 Add(TSVector3 value1, TSVector3 value2) { throw new NoImpl(0x6a6cf30); }
    [Rva(0x6a6cfb0)] public static void Add(ref TSVector3 value1, ref TSVector3 value2, out TSVector3 result) { throw new NoImpl(0x6a6cfb0); }
    [Rva(0x6a6d920)] public static TSVector3 Divide(TSVector3 value1, FP scaleFactor) { throw new NoImpl(0x6a6d920); }
    [Rva(0x6a6d9a0)] public static void Divide(ref TSVector3 value1, FP scaleFactor, out TSVector3 result) { throw new NoImpl(0x6a6d9a0); }
    [Rva(0x6a6efd0)] public static TSVector3 Subtract(TSVector3 value1, TSVector3 value2) { throw new NoImpl(0x6a6efd0); }
    [Rva(0x6a6f050)] public static void Subtract(ref TSVector3 value1, ref TSVector3 value2, out TSVector3 result) { throw new NoImpl(0x6a6f050); }
    [Rva(0x6a6d420)] public static TSVector3 Cross(TSVector3 vector1, TSVector3 vector2) { throw new NoImpl(0x6a6d420); }
    [Rva(0x6a6d4a0)] public static void Cross(ref TSVector3 vector1, ref TSVector3 vector2, out TSVector3 result) { throw new NoImpl(0x6a6d4a0); }
    [Rva(0x6a6dcd0)] public override int GetHashCode() { throw new NoImpl(0x6a6dcd0); }
    [Rva(0x6a6e770)] public void Negate() { throw new NoImpl(0x6a6e770); }
    [Rva(0x6a6e690)] public static TSVector3 Negate(TSVector3 value) { throw new NoImpl(0x6a6e690); }
    [Rva(0x6a6e7f0)] public static void Negate(ref TSVector3 value, out TSVector3 result) { throw new NoImpl(0x6a6e7f0); }
    [Rva(0x6a6e890)] public static TSVector3 Normalize(TSVector3 value) { throw new NoImpl(0x6a6e890); }
    [Rva(0x6a6e900)] public void Normalize() { throw new NoImpl(0x6a6e900); }
    [Rva(0x6a6eb00)] public static void Normalize(ref TSVector3 value, out TSVector3 result) { throw new NoImpl(0x6a6eb00); }
    [Rva(0x6a6f0f0)] public static void Swap(ref TSVector3 vector1, ref TSVector3 vector2) { throw new NoImpl(0x6a6f0f0); }
    [Rva(0x6a6e610)] public static TSVector3 Multiply(TSVector3 value1, FP scaleFactor) { throw new NoImpl(0x6a6e610); }
    [Rva(0x6a6e500)] public static void Multiply(ref TSVector3 value1, FP scaleFactor, out TSVector3 result) { throw new NoImpl(0x6a6e500); }
    [Rva(0x6a706a0)] public static TSVector3 operator %(TSVector3 value1, TSVector3 value2) { throw new NoImpl(0x6a706a0); }
    [Rva(0x6a70720)] public static FP operator *(TSVector3 value1, TSVector3 value2) { throw new NoImpl(0x6a70720); }
    [Rva(0x6a70800)] public static TSVector3 operator *(TSVector3 value1, FP value2) { throw new NoImpl(0x6a70800); }
    [Rva(0x6a70780)] public static TSVector3 operator *(FP value1, TSVector3 value2) { throw new NoImpl(0x6a70780); }
    [Rva(0x6a70880)] public static TSVector3 operator -(TSVector3 value1, TSVector3 value2) { throw new NoImpl(0x6a70880); }
    [Rva(0x6a70380)] public static TSVector3 operator +(TSVector3 value1, TSVector3 value2) { throw new NoImpl(0x6a70380); }
    [Rva(0x6a70400)] public static TSVector3 operator /(TSVector3 value1, FP value2) { throw new NoImpl(0x6a70400); }
    [Rva(0x6a6d050)] public static FP Angle(TSVector3 a, TSVector3 b) { throw new NoImpl(0x6a6d050); }
    [Rva(0x6a6f2c0)] public TSVector2 ToTSVector2() { throw new NoImpl(0x6a6f2c0); }
}
