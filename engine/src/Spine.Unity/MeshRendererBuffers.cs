using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public partial class MeshRendererBuffers : IDisposable
{
    public DoubleBuffered<SmartMesh> doubleBufferedMesh;
    public ExposedList<Material> submeshMaterials;
    public Material[] sharedMaterials;

    [Rva(0x6482290)] public void Initialize() { throw new NoImpl(0x6482290); }
    [Rva(0x64821f0)] public Material[] GetUpdatedSharedMaterialsArray() { throw new NoImpl(0x64821f0); }
    [Rva(0x64823d0)] public bool MaterialsChangedInLastUpdate() { throw new NoImpl(0x64823d0); }
    [Rva(0x6482460)] public void UpdateSharedMaterials(ExposedList<SubmeshInstruction> instructions) { throw new NoImpl(0x6482460); }
    [Rva(0x64821a0)] public SmartMesh GetNextMesh() { throw new NoImpl(0x64821a0); }
    [Rva(0x6482080)] public void Clear() { throw new NoImpl(0x6482080); }
    [Rva(0x6482100)] public void Dispose() { throw new NoImpl(0x6482100); }
    [Rva(0x64825c0)] public MeshRendererBuffers() { throw new NoImpl(0x64825c0); }

    public partial class SmartMesh : IDisposable
    {
        public Mesh mesh;
        public SkeletonRendererInstruction instructionUsed;

        [Rva(0x648bac0)] public void Clear() { throw new NoImpl(0x648bac0); }
        [Rva(0x648bb00)] public void Dispose() { throw new NoImpl(0x648bb00); }
        [Rva(0x648bba0)] public SmartMesh() { throw new NoImpl(0x648bba0); }
    }
}
