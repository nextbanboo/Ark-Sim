using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class MeshFilter : Component
{
    public Mesh sharedMesh
    {
        [Rva(0x6ea69f0)] [Visual] get { return default; }
        [Rva(0x6ea6a80)] [Visual] set { }
    }
    public Mesh mesh
    {
        [Rva(0x6ea69b0)] [Visual] get { return default; }
        [Rva(0x6ea6a30)] [Visual] set { }
    }
    [Rva(0x527f60)] [Visual] public void DontStripMeshFilter() { }
    protected MeshFilter() { } // Placeholder: for subclasses and for loading snapshots
}
