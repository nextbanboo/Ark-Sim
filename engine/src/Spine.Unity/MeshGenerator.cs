using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public partial class MeshGenerator
{
    public Settings settings;
    public const float BoundsMinDefault = float.PositiveInfinity;
    public const float BoundsMaxDefault = float.NegativeInfinity;
    public ExposedList<Vector3> vertexBuffer;
    public ExposedList<Vector2> uvBuffer;
    public ExposedList<Color32> colorBuffer;
    public ExposedList<ExposedList<int>> submeshes;
    public Vector2 meshBoundsMin;
    public Vector2 meshBoundsMax;
    public float meshBoundsThickness;
    public int submeshIndex;
    public SkeletonClipping clipper;
    public float[] tempVerts;
    public int[] regionTriangles;
    public Vector3[] normals;
    public Vector4[] tangents;
    public Vector2[] tempTanBuffer;
    public ExposedList<Vector2> uv2;
    public ExposedList<Vector2> uv3;
    public static List<Vector3> AttachmentVerts;
    public static List<Vector2> AttachmentUVs;
    public static List<Color32> AttachmentColors32;
    public static List<int> AttachmentIndices;

    public int VertexCount
    {
        [Rva(0x6482060)] get { throw new NoImpl(0x6482060); }
    }
    public MeshGeneratorBuffers Buffers
    {
        [Rva(0x6481fc0)] get { throw new NoImpl(0x6481fc0); }
    }
    [Rva(0x6481c90)] public MeshGenerator() { throw new NoImpl(0x6481c90); }
    [Rva(0x6480300)] public static void GenerateSingleSubmeshInstruction(SkeletonRendererInstruction instructionOutput, Skeleton skeleton, Material material) { throw new NoImpl(0x6480300); }
    [Rva(0x6481090)] public static bool RequiresMultipleSubmeshesByDrawOrder(Skeleton skeleton) { throw new NoImpl(0x6481090); }
    [Rva(0x6480900)] public static void GenerateSkeletonRendererInstruction(SkeletonRendererInstruction instructionOutput, Skeleton skeleton, Dictionary<Slot, Material> customSlotMaterials, List<Slot> separatorSlots, bool generateMeshOverride, bool immutableTriangles) { throw new NoImpl(0x6480900); }
    [Rva(0x64819f0)] public static void TryReplaceMaterials(ExposedList<SubmeshInstruction> workingSubmeshInstructions, Dictionary<Material, Material> customMaterialOverride) { throw new NoImpl(0x64819f0); }
    [Rva(0x647ca40)] public void Begin() { throw new NoImpl(0x647ca40); }
    [Rva(0x647bbc0)] public void AddSubmesh(SubmeshInstruction instruction, bool updateTriangles) { throw new NoImpl(0x647bbc0); }
    [Rva(0x647e360)] public void BuildMesh(SkeletonRendererInstruction instruction, bool updateTriangles) { throw new NoImpl(0x647e360); }
    [Rva(0x647cb20)] public void BuildMeshWithArrays(SkeletonRendererInstruction instruction, bool updateTriangles) { throw new NoImpl(0x647cb20); }
    [Rva(0x6481270)] public void ScaleVertexData(float scale) { throw new NoImpl(0x6481270); }
    [Rva(0x647b980)] public void AddAttachmentTintBlack(float r2, float g2, float b2, float a, int vertexCount) { throw new NoImpl(0x647b980); }
    [Rva(0x647fcf0)] public void FillVertexData(Mesh mesh, Vector3? overrideBoundsCenter, bool reverseMesh) { throw new NoImpl(0x647fcf0); }
    [Rva(0x647e6b0)] public void FillLateVertexData(Mesh mesh) { throw new NoImpl(0x647e6b0); }
    [Rva(0x647fac0)] public void FillTriangles(Mesh mesh, bool reverseMesh) { throw new NoImpl(0x647fac0); }
    [Rva(0x647e430)] public void EnsureVertexCapacity(int minimumVertexCount, bool inlcudeTintBlack, bool includeTangents, bool includeNormals) { throw new NoImpl(0x647e430); }
    [Rva(0x64818b0)] public void TrimExcess() { throw new NoImpl(0x64818b0); }
    [Rva(0x64814b0)] public static void SolveTangents2DEnsureSize(ref Vector4[] tangentBuffer, ref Vector2[] tempTanBuffer, int vertexCount, int vertexBufferLength) { throw new NoImpl(0x64814b0); }
    [Rva(0x6481570)] public static void SolveTangents2DTriangles(Vector2[] tempTanBuffer, int[] triangles, int triangleCount, Vector3[] vertices, Vector2[] uvs, int vertexCount) { throw new NoImpl(0x6481570); }
    [Rva(0x6481320)] public static void SolveTangents2DBuffer(Vector4[] tangents, Vector2[] tempTanBuffer, int vertexCount) { throw new NoImpl(0x6481320); }
    [Rva(0x647f3d0)] public static void FillMeshLocal(Mesh mesh, RegionAttachment regionAttachment) { throw new NoImpl(0x647f3d0); }
    [Rva(0x647ead0)] public static void FillMeshLocal(Mesh mesh, MeshAttachment meshAttachment, SkeletonData skeletonData) { throw new NoImpl(0x647ead0); }
    static MeshGenerator() { } // .cctor 0x6481ac0: static data is imported from original memory

    public partial struct Settings
    {
        public bool useClipping;
        public float zSpacing;
        public bool pmaVertexColors;
        public bool tintBlack;
        public bool canvasGroupTintBlack;
        public bool calculateTangents;
        public bool addNormals;
        public bool immutableTriangles;

        public static Settings Default
        {
            [Rva(0x6482670)] get { throw new NoImpl(0x6482670); }
        }
    }
}
