using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct Matrix4x4 : IEquatable<Matrix4x4>, IFormattable
{
    public float m00;
    public float m10;
    public float m20;
    public float m30;
    public float m01;
    public float m11;
    public float m21;
    public float m31;
    public float m02;
    public float m12;
    public float m22;
    public float m32;
    public float m03;
    public float m13;
    public float m23;
    public float m33;
    public static Matrix4x4 zeroMatrix;
    public static Matrix4x4 identityMatrix;

    public Quaternion rotation
    {
        [Rva(0x6ec2730)] get { throw new NoImpl(0x6ec2730); }
    }
    public Vector3 lossyScale
    {
        [Rva(0x6ec26c0)] get { throw new NoImpl(0x6ec26c0); }
    }
    public float determinant
    {
        [Rva(0x6ec0c30)] get { throw new NoImpl(0x6ec0c30); }
    }
    public FrustumPlanes decomposeProjection
    {
        [Rva(0x6ec2540)] get { throw new NoImpl(0x6ec2540); }
    }
    public Matrix4x4 inverse
    {
        [Rva(0x6ec2610)] get { throw new NoImpl(0x6ec2610); }
    }
    public float this[int row, int column]
    {
        [Rva(0x6ec2530)] get { throw new NoImpl(0x6ec2530); }
        [Rva(0x6ec3160)] set { throw new NoImpl(0x6ec3160); }
    }
    public float this[int index]
    {
        [Rva(0x6ec23d0)] get { throw new NoImpl(0x6ec23d0); }
        [Rva(0x6ec3000)] set { throw new NoImpl(0x6ec3000); }
    }
    public static Matrix4x4 zero
    {
        [Rva(0x6ec2790)] get { throw new NoImpl(0x6ec2790); }
    }
    public static Matrix4x4 identity
    {
        [Rva(0x6ec25b0)] get { throw new NoImpl(0x6ec25b0); }
    }
    [Rva(0x6ec0f30)] public Quaternion GetRotation() { throw new NoImpl(0x6ec0f30); }
    [Rva(0x6ec0e70)] public Vector3 GetLossyScale() { throw new NoImpl(0x6ec0e70); }
    [Rva(0x6ec0c30)] public float GetDeterminant() { throw new NoImpl(0x6ec0c30); }
    [Rva(0x6ec06e0)] public FrustumPlanes DecomposeProjection() { throw new NoImpl(0x6ec06e0); }
    [Rva(0x6ec1a30)] public static Matrix4x4 TRS(Vector3 pos, Quaternion q, Vector3 s) { throw new NoImpl(0x6ec1a30); }
    [Rva(0x6ec1900)] public void SetTRS(Vector3 pos, Quaternion q, Vector3 s) { throw new NoImpl(0x6ec1900); }
    [Rva(0x6ec10d0)] public static bool Inverse3DAffine(Matrix4x4 input, ref Matrix4x4 result) { throw new NoImpl(0x6ec10d0); }
    [Rva(0x6ec1170)] public static Matrix4x4 Inverse(Matrix4x4 m) { throw new NoImpl(0x6ec1170); }
    [Rva(0x6ec1480)] public static Matrix4x4 Ortho(float left, float right, float bottom, float top, float zNear, float zFar) { throw new NoImpl(0x6ec1480); }
    [Rva(0x6ec15b0)] public static Matrix4x4 Perspective(float fov, float aspect, float zNear, float zFar) { throw new NoImpl(0x6ec15b0); }
    [Rva(0x6ec0ab0)] public static Matrix4x4 Frustum(float left, float right, float bottom, float top, float zNear, float zFar) { throw new NoImpl(0x6ec0ab0); }
    [Rva(0x6ec0980)] public static Matrix4x4 Frustum(FrustumPlanes fp) { throw new NoImpl(0x6ec0980); }
    [Rva(0x6ec2360)] public Matrix4x4(Vector4 column0, Vector4 column1, Vector4 column2, Vector4 column3) : this() { throw new NoImpl(0x6ec2360); }
    [Rva(0x6ec0c70)] public override int GetHashCode() { throw new NoImpl(0x6ec0c70); }
    [Rva(0x6ec0740)] public override bool Equals(object other) { throw new NoImpl(0x6ec0740); }
    [Rva(0x6ec07f0)] public bool Equals(Matrix4x4 other) { throw new NoImpl(0x6ec07f0); }
    [Rva(0x6ec2ac0)] public static Matrix4x4 operator *(Matrix4x4 lhs, Matrix4x4 rhs) { throw new NoImpl(0x6ec2ac0); }
    [Rva(0x6ec29a0)] public static Vector4 operator *(Matrix4x4 lhs, Vector4 vector) { throw new NoImpl(0x6ec29a0); }
    [Rva(0x6ec27f0)] public static bool operator ==(Matrix4x4 lhs, Matrix4x4 rhs) { throw new NoImpl(0x6ec27f0); }
    [Rva(0x6ec2930)] public static bool operator !=(Matrix4x4 lhs, Matrix4x4 rhs) { throw new NoImpl(0x6ec2930); }
    [Rva(0x6ec0b60)] public Vector4 GetColumn(int index) { throw new NoImpl(0x6ec0b60); }
    [Rva(0x6ec0f80)] public Vector4 GetRow(int index) { throw new NoImpl(0x6ec0f80); }
    [Rva(0x6ec0ec0)] public Vector3 GetPosition() { throw new NoImpl(0x6ec0ec0); }
    [Rva(0x6ec1890)] public void SetRow(int index, Vector4 row) { throw new NoImpl(0x6ec1890); }
    [Rva(0x6ec1270)] public Vector3 MultiplyPoint(Vector3 point) { throw new NoImpl(0x6ec1270); }
    [Rva(0x6ec11d0)] public Vector3 MultiplyPoint3x4(Vector3 point) { throw new NoImpl(0x6ec11d0); }
    [Rva(0x6ec1370)] public Vector3 MultiplyVector(Vector3 vector) { throw new NoImpl(0x6ec1370); }
    [Rva(0x6ec17f0)] public static Matrix4x4 Scale(Vector3 vector) { throw new NoImpl(0x6ec17f0); }
    [Rva(0x6ec21a0)] public static Matrix4x4 Translate(Vector3 vector) { throw new NoImpl(0x6ec21a0); }
    [Rva(0x6ec1640)] public static Matrix4x4 Rotate(Quaternion q) { throw new NoImpl(0x6ec1640); }
    [Rva(0x6ec1ab0)] public override string ToString() { throw new NoImpl(0x6ec1ab0); }
    [Rva(0x6ec1ac0)] public string ToString(string format, IFormatProvider formatProvider) { throw new NoImpl(0x6ec1ac0); }
    static Matrix4x4() { } // .cctor 0x6ec2240: static data is imported from original memory
}
