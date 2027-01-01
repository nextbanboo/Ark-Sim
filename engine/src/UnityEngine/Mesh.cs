using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class Mesh : Object
{
    public bool canAccess
    {
        [Rva(0x6eaa2b0)] [Visual] get { return default; }
    }
    public int vertexCount
    {
        [Rva(0x6eaa4e0)] [Visual] get { return default; }
    }
    public int subMeshCount
    {
        [Rva(0x6eaa380)] [Visual] get { return default; }
        [Rva(0x6eaa730)] [Visual] set { }
    }
    public Bounds bounds
    {
        [Rva(0x6eaa250)] [Visual] get { return default; }
        [Rva(0x6eaa5b0)] [Visual] set { }
    }
    public Vector3[] vertices
    {
        [Rva(0x6eaa520)] [Visual] get { return default; }
        [Rva(0x6eaa9e0)] [Visual] set { }
    }
    public Vector3[] normals
    {
        [Rva(0x6eaa340)] [Visual] get { return default; }
        [Rva(0x6eaa6d0)] [Visual] set { }
    }
    public Vector4[] tangents
    {
        [Rva(0x6eaa3c0)] [Visual] get { return default; }
        [Rva(0x6eaa770)] [Visual] set { }
    }
    public Vector2[] uv
    {
        [Rva(0x6eaa4a0)] [Visual] get { return default; }
        [Rva(0x6eaa980)] [Visual] set { }
    }
    public Vector2[] uv2
    {
        [Rva(0x6eaa8c0)] [Visual] set { }
    }
    public Vector2[] uv3
    {
        [Rva(0x6eaa920)] [Visual] set { }
    }
    public Color[] colors
    {
        [Rva(0x6eaa670)] [Visual] set { }
    }
    public Color32[] colors32
    {
        [Rva(0x6eaa2f0)] [Visual] get { return default; }
        [Rva(0x6eaa600)] [Visual] set { }
    }
    public int vertexAttributeCount
    {
        [Rva(0x6ea7da0)] [Visual] get { return default; }
    }
    public int[] triangles
    {
        [Rva(0x6eaa400)] [Visual] get { return default; }
        [Rva(0x6eaa7d0)] [Visual] set { }
    }
    [Rva(0x6ea7fc0)] [Visual] public static void Internal_Create(Mesh mono) { }
    [Rva(0x6eaa190)] [Visual] public Mesh() { }
    [Rva(0x6ea7220)] [Visual] public static Mesh FromInstanceID(int id) { return default; }
    [Rva(0x6ea7da0)] [Visual] public int GetVertexAttributeCountImpl() { return default; }
    [Rva(0x6ea7e30)] [Visual] public UnityEngine.Rendering.VertexAttributeDescriptor GetVertexAttribute(int index) { return default; }
    [Rva(0x6ea7790)] [Visual] public uint GetTrianglesCountImpl(int submesh) { return default; }
    [Rva(0x6ea77d0)] [Visual] public int[] GetTrianglesImpl(int submesh, bool applyBaseVertex) { return default; }
    [Rva(0x6ea7420)] [Visual] public int[] GetIndicesImpl(int submesh, bool applyBaseVertex) { return default; }
    [Rva(0x6ea8b10)] [Visual] public void SetIndicesImpl(int submesh, MeshTopology topology, UnityEngine.Rendering.IndexFormat indicesFormat, Array indices, int arrayStart, int arraySize, bool calculateBounds, int baseVertex) { }
    [Rva(0x6ea7830)] [Visual] public void GetTrianglesNonAllocImpl(int[] values, int submesh, bool applyBaseVertex) { }
    [Rva(0x6ea80b0)] [Visual] public void PrintErrorCantAccessChannel(UnityEngine.Rendering.VertexAttribute ch) { }
    [Rva(0x6ea7f80)] [Visual] public bool HasVertexAttribute(UnityEngine.Rendering.VertexAttribute attr) { return default; }
    [Rva(0x6ea8740)] [Visual] public void SetArrayForChannelImpl(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, Array values, int arraySize, int valuesStart, int valuesCount, UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Rva(0x6ea7260)] [Visual] public Array GetAllocArrayFromChannelImpl(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim) { return default; }
    [Rva(0x6ea72c0)] [Visual] public void GetArrayFromChannelImpl(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, Array values) { }
    [Rva(0x6ea6fe0)] [Visual] public void ClearImpl(bool keepVertexLayout) { }
    [Rva(0x6ea8170)] [Visual] public void RecalculateBoundsImpl(UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Rva(0x6ea8360)] [Visual] public void RecalculateNormalsImpl(UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Rva(0x6ea8550)] [Visual] public void RecalculateTangentsImpl(UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Rva(0x6ea8000)] [Visual] public void MarkDynamicImpl() { }
    [Rva(0x6eaa0d0)] [Visual] public void UploadMeshDataImpl(bool markNoLongerReadable) { }
    [Rva(0x6ea7070)] [Visual] public void CombineMeshesImpl(CombineInstance[] combine, bool mergeSubMeshes, bool useMatrices, bool hasLightmapData) { }
    [Rva(0x6ea7c30)] [Visual] public static UnityEngine.Rendering.VertexAttribute GetUVChannel(int uvIndex) { return default; }
    [Rva(0x6ea7160)] [Visual] public static int DefaultDimensionForChannel(UnityEngine.Rendering.VertexAttribute channel) { return default; }
    [Visual] public T[] GetAllocArrayFromChannel<T>(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim) { return default; }
    [Visual] public T[] GetAllocArrayFromChannel<T>(UnityEngine.Rendering.VertexAttribute channel) { return default; }
    [Rva(0x6ea8f20)] [Visual] public void SetSizedArrayForChannel(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, Array values, int valuesArrayLength, int valuesStart, int valuesCount, UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Visual] public void SetArrayForChannel<T>(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, T[] values, UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Visual] public void SetArrayForChannel<T>(UnityEngine.Rendering.VertexAttribute channel, T[] values, UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Visual] public void SetListForChannel<T>(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, List<T> values, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Visual] public void SetListForChannel<T>(UnityEngine.Rendering.VertexAttribute channel, List<T> values, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Visual] public void GetListForChannel<T>(List<T> buffer, int capacity, UnityEngine.Rendering.VertexAttribute channel, int dim) { }
    [Visual] public void GetListForChannel<T>(List<T> buffer, int capacity, UnityEngine.Rendering.VertexAttribute channel, int dim, UnityEngine.Rendering.VertexAttributeFormat channelType) { }
    [Rva(0x6ea7e90)] [Visual] public void GetVertices(List<Vector3> vertices) { }
    [Rva(0x6eaa030)] [Visual] public void SetVertices(List<Vector3> inVertices) { }
    [Rva(0x6ea9fb0)] [Visual] public void SetVertices(List<Vector3> inVertices, int start, int length) { }
    [Rva(0x6ea9f30)] [Visual] public void SetVertices(List<Vector3> inVertices, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Rva(0x6ea75b0)] [Visual] public void GetNormals(List<Vector3> normals) { }
    [Rva(0x6ea8e80)] [Visual] public void SetNormals(List<Vector3> inNormals) { }
    [Rva(0x6ea8e00)] [Visual] public void SetNormals(List<Vector3> inNormals, int start, int length) { }
    [Rva(0x6ea8d80)] [Visual] public void SetNormals(List<Vector3> inNormals, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Rva(0x6ea76a0)] [Visual] public void GetTangents(List<Vector4> tangents) { }
    [Rva(0x6ea92a0)] [Visual] public void SetTangents(List<Vector4> inTangents) { }
    [Rva(0x6ea93c0)] [Visual] public void SetTangents(List<Vector4> inTangents, int start, int length) { }
    [Rva(0x6ea9340)] [Visual] public void SetTangents(List<Vector4> inTangents, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Rva(0x6ea8a70)] [Visual] public void SetColors(List<Color> inColors) { }
    [Rva(0x6ea8830)] [Visual] public void SetColors(List<Color> inColors, int start, int length) { }
    [Rva(0x6ea8960)] [Visual] public void SetColors(List<Color> inColors, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Rva(0x6ea7320)] [Visual] public void GetColors(List<Color32> colors) { }
    [Rva(0x6ea88b0)] [Visual] public void SetColors(List<Color32> inColors) { }
    [Rva(0x6ea89e0)] [Visual] public void SetColors(List<Color32> inColors, int start, int length) { }
    [Rva(0x6ea87a0)] [Visual] public void SetColors(List<Color32> inColors, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Visual] public void SetUvsImpl<T>(int uvIndex, int dim, List<T> uvs, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Rva(0x6ea9b70)] [Visual] public void SetUVs(int channel, List<Vector2> uvs) { }
    [Rva(0x6ea9e80)] [Visual] public void SetUVs(int channel, List<Vector3> uvs) { }
    [Rva(0x6ea9d40)] [Visual] public void SetUVs(int channel, List<Vector4> uvs) { }
    [Rva(0x6ea9cb0)] [Visual] public void SetUVs(int channel, List<Vector2> uvs, int start, int length) { }
    [Rva(0x6ea9df0)] [Visual] public void SetUVs(int channel, List<Vector2> uvs, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Rva(0x6ea9ae0)] [Visual] public void SetUVs(int channel, List<Vector3> uvs, int start, int length) { }
    [Rva(0x6ea9a50)] [Visual] public void SetUVs(int channel, List<Vector3> uvs, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Rva(0x6ea9c20)] [Visual] public void SetUVs(int channel, List<Vector4> uvs, int start, int length) { }
    [Rva(0x6ea99c0)] [Visual] public void SetUVs(int channel, List<Vector4> uvs, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Visual] public void GetUVsImpl<T>(int uvIndex, List<T> uvs, int dim) { }
    [Rva(0x6ea7d30)] [Visual] public void GetUVs(int channel, List<Vector2> uvs) { }
    [Rva(0x6ea7cc0)] [Visual] public void GetUVs(int channel, List<Vector4> uvs) { }
    [Rva(0x6ea80f0)] [Visual] public void PrintErrorCantAccessIndices() { }
    [Rva(0x6ea6c10)] [Visual] public bool CheckCanAccessSubmesh(int submesh, bool errorAboutTriangles) { return default; }
    [Rva(0x6ea6c00)] [Visual] public bool CheckCanAccessSubmeshTriangles(int submesh) { return default; }
    [Rva(0x6ea6bf0)] [Visual] public bool CheckCanAccessSubmeshIndices(int submesh) { return default; }
    [Rva(0x6ea7a70)] [Visual] public void GetTriangles(List<int> triangles, int submesh) { }
    [Rva(0x6ea78a0)] [Visual] public void GetTriangles(List<int> triangles, int submesh, bool applyBaseVertex) { }
    [Rva(0x6ea7480)] [Visual] public int[] GetIndices(int submesh) { return default; }
    [Rva(0x6ea7510)] [Visual] public int[] GetIndices(int submesh, bool applyBaseVertex) { return default; }
    [Rva(0x6ea6d50)] [Visual] public void CheckIndicesArrayRange(int valuesLength, int start, int length) { }
    [Rva(0x6ea9440)] [Visual] public void SetTrianglesImpl(int submesh, UnityEngine.Rendering.IndexFormat indicesFormat, Array triangles, int trianglesArrayLength, int start, int length, bool calculateBounds, int baseVertex) { }
    [Rva(0x6ea95e0)] [Visual] public void SetTriangles(int[] triangles, int submesh, bool calculateBounds) { }
    [Rva(0x6ea9680)] [Visual] public void SetTriangles(int[] triangles, int submesh, bool calculateBounds, int baseVertex) { }
    [Rva(0x6ea9920)] [Visual] public void SetTriangles(int[] triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds, int baseVertex) { }
    [Rva(0x6ea9830)] [Visual] public void SetTriangles(List<int> triangles, int submesh) { }
    [Rva(0x6ea9730)] [Visual] public void SetTriangles(List<int> triangles, int submesh, bool calculateBounds, int baseVertex) { }
    [Rva(0x6ea9500)] [Visual] public void SetTriangles(List<int> triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds, int baseVertex) { }
    [Rva(0x6ea8c50)] [Visual] public void SetIndices(int[] indices, MeshTopology topology, int submesh) { }
    [Rva(0x6ea8d50)] [Visual] public void SetIndices(int[] indices, MeshTopology topology, int submesh, bool calculateBounds) { }
    [Rva(0x6ea8c70)] [Visual] public void SetIndices(int[] indices, MeshTopology topology, int submesh, bool calculateBounds, int baseVertex) { }
    [Rva(0x6ea8b80)] [Visual] public void SetIndices(int[] indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds, int baseVertex) { }
    [Rva(0x6ea6fe0)] [Visual] public void Clear(bool keepVertexLayout) { }
    [Rva(0x6ea7030)] [Visual] public void Clear() { }
    [Rva(0x6ea81b0)] [Visual] public void RecalculateBounds() { }
    [Rva(0x6ea83a0)] [Visual] public void RecalculateNormals() { }
    [Rva(0x6ea8590)] [Visual] public void RecalculateTangents() { }
    [Rva(0x6ea8280)] [Visual] public void RecalculateBounds(UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Rva(0x6ea8470)] [Visual] public void RecalculateNormals(UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Rva(0x6ea8660)] [Visual] public void RecalculateTangents(UnityEngine.Rendering.MeshUpdateFlags flags) { }
    [Rva(0x6ea8040)] [Visual] public void MarkDynamic() { }
    [Rva(0x6eaa120)] [Visual] public void UploadMeshData(bool markNoLongerReadable) { }
    [Rva(0x6ea70f0)] [Visual] public void CombineMeshes(CombineInstance[] combine, bool mergeSubMeshes, bool useMatrices) { }
}
