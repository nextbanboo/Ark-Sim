using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class CanvasRenderer : Component
{
    public bool _isMask_k__BackingField;

    public bool hasPopInstruction
    {
        [Rva(0x70e8a60)] [Visual] set { }
    }
    public int materialCount
    {
        [Rva(0x70e88f0)] [Visual] get { return default; }
        [Rva(0x70e8ab0)] [Visual] set { }
    }
    public int popMaterialCount
    {
        [Rva(0x70e8af0)] [Visual] set { }
    }
    public int absoluteDepth
    {
        [Rva(0x70e87f0)] [Visual] get { return default; }
    }
    public bool hasMoved
    {
        [Rva(0x70e88b0)] [Visual] get { return default; }
    }
    public bool cullTransparentMesh
    {
        [Rva(0x70e8830)] [Visual] get { return default; }
        [Rva(0x70e89c0)] [Visual] set { }
    }
    public bool cull
    {
        [Rva(0x70e8870)] [Visual] get { return default; }
        [Rva(0x70e8a10)] [Visual] set { }
    }
    public Vector2 clippingSoftness
    {
        [Rva(0x70e8980)] [Visual] set { }
    }
    [Rva(0x70e8400)] [Visual] public void SetColor(Color color) { }
    [Rva(0x70e8250)] [Visual] public Color GetColor() { return default; }
    [Rva(0x70e81b0)] [Visual] public void EnableRectClipping(Rect rect) { }
    [Rva(0x70e8120)] [Visual] public void DisableRectClipping() { }
    [Rva(0x70e8570)] [Visual] public void SetMaterial(Material material, int index) { }
    [Rva(0x70e8320)] [Visual] public Material GetMaterial(int index) { return default; }
    [Rva(0x70e8620)] [Visual] public void SetPopMaterial(Material material, int index) { }
    [Rva(0x70e8680)] [Visual] public void SetTexture(Texture texture) { }
    [Rva(0x70e8360)] [Visual] public void SetAlphaTexture(Texture texture) { }
    [Rva(0x70e85d0)] [Visual] public void SetMesh(Mesh mesh) { }
    [Rva(0x70e8070)] [Visual] public void Clear() { }
    [Rva(0x70e82a0)] [Visual] public float GetInheritedAlpha() { return default; }
    [Rva(0x70e8450)] [Visual] public void SetMaterial(Material material, Texture texture) { }
    [Rva(0x70e82e0)] [Visual] public Material GetMaterial() { return default; }
    [Rva(0x70e8720)] [Visual] public static void SplitUIVertexStreams(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector4> uv0S, List<Vector4> uv1S, List<Vector4> uv2S, List<Vector4> uv3S, List<Vector3> normals, List<Vector4> tangents, List<int> indices) { }
    [Rva(0x70e80b0)] [Visual] public static void CreateUIVertexStream(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector4> uv0S, List<Vector4> uv1S, List<Vector4> uv2S, List<Vector4> uv3S, List<Vector3> normals, List<Vector4> tangents, List<int> indices) { }
    [Rva(0x70e8000)] [Visual] public static void AddUIVertexStream(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector4> uv0S, List<Vector4> uv1S, List<Vector4> uv2S, List<Vector4> uv3S, List<Vector3> normals, List<Vector4> tangents) { }
    [Rva(0x70e86d0)] [Visual] public static void SplitIndicesStreamsInternal(object verts, object indices) { }
    [Rva(0x70e8000)] [Visual] public static void SplitUIVertexStreamsInternal(object verts, object positions, object colors, object uv0S, object uv1S, object uv2S, object uv3S, object normals, object tangents) { }
    [Rva(0x70e80b0)] [Visual] public static void CreateUIVertexStreamInternal(object verts, object positions, object colors, object uv0S, object uv1S, object uv2S, object uv3S, object normals, object tangents, object indices) { }
    protected CanvasRenderer() { } // Placeholder: for subclasses and for loading snapshots
}
