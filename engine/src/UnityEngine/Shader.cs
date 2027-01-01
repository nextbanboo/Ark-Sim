using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class Shader : Object
{
    public bool isSupported
    {
        [Rva(0x6eb5c40)] [Visual] get { return default; }
    }
    public DisableBatchingType disableBatching
    {
        [Rva(0x6eb5c00)] [Visual] get { return default; }
    }
    [Rva(0x6eb4db0)] [Visual] public static Shader Find(string name) { return default; }
    [Rva(0x6eb4d70)] [Visual] public static void EnableKeyword(string keyword) { }
    [Rva(0x6eb4d30)] [Visual] public static void DisableKeyword(string keyword) { }
    [Rva(0x6eb5b70)] [Visual] public static int TagToID(string name) { return default; }
    [Rva(0x6eb4e50)] [Visual] public static int PropertyToID(string name) { return default; }
    [Rva(0x6eb51b0)] [Visual] public static void SetGlobalFloatImpl(int name, float value) { }
    [Rva(0x6eb5a70)] [Visual] public static void SetGlobalVectorImpl(int name, Vector4 value) { }
    [Rva(0x6eb55e0)] [Visual] public static void SetGlobalMatrixImpl(int name, Matrix4x4 value) { }
    [Rva(0x6eb5710)] [Visual] public static void SetGlobalTextureImpl(int name, Texture value) { }
    [Rva(0x6eb4e10)] [Visual] public static float GetGlobalFloatImpl(int name) { return default; }
    [Rva(0x6eb4f40)] [Visual] public static void SetGlobalFloatArrayImpl(int name, float[] values, int count) { }
    [Rva(0x6eb57c0)] [Visual] public static void SetGlobalVectorArrayImpl(int name, Vector4[] values, int count) { }
    [Rva(0x6eb5330)] [Visual] public static void SetGlobalMatrixArrayImpl(int name, Matrix4x4[] values, int count) { }
    [Rva(0x6eb5050)] [Visual] public static void SetGlobalFloatArray(int name, float[] values, int count) { }
    [Rva(0x6eb5810)] [Visual] public static void SetGlobalVectorArray(int name, Vector4[] values, int count) { }
    [Rva(0x6eb5440)] [Visual] public static void SetGlobalMatrixArray(int name, Matrix4x4[] values, int count) { }
    [Rva(0x6eb5270)] [Visual] public static void SetGlobalInt(string name, int value) { }
    [Rva(0x6eb52e0)] [Visual] public static void SetGlobalInt(int nameID, int value) { }
    [Rva(0x6eb5200)] [Visual] public static void SetGlobalFloat(string name, float value) { }
    [Rva(0x6eb51b0)] [Visual] public static void SetGlobalFloat(int nameID, float value) { }
    [Rva(0x6eb5ab0)] [Visual] public static void SetGlobalVector(string name, Vector4 value) { }
    [Rva(0x6eb5b30)] [Visual] public static void SetGlobalVector(int nameID, Vector4 value) { }
    [Rva(0x6eb4e90)] [Visual] public static void SetGlobalColor(string name, Color value) { }
    [Rva(0x6eb5620)] [Visual] public static void SetGlobalMatrix(string name, Matrix4x4 value) { }
    [Rva(0x6eb56b0)] [Visual] public static void SetGlobalMatrix(int nameID, Matrix4x4 value) { }
    [Rva(0x6eb5750)] [Visual] public static void SetGlobalTexture(string name, Texture value) { }
    [Rva(0x6eb5710)] [Visual] public static void SetGlobalTexture(int nameID, Texture value) { }
    [Rva(0x6eb4f90)] [Visual] public static void SetGlobalFloatArray(int nameID, float[] values) { }
    [Rva(0x6eb5970)] [Visual] public static void SetGlobalVectorArray(int nameID, Vector4[] values) { }
    [Rva(0x6eb5380)] [Visual] public static void SetGlobalMatrixArray(int nameID, Matrix4x4[] values) { }
    [Rva(0x6eb4e10)] [Visual] public static float GetGlobalFloat(int nameID) { return default; }
    [Rva(0x6eb5bb0)] [Visual] public Shader() { }
}
