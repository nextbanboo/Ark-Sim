using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct Vector2 : IEquatable<Vector2>, IFormattable
{
    public float x;
    public float y;
    public static Vector2 zeroVector;
    public static Vector2 oneVector;
    public static Vector2 upVector;
    public static Vector2 downVector;
    public static Vector2 leftVector;
    public static Vector2 rightVector;
    public static Vector2 positiveInfinityVector;
    public static Vector2 negativeInfinityVector;
    public const float kEpsilon = 9.99999975e-06f;
    public const float kEpsilonNormalSqrt = 1e-15f;

    public float this[int index]
    {
        [Rva(0x1483960)] get { return index switch { 0 => x, 1 => y, _ => throw new IndexOutOfRangeException("Invalid Vector2 index!") }; }
        [Rva(0x14839e0)] set { switch (index) { case 0: x = value; break; case 1: y = value; break; default: throw new IndexOutOfRangeException("Invalid Vector2 index!"); } }
    }
    public Vector2 normalized
    {
        [Rva(0x5544c0)] get { Vector2 v = new Vector2(x, y); v.Normalize(); return v; }
    }
    public float magnitude
    {
        [Rva(0x6ec8940)] get { return (float)Math.Sqrt(x * x + y * y); }
    }
    public float sqrMagnitude
    {
        [Rva(0x6ec85b0)] get { return x*x+y*y; }
    }
    public static Vector2 zero
    {
        [Rva(0x6ec8b80)] get { return zeroVector; }
    }
    public static Vector2 one
    {
        [Rva(0x6ec8a40)] get { return oneVector; }
    }
    public static Vector2 up
    {
        [Rva(0x6ec8b30)] get { return upVector; }
    }
    public static Vector2 down
    {
        [Rva(0x6ec88a0)] get { return downVector; }
    }
    public static Vector2 left
    {
        [Rva(0x6ec88f0)] get { return leftVector; }
    }
    public static Vector2 right
    {
        [Rva(0x6ec8ae0)] get { return rightVector; }
    }
    public static Vector2 positiveInfinity
    {
        [Rva(0x6ec8a90)] get { return positiveInfinityVector; }
    }
    public static Vector2 negativeInfinity
    {
        [Rva(0x6ec89f0)] get { return negativeInfinityVector; }
    }
    [Rva(0x533dd0)] public Vector2(float x, float y) : this() { this.x=x; this.y=y; }
    [Rva(0x533dd0)] public void Set(float newX, float newY) { x=newX; y=newY; }
    [Rva(0x8e5120)] public static Vector2 Lerp(Vector2 a, Vector2 b, float t) { if(t<0f)t=0f;else if(t>1f)t=1f;return new Vector2((b.x-a.x)*t+a.x,(b.y-a.y)*t+a.y); }
    [Rva(0x6ca32f0)] public static Vector2 LerpUnclamped(Vector2 a, Vector2 b, float t) { return new Vector2((b.x-a.x)*t+a.x,(b.y-a.y)*t+a.y); }
    [Rva(0x6ec8010)] public static Vector2 MoveTowards(Vector2 current, Vector2 target, float maxDistanceDelta) { float dx = target.x - current.x, dy = target.y - current.y, d2 = dx * dx + dy * dy; if (d2 == 0f || maxDistanceDelta >= 0f && d2 <= maxDistanceDelta * maxDistanceDelta) return target; float d = (float)Math.Sqrt(d2); return new Vector2(current.x + dx / d * maxDistanceDelta, current.y + dy / d * maxDistanceDelta); }
    [Rva(0x6d1b210)] public static Vector2 Scale(Vector2 a, Vector2 b) { return new Vector2(b.x*a.x,b.y*a.y); }
    [Rva(0x6ec81d0)] public void Scale(Vector2 scale) { x=scale.x*x; y=scale.y*y; }
    [Rva(0x554380)] public void Normalize() { float m = magnitude; if (m > 1E-05f) { x /= m; y /= m; } else { x = 0f; y = 0f; } }
    [Rva(0x6ec85e0)] public override string ToString() { return ToString(null,null); }
    [Rva(0x6ec85d0)] public string ToString(string format) { return ToString(format, null); }
    [Rva(0x6ec85f0)] public string ToString(string format, IFormatProvider formatProvider) { if (string.IsNullOrEmpty(format)) format="F2"; formatProvider ??= System.Globalization.CultureInfo.InvariantCulture.NumberFormat; return string.Format("({0}, {1})",x.ToString(format,formatProvider),y.ToString(format,formatProvider)); }
    [Rva(0x1685050)] public override int GetHashCode() { return x.GetHashCode() ^ (y.GetHashCode()<<2); }
    [Rva(0x6ec7ef0)] public override bool Equals(object other) { return other is Vector2 v && Equals(v); }
    [Rva(0x6d1a760)] public bool Equals(Vector2 other) { return x == other.x && y == other.y; }
    [Rva(0x6ec8170)] public static Vector2 Reflect(Vector2 inDirection, Vector2 inNormal) { float f = -2f * Dot(inNormal, inDirection); return new Vector2(f * inNormal.x + inDirection.x, f * inNormal.y + inDirection.y); }
    [Rva(0x6ec8140)] public static Vector2 Perpendicular(Vector2 inDirection) { return new Vector2(-inDirection.y,inDirection.x); }
    [Rva(0x6ec7ec0)] public static float Dot(Vector2 lhs, Vector2 rhs) { return rhs.y*lhs.y+rhs.x*lhs.x; }
    [Rva(0x6ec7bb0)] public static float Angle(Vector2 from, Vector2 to) { float d = (float)Math.Sqrt(from.sqrMagnitude * to.sqrMagnitude); if (d < 1E-15f) return 0f; return (float)Math.Acos(Mathf.Clamp(Dot(from, to) / d, -1f, 1f)) * 57.29578f; }
    [Rva(0x635bc0)] public static float SignedAngle(Vector2 from, Vector2 to) { return Angle(from, to) * Mathf.Sign(from.x * to.y - from.y * to.x); }
    [Rva(0x6ec7e10)] public static float Distance(Vector2 a, Vector2 b) { float dx = a.x - b.x, dy = a.y - b.y; return (float)Math.Sqrt(dx * dx + dy * dy); }
    [Rva(0x6ec7d10)] public static Vector2 ClampMagnitude(Vector2 vector, float maxLength) { float d2 = vector.sqrMagnitude; if (!(d2 > maxLength * maxLength)) return vector; float d = (float)Math.Sqrt(d2); return new Vector2(vector.x / d * maxLength, vector.y / d * maxLength); }
    [Rva(0x6ca2db0)] public static float SqrMagnitude(Vector2 a) { return a.x * a.x + a.y * a.y; }
    [Rva(0x6ec85b0)] public float SqrMagnitude() { return x*x+y*y; }
    [Rva(0x6ec7fd0)] public static Vector2 Min(Vector2 lhs, Vector2 rhs) { return new Vector2(Mathf.Min(lhs.x, rhs.x), Mathf.Min(lhs.y, rhs.y)); }
    [Rva(0x6ec7f90)] public static Vector2 Max(Vector2 lhs, Vector2 rhs) { return new Vector2(Mathf.Max(lhs.x, rhs.x), Mathf.Max(lhs.y, rhs.y)); }
    [Rva(0x6ec8200)] public static Vector2 SmoothDamp(Vector2 current, Vector2 target, ref Vector2 currentVelocity, float smoothTime, float maxSpeed) { throw new NoImpl(0x6ec8200); }
    [Rva(0x6ec8280)] public static Vector2 SmoothDamp(Vector2 current, Vector2 target, ref Vector2 currentVelocity, float smoothTime) { throw new NoImpl(0x6ec8280); }
    [Rva(0x6ec8300)] public static Vector2 SmoothDamp(Vector2 current, Vector2 target, ref Vector2 currentVelocity, float smoothTime, float maxSpeed, float deltaTime) { throw new NoImpl(0x6ec8300); }
    [Rva(0x6d1abd0)] public static Vector2 operator +(Vector2 a, Vector2 b) { return new Vector2(b.x+a.x,b.y+a.y); }
    [Rva(0x6d1b250)] public static Vector2 operator -(Vector2 a, Vector2 b) { return new Vector2(a.x-b.x,a.y-b.y); }
    [Rva(0x6d1b210)] public static Vector2 operator *(Vector2 a, Vector2 b) { return new Vector2(b.x*a.x,b.y*a.y); }
    [Rva(0x18ac840)] public static Vector2 operator /(Vector2 a, Vector2 b) { return new Vector2(a.x/b.x,a.y/b.y); }
    [Rva(0x6d1b2e0)] public static Vector2 operator -(Vector2 a) { return new Vector2(-a.x, -a.y); }
    [Rva(0x6d1b1b0)] public static Vector2 operator *(Vector2 a, float d) { return new Vector2(a.x*d,a.y*d); }
    [Rva(0x6d1b1e0)] public static Vector2 operator *(float d, Vector2 a) { return new Vector2(a.x*d,a.y*d); }
    [Rva(0x6d1ac70)] public static Vector2 operator /(Vector2 a, float d) { return new Vector2(a.x/d,a.y/d); }
    [Rva(0x6ec8bd0)] public static bool operator ==(Vector2 lhs, Vector2 rhs) { float dx = lhs.x - rhs.x, dy = lhs.y - rhs.y; return dx * dx + dy * dy < 9.99999944E-11f; }
    [Rva(0x6ec8c20)] public static bool operator !=(Vector2 lhs, Vector2 rhs) { return !(lhs == rhs); }
    [Rva(0x6eab9e0)] public static implicit operator Vector2(Vector3 v) { return new Vector2(v.x,v.y); }
    [Rva(0x5545a0)] public static implicit operator Vector3(Vector2 v) { return new Vector3(v.x,v.y,0f); }
    static Vector2() { } // .cctor 0x6ec87b0: static data is imported from original memory
}
