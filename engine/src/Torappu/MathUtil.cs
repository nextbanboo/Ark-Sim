using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class MathUtil
{
    public static FP FP_LARGE_EPS;
    public static FP FP_HUGE_EPS;
    public static Func<FP, FP, bool> s_ltFunc;
    public static Func<FP, FP, bool> s_leFunc;
    public static Func<FP, FP, bool> s_gtFunc;
    public static Func<FP, FP, bool> s_geFunc;
    public static Func<FP, FP, bool> s_equalsFunc;
    public const float LARGE_EPS = 9.99999975e-06f;
    public const float HUGE_EPS = 0.00999999978f;
    public const double SIN30 = 0.5d;
    public const double COS30 = 0.86602539999999995d;
    public const double SQRT2 = 1.4142135600000001d;

    [Rva(0x6a42ec0)] public static bool GT(FP a, FP b) { return b + FP_LARGE_EPS < a; }
    [Rva(0x6a44720)] public static bool RELATIVE_GT(FP a, FP b) { throw new NoImpl(0x6a44720); }
    [Rva(0x6a42e00)] public static bool GE(FP a, FP b) { return b - FP_LARGE_EPS < a; }
    [Rva(0x6a43a10)] public static bool LT(FP a, FP b) { return a < b - FP_LARGE_EPS; }
    [Rva(0x6a43960)] public static bool LE(FP a, FP b) { return a < b + FP_LARGE_EPS; }
    [Rva(0x6a45090)] public static FP Square(FP val) { throw new NoImpl(0x6a45090); }
    [Rva(0x6a43fe0)] public static FP ModOne(FP val) { throw new NoImpl(0x6a43fe0); }
    [Rva(0x6a43ae0)] public static FP Lerp(FP a, FP b, FP t) { throw new NoImpl(0x6a43ae0); }
    [Rva(0x6a43360)] public static FP InverseLerp(FP a, FP b, FP value) { return a == b ? new FP(0L) : (value-a)/(b-a); }
    [Rva(0x6a448f0)] public static int RoundToInt(FP value) { return FP.Round(value).AsInt(); }
    [Rva(0x6a42ca0)] public static int FloorToInt(FP value) { return FP.Floor(value).AsInt(); }
    [Rva(0x6a41de0)] public static int CeilToInt(FP value) { throw new NoImpl(0x6a41de0); }
    [Rva(0x6a449a0)] public static FP Round(FP value, int decimalCnt) { throw new NoImpl(0x6a449a0); }
    [Rva(0x6a42d10)] public static FP Floor(FP value, int decimalCnt) { throw new NoImpl(0x6a42d10); }
    [Rva(0x6a41e60)] public static FP Ceil(FP value, int decimalCnt) { throw new NoImpl(0x6a41e60); }
    [Rva(0x6a43680)] public static bool IsZero(FP value) { return TSMath.Abs(value) < FP_LARGE_EPS; }
    [Rva(0x6a43600)] public static bool IsZero(TSVector2 pos) { throw new NoImpl(0x6a43600); }
    [Rva(0x6a42950)] public static bool Equals(FP a, FP b) { return TSMath.Abs(a-b) < FP_LARGE_EPS; }
    [Rva(0x6a44b40)] public static bool Similar(FP a, FP b) { throw new NoImpl(0x6a44b40); }
    [Rva(0x6a44a90)] public static bool SimilarButInSmallDiff(FP a, FP b, FP diff) { throw new NoImpl(0x6a44a90); }
    [Rva(0x6a41bb0)] public static bool Between(FP a, FP min, FP max) { return a>min-FP_LARGE_EPS&&a<max+FP_LARGE_EPS; }
    [Rva(0x6a435a0)] public static bool IsInOneFrame(FP v, FP oneFrameDuration) { throw new NoImpl(0x6a435a0); }
    [Rva(0x6a43470)] public static bool IsInHalfFrame(FP v) { return LT(v,GlobalConsts.HALF_FIXED_DELTA_TIME_FP); }
    [Rva(0x6a42070)] public static FP Clamp01(FP value) { return Clamp(value, FP.Zero, FP.One); }
    [Rva(0x6a42140)] public static FP Clamp(FP value, FP min, FP max) { if(value <= max) max=value; return max < min ? min : max; }
    [Rva(0x6a42f80)] public static Func<FP, FP, bool> GetCompareFuncFP(CompareType type) { switch(type) { case CompareType.LT: return s_ltFunc; case CompareType.LE: return s_leFunc; case CompareType.GT: return s_gtFunc; case CompareType.GE: return s_geFunc; default: return s_equalsFunc; } }
    [Rva(0x6a422a0)] public static bool CompareFP(FP lhs, FP rhs, CompareType type) { return GetCompareFuncFP(type)(lhs,rhs); }
    [Rva(0x6a450e0)] public static int ToIntSign(float value) { throw new NoImpl(0x6a450e0); }
    [Rva(0x6a42eb0)] public static bool GT(float a, float b) { return b + LARGE_EPS < a; }
    [Rva(0x6a42f70)] public static bool GT(double a, double b) { throw new NoImpl(0x6a42f70); }
    [Rva(0x6a42df0)] public static bool GE(float a, float b) { return b - LARGE_EPS <= a; }
    [Rva(0x6a42de0)] public static bool GE(double a, double b) { throw new NoImpl(0x6a42de0); }
    [Rva(0x6a42f70)] public static bool _GE_Legacy(double a, double b) { throw new NoImpl(0x6a42f70); }
    [Rva(0x6a43ad0)] public static bool LT(float a, float b) { return a < b - LARGE_EPS; }
    [Rva(0x6a43ac0)] public static bool LT(double a, double b) { throw new NoImpl(0x6a43ac0); }
    [Rva(0x6a43950)] public static bool LE(float a, float b) { return a <= b + LARGE_EPS; }
    [Rva(0x6a43940)] public static bool LE(double a, double b) { throw new NoImpl(0x6a43940); }
    [Rva(0x6a42730)] public static bool Equals(float a, float b) { return Math.Abs(a-b) <= LARGE_EPS; }
    [Rva(0x6a42a20)] public static bool Equals(double a, double b) { throw new NoImpl(0x6a42a20); }
    [Rva(0x6a44c10)] public static bool Similar(float a, float b) { throw new NoImpl(0x6a44c10); }
    [Rva(0x6a44cd0)] public static bool Similar(Vector2 a, Vector2 b) { throw new NoImpl(0x6a44cd0); }
    [Rva(0x6a44c30)] public static bool Similar(Vector3 a, Vector3 b) { throw new NoImpl(0x6a44c30); }
    [Rva(0x6a44ed0)] public static bool Similar(Vector4 a, Vector4 b) { throw new NoImpl(0x6a44ed0); }
    [Rva(0x6a44e30)] public static bool Similar(Color a, Color b) { throw new NoImpl(0x6a44e30); }
    [Rva(0x6a44d90)] public static bool Similar(Quaternion a, Quaternion b) { throw new NoImpl(0x6a44d90); }
    [Rva(0x6a430a0)] public static Func<float, float, bool> GetCompareFuncFloat(CompareType type) { throw new NoImpl(0x6a430a0); }
    [Rva(0x6a42410)] public static bool CompareFloat(float lhs, float rhs, CompareType type) { throw new NoImpl(0x6a42410); }
    [Rva(0x6a41d30)] public static bool Between(float a, float min, float max) { throw new NoImpl(0x6a41d30); }
    [Rva(0x6a42570)] public static bool Contains(Rect rect, Vector2 point) { throw new NoImpl(0x6a42570); }
    [Rva(0x6a43740)] public static bool IsZero(float v) { return Math.Abs(v) <= LARGE_EPS; }
    [Rva(0x6a43860)] public static bool IsZero(double v) { throw new NoImpl(0x6a43860); }
    [Rva(0x6a43570)] public static bool IsInOneFrame(float v) { throw new NoImpl(0x6a43570); }
    [Rva(0x6a43500)] public static bool IsInHalfFrame(float v) { return LT(v,GlobalConsts.HALF_FIXED_DELTA_TIME); }
    public static void Swap<T>(ref T a, ref T b) { T old=a;a=b;b=old; }
    [Rva(0x6a43f40)] public static Vector2 Min(Vector2 a, Vector2 b) { return new Vector2(a.x < b.x || float.IsNaN(a.x) ? a.x : b.x, a.y < b.y || float.IsNaN(a.y) ? a.y : b.y); }
    [Rva(0x6a43d80)] public static Vector2 Max(Vector2 a, Vector2 b) { return new Vector2(Max(a.x,b.x),Max(a.y,b.y)); }
    [Rva(0x6a43d10)] public static float Max(float a, float b) { return a>b || float.IsNaN(a) ? a : b; }
    [Rva(0x6a43e10)] public static int Max(int a, int b) { return a >= b ? a : b; }
    [Rva(0x6a43ca0)] public static double Max(double a, double b) { throw new NoImpl(0x6a43ca0); }
    public static T Max<T>(T a, T b) where T : IComparable { throw new NoImpl(0x0); }
    [Rva(0x6a43e70)] public static float Min(float a, float b) { throw new NoImpl(0x6a43e70); }
    [Rva(0x6a43ee0)] public static int Min(int a, int b) { return a <= b ? a : b; }
    public static T Min<T>(T a, T b) where T : IComparable { throw new NoImpl(0x0); }
    [Rva(0x6a421b0)] public static float Clamp(float val, float min, float max) { throw new NoImpl(0x6a421b0); }
    public static T Clamp<T>(T val, T min, T max) where T : IComparable { if (val.CompareTo(min) < 0) val = min; return val.CompareTo(max) > 0 ? max : val; }
    [Rva(0x6a43c30)] public static int Lerp(int a, int b, float t) { throw new NoImpl(0x6a43c30); }
    [Rva(0x64122e0)] public static Vector2 Lerp(Vector2 a, Vector2 b, float t) { throw new NoImpl(0x64122e0); }
    [Rva(0x6a43b70)] public static Color Lerp(Color a, Color b, float t) { throw new NoImpl(0x6a43b70); }
    [Rva(0x6a446c0)] public static Vector2 Project(Vector2 a, Vector2 b) { throw new NoImpl(0x6a446c0); }
    [Rva(0x6a45080)] public static float Square(float val) { return val*val; }
    [Rva(0x6a43fd0)] public static float ModOne(float val) { throw new NoImpl(0x6a43fd0); }
    [Rva(0x6a44640)] public static void Order(ref float minVal, ref float maxVal) { throw new NoImpl(0x6a44640); }
    [Rva(0x6a44050)] public static int ModWithinRange(int value, int range) { throw new NoImpl(0x6a44050); }
    [Rva(0x6a42d00)] public static long FloorToLong(double value) { throw new NoImpl(0x6a42d00); }
    [Rva(0x6a44950)] public static long RoundToLong(double value) { throw new NoImpl(0x6a44950); }
    [Rva(0x6a44960)] public static Vector2Int RoundToVector2Int(Vector2 value) { throw new NoImpl(0x6a44960); }
    [Rva(0x6a41e40)] public static long CeilToLong(double value) { throw new NoImpl(0x6a41e40); }
    [Rva(0x6a42650)] public static int DivideAndCeil(int a, int b) { throw new NoImpl(0x6a42650); }
    [Rva(0x6a42120)] public static long ClampLong(long value, long min, long max) { throw new NoImpl(0x6a42120); }
    [Rva(0x6a43440)] public static float InverseLerp(float v, float a, float b) { throw new NoImpl(0x6a43440); }
    [Rva(0x6a43450)] public static float InverseLerp(long v, long a, long b) { throw new NoImpl(0x6a43450); }
    [Rva(0x6a44830)] public static float Reciprocal(float v) { throw new NoImpl(0x6a44830); }
    [Rva(0x6a448c0)] public static float Reciprocal(int v) { throw new NoImpl(0x6a448c0); }
    [Rva(0x6a42c50)] public static int Float2Int(float v, RoundingMode mode) { throw new NoImpl(0x6a42c50); }
    [Rva(0x6a43880)] public static bool IsZero(Vector2 pos) { return IsZero(pos.x) && IsZero(pos.y); }
    [Rva(0x6a43760)] public static bool IsZero(Vector3 pos) { return IsZero(pos.x) && IsZero(pos.y) && IsZero(pos.z); }
    [Rva(0x6a42750)] public static bool Equals(Vector2 lhs, Vector2 rhs) { return Equals(lhs.x,rhs.x) && Equals(lhs.y,rhs.y); }
    [Rva(0x6a42a90)] public static bool Equals(Vector3 lhs, Vector3 rhs) { throw new NoImpl(0x6a42a90); }
    [Rva(0x6a42810)] public static bool Equals(Quaternion lhs, Quaternion rhs) { throw new NoImpl(0x6a42810); }
    [Rva(0x6a426b0)] public static Vector3 DivideEachComponent(Vector2 lhs, Vector2 rhs) { throw new NoImpl(0x6a426b0); }
    [Rva(0x6a42670)] public static Vector3 DivideEachComponent(Vector3 lhs, Vector3 rhs) { throw new NoImpl(0x6a42670); }
    [Rva(0x6a440b0)] public static Vector3 MultiEachComponent(Vector2 lhs, Vector2 rhs) { throw new NoImpl(0x6a440b0); }
    [Rva(0x6a44070)] public static Vector3 MultiEachComponent(Vector3 lhs, Vector3 rhs) { throw new NoImpl(0x6a44070); }
    [Rva(0x6a41f30)] public static bool CheckDistance(Vector2 a, Vector2 b, float radius) { float dx = a.x-b.x, dy = a.y-b.y; return dy*dy+dx*dx <= radius*radius; }
    [Rva(0x6a41fc0)] public static bool CheckDistance(Vector2 a, Vector2 b, FP radius) { throw new NoImpl(0x6a41fc0); }
    [Rva(0x6a41f70)] public static bool CheckDistance(Vector3 a, Vector3 b, float radius) { float dx=a.x-b.x, dy=a.y-b.y, dz=a.z-b.z; return dy*dy+dx*dx+dz*dz <= radius*radius; }
    [Rva(0x6a440f0)] public static Vector2 NormalizeDirectionSafely(Vector2 direction, float tolerance) { if(Math.Abs(direction.x) <= tolerance && Math.Abs(direction.y) <= tolerance) return Vector2.zeroVector; direction.Normalize(); return direction; }
    [Rva(0x6a44190)] public static Vector3 NormalizeDirectionSafely(Vector3 direction) { throw new NoImpl(0x6a44190); }
    [Rva(0x44491e0)] public static Vector3 Abs(Vector3 v) { throw new NoImpl(0x44491e0); }
    [Rva(0x6a426f0)] public static float Dot(Vector3 a, Vector3 b) { throw new NoImpl(0x6a426f0); }
    [Rva(0x6a44a70)] public static float SafeAdd(float a, float b) { return a < float.MaxValue - b ? a+b : float.MaxValue; }
    [Rva(0x6a44f70)] public static Vector2 Slerp(Vector2 start, Vector2 end, float percent) { throw new NoImpl(0x6a44f70); }
    [Rva(0x6a432a0)] public static bool HasZeroComponent(Vector2 v) { throw new NoImpl(0x6a432a0); }
    [Rva(0x6a431a0)] public static bool HasZeroComponent(Vector3 v) { throw new NoImpl(0x6a431a0); }
    [Rva(0x6a43c60)] public static float MaxByAbsWithSign(float x, float min) { throw new NoImpl(0x6a43c60); }
    [Rva(0x6a443e0)] public static float OldVertionVector2DotAngle(Vector2 from, Vector2 to) { if(Equals(from, Vector2.zeroVector) || Equals(to, Vector2.zeroVector)) return 90f; float len=(float)Math.Sqrt((to.y*to.y + to.x*to.x)*(from.y*from.y + from.x*from.x)); if(len < 1e-15f) return 0f; float cos=(from.y*to.y+from.x*to.x)/len; if(cos < -1f) cos=-1f; else if(cos > 1f) cos=1f; return (float)Math.Acos(cos)*57.29578f; }
    [Rva(0x6a42b90)] public static Rect Extend(Rect rect, float extendX, float extendY) { throw new NoImpl(0x6a42b90); }
    [Rva(0x44e61e0)] public static uint NextPowerOf2(uint val) { throw new NoImpl(0x44e61e0); }
    static MathUtil() { } // .cctor 0x6a45120: static data is imported from original memory
}
