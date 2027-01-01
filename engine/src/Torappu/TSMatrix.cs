using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct TSMatrix
{
    public FP M11;
    public FP M12;
    public FP M13;
    public FP M21;
    public FP M22;
    public FP M23;
    public FP M31;
    public FP M32;
    public FP M33;
    public static TSMatrix InternalIdentity;
    public static TSMatrix Identity;
    public static TSMatrix Zero;

    public TSVector3 eulerAngles
    {
        [Rva(0x6a62c60)] get { throw new NoImpl(0x6a62c60); }
    }
    static TSMatrix() { } // .cctor 0x6a62ac0: static data is imported from original memory
    [Rva(0x6a5ef70)] public static TSMatrix CreateFromYawPitchRoll(FP yaw, FP pitch, FP roll) { throw new NoImpl(0x6a5ef70); }
    [Rva(0x6a5f050)] public static TSMatrix CreateRotationX(FP radians) { throw new NoImpl(0x6a5f050); }
    [Rva(0x6a5f170)] public static void CreateRotationX(FP radians, out TSMatrix result) { throw new NoImpl(0x6a5f170); }
    [Rva(0x6a5f410)] public static TSMatrix CreateRotationY(FP radians) { throw new NoImpl(0x6a5f410); }
    [Rva(0x6a5f2c0)] public static void CreateRotationY(FP radians, out TSMatrix result) { throw new NoImpl(0x6a5f2c0); }
    [Rva(0x6a5f690)] public static TSMatrix CreateRotationZ(FP radians) { throw new NoImpl(0x6a5f690); }
    [Rva(0x6a5f540)] public static void CreateRotationZ(FP radians, out TSMatrix result) { throw new NoImpl(0x6a5f540); }
    [Rva(0x6a62c10)] public TSMatrix(FP m11, FP m12, FP m13, FP m21, FP m22, FP m23, FP m31, FP m32, FP m33) : this() { throw new NoImpl(0x6a62c10); }
    [Rva(0x6a61450)] public static TSMatrix Multiply(TSMatrix matrix1, TSMatrix matrix2) { throw new NoImpl(0x6a61450); }
    [Rva(0x6a614e0)] public static void Multiply(ref TSMatrix matrix1, ref TSMatrix matrix2, out TSMatrix result) { throw new NoImpl(0x6a614e0); }
    [Rva(0x6a5e340)] public static TSMatrix Add(TSMatrix matrix1, TSMatrix matrix2) { throw new NoImpl(0x6a5e340); }
    [Rva(0x6a5e260)] public static void Add(ref TSMatrix matrix1, ref TSMatrix matrix2, out TSMatrix result) { throw new NoImpl(0x6a5e260); }
    [Rva(0x6a5fe50)] public static TSMatrix Inverse(TSMatrix matrix) { throw new NoImpl(0x6a5fe50); }
    [Rva(0x6a5f7c0)] public FP Determinant() { throw new NoImpl(0x6a5f7c0); }
    [Rva(0x6a60a70)] public static void Invert(ref TSMatrix matrix, out TSMatrix result) { throw new NoImpl(0x6a60a70); }
    [Rva(0x6a5fed0)] public static void Inverse(ref TSMatrix matrix, out TSMatrix result) { throw new NoImpl(0x6a5fed0); }
    [Rva(0x6a613c0)] public static TSMatrix Multiply(TSMatrix matrix1, FP scaleFactor) { throw new NoImpl(0x6a613c0); }
    [Rva(0x6a622c0)] public static void Multiply(ref TSMatrix matrix1, FP scaleFactor, out TSMatrix result) { throw new NoImpl(0x6a622c0); }
    [Rva(0x6a5e9a0)] public static TSMatrix CreateFromLookAt(TSVector3 position, TSVector3 target) { throw new NoImpl(0x6a5e9a0); }
    [Rva(0x6a61130)] public static TSMatrix LookAt(TSVector3 forward, TSVector3 upwards) { throw new NoImpl(0x6a61130); }
    [Rva(0x6a611e0)] public static void LookAt(TSVector3 forward, TSVector3 upwards, out TSMatrix result) { throw new NoImpl(0x6a611e0); }
    [Rva(0x6a5eb50)] public static TSMatrix CreateFromQuaternion(TSQuaternion quaternion) { throw new NoImpl(0x6a5eb50); }
    [Rva(0x6a5ebd0)] public static void CreateFromQuaternion(ref TSQuaternion quaternion, out TSMatrix result) { throw new NoImpl(0x6a5ebd0); }
    [Rva(0x6a629c0)] public static TSMatrix Transpose(TSMatrix matrix) { throw new NoImpl(0x6a629c0); }
    [Rva(0x6a62a70)] public static void Transpose(ref TSMatrix matrix, out TSMatrix result) { throw new NoImpl(0x6a62a70); }
    [Rva(0x6a63790)] public static TSMatrix operator *(TSMatrix value1, TSMatrix value2) { throw new NoImpl(0x6a63790); }
    [Rva(0x6a62950)] public FP Trace() { throw new NoImpl(0x6a62950); }
    [Rva(0x6a63000)] public static TSMatrix operator +(TSMatrix value1, TSMatrix value2) { throw new NoImpl(0x6a63000); }
    [Rva(0x6a63820)] public static TSMatrix operator -(TSMatrix value1, TSMatrix value2) { throw new NoImpl(0x6a63820); }
    [Rva(0x6a63090)] public static bool operator ==(TSMatrix value1, TSMatrix value2) { throw new NoImpl(0x6a63090); }
    [Rva(0x6a63410)] public static bool operator !=(TSMatrix value1, TSMatrix value2) { throw new NoImpl(0x6a63410); }
    [Rva(0x6a5fb30)] public override bool Equals(object obj) { throw new NoImpl(0x6a5fb30); }
    [Rva(0x6a5fd40)] public override int GetHashCode() { throw new NoImpl(0x6a5fd40); }
    [Rva(0x6a5e460)] public static void CreateFromAxisAngle(ref TSVector3 axis, FP angle, out TSMatrix result) { throw new NoImpl(0x6a5e460); }
    [Rva(0x6a5e3d0)] public static TSMatrix AngleAxis(FP angle, TSVector3 axis) { throw new NoImpl(0x6a5e3d0); }
    [Rva(0x6a62510)] public override string ToString() { throw new NoImpl(0x6a62510); }
}
