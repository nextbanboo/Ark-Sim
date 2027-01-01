using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct TSVector2 : IEquatable<TSVector2>
{
    public static TSVector2 zeroVector;
    public static TSVector2 oneVector;
    public static TSVector2 rightVector;
    public static TSVector2 leftVector;
    public static TSVector2 upVector;
    public static TSVector2 downVector;
    public FP x;
    public FP y;

    public static TSVector2 zero
    {
        [Rva(0x6a6c660)] get { throw new NoImpl(0x6a6c660); }
    }
    public static TSVector2 one
    {
        [Rva(0x6a6c540)] get { throw new NoImpl(0x6a6c540); }
    }
    public static TSVector2 right
    {
        [Rva(0x6a6c5a0)] get { throw new NoImpl(0x6a6c5a0); }
    }
    public static TSVector2 left
    {
        [Rva(0x6a6c3d0)] get { throw new NoImpl(0x6a6c3d0); }
    }
    public static TSVector2 up
    {
        [Rva(0x6a6c600)] get { throw new NoImpl(0x6a6c600); }
    }
    public static TSVector2 down
    {
        [Rva(0x6a6c370)] get { throw new NoImpl(0x6a6c370); }
    }
    public FP magnitude
    {
        [Rva(0x6a6c430)] get { throw new NoImpl(0x6a6c430); }
    }
    public TSVector2 normalized
    {
        [Rva(0x6a6c4d0)] get { throw new NoImpl(0x6a6c4d0); }
    }
    [Rva(0x1acb660)] public TSVector2(FP x, FP y) : this() { this.x = x; this.y = y; }
    [Rva(0x6a6c360)] public TSVector2(FP value) : this() { x = value; y = value; }
    [Rva(0x1acb660)] public void Set(FP x, FP y) { this.x = x; this.y = y; }
    [Rva(0x6a698d0)] public Vector2 AsVector2() { throw new NoImpl(0x6a698d0); }
    [Rva(0x6a6c960)] public static implicit operator TSVector2(Vector2 value) { throw new NoImpl(0x6a6c960); }
    [Rva(0x6a6ba60)] public static void Reflect(ref TSVector2 vector, ref TSVector2 normal, out TSVector2 result) { throw new NoImpl(0x6a6ba60); }
    [Rva(0x6a6b9e0)] public static TSVector2 Reflect(TSVector2 vector, TSVector2 normal) { throw new NoImpl(0x6a6b9e0); }
    [Rva(0x6a69580)] public static TSVector2 Add(TSVector2 value1, TSVector2 value2) { throw new NoImpl(0x6a69580); }
    [Rva(0x6a69610)] public static void Add(ref TSVector2 value1, ref TSVector2 value2, out TSVector2 result) { throw new NoImpl(0x6a69610); }
    [Rva(0x6a69ab0)] public static TSVector2 Barycentric(TSVector2 value1, TSVector2 value2, TSVector2 value3, FP amount1, FP amount2) { throw new NoImpl(0x6a69ab0); }
    [Rva(0x6a699c0)] public static void Barycentric(ref TSVector2 value1, ref TSVector2 value2, ref TSVector2 value3, FP amount1, FP amount2, out TSVector2 result) { throw new NoImpl(0x6a699c0); }
    [Rva(0x6a69c80)] public static TSVector2 CatmullRom(TSVector2 value1, TSVector2 value2, TSVector2 value3, TSVector2 value4, FP amount) { throw new NoImpl(0x6a69c80); }
    [Rva(0x6a69b80)] public static void CatmullRom(ref TSVector2 value1, ref TSVector2 value2, ref TSVector2 value3, ref TSVector2 value4, FP amount, out TSVector2 result) { throw new NoImpl(0x6a69b80); }
    [Rva(0x6a6a040)] public static TSVector2 Clamp(TSVector2 value1, TSVector2 min, TSVector2 max) { throw new NoImpl(0x6a6a040); }
    [Rva(0x6a69f80)] public static void Clamp(ref TSVector2 value1, ref TSVector2 min, ref TSVector2 max, out TSVector2 result) { throw new NoImpl(0x6a69f80); }
    [Rva(0x6a6a260)] public static FP Distance(TSVector2 value1, TSVector2 value2) { throw new NoImpl(0x6a6a260); }
    [Rva(0x6a6a300)] public static void Distance(ref TSVector2 value1, ref TSVector2 value2, out FP result) { throw new NoImpl(0x6a6a300); }
    [Rva(0x6a6a1f0)] public static FP DistanceSquared(TSVector2 value1, TSVector2 value2) { throw new NoImpl(0x6a6a1f0); }
    [Rva(0x6a6a0f0)] public static void DistanceSquared(ref TSVector2 value1, ref TSVector2 value2, out FP result) { throw new NoImpl(0x6a6a0f0); }
    [Rva(0x6a6a610)] public static TSVector2 Divide(TSVector2 value1, TSVector2 value2) { throw new NoImpl(0x6a6a610); }
    [Rva(0x6a6a3a0)] public static void Divide(ref TSVector2 value1, ref TSVector2 value2, out TSVector2 result) { throw new NoImpl(0x6a6a3a0); }
    [Rva(0x6a6a520)] public static TSVector2 Divide(TSVector2 value1, FP divider) { throw new NoImpl(0x6a6a520); }
    [Rva(0x6a6a440)] public static void Divide(ref TSVector2 value1, FP divider, out TSVector2 result) { throw new NoImpl(0x6a6a440); }
    [Rva(0x6a6a780)] public static FP Dot(TSVector2 value1, TSVector2 value2) { throw new NoImpl(0x6a6a780); }
    [Rva(0x6a6a6a0)] public static void Dot(ref TSVector2 value1, ref TSVector2 value2, out FP result) { throw new NoImpl(0x6a6a6a0); }
    [Rva(0x6a6a930)] public override bool Equals(object obj) { throw new NoImpl(0x6a6a930); }
    [Rva(0x6a6a860)] public bool Equals(TSVector2 other) { throw new NoImpl(0x6a6a860); }
    [Rva(0x6a6aa40)] public override int GetHashCode() { throw new NoImpl(0x6a6aa40); }
    [Rva(0x6a6ab90)] public static TSVector2 Hermite(TSVector2 value1, TSVector2 tangent1, TSVector2 value2, TSVector2 tangent2, FP amount) { throw new NoImpl(0x6a6ab90); }
    [Rva(0x6a6aaa0)] public static void Hermite(ref TSVector2 value1, ref TSVector2 tangent1, ref TSVector2 value2, ref TSVector2 tangent2, FP amount, out TSVector2 result) { throw new NoImpl(0x6a6aaa0); }
    [Rva(0x6a69d60)] public static TSVector2 ClampMagnitude(TSVector2 vector, FP maxLength) { throw new NoImpl(0x6a69d60); }
    [Rva(0x6a6ac90)] public FP LengthSquared() { throw new NoImpl(0x6a6ac90); }
    [Rva(0x6a6ae60)] public static TSVector2 Lerp(TSVector2 value1, TSVector2 value2, FP amount) { throw new NoImpl(0x6a6ae60); }
    [Rva(0x6a6ad00)] public static TSVector2 LerpUnclamped(TSVector2 value1, TSVector2 value2, FP amount) { throw new NoImpl(0x6a6ad00); }
    [Rva(0x6a6adb0)] public static void LerpUnclamped(ref TSVector2 value1, ref TSVector2 value2, FP amount, out TSVector2 result) { throw new NoImpl(0x6a6adb0); }
    [Rva(0x6a6b050)] public static TSVector2 Max(TSVector2 value1, TSVector2 value2) { throw new NoImpl(0x6a6b050); }
    [Rva(0x6a6af50)] public static void Max(ref TSVector2 value1, ref TSVector2 value2, out TSVector2 result) { throw new NoImpl(0x6a6af50); }
    [Rva(0x6a6b250)] public static TSVector2 Min(TSVector2 value1, TSVector2 value2) { throw new NoImpl(0x6a6b250); }
    [Rva(0x6a6b150)] public static void Min(ref TSVector2 value1, ref TSVector2 value2, out TSVector2 result) { throw new NoImpl(0x6a6b150); }
    [Rva(0x6a6bc40)] public void Scale(TSVector2 other) { throw new NoImpl(0x6a6bc40); }
    [Rva(0x6a6bd20)] public static TSVector2 Scale(TSVector2 value1, TSVector2 value2) { throw new NoImpl(0x6a6bd20); }
    [Rva(0x6a6b430)] public static TSVector2 Multiply(TSVector2 value1, TSVector2 value2) { throw new NoImpl(0x6a6b430); }
    [Rva(0x6a6b600)] public static TSVector2 Multiply(TSVector2 value1, FP scaleFactor) { throw new NoImpl(0x6a6b600); }
    [Rva(0x6a6b350)] public static void Multiply(ref TSVector2 value1, FP scaleFactor, out TSVector2 result) { throw new NoImpl(0x6a6b350); }
    [Rva(0x6a6b520)] public static void Multiply(ref TSVector2 value1, ref TSVector2 value2, out TSVector2 result) { throw new NoImpl(0x6a6b520); }
    [Rva(0x6a6b760)] public static TSVector2 Negate(TSVector2 value) { throw new NoImpl(0x6a6b760); }
    [Rva(0x6a6b6e0)] public static void Negate(ref TSVector2 value, out TSVector2 result) { throw new NoImpl(0x6a6b6e0); }
    [Rva(0x6a6b990)] public void Normalize() { throw new NoImpl(0x6a6b990); }
    [Rva(0x6a6b920)] public static TSVector2 Normalize(TSVector2 value) { throw new NoImpl(0x6a6b920); }
    [Rva(0x6a6b7e0)] public static void Normalize(ref TSVector2 value, out TSVector2 result) { throw new NoImpl(0x6a6b7e0); }
    [Rva(0x6a6bec0)] public static TSVector2 SmoothStep(TSVector2 value1, TSVector2 value2, FP amount) { throw new NoImpl(0x6a6bec0); }
    [Rva(0x6a6be10)] public static void SmoothStep(ref TSVector2 value1, ref TSVector2 value2, FP amount, out TSVector2 result) { throw new NoImpl(0x6a6be10); }
    [Rva(0x6a6c000)] public static TSVector2 Subtract(TSVector2 value1, TSVector2 value2) { throw new NoImpl(0x6a6c000); }
    [Rva(0x6a6bf70)] public static void Subtract(ref TSVector2 value1, ref TSVector2 value2, out TSVector2 result) { throw new NoImpl(0x6a6bf70); }
    [Rva(0x6a696a0)] public static FP Angle(TSVector2 a, TSVector2 b) { throw new NoImpl(0x6a696a0); }
    [Rva(0x6a6c1c0)] public TSVector3 ToTSVector() { throw new NoImpl(0x6a6c1c0); }
    [Rva(0x6a6c080)] public override string ToString() { throw new NoImpl(0x6a6c080); }
    [Rva(0x6a6cde0)] public static TSVector2 operator -(TSVector2 value) { throw new NoImpl(0x6a6cde0); }
    [Rva(0x6a6c8d0)] public static bool operator ==(TSVector2 value1, TSVector2 value2) { throw new NoImpl(0x6a6c8d0); }
    [Rva(0x6a6c9e0)] public static bool operator !=(TSVector2 value1, TSVector2 value2) { throw new NoImpl(0x6a6c9e0); }
    [Rva(0x6a6c6c0)] public static TSVector2 operator +(TSVector2 value1, TSVector2 value2) { throw new NoImpl(0x6a6c6c0); }
    [Rva(0x6a6cd60)] public static TSVector2 operator -(TSVector2 value1, TSVector2 value2) { throw new NoImpl(0x6a6cd60); }
    [Rva(0x6a6cc30)] public static FP operator *(TSVector2 value1, TSVector2 value2) { throw new NoImpl(0x6a6cc30); }
    [Rva(0x6a6cb50)] public static TSVector2 operator *(TSVector2 value, FP scaleFactor) { throw new NoImpl(0x6a6cb50); }
    [Rva(0x6a6ca70)] public static TSVector2 operator *(FP scaleFactor, TSVector2 value) { throw new NoImpl(0x6a6ca70); }
    [Rva(0x6a6c750)] public static TSVector2 operator /(TSVector2 value1, TSVector2 value2) { throw new NoImpl(0x6a6c750); }
    [Rva(0x6a6c7e0)] public static TSVector2 operator /(TSVector2 value1, FP divider) { throw new NoImpl(0x6a6c7e0); }
    static TSVector2() { } // .cctor 0x6a6c230: static data is imported from original memory
}
