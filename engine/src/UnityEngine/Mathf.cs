using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct Mathf
{
    public const float PI = 3.14159274f;
    public const float Infinity = float.PositiveInfinity;
    public const float NegativeInfinity = float.NegativeInfinity;
    public const float Deg2Rad = 0.0174532924f;
    public const float Rad2Deg = 57.2957802f;
    public static float Epsilon;

    [Rva(0x6ebf350)] public static int ClosestPowerOfTwo(int value) { throw new NoImpl(0x6ebf350); }
    [Rva(0x6ebf710)] public static bool IsPowerOfTwo(int value) { throw new NoImpl(0x6ebf710); }
    [Rva(0x6ebfe60)] public static int NextPowerOfTwo(int value) { throw new NoImpl(0x6ebfe60); }
    [Rva(0x6ebf5f0)] public static float GammaToLinearSpace(float value) { throw new NoImpl(0x6ebf5f0); }
    [Rva(0x6ebf9a0)] public static float LinearToGammaSpace(float value) { throw new NoImpl(0x6ebf9a0); }
    [Rva(0x6ebf3e0)] public static Color CorrelatedColorTemperatureToRGB(float kelvin) { throw new NoImpl(0x6ebf3e0); }
    [Rva(0x6ebf4f0)] public static ushort FloatToHalf(float val) { throw new NoImpl(0x6ebf4f0); }
    [Rva(0x6ebf690)] public static float HalfToFloat(ushort val) { throw new NoImpl(0x6ebf690); }
    [Rva(0x6ebfea0)] public static float PerlinNoise(float x, float y) { throw new NoImpl(0x6ebfea0); }
    [Rva(0x6ec0180)] public static float Sin(float f) { return (float)Math.Sin(f); }
    [Rva(0x6ebf430)] public static float Cos(float f) { return (float)Math.Cos(f); }
    [Rva(0x6ec05c0)] public static float Tan(float f) { return (float)Math.Tan(f); }
    [Rva(0x6ebf120)] public static float Asin(float f) { return (float)Math.Asin(f); }
    [Rva(0x6ebf030)] public static float Acos(float f) { return (float)Math.Acos(f); }
    [Rva(0x6ebf1f0)] public static float Atan(float f) { return (float)Math.Atan(f); }
    [Rva(0x6ebf180)] public static float Atan2(float y, float x) { return (float)Math.Atan2(y, x); }
    [Rva(0x6ec0540)] public static float Sqrt(float f) { return (float)Math.Sqrt(f); }
    [Rva(0x6ebef80)] public static float Abs(float f) { return Math.Abs(f); }
    [Rva(0x6ebefe0)] public static int Abs(int value) { return Math.Abs(value); }
    [Rva(0x6ebfc20)] public static float Min(float a, float b) { return a < b ? a : b; }
    [Rva(0x6ebfc30)] public static float Min(float[] values) { if (values.Length == 0) return 0f; float m = values[0]; for (int i = 1; i < values.Length; i++) if (values[i] < m) m = values[i]; return m; }
    [Rva(0x538af0)] public static int Min(int a, int b) { return a < b ? a : b; }
    [Rva(0x6ebfca0)] public static int Min(int[] values) { if (values.Length == 0) return 0; int m = values[0]; for (int i = 1; i < values.Length; i++) if (values[i] < m) m = values[i]; return m; }
    [Rva(0x6ebfc10)] public static float Max(float a, float b) { return a > b ? a : b; }
    [Rva(0x6ebfb90)] public static float Max(float[] values) { if (values.Length == 0) return 0f; float m = values[0]; for (int i = 1; i < values.Length; i++) if (values[i] > m) m = values[i]; return m; }
    [Rva(0x6ebfb80)] public static int Max(int a, int b) { return a > b ? a : b; }
    [Rva(0x6ebfb10)] public static int Max(int[] values) { if (values.Length == 0) return 0; int m = values[0]; for (int i = 1; i < values.Length; i++) if (values[i] > m) m = values[i]; return m; }
    [Rva(0x6ebff70)] public static float Pow(float f, float p) { return f == 0f && p > 0f ? 0f : (float)Math.Pow(f, p); }
    [Rva(0x6ebf490)] public static float Exp(float power) { return (float)Math.Exp(power); }
    [Rva(0x6ebfa40)] public static float Log(float f, float p) { return (float)Math.Log(f, p); }
    [Rva(0x6ebfab0)] public static float Log(float f) { return (float)Math.Log(f); }
    [Rva(0x6ebf9e0)] public static float Log10(float f) { return (float)Math.Log10(f); }
    [Rva(0x6ebf2b0)] public static float Ceil(float f) { return (float)Math.Ceiling(f); }
    [Rva(0x6ebf590)] public static float Floor(float f) { return (float)Math.Floor(f); }
    [Rva(0x6ec0100)] public static float Round(float f) { return f == 0f ? 0f : (float)Math.Round(f); }
    [Rva(0x6ebf250)] public static int CeilToInt(float f) { return (int)Math.Ceiling(f); }
    [Rva(0x6ebf530)] public static int FloorToInt(float f) { return (int)Math.Floor(f); }
    [Rva(0x6ec00a0)] public static int RoundToInt(float f) { return (int)Math.Round(f); }
    [Rva(0x6ec0160)] public static float Sign(float f) { return f >= 0f ? 1f : -1f; }
    [Rva(0x643cd80)] public static float Clamp(float value, float min, float max) { return value < min ? min : value > max ? max : value; }
    [Rva(0x6ebf330)] public static int Clamp(int value, int min, int max) { return value < min ? min : value > max ? max : value; }
    [Rva(0x6ebf310)] public static float Clamp01(float value) { return value < 0f ? 0f : value > 1f ? 1f : value; }
    [Rva(0x69b13f0)] public static float Lerp(float a, float b, float t) { return a + (b - a) * Clamp01(t); }
    [Rva(0x6ebf750)] public static float LerpUnclamped(float a, float b, float t) { return a + (b - a) * t; }
    [Rva(0x538a40)] public static float LerpAngle(float a, float b, float t) { float d = Repeat(b - a, 360f); if (d > 180f) d -= 360f; return a + d * Clamp01(t); }
    [Rva(0x6ebfe10)] public static float MoveTowards(float current, float target, float maxDelta) { return Abs(target - current) <= maxDelta ? target : current + Sign(target - current) * maxDelta; }
    [Rva(0x6ebfd10)] public static float MoveTowardsAngle(float current, float target, float maxDelta) { float d = DeltaAngle(current, target); return -maxDelta < d && d < maxDelta ? target : MoveTowards(current, current + d, maxDelta); }
    [Rva(0x6ec04e0)] public static float SmoothStep(float from, float to, float t) { t = Clamp01(t); t = -2f * t * t * t + 3f * t * t; return to * t + from * (1f - t); }
    [Rva(0x6ebf630)] public static float Gamma(float value, float absmax, float gamma) { float v = Abs(value); if (v > absmax) return value < 0f ? -v : v; v = Pow(v / absmax, gamma) * absmax; return value < 0f ? -v : v; }
    [Rva(0x6ebf090)] public static bool Approximately(float a, float b) { return Abs(b - a) < Max(1E-06f * Max(Abs(a), Abs(b)), Epsilon * 8f); }
    [Rva(0x6ec0330)] public static float SmoothDamp(float current, float target, ref float currentVelocity, float smoothTime, float maxSpeed) { return SmoothDamp(current, target, ref currentVelocity, smoothTime, maxSpeed, Time.deltaTime); }
    [Rva(0x6ec02c0)] public static float SmoothDamp(float current, float target, ref float currentVelocity, float smoothTime) { return SmoothDamp(current, target, ref currentVelocity, smoothTime, Infinity, Time.deltaTime); }
    [Rva(0x6ec03a0)] public static float SmoothDamp(float current, float target, ref float currentVelocity, float smoothTime, float maxSpeed, float deltaTime) { smoothTime = Max(0.0001f, smoothTime); float omega = 2f / smoothTime, x = omega * deltaTime, exp = 1f / (1f + x + 0.48f * x * x + 0.235f * x * x * x), change = current - target, to = target, most = maxSpeed * smoothTime; change = Clamp(change, -most, most); target = current - change; float temp = (currentVelocity + omega * change) * deltaTime; currentVelocity = (currentVelocity - omega * temp) * exp; float o = target + (change + temp) * exp; if (to - current > 0f == o > to) { o = to; currentVelocity = (o - to) / deltaTime; } return o; }
    [Rva(0x6ec01e0)] public static float SmoothDampAngle(float current, float target, ref float currentVelocity, float smoothTime, float maxSpeed) { return SmoothDampAngle(current, target, ref currentVelocity, smoothTime, maxSpeed, Time.deltaTime); }
    [Rva(0x6ec0250)] public static float SmoothDampAngle(float current, float target, ref float currentVelocity, float smoothTime) { return SmoothDampAngle(current, target, ref currentVelocity, smoothTime, Infinity, Time.deltaTime); }
    [Rva(0x13397c0)] public static float SmoothDampAngle(float current, float target, ref float currentVelocity, float smoothTime, float maxSpeed, float deltaTime) { return SmoothDamp(current, current + DeltaAngle(current, target), ref currentVelocity, smoothTime, maxSpeed, deltaTime); }
    [Rva(0x538b00)] public static float Repeat(float t, float length) { return Clamp(t - Floor(t / length) * length, 0f, length); }
    [Rva(0x6ebfef0)] public static float PingPong(float t, float length) { t = Repeat(t, length * 2f); return length - Abs(t - length); }
    [Rva(0x6ebf6d0)] public static float InverseLerp(float a, float b, float value) { return a != b ? Clamp01((value - a) / (b - a)) : 0f; }
    [Rva(0x13396e0)] public static float DeltaAngle(float current, float target) { float d = Repeat(target - current, 360f); if (d > 180f) d -= 360f; return d; }
    [Rva(0x6ebf770)] public static bool LineIntersection(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, ref Vector2 result) { throw new NoImpl(0x6ebf770); }
    [Rva(0x6ebf860)] public static bool LineSegmentIntersection(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, ref Vector2 result) { throw new NoImpl(0x6ebf860); }
    [Rva(0x6ebffe0)] public static long RandomToLong(System.Random r) { throw new NoImpl(0x6ebffe0); }
    static Mathf() { } // .cctor 0x6ec0620: static data is imported from original memory
}
