using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class MaterialPropertyBlock
{
    public nint m_Ptr;

    public bool isEmpty
    {
        [Rva(0x6ea3fd0)] [Visual] get { return default; }
    }
    [Rva(0x6ea3260)] [Visual] public Color GetColorImpl(int name) { return default; }
    [Rva(0x6ea3840)] [Visual] public void SetFloatImpl(int name, float value) { }
    [Rva(0x6ea3e60)] [Visual] public void SetVectorImpl(int name, Vector4 value) { }
    [Rva(0x6ea3470)] [Visual] public void SetColorImpl(int name, Color value) { }
    [Rva(0x6ea39e0)] [Visual] public void SetMatrixImpl(int name, Matrix4x4 value) { }
    [Rva(0x6ea3aa0)] [Visual] public void SetTextureImpl(int name, Texture value) { }
    [Rva(0x6ea33d0)] [Visual] public void SetBufferImpl(int name, ComputeBuffer value) { }
    [Rva(0x6ea35a0)] [Visual] public void SetFloatArrayImpl(int name, float[] values, int count) { }
    [Rva(0x6ea3b70)] [Visual] public void SetVectorArrayImpl(int name, Vector4[] values, int count) { }
    [Rva(0x6ea3020)] [Visual] public static nint CreateImpl() { return default; }
    [Rva(0x6ea3050)] [Visual] public static void DestroyImpl(nint mpb) { }
    [Rva(0x6ea2f90)] [Visual] public void Clear(bool keepMemory) { }
    [Rva(0x6ea2fe0)] [Visual] public void Clear() { }
    [Rva(0x6ea3600)] [Visual] public void SetFloatArray(int name, float[] values, int count) { }
    [Rva(0x6ea3ca0)] [Visual] public void SetVectorArray(int name, Vector4[] values, int count) { }
    [Rva(0x6ea3f90)] [Visual] public MaterialPropertyBlock() { }
    [Rva(0x6ea3090)] [Visual] public void Dispose() { }
    [Rva(0x6ea3910)] [Visual] public void SetInt(string name, int value) { }
    [Rva(0x6ea3890)] [Visual] public void SetFloat(string name, float value) { }
    [Rva(0x6ea3840)] [Visual] public void SetFloat(int nameID, float value) { }
    [Rva(0x6ea3f00)] [Visual] public void SetVector(string name, Vector4 value) { }
    [Rva(0x6ea3eb0)] [Visual] public void SetVector(int nameID, Vector4 value) { }
    [Rva(0x6ea3510)] [Visual] public void SetColor(string name, Color value) { }
    [Rva(0x6ea34c0)] [Visual] public void SetColor(int nameID, Color value) { }
    [Rva(0x6ea3a30)] [Visual] public void SetMatrix(int nameID, Matrix4x4 value) { }
    [Rva(0x6ea33d0)] [Visual] public void SetBuffer(int nameID, ComputeBuffer value) { }
    [Rva(0x6ea3af0)] [Visual] public void SetTexture(string name, Texture value) { }
    [Rva(0x6ea3aa0)] [Visual] public void SetTexture(int nameID, Texture value) { }
    [Rva(0x6ea3770)] [Visual] public void SetFloatArray(int nameID, float[] values) { }
    [Rva(0x6ea3bd0)] [Visual] public void SetVectorArray(int nameID, Vector4[] values) { }
    [Rva(0x6ea3330)] [Visual] public Color GetColor(string name) { return default; }
    [Rva(0x6ea32c0)] [Visual] public Color GetColor(int nameID) { return default; }
}
