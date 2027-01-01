using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct Vector4 : IEquatable<Vector4>, IFormattable
{
    public const float kEpsilon = 9.99999975e-06f;
    public float x;
    public float y;
    public float z;
    public float w;
    public static Vector4 zeroVector;
    public static Vector4 oneVector;
    public static Vector4 positiveInfinityVector;
    public static Vector4 negativeInfinityVector;

    public float this[int index]
    {
        [Rva(0x538fe0)] get { return index switch {0=>x,1=>y,2=>z,3=>w,_=>throw new IndexOutOfRangeException("Invalid Vector4 index!")}; }
        [Rva(0x1483a60)] set { switch(index){case 0:x=value;break;case 1:y=value;break;case 2:z=value;break;case 3:w=value;break;default:throw new IndexOutOfRangeException("Invalid Vector4 index!");} }
    }
    public Vector4 normalized
    {
        [Rva(0x6ecbff0)] get { return Normalize(this); }
    }
    public float magnitude
    {
        [Rva(0x6ecbed0)] get { return Magnitude(this); }
    }
    public float sqrMagnitude
    {
        [Rva(0x6ecbb30)] get { return ((y*y+x*x)+z*z)+w*w; }
    }
    public static Vector4 zero
    {
        [Rva(0x6ecc160)] get { return zeroVector; }
    }
    public static Vector4 one
    {
        [Rva(0x6ecc0c0)] get { return oneVector; }
    }
    public static Vector4 positiveInfinity
    {
        [Rva(0x6ecc110)] get { return positiveInfinityVector; }
    }
    public static Vector4 negativeInfinity
    {
        [Rva(0x6ecbfa0)] get { return negativeInfinityVector; }
    }
    [Rva(0x6d2fb90)] public Vector4(float x, float y, float z, float w) : this() { this.x=x;this.y=y;this.z=z;this.w=w; }
    [Rva(0x6ecbeb0)] public Vector4(float x, float y, float z) : this() { this.x=x;this.y=y;this.z=z;w=0f; }
    [Rva(0x6ecbea0)] public Vector4(float x, float y) : this() { this.x=x;this.y=y;z=0f;w=0f; }
    [Rva(0x6d2fb90)] public void Set(float newX, float newY, float newZ, float newW) { x=newX;y=newY;z=newZ;w=newW; }
    [Rva(0x6ebd4f0)] public static Vector4 Lerp(Vector4 a, Vector4 b, float t) { if(t<0f)t=0f;else if(t>1f)t=1f;return LerpUnclamped(a,b,t); }
    [Rva(0x6ebd470)] public static Vector4 LerpUnclamped(Vector4 a, Vector4 b, float t) { return new Vector4((b.x-a.x)*t+a.x,(b.y-a.y)*t+a.y,(b.z-a.z)*t+a.z,(b.w-a.w)*t+a.w); }
    [Rva(0x6ecb6a0)] public static Vector4 MoveTowards(Vector4 current, Vector4 target, float maxDistanceDelta) { Vector4 delta=target-current;float sq=delta.sqrMagnitude; if(sq==0f || (maxDistanceDelta>=0f && maxDistanceDelta*maxDistanceDelta>=sq))return target; float len=(float)Math.Sqrt((double)sq); return delta/len*maxDistanceDelta+current; }
    [Rva(0x6ebdf10)] public static Vector4 Scale(Vector4 a, Vector4 b) { return new Vector4(a.x*b.x,a.y*b.y,a.z*b.z,a.w*b.w); }
    [Rva(0x6ecbaf0)] public void Scale(Vector4 scale) { x*=scale.x;y*=scale.y;z*=scale.z;w*=scale.w; }
    [Rva(0x1233580)] public override int GetHashCode() { return x.GetHashCode() ^ (y.GetHashCode()<<2) ^ (z.GetHashCode()>>2) ^ (w.GetHashCode()>>1); }
    [Rva(0x6ecb450)] public override bool Equals(object other) { return other is Vector4 v && Equals(v); }
    [Rva(0x63f4200)] public bool Equals(Vector4 other) { return x==other.x && y==other.y && z==other.z && w==other.w; }
    [Rva(0x6ecb860)] public static Vector4 Normalize(Vector4 a) { float len=Magnitude(a); return len>kEpsilon ? a/len : zeroVector; }
    [Rva(0x6ecb930)] public void Normalize() { this=Normalize(this); }
    [Rva(0x6ec3fd0)] public static float Dot(Vector4 a, Vector4 b) { return ((a.y*b.y+a.x*b.x)+a.z*b.z)+a.w*b.w; }
    [Rva(0x6ecb9e0)] public static Vector4 Project(Vector4 a, Vector4 b) { return (Dot(b,a)/Dot(b,b))*b; }
    [Rva(0x6ecb3d0)] public static float Distance(Vector4 a, Vector4 b) { return Magnitude(a-b); }
    [Rva(0x6ecb510)] public static float Magnitude(Vector4 a) { return (float)Math.Sqrt((double)SqrMagnitude(a)); }
    [Rva(0x6ecb640)] public static Vector4 Min(Vector4 lhs, Vector4 rhs) { return new Vector4(lhs.x<rhs.x?lhs.x:rhs.x,lhs.y<rhs.y?lhs.y:rhs.y,lhs.z<rhs.z?lhs.z:rhs.z,lhs.w<rhs.w?lhs.w:rhs.w); }
    [Rva(0x6ecb5e0)] public static Vector4 Max(Vector4 lhs, Vector4 rhs) { return new Vector4(lhs.x>rhs.x?lhs.x:rhs.x,lhs.y>rhs.y?lhs.y:rhs.y,lhs.z>rhs.z?lhs.z:rhs.z,lhs.w>rhs.w?lhs.w:rhs.w); }
    [Rva(0x6ebdcf0)] public static Vector4 operator +(Vector4 a, Vector4 b) { return new Vector4(a.x+b.x,a.y+b.y,a.z+b.z,a.w+b.w); }
    [Rva(0x6ebdf70)] public static Vector4 operator -(Vector4 a, Vector4 b) { return new Vector4(a.x-b.x,a.y-b.y,a.z-b.z,a.w-b.w); }
    [Rva(0x6ecc330)] public static Vector4 operator -(Vector4 a) { return new Vector4(-a.x,-a.y,-a.z,-a.w); }
    [Rva(0x6ebde70)] public static Vector4 operator *(Vector4 a, float d) { return new Vector4(d*a.x,d*a.y,d*a.z,d*a.w); }
    [Rva(0x6ebdec0)] public static Vector4 operator *(float d, Vector4 a) { return new Vector4(d*a.x,d*a.y,d*a.z,d*a.w); }
    [Rva(0x6ebdd50)] public static Vector4 operator /(Vector4 a, float d) { return new Vector4(a.x/d,a.y/d,a.z/d,a.w/d); }
    [Rva(0x6ecc1b0)] public static bool operator ==(Vector4 lhs, Vector4 rhs) { return (lhs-rhs).sqrMagnitude < 9.999999439624929e-11f; }
    [Rva(0x6ecc2c0)] public static bool operator !=(Vector4 lhs, Vector4 rhs) { return !(lhs==rhs); }
    [Rva(0x6ecc230)] public static implicit operator Vector4(Vector3 v) { return new Vector4(v.x,v.y,v.z,0f); }
    [Rva(0x6ecc210)] public static implicit operator Vector3(Vector4 v) { return new Vector3(v.x,v.y,v.z); }
    [Rva(0x6ecc280)] public static implicit operator Vector4(Vector2 v) { return new Vector4(v.x,v.y,0f,0f); }
    [Rva(0x6eab9e0)] public static implicit operator Vector2(Vector4 v) { return new Vector2(v.x,v.y); }
    [Rva(0x6ecbe00)] public override string ToString() { return ToString(null,null); }
    [Rva(0x6ecbdf0)] public string ToString(string format) { return ToString(format,null); }
    [Rva(0x6ecbb80)] public string ToString(string format, IFormatProvider formatProvider) { if(string.IsNullOrEmpty(format))format="F2"; formatProvider??=System.Globalization.CultureInfo.InvariantCulture.NumberFormat; return string.Format("({0}, {1}, {2}, {3})",x.ToString(format,formatProvider),y.ToString(format,formatProvider),z.ToString(format,formatProvider),w.ToString(format,formatProvider)); }
    [Rva(0x6ecbb30)] public static float SqrMagnitude(Vector4 a) { return ((a.y*a.y+a.x*a.x)+a.z*a.z)+a.w*a.w; }
    [Rva(0x6ecbb30)] public float SqrMagnitude() { return ((y*y+x*x)+z*z)+w*w; }
    static Vector4() { } // .cctor 0x6ecbe10: static data is imported from original memory
}
