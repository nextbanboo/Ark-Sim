using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct Vector3 : IEquatable<Vector3>, IFormattable
{
    public const float kEpsilon = 9.99999975e-06f;
    public const float kEpsilonNormalSqrt = 1e-15f;
    public float x;
    public float y;
    public float z;
    public static Vector3 zeroVector;
    public static Vector3 oneVector;
    public static Vector3 upVector;
    public static Vector3 downVector;
    public static Vector3 leftVector;
    public static Vector3 rightVector;
    public static Vector3 forwardVector;
    public static Vector3 backVector;
    public static Vector3 positiveInfinityVector;
    public static Vector3 negativeInfinityVector;

    public float this[int index]
    {
        [Rva(0xe2fb00)] get { return index switch { 0 => x, 1 => y, 2 => z, _ => throw new IndexOutOfRangeException("Invalid Vector3 index!") }; }
        [Rva(0x16aac50)] set { switch (index) { case 0: x = value; break; case 1: y = value; break; case 2: z = value; break; default: throw new IndexOutOfRangeException("Invalid Vector3 index!"); } }
    }
    public Vector3 normalized
    {
        [Rva(0x6ecb0c0)] get { return Normalize(this); }
    }
    public float magnitude
    {
        [Rva(0x6ecaf80)] get { return (float)Math.Sqrt((y*y+x*x)+z*z); }
    }
    public float sqrMagnitude
    {
        [Rva(0x6ecaa20)] get { return (x*x+y*y)+z*z; }
    }
    public static Vector3 zero
    {
        [Rva(0x6ecb250)] get { return zeroVector; }
    }
    public static Vector3 one
    {
        [Rva(0x6ecb110)] get { return oneVector; }
    }
    public static Vector3 forward
    {
        [Rva(0x6ecaec0)] get { return forwardVector; }
    }
    public static Vector3 back
    {
        [Rva(0x6ecae20)] get { return backVector; }
    }
    public static Vector3 up
    {
        [Rva(0x6ecb200)] get { return upVector; }
    }
    public static Vector3 down
    {
        [Rva(0x6ecae70)] get { return downVector; }
    }
    public static Vector3 left
    {
        [Rva(0x6ecaf30)] get { return leftVector; }
    }
    public static Vector3 right
    {
        [Rva(0x6ecb1b0)] get { return rightVector; }
    }
    public static Vector3 positiveInfinity
    {
        [Rva(0x6ecb160)] get { return positiveInfinityVector; }
    }
    public static Vector3 negativeInfinity
    {
        [Rva(0x6ecb070)] get { return negativeInfinityVector; }
    }
    public static Vector3 fwd
    {
        [Rva(0x6ecaf10)] get { return new Vector3(0f,0f,1f); }
    }
    [Rva(0x6eca4d0)] public static Vector3 Slerp(Vector3 a, Vector3 b, float t) { throw new NoImpl(0x6eca4d0); }
    [Rva(0x6eca3f0)] public static Vector3 SlerpUnclamped(Vector3 a, Vector3 b, float t) { throw new NoImpl(0x6eca3f0); }
    [Rva(0x6ec9dc0)] public static void OrthoNormalize2(ref Vector3 a, ref Vector3 b) { throw new NoImpl(0x6ec9dc0); }
    [Rva(0x6ec9dc0)] public static void OrthoNormalize(ref Vector3 normal, ref Vector3 tangent) { throw new NoImpl(0x6ec9dc0); }
    [Rva(0x6ec9e10)] public static void OrthoNormalize3(ref Vector3 a, ref Vector3 b, ref Vector3 c) { throw new NoImpl(0x6ec9e10); }
    [Rva(0x6ec9e10)] public static void OrthoNormalize(ref Vector3 normal, ref Vector3 tangent, ref Vector3 binormal) { throw new NoImpl(0x6ec9e10); }
    [Rva(0x6eca1c0)] public static Vector3 RotateTowards(Vector3 current, Vector3 target, float maxRadiansDelta, float maxMagnitudeDelta) { throw new NoImpl(0x6eca1c0); }
    [Rva(0x6ec9ab0)] public static Vector3 Lerp(Vector3 a, Vector3 b, float t) { if (t<0f) t=0f; else if(t>1f) t=1f; return LerpUnclamped(a,b,t); }
    [Rva(0x6ec9a60)] public static Vector3 LerpUnclamped(Vector3 a, Vector3 b, float t) { return new Vector3((b.x-a.x)*t+a.x,(b.y-a.y)*t+a.y,(b.z-a.z)*t+a.z); }
    [Rva(0x6ec9c50)] public static Vector3 MoveTowards(Vector3 current, Vector3 target, float maxDistanceDelta) { float dx = target.x - current.x, dy = target.y - current.y, dz = target.z - current.z, d2 = dx * dx + dy * dy + dz * dz; if (d2 == 0f || maxDistanceDelta >= 0f && d2 <= maxDistanceDelta * maxDistanceDelta) return target; float d = (float)Math.Sqrt(d2); return new Vector3(current.x + dx / d * maxDistanceDelta, current.y + dy / d * maxDistanceDelta, current.z + dz / d * maxDistanceDelta); }
    [Rva(0x6eca8a0)] public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime, float maxSpeed) { throw new NoImpl(0x6eca8a0); }
    [Rva(0x6eca960)] public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime) { throw new NoImpl(0x6eca960); }
    [Rva(0x6eca540)] public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime, float maxSpeed, float deltaTime) { throw new NoImpl(0x6eca540); }
    [Rva(0x44a4990)] public Vector3(float x, float y, float z) : this() { this.x=x; this.y=y; this.z=z; }
    [Rva(0x6ecae00)] public Vector3(float x, float y) : this() { this.x=x; this.y=y; z=0f; }
    [Rva(0x44a4990)] public void Set(float newX, float newY, float newZ) { x=newX; y=newY; z=newZ; }
    [Rva(0x6eca240)] public static Vector3 Scale(Vector3 a, Vector3 b) { return new Vector3(a.x*b.x,a.y*b.y,a.z*b.z); }
    [Rva(0x6eca270)] public void Scale(Vector3 scale) { x*=scale.x; y*=scale.y; z*=scale.z; }
    [Rva(0x6ec96b0)] public static Vector3 Cross(Vector3 lhs, Vector3 rhs) { return new Vector3(lhs.y*rhs.z-lhs.z*rhs.y,lhs.z*rhs.x-rhs.z*lhs.x,rhs.y*lhs.x-lhs.y*rhs.x); }
    [Rva(0x6ec9a00)] public override int GetHashCode() { return x.GetHashCode() ^ (y.GetHashCode()<<2) ^ (z.GetHashCode()>>2); }
    [Rva(0x6ec9810)] public override bool Equals(object other) { return other is Vector3 v && Equals(v); }
    [Rva(0x6d21220)] public bool Equals(Vector3 other) { return x==other.x && y==other.y && z==other.z; }
    [Rva(0x6eca0d0)] public static Vector3 Reflect(Vector3 inDirection, Vector3 inNormal) { float k=Dot(inNormal,inDirection)*-2f; return k*inNormal+inDirection; }
    [Rva(0x538d10)] public static Vector3 Normalize(Vector3 value) { float n=Magnitude(value); return n>kEpsilon ? value/n : zeroVector; }
    [Rva(0xe2f8b0)] public void Normalize() { this=Normalize(this); }
    [Rva(0x6ec97e0)] public static float Dot(Vector3 lhs, Vector3 rhs) { return (lhs.y*rhs.y+lhs.x*rhs.x)+lhs.z*rhs.z; }
    [Rva(0x6ec9f90)] public static Vector3 Project(Vector3 vector, Vector3 onNormal) { float s = Dot(onNormal, onNormal); if (s < Mathf.Epsilon) return zero; float d = Dot(vector, onNormal); return new Vector3(onNormal.x * d / s, onNormal.y * d / s, onNormal.z * d / s); }
    [Rva(0x6ec9e70)] public static Vector3 ProjectOnPlane(Vector3 vector, Vector3 planeNormal) { float s = Dot(planeNormal, planeNormal); if (s < Mathf.Epsilon) return vector; float d = Dot(vector, planeNormal); return new Vector3(vector.x - planeNormal.x * d / s, vector.y - planeNormal.y * d / s, vector.z - planeNormal.z * d / s); }
    [Rva(0x6ec9440)] public static float Angle(Vector3 from, Vector3 to) { float d = (float)Math.Sqrt(from.sqrMagnitude * to.sqrMagnitude); if (d < 1E-15f) return 0f; return (float)Math.Acos(Mathf.Clamp(Dot(from, to) / d, -1f, 1f)) * 57.29578f; }
    [Rva(0x6eca2a0)] public static float SignedAngle(Vector3 from, Vector3 to, Vector3 axis) { float a = Angle(from, to), cx = from.y * to.z - from.z * to.y, cy = from.z * to.x - from.x * to.z, cz = from.x * to.y - from.y * to.x; return a * Mathf.Sign(axis.x * cx + axis.y * cy + axis.z * cz); }
    [Rva(0x6ec9710)] public static float Distance(Vector3 a, Vector3 b) { var delta=a-b; return Magnitude(delta); }
    [Rva(0x6ec95b0)] public static Vector3 ClampMagnitude(Vector3 vector, float maxLength) { float d2 = vector.sqrMagnitude; if (!(d2 > maxLength * maxLength)) return vector; float d = (float)Math.Sqrt(d2); return new Vector3(vector.x / d * maxLength, vector.y / d * maxLength, vector.z / d * maxLength); }
    [Rva(0x6ec9b20)] public static float Magnitude(Vector3 vector) { return (float)Math.Sqrt((vector.y*vector.y+vector.x*vector.x)+vector.z*vector.z); }
    [Rva(0x6ecaa20)] public static float SqrMagnitude(Vector3 vector) { return (vector.x*vector.x+vector.y*vector.y)+vector.z*vector.z; }
    [Rva(0x6ec9c10)] public static Vector3 Min(Vector3 lhs, Vector3 rhs) { return new Vector3(lhs.x<rhs.x?lhs.x:rhs.x,lhs.y<rhs.y?lhs.y:rhs.y,lhs.z<rhs.z?lhs.z:rhs.z); }
    [Rva(0x6ec9bd0)] public static Vector3 Max(Vector3 lhs, Vector3 rhs) { return new Vector3(lhs.x>rhs.x?lhs.x:rhs.x,lhs.y>rhs.y?lhs.y:rhs.y,lhs.z>rhs.z?lhs.z:rhs.z); }
    [Rva(0x538f50)] public static Vector3 operator +(Vector3 a, Vector3 b) { return new Vector3(a.x+b.x,a.y+b.y,a.z+b.z); }
    [Rva(0x538fb0)] public static Vector3 operator -(Vector3 a, Vector3 b) { return new Vector3(a.x-b.x,a.y-b.y,a.z-b.z); }
    [Rva(0x6ecb3a0)] public static Vector3 operator -(Vector3 a) { return new Vector3(-a.x,-a.y,-a.z); }
    [Rva(0x6ecb370)] public static Vector3 operator *(Vector3 a, float d) { return new Vector3(d*a.x,d*a.y,d*a.z); }
    [Rva(0x6ecb340)] public static Vector3 operator *(float d, Vector3 a) { return new Vector3(d*a.x,d*a.y,d*a.z); }
    [Rva(0x538f80)] public static Vector3 operator /(Vector3 a, float d) { return new Vector3(a.x/d,a.y/d,a.z/d); }
    [Rva(0x6ecb2a0)] public static bool operator ==(Vector3 lhs, Vector3 rhs) { float x=lhs.x-rhs.x,y=lhs.y-rhs.y,z=lhs.z-rhs.z; return (y*y+x*x)+z*z < kEpsilon*kEpsilon; }
    [Rva(0x6ecb2e0)] public static bool operator !=(Vector3 lhs, Vector3 rhs) { return !(lhs==rhs); }
    [Rva(0x6ecaa60)] public override string ToString() { return ToString(null,null); }
    [Rva(0x6ecaa50)] public string ToString(string format) { return ToString(format,null); }
    [Rva(0x6ecaa70)] public string ToString(string format, IFormatProvider formatProvider) { if(string.IsNullOrEmpty(format)) format="F2"; formatProvider ??= System.Globalization.CultureInfo.InvariantCulture.NumberFormat; return string.Format("({0}, {1}, {2})",x.ToString(format,formatProvider),y.ToString(format,formatProvider),z.ToString(format,formatProvider)); }
    [Rva(0x6ec9330)] public static float AngleBetween(Vector3 from, Vector3 to) { throw new NoImpl(0x6ec9330); }
    [Rva(0x6ec98c0)] public static Vector3 Exclude(Vector3 excludeThis, Vector3 fromThat) { throw new NoImpl(0x6ec98c0); }
    static Vector3() { } // .cctor 0x6ecac80: static data is imported from original memory
}
