using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Material : Object
{
    public Shader shader
    {
        [Rva(0x6ea5c40)] [Visual] get { return default; }
        [Rva(0x6ea6070)] [Visual] set { }
    }
    public Color color
    {
        [Rva(0x6ea57f0)] [Visual] get { return default; }
        [Rva(0x6ea5c80)] [Visual] set { }
    }
    public Texture mainTexture
    {
        [Rva(0x6ea5b00)] [Visual] get { return default; }
        [Rva(0x6ea5f60)] [Visual] set { }
    }
    public Vector2 mainTextureOffset
    {
        [Rva(0x6ea5920)] [Visual] get { return default; }
        [Rva(0x6ea5da0)] [Visual] set { }
    }
    public Vector2 mainTextureScale
    {
        [Rva(0x6ea5a10)] [Visual] get { return default; }
        [Rva(0x6ea5e80)] [Visual] set { }
    }
    public int renderQueue
    {
        [Rva(0x6ea5c00)] [Visual] get { return default; }
        [Rva(0x6ea6030)] [Visual] set { }
    }
    public bool enableInstancing
    {
        [Rva(0x6ea58e0)] [Visual] get { return default; }
        [Rva(0x6ea5d50)] [Visual] set { }
    }
    public int passCount
    {
        [Rva(0x6ea5bc0)] [Visual] get { return default; }
    }
    public string[] shaderKeywords
    {
        [Rva(0x6ea4510)] [Visual] get { return default; }
        [Rva(0x6ea51b0)] [Visual] set { }
    }
    [Rva(0x6ea40f0)] [Visual] public static void CreateWithShader(Material self, Shader shader) { }
    [Rva(0x6ea40a0)] [Visual] public static void CreateWithMaterial(Material self, Material source) { }
    [Rva(0x6ea4140)] [Visual] public static void CreateWithString(Material self) { }
    [Rva(0x6ea5680)] [Visual] public Material(Shader shader) { }
    [Rva(0x6ea5770)] [Visual] public Material(Material source) { }
    [Rva(0x6ea5700)] [Visual] public Material(string contents) { }
    [Rva(0x6ea43e0)] [Visual] public int GetFirstPropertyNameIdByAttribute(UnityEngine.Rendering.ShaderPropertyFlags attributeFlag) { return default; }
    [Rva(0x6ea4ac0)] [Visual] public bool HasProperty(int nameID) { return default; }
    [Rva(0x6ea4b00)] [Visual] public bool HasProperty(string name) { return default; }
    [Rva(0x6ea41d0)] [Visual] public void EnableKeyword(string keyword) { }
    [Rva(0x6ea4180)] [Visual] public void DisableKeyword(string keyword) { }
    [Rva(0x6ea4b70)] [Visual] public bool IsKeywordEnabled(string keyword) { return default; }
    [Rva(0x6ea44d0)] [Visual] public string GetPassName(int pass) { return default; }
    [Rva(0x6ea4550)] [Visual] public string GetTagImpl(string tag, bool currentSubShaderOnly, string defaultValue) { return default; }
    [Rva(0x6ea45c0)] [Visual] public string GetTag(string tag, bool searchFallbacks) { return default; }
    [Rva(0x6ea5170)] [Visual] public bool SetPass(int pass) { return default; }
    [Rva(0x6ea4050)] [Visual] public void CopyPropertiesFromMaterial(Material mat) { }
    [Rva(0x6ea4510)] [Visual] public string[] GetShaderKeywords() { return default; }
    [Rva(0x6ea51b0)] [Visual] public void SetShaderKeywords(string[] names) { }
    [Rva(0x6ea4010)] [Visual] public int ComputeCRC() { return default; }
    [Rva(0x6ea4e10)] [Visual] public void SetFloatImpl(int name, float value) { }
    [Rva(0x6ea4ce0)] [Visual] public void SetColorImpl(int name, Color value) { }
    [Rva(0x6ea5010)] [Visual] public void SetMatrixImpl(int name, Matrix4x4 value) { }
    [Rva(0x6ea5200)] [Visual] public void SetTextureImpl(int name, Texture value) { }
    [Rva(0x6ea4bc0)] [Visual] public void SetBufferImpl(int name, ComputeBuffer value) { }
    [Rva(0x6ea4420)] [Visual] public float GetFloatImpl(int name) { return default; }
    [Rva(0x6ea4270)] [Visual] public Color GetColorImpl(int name) { return default; }
    [Rva(0x6ea4650)] [Visual] public Texture GetTextureImpl(int name) { return default; }
    [Rva(0x6ea47e0)] [Visual] public Vector4 GetTextureScaleAndOffsetImpl(int name) { return default; }
    [Rva(0x6ea52a0)] [Visual] public void SetTextureOffsetImpl(int name, Vector2 offset) { }
    [Rva(0x6ea53d0)] [Visual] public void SetTextureScaleImpl(int name, Vector2 scale) { }
    [Rva(0x6ea4ee0)] [Visual] public void SetInt(string name, int value) { }
    [Rva(0x6ea4f60)] [Visual] public void SetInt(int nameID, int value) { }
    [Rva(0x6ea4e60)] [Visual] public void SetFloat(string name, float value) { }
    [Rva(0x6ea4e10)] [Visual] public void SetFloat(int nameID, float value) { }
    [Rva(0x6ea4d80)] [Visual] public void SetColor(string name, Color value) { }
    [Rva(0x6ea4d30)] [Visual] public void SetColor(int nameID, Color value) { }
    [Rva(0x6ea55c0)] [Visual] public void SetVector(string name, Vector4 value) { }
    [Rva(0x6ea5530)] [Visual] public void SetVector(int nameID, Vector4 value) { }
    [Rva(0x6ea5060)] [Visual] public void SetMatrix(string name, Matrix4x4 value) { }
    [Rva(0x6ea5100)] [Visual] public void SetMatrix(int nameID, Matrix4x4 value) { }
    [Rva(0x6ea54b0)] [Visual] public void SetTexture(string name, Texture value) { }
    [Rva(0x6ea5200)] [Visual] public void SetTexture(int nameID, Texture value) { }
    [Rva(0x6ea4c10)] [Visual] public void SetBuffer(string name, ComputeBuffer value) { }
    [Rva(0x6ea4460)] [Visual] public float GetFloat(string name) { return default; }
    [Rva(0x6ea4420)] [Visual] public float GetFloat(int nameID) { return default; }
    [Rva(0x6ea42d0)] [Visual] public Color GetColor(string name) { return default; }
    [Rva(0x6ea4370)] [Visual] public Color GetColor(int nameID) { return default; }
    [Rva(0x6ea49b0)] [Visual] public Vector4 GetVector(string name) { return default; }
    [Rva(0x6ea4a50)] [Visual] public Vector4 GetVector(int nameID) { return default; }
    [Rva(0x6ea4940)] [Visual] public Texture GetTexture(string name) { return default; }
    [Rva(0x6ea4650)] [Visual] public Texture GetTexture(int nameID) { return default; }
    [Rva(0x6ea52f0)] [Visual] public void SetTextureOffset(string name, Vector2 value) { }
    [Rva(0x6ea52a0)] [Visual] public void SetTextureOffset(int nameID, Vector2 value) { }
    [Rva(0x6ea5420)] [Visual] public void SetTextureScale(string name, Vector2 value) { }
    [Rva(0x6ea53d0)] [Visual] public void SetTextureScale(int nameID, Vector2 value) { }
    [Rva(0x6ea4700)] [Visual] public Vector2 GetTextureOffset(string name) { return default; }
    [Rva(0x6ea4690)] [Visual] public Vector2 GetTextureOffset(int nameID) { return default; }
    [Rva(0x6ea48b0)] [Visual] public Vector2 GetTextureScale(string name) { return default; }
    [Rva(0x6ea4840)] [Visual] public Vector2 GetTextureScale(int nameID) { return default; }
    protected Material() { } // Placeholder: for subclasses and for loading snapshots
}
