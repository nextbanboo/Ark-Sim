using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class MeshRenderer : Renderer
{
    public Mesh additionalVertexStreams
    {
        [Rva(0x6ea6ad0)] [Visual] get { return default; }
        [Rva(0x6ea6b50)] [Visual] set { }
    }
    public Mesh enlightenVertexStream
    {
        [Rva(0x6ea6b10)] [Visual] get { return default; }
        [Rva(0x6ea6ba0)] [Visual] set { }
    }
    [Rva(0x527f60)] [Visual] public void DontStripMeshRenderer() { }
    [Rva(0x52c1c0)] [Visual] public MeshRenderer() { }
}
