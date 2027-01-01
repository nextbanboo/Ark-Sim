using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct FP : IEquatable<FP>, IComparable<FP>
{
    public long _serializedValue;
    public const long MAX_VALUE = 9223372036854775807;
    public const long MIN_VALUE = -9223372036854775808;
    public const int NUM_BITS = 64;
    public const int FRACTIONAL_PLACES = 32;
    public const long ONE = 4294967296;
    public const long TEN = 42949672960;
    public const long HALF = 2147483648;
    public const long PI_TIMES_2 = 26986075409;
    public const long PI = 13493037704;
    public const long PI_OVER_2 = 6746518852;
    public const int LUT_SIZE = 205887;
    public static decimal Precision;
    public static FP MaxValue;
    public static FP MinValue;
    public static FP One;
    public static FP Ten;
    public static FP Half;
    public static FP Zero;
    public static FP PositiveInfinity;
    public static FP NegativeInfinity;
    public static FP NaN;
    public static FP EN1;
    public static FP EN2;
    public static FP EN3;
    public static FP EN4;
    public static FP EN5;
    public static FP EN6;
    public static FP EN7;
    public static FP EN8;
    public static FP Epsilon;
    public static FP Pi;
    public static FP PiOver2;
    public static FP PiTimes2;
    public static FP PiInv;
    public static FP PiOver2Inv;
    public static FP Deg2Rad;
    public static FP Rad2Deg;
    public static FP LutInterval;
    public static long[] AcosLut;
    public static long[] SinLut;
    public static long[] TanLut;

    public long RawValue
    {
        [Rva(0x706310)] get { throw new NoImpl(0x706310); }
    }
    [Rva(0x6a5afe0)] public static int Sign(FP value) { throw new NoImpl(0x6a5afe0); }
    [Rva(0x6a59070)] public static FP Abs(FP value) { long a = value._serializedValue; return a == long.MinValue ? MaxValue : new FP(Math.Abs(a)); }
    [Rva(0x6a59cf0)] public static FP FastAbs(FP value) { throw new NoImpl(0x6a59cf0); }
    [Rva(0x6a5a080)] public static FP Floor(FP value) { return new FP(value._serializedValue & ~0xffffffffL); }
    [Rva(0x6a59ac0)] public static FP Ceiling(FP value) { throw new NoImpl(0x6a59ac0); }
    [Rva(0x6a5af30)] public static FP Round(FP value) { long r = value._serializedValue; uint frac = (uint)r; long low = r & ~0xffffffffL; return new FP(unchecked(low + (frac > 0x80000000U || (frac == 0x80000000U && (low & ONE) != 0) ? One._serializedValue : 0))); }
    [Rva(0x48d1350)] public static FP operator +(FP x, FP y) { return new FP(unchecked(x._serializedValue + y._serializedValue)); }
    [Rva(0x6a5acf0)] public static FP OverflowAdd(FP x, FP y) { throw new NoImpl(0x6a5acf0); }
    [Rva(0x48d1350)] public static FP FastAdd(FP x, FP y) { return new FP(unchecked(x._serializedValue + y._serializedValue)); }
    [Rva(0x6a5a070)] public static FP operator -(FP x, FP y) { return new FP(unchecked(x._serializedValue - y._serializedValue)); }
    [Rva(0x6a5aef0)] public static FP OverflowSub(FP x, FP y) { throw new NoImpl(0x6a5aef0); }
    [Rva(0x6a5a070)] public static FP FastSub(FP x, FP y) { return new FP(unchecked(x._serializedValue - y._serializedValue)); }
    [Rva(0x6a59380)] public static long AddOverflowHelper(long x, long y, ref bool overflow) { throw new NoImpl(0x6a59380); }
    [Rva(0x6a59ed0)] public static FP operator *(FP x, FP y) { long a = x._serializedValue, b = y._serializedValue; return new FP(unchecked(b * (a >> 32) + (long)(((ulong)(uint)a * (uint)b) >> 32) + (b >> 32) * (long)(uint)a)); }
    [Rva(0x6a5ad30)] public static FP OverflowMul(FP x, FP y) { throw new NoImpl(0x6a5ad30); }
    [Rva(0x6a59ed0)] public static FP FastMul(FP x, FP y) { long a = x._serializedValue, b = y._serializedValue; return new FP(unchecked(b * (a >> 32) + (long)(((ulong)(uint)a * (uint)b) >> 32) + (b >> 32) * (long)(uint)a)); }
    [Rva(0x6a59c30)] public static int CountLeadingZeroes(ulong x) { throw new NoImpl(0x6a59c30); }
    [Rva(0x6a5bd90)] public static FP operator /(FP x, FP y) { long a = x._serializedValue, b = y._serializedValue;
        if (b == 0) return new FP(-ONE);
        ulong rem = (ulong)(a < 0 ? unchecked(-a) : a), div = (ulong)(b < 0 ? unchecked(-b) : b);
        ulong q = 0; int pos = 33;
        while ((div & 15) == 0 && pos >= 4) { div >>= 4; pos -= 4; }
        while (rem != 0 && pos >= 0) {
            int shift = Math.Min(System.Numerics.BitOperations.LeadingZeroCount(rem), pos); rem <<= shift; pos -= shift;
            ulong part = rem / div; q = unchecked(q + (part << pos));
            if ((part & ~(ulong.MaxValue >> pos)) != 0) return (a ^ b) < 0 ? MinValue : MaxValue;
            rem = (rem % div) << 1; pos--;
        }
        long rounded = (long)(unchecked(q + 1) >> 1); return new FP((a ^ b) < 0 ? -rounded : rounded); }
    [Rva(0x6a5c160)] public static FP operator %(FP x, FP y) { throw new NoImpl(0x6a5c160); }
    [Rva(0x6a59ec0)] public static FP FastMod(FP x, FP y) { throw new NoImpl(0x6a59ec0); }
    [Rva(0x6a5c1a0)] public static FP operator -(FP x) { return x._serializedValue == long.MinValue ? MaxValue : new FP(-x._serializedValue); }
    [Rva(0x48d13a0)] public static bool operator ==(FP x, FP y) { return x._serializedValue == y._serializedValue; }
    [Rva(0x6234c40)] public static bool operator !=(FP x, FP y) { return x._serializedValue != y._serializedValue; }
    [Rva(0x6234c30)] public static bool operator >(FP x, FP y) { return x._serializedValue > y._serializedValue; }
    [Rva(0x6234c60)] public static bool operator <(FP x, FP y) { return x._serializedValue < y._serializedValue; }
    [Rva(0x6234c20)] public static bool operator >=(FP x, FP y) { return x._serializedValue >= y._serializedValue; }
    [Rva(0x6234c50)] public static bool operator <=(FP x, FP y) { return x._serializedValue <= y._serializedValue; }
    [Rva(0x6a5b260)] public static FP Sqrt(FP x) { throw new NoImpl(0x6a5b260); }
    [Rva(0x6a5b000)] public static FP Sin(FP x) { throw new NoImpl(0x6a5b000); }
    [Rva(0x6a59f00)] public static FP FastSin(FP x) { throw new NoImpl(0x6a59f00); }
    [Rva(0x6a59b30)] public static long ClampSinValue(long angle, out bool flipHorizontal, out bool flipVertical) { throw new NoImpl(0x6a59b30); }
    [Rva(0x6a59bc0)] public static FP Cos(FP x) { throw new NoImpl(0x6a59bc0); }
    [Rva(0x6a59d00)] public static FP FastCos(FP x) { throw new NoImpl(0x6a59d00); }
    [Rva(0x6a5b3a0)] public static FP Tan(FP x) { throw new NoImpl(0x6a5b3a0); }
    [Rva(0x6a59a60)] public static FP Atan(FP y) { throw new NoImpl(0x6a59a60); }
    [Rva(0x6a59600)] public static FP Atan2(FP y, FP x) { throw new NoImpl(0x6a59600); }
    [Rva(0x6a59580)] public static FP Asin(FP value) { throw new NoImpl(0x6a59580); }
    [Rva(0x6a590f0)] public static FP Acos(FP value) { throw new NoImpl(0x6a590f0); }
    [Rva(0x6a5c140)] public static implicit operator FP(long value) { return new FP(value << 32); }
    [Rva(0x6a5bf70)] public static explicit operator long(FP value) { return value._serializedValue >> 32; }
    [Rva(0x6a5c130)] public static implicit operator FP(float value) { return new FP(unchecked((long)(value * 4294967296f))); }
    [Rva(0x6a5c040)] public static explicit operator float(FP value) { return (float)value._serializedValue * 2.3283064e-10f; }
    [Rva(0x6a5c150)] public static implicit operator FP(double value) { return new FP(unchecked((long)(value * 4294967296d))); }
    [Rva(0x6a5bf80)] public static explicit operator double(FP value) { throw new NoImpl(0x6a5bf80); }
    [Rva(0x6a5bfa0)] public static explicit operator FP(decimal value) { throw new NoImpl(0x6a5bfa0); }
    [Rva(0x6a5c120)] public static implicit operator FP(int value) { return new FP((long)value << 32); }
    [Rva(0x6a5c060)] public static explicit operator decimal(FP value) { throw new NoImpl(0x6a5c060); }
    [Rva(0x6a59480)] public float AsFloat() { return (float)_serializedValue * 2.3283064365386963e-10f; }
    [Rva(0x6a594e0)] public int AsInt() { return (int)(_serializedValue >> 32); }
    [Rva(0x6a59530)] public long AsLong() { throw new NoImpl(0x6a59530); }
    [Rva(0x6a59420)] public double AsDouble() { throw new NoImpl(0x6a59420); }
    [Rva(0x6a593b0)] public decimal AsDecimal() { throw new NoImpl(0x6a593b0); }
    [Rva(0x6a5b560)] public static float ToFloat(FP value) { throw new NoImpl(0x6a5b560); }
    [Rva(0x6a5b5b0)] public static int ToInt(FP value) { throw new NoImpl(0x6a5b5b0); }
    [Rva(0x6a5a090)] public static FP FromFloat(float value) { return new FP(unchecked((long)(value * 4294967296f))); }
    [Rva(0x6a5ac10)] public static bool IsInfinity(FP value) { throw new NoImpl(0x6a5ac10); }
    [Rva(0x6a5ac90)] public static bool IsNaN(FP value) { throw new NoImpl(0x6a5ac90); }
    [Rva(0x6a59c60)] public override bool Equals(object obj) { throw new NoImpl(0x6a59c60); }
    [Rva(0x6a5ac00)] public override int GetHashCode() { throw new NoImpl(0x6a5ac00); }
    [Rva(0x4c94b70)] public bool Equals(FP other) { throw new NoImpl(0x4c94b70); }
    [Rva(0x6a59bb0)] public int CompareTo(FP other) { return _serializedValue < other._serializedValue ? -1 : _serializedValue > other._serializedValue ? 1 : 0; }
    [Rva(0x6a5b600)] public override string ToString() { throw new NoImpl(0x6a5b600); }
    [Rva(0x154b7d0)] public static FP FromRaw(long rawValue) { return new FP(rawValue); }
    [Rva(0x6a5a0f0)] public static void GenerateAcosLut() { throw new NoImpl(0x6a5a0f0); }
    [Rva(0x6a5a400)] public static void GenerateSinLut() { throw new NoImpl(0x6a5a400); }
    [Rva(0x6a5a750)] public static void GenerateTanLut() { throw new NoImpl(0x6a5a750); }
    [Rva(0x691d50)] public FP(long rawValue) : this() { _serializedValue = rawValue; }
    [Rva(0x6a5bd80)] public FP(int value) : this() { throw new NoImpl(0x6a5bd80); }
    static FP() { } // .cctor 0x6a5b670: static data is imported from original memory
}
