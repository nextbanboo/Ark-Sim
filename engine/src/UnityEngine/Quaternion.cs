using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct Quaternion : IEquatable<Quaternion>, IFormattable
{
    public float x;
    public float y;
    public float z;
    public float w;
    public static Quaternion identityQuaternion;
    public const float kEpsilon = 9.99999997e-07f;

    public float this[int index]
    {
        [Rva(0x1450d50)] get { return index switch {0=>x,1=>y,2=>z,3=>w,_=>throw new IndexOutOfRangeException("Invalid Quaternion index!")}; }
        [Rva(0x6ec5a40)] set { switch(index){case 0:x=value;break;case 1:y=value;break;case 2:z=value;break;case 3:w=value;break;default:throw new IndexOutOfRangeException("Invalid Quaternion index!");} }
    }
    public static Quaternion identity
    {
        [Rva(0x6ec5670)] get { return identityQuaternion; }
    }
    public Vector3 eulerAngles
    {
        [Rva(0x6ec5560)] get { return Internal_MakePositive(Internal_ToEulerRad(this)*57.295780181884766f); }
        [Rva(0x6ec5ae0)] set { this=Internal_FromEulerRad(value*0.01745329238474369f); }
    }
    public Quaternion normalized
    {
        [Rva(0x6ec56c0)] get { return Normalize(this); }
    }
    [Rva(0x6ec4360)] public static Quaternion FromToRotation(Vector3 fromDirection, Vector3 toDirection) { return _FromToAny(fromDirection, toDirection); }
    [Rva(0x6ec46a0)] public static Quaternion Inverse(Quaternion rotation) { return new Quaternion(-rotation.x,-rotation.y,-rotation.z,rotation.w); }
    [Rva(0x6ec5100)] public static Quaternion Slerp(Quaternion a, Quaternion b, float t) { return SlerpUnclamped(a,b,t<0f?0f:t>1f?1f:t); }
    [Rva(0x6ec5020)] public static Quaternion SlerpUnclamped(Quaternion a, Quaternion b, float t) { float dot=((b.x*a.x+b.y*a.y)+b.z*a.z)+b.w*a.w; if(dot<0f){dot=-dot;b=new Quaternion(-b.x,-b.y,-b.z,-b.w);} if(!(dot<0.95f))return LerpUnclamped(a,b,t); float theta=_Crt.Acosf(dot,false),inv=1f/_Crt.Sinf(theta),s2=_Crt.Sinf(theta*t),s1=_Crt.Sinf((1f-t)*theta);return new Quaternion((a.x*s1+b.x*s2)*inv,(a.y*s1+b.y*s2)*inv,(a.z*s1+b.z*s2)*inv,(a.w*s1+b.w*s2)*inv); }
    [Rva(0x6ec4850)] public static Quaternion Lerp(Quaternion a, Quaternion b, float t) { return LerpUnclamped(a,b,t<0f?0f:t>1f?1f:t); }
    [Rva(0x6ec4770)] public static Quaternion LerpUnclamped(Quaternion a, Quaternion b, float t) { float dot=((b.x*a.x+b.y*a.y)+b.z*a.z)+b.w*a.w;if(dot<0f)b=new Quaternion(-b.x,-b.y,-b.z,-b.w);float x=t*(b.x-a.x)+a.x; float y=t*(b.y-a.y)+a.y; float z=t*(b.z-a.z)+a.z; float w=t*(b.w-a.w)+a.w; float len=MathF.Sqrt(((x*x+y*y)+z*z)+w*w);return new Quaternion(x/len,y/len,z/len,w/len); }
    [Rva(0x6ec4410)] public static Quaternion Internal_FromEulerRad(Vector3 euler) { return _FromEuler(euler); }
    [Rva(0x6ec4600)] public static Vector3 Internal_ToEulerRad(Quaternion rotation) { return _ToEuler(rotation); }
    [Rva(0x6ec4550)] public static void Internal_ToAxisAngleRad(Quaternion q, out Vector3 axis, out float angle) { throw new NoImpl(0x6ec4550); }
    [Rva(0x6ec3e60)] public static Quaternion AngleAxis(float angle, Vector3 axis) { float len=MathF.Sqrt((axis.x*axis.x+axis.y*axis.y)+axis.z*axis.z);if(!(len>1e-6f))return new Quaternion(0f,0f,0f,1f);float turn=angle/360f;float half=((turn+turn)*3.1415927410125732f)*0.5f;float ca=_Crt.Cosf(half),k=_Crt.Sinf(half)/len;return new Quaternion(axis.x*k,axis.y*k,axis.z*k,ca); }
    [Rva(0x6ec49e0)] public static Quaternion LookRotation(Vector3 forward, Vector3 upwards) { return _Look(forward, upwards); }
    [Rva(0x6ec4920)] public static Quaternion LookRotation(Vector3 forward) { return LookRotation(forward,Vector3.up); }
    [Rva(0x6d2fb90)] public Quaternion(float x, float y, float z, float w) : this() { this.x=x;this.y=y;this.z=z;this.w=w; }
    [Rva(0x6d2fb90)] public void Set(float newX, float newY, float newZ, float newW) { x=newX;y=newY;z=newZ;w=newW; }
    [Rva(0x6ec57c0)] public static Quaternion operator *(Quaternion lhs, Quaternion rhs) { return new Quaternion(lhs.w * rhs.x + lhs.x * rhs.w + lhs.y * rhs.z - lhs.z * rhs.y, lhs.w * rhs.y + lhs.y * rhs.w + lhs.z * rhs.x - lhs.x * rhs.z, lhs.w * rhs.z + lhs.z * rhs.w + lhs.x * rhs.y - lhs.y * rhs.x, lhs.w * rhs.w - lhs.x * rhs.x - lhs.y * rhs.y - lhs.z * rhs.z); }
    [Rva(0x6ec58d0)] public static Vector3 operator *(Quaternion rotation, Vector3 point) { float x = rotation.x * 2f, y = rotation.y * 2f, z = rotation.z * 2f, xx = rotation.x * x, yy = rotation.y * y, zz = rotation.z * z, xy = rotation.x * y, xz = rotation.x * z, yz = rotation.y * z, wx = rotation.w * x, wy = rotation.w * y, wz = rotation.w * z; return new Vector3((1f - (yy + zz)) * point.x + (xy - wz) * point.y + (xz + wy) * point.z, (xy + wz) * point.x + (1f - (xx + zz)) * point.y + (yz - wx) * point.z, (xz - wy) * point.x + (yz + wx) * point.y + (1f - (xx + yy)) * point.z); }
    [Rva(0x6ec46f0)] public static bool IsEqualUsingDot(float dot) { return dot>0.9999989867210388f; }
    [Rva(0x6ec5700)] public static bool operator ==(Quaternion lhs, Quaternion rhs) { return IsEqualUsingDot(Dot(rhs,lhs)); }
    [Rva(0x6ec5760)] public static bool operator !=(Quaternion lhs, Quaternion rhs) { return !(lhs==rhs); }
    [Rva(0x6ec3fd0)] public static float Dot(Quaternion a, Quaternion b) { return ((a.y*b.y+a.x*b.x)+a.z*b.z)+a.w*b.w; }
    [Rva(0x6ec4f00)] public void SetLookRotation(Vector3 view) { this=LookRotation(view,Vector3.up); }
    [Rva(0x6ec4e80)] public void SetLookRotation(Vector3 view, Vector3 up) { this=LookRotation(view,up); }
    [Rva(0x6ec3ec0)] public static float Angle(Quaternion a, Quaternion b) { float d=MathF.Abs(Dot(b,a));d=d<1f?d:1f;if(IsEqualUsingDot(d))return 0f; float arc=_Crt.Acosf(d,true); return (arc+arc)*57.295780181884766f; }
    [Rva(0x6ec4460)] public static Vector3 Internal_MakePositive(Vector3 euler) { if(euler.x< -0.005729577969759703f)euler.x+=360f; else if(euler.x>359.9942626953125f)euler.x-=360f; if(euler.y< -0.005729577969759703f)euler.y+=360f; else if(euler.y>359.9942626953125f)euler.y-=360f; if(euler.z< -0.005729577969759703f)euler.z+=360f; else if(euler.z>359.9942626953125f)euler.z-=360f; return euler; }
    [Rva(0x6ec4280)] public static Quaternion Euler(float x, float y, float z) { return Internal_FromEulerRad(new Vector3(x,y,z)*0.01745329238474369f); }
    [Rva(0x6ec41f0)] public static Quaternion Euler(Vector3 euler) { return Internal_FromEulerRad(euler*0.01745329238474369f); }
    [Rva(0x6ec5170)] public void ToAngleAxis(out float angle, out Vector3 axis) { Internal_ToAxisAngleRad(this,out axis,out angle);angle*=57.295780181884766f; }
    [Rva(0x6ec4e00)] public void SetFromToRotation(Vector3 fromDirection, Vector3 toDirection) { this=FromToRotation(fromDirection,toDirection); }
    [Rva(0x6ec4b80)] public static Quaternion RotateTowards(Quaternion from, Quaternion to, float maxDegreesDelta) { float a=Angle(from,to);if(a==0f)return to;float t=maxDegreesDelta/a;return SlerpUnclamped(from,to,t>1f?1f:t); }
    [Rva(0x6ec4a70)] public static Quaternion Normalize(Quaternion q) { float m = (float)Math.Sqrt(Dot(q, q)); return m < Mathf.Epsilon ? identity : new Quaternion(q.x / m, q.y / m, q.z / m, q.w / m); }
    [Rva(0x6ec4a40)] public void Normalize() { this=Normalize(this); }
    [Rva(0x1233580)] public override int GetHashCode() { return x.GetHashCode()^(y.GetHashCode()<<2)^(z.GetHashCode()>>2)^(w.GetHashCode()>>1); }
    [Rva(0x6ec4010)] public override bool Equals(object other) { return other is Quaternion q && Equals(q); }
    [Rva(0x6ebd110)] public bool Equals(Quaternion other) { return x.Equals(other.x)&&y.Equals(other.y)&&z.Equals(other.z)&&w.Equals(other.w); }
    [Rva(0x6ec5510)] public override string ToString() { return ToString(null,null); }
    [Rva(0x6ec5290)] public string ToString(string format) { return ToString(format,null); }
    [Rva(0x6ec52a0)] public string ToString(string format, IFormatProvider formatProvider) { if(string.IsNullOrEmpty(format))format="F5";formatProvider??=System.Globalization.CultureInfo.InvariantCulture.NumberFormat;return string.Format("({0}, {1}, {2}, {3})",x.ToString(format,formatProvider),y.ToString(format,formatProvider),z.ToString(format,formatProvider),w.ToString(format,formatProvider)); }
    [Rva(0x6ec4180)] public static Quaternion EulerRotation(float x, float y, float z) { return Internal_FromEulerRad(new Vector3(x,y,z)); }
    [Rva(0x6ec4110)] public static Quaternion EulerRotation(Vector3 euler) { return Internal_FromEulerRad(euler); }
    [Rva(0x6ec4da0)] public void SetEulerRotation(float x, float y, float z) { this=Internal_FromEulerRad(new Vector3(x,y,z)); }
    [Rva(0x6ec4d40)] public void SetEulerRotation(Vector3 euler) { this=Internal_FromEulerRad(euler); }
    [Rva(0x6ec5220)] public Vector3 ToEuler() { return Internal_ToEulerRad(this); }
    [Rva(0x6ec4180)] public static Quaternion EulerAngles(float x, float y, float z) { return Internal_FromEulerRad(new Vector3(x,y,z)); }
    [Rva(0x6ec4110)] public static Quaternion EulerAngles(Vector3 euler) { return Internal_FromEulerRad(euler); }
    [Rva(0x6ec51d0)] public void ToAxisAngle(out Vector3 axis, out float angle) { Internal_ToAxisAngleRad(this,out axis,out angle); }
    [Rva(0x6ec4da0)] public void SetEulerAngles(float x, float y, float z) { this=Internal_FromEulerRad(new Vector3(x,y,z)); }
    [Rva(0x6ec4d40)] public void SetEulerAngles(Vector3 euler) { this=Internal_FromEulerRad(euler); }
    [Rva(0x6ec5220)] public static Vector3 ToEulerAngles(Quaternion rotation) { return Internal_ToEulerRad(rotation); }
    [Rva(0x6ec5220)] public Vector3 ToEulerAngles() { return Internal_ToEulerRad(this); }
    [Rva(0x6ec4cc0)] public void SetAxisAngle(Vector3 axis, float angle) { this=AngleAxis(angle*57.295780181884766f,axis); }
    [Rva(0x6ec3f50)] public static Quaternion AxisAngle(Vector3 axis, float angle) { return AngleAxis(angle*57.295780181884766f,axis); }
    static Quaternion() { } // .cctor 0x6ec5520: static data is imported from original memory
}
