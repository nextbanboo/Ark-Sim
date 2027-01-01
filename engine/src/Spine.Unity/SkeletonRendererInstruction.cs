using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public partial class SkeletonRendererInstruction
{
    public ExposedList<SubmeshInstruction> submeshInstructions;
    public bool immutableTriangles;
    public bool hasActiveClipping;
    public int rawVertexCount;
    public ExposedList<Attachment> attachments;
    public bool reverseMesh;

    [Rva(0x6486d20)] public void Clear() { throw new NoImpl(0x6486d20); }
    [Rva(0x6486da0)] public void Dispose() { throw new NoImpl(0x6486da0); }
    [Rva(0x6486ff0)] public void SetWithSubset(ExposedList<SubmeshInstruction> instructions, int startSubmesh, int endSubmesh) { throw new NoImpl(0x6486ff0); }
    [Rva(0x6487370)] public void Set(SkeletonRendererInstruction other) { throw new NoImpl(0x6487370); }
    [Rva(0x6486df0)] public static bool GeometryNotEqual(SkeletonRendererInstruction a, SkeletonRendererInstruction b) { throw new NoImpl(0x6486df0); }
    [Rva(0x6487550)] public SkeletonRendererInstruction() { throw new NoImpl(0x6487550); }
}
