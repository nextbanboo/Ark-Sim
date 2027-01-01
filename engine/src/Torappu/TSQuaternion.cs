using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct TSQuaternion
{
    public FP x;
    public FP y;
    public FP z;
    public FP w;
    public static TSQuaternion identity;

    public TSVector3 eulerAngles
    {
        [Rva(0x6a675e0)] get { throw new NoImpl(0x6a675e0); }
    }
    static TSQuaternion() { } // .cctor 0x6a67550: static data is imported from original memory
    [Rva(0x445c910)] public TSQuaternion(FP x, FP y, FP z, FP w) : this() { throw new NoImpl(0x445c910); }
    [Rva(0x445c910)] public void Set(FP new_x, FP new_y, FP new_z, FP new_w) { throw new NoImpl(0x445c910); }
    [Rva(0x6a66c30)] public void SetFromToRotation(TSVector3 fromDirection, TSVector3 toDirection) { throw new NoImpl(0x6a66c30); }
    [Rva(0x6a63d50)] public static FP Angle(TSQuaternion a, TSQuaternion b) { throw new NoImpl(0x6a63d50); }
    [Rva(0x6a639f0)] public static TSQuaternion Add(TSQuaternion quaternion1, TSQuaternion quaternion2) { throw new NoImpl(0x6a639f0); }
    [Rva(0x6a65b10)] public static TSQuaternion LookRotation(TSVector3 forward) { throw new NoImpl(0x6a65b10); }
    [Rva(0x6a65cf0)] public static TSQuaternion LookRotation(TSVector3 forward, TSVector3 upwards) { throw new NoImpl(0x6a65cf0); }
    [Rva(0x6a66d20)] public static TSQuaternion Slerp(TSQuaternion from, TSQuaternion to, FP t) { throw new NoImpl(0x6a66d20); }
    [Rva(0x6a66810)] public static TSQuaternion RotateTowards(TSQuaternion from, TSQuaternion to, FP maxDegreesDelta) { throw new NoImpl(0x6a66810); }
    [Rva(0x6a64da0)] public static TSQuaternion Euler(FP x, FP y, FP z) { throw new NoImpl(0x6a64da0); }
    [Rva(0x6a64f20)] public static TSQuaternion Euler(TSVector3 eulerAngles) { throw new NoImpl(0x6a64f20); }
    [Rva(0x6a63a70)] public static TSQuaternion AngleAxis(FP angle, TSVector3 axis) { throw new NoImpl(0x6a63a70); }
    [Rva(0x6a64650)] public static void CreateFromYawPitchRoll(FP yaw, FP pitch, FP roll, out TSQuaternion result) { throw new NoImpl(0x6a64650); }
    [Rva(0x6a63950)] public static void Add(ref TSQuaternion quaternion1, ref TSQuaternion quaternion2, out TSQuaternion result) { throw new NoImpl(0x6a63950); }
    [Rva(0x6a63f10)] public static TSQuaternion Conjugate(TSQuaternion value) { throw new NoImpl(0x6a63f10); }
    [Rva(0x6a64bd0)] public static FP Dot(TSQuaternion a, TSQuaternion b) { throw new NoImpl(0x6a64bd0); }
    [Rva(0x6a65340)] public static TSQuaternion Inverse(TSQuaternion rotation) { throw new NoImpl(0x6a65340); }
    [Rva(0x6a65110)] public static TSQuaternion FromToRotation(TSVector3 fromVector, TSVector3 toVector) { throw new NoImpl(0x6a65110); }
    [Rva(0x6a65840)] public static TSQuaternion Lerp(TSQuaternion a, TSQuaternion b, FP t) { throw new NoImpl(0x6a65840); }
    [Rva(0x6a65620)] public static TSQuaternion LerpUnclamped(TSQuaternion a, TSQuaternion b, FP t) { throw new NoImpl(0x6a65620); }
    [Rva(0x6a670f0)] public static TSQuaternion Subtract(TSQuaternion quaternion1, TSQuaternion quaternion2) { throw new NoImpl(0x6a670f0); }
    [Rva(0x6a67170)] public static void Subtract(ref TSQuaternion quaternion1, ref TSQuaternion quaternion2, out TSQuaternion result) { throw new NoImpl(0x6a67170); }
    [Rva(0x6a66520)] public static TSQuaternion Multiply(TSQuaternion quaternion1, TSQuaternion quaternion2) { throw new NoImpl(0x6a66520); }
    [Rva(0x6a66150)] public static void Multiply(ref TSQuaternion quaternion1, ref TSQuaternion quaternion2, out TSQuaternion result) { throw new NoImpl(0x6a66150); }
    [Rva(0x6a65e90)] public static TSQuaternion Multiply(TSQuaternion quaternion1, FP scaleFactor) { throw new NoImpl(0x6a65e90); }
    [Rva(0x6a66010)] public static void Multiply(ref TSQuaternion quaternion1, FP scaleFactor, out TSQuaternion result) { throw new NoImpl(0x6a66010); }
    [Rva(0x6a665a0)] public void Normalize() { throw new NoImpl(0x6a665a0); }
    [Rva(0x6a645e0)] public static TSQuaternion CreateFromMatrix(TSMatrix matrix) { throw new NoImpl(0x6a645e0); }
    [Rva(0x6a63fe0)] public static void CreateFromMatrix(ref TSMatrix matrix, out TSQuaternion result) { throw new NoImpl(0x6a63fe0); }
    [Rva(0x6a68130)] public static TSQuaternion operator *(TSQuaternion value1, TSQuaternion value2) { throw new NoImpl(0x6a68130); }
    [Rva(0x6a67af0)] public static TSQuaternion operator +(TSQuaternion value1, TSQuaternion value2) { throw new NoImpl(0x6a67af0); }
    [Rva(0x6a681b0)] public static TSQuaternion operator -(TSQuaternion value1, TSQuaternion value2) { throw new NoImpl(0x6a681b0); }
    [Rva(0x6a67b70)] public static TSVector3 operator *(TSQuaternion quat, TSVector3 vec) { throw new NoImpl(0x6a67b70); }
    [Rva(0x6a67210)] public override string ToString() { throw new NoImpl(0x6a67210); }
}
