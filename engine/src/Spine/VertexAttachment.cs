using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public abstract partial class VertexAttachment : Attachment
{
    public static int nextID;
    public static object nextIdLock;
    public int id;
    public int[] bones;
    public float[] vertices;
    public int worldVerticesLength;
    public VertexAttachment deformAttachment;

    public int Id
    {
        [Rva(0x52cd30)] get { return id; }
    }
    public int[] Bones
    {
        [Rva(0x523c40)] get { return bones; }
        [Rva(0x525050)] set { throw new NoImpl(0x525050); }
    }
    public float[] Vertices
    {
        [Rva(0x5222c0)] get { return vertices; }
        [Rva(0x525040)] set { throw new NoImpl(0x525040); }
    }
    public int WorldVerticesLength
    {
        [Rva(0x12a93c0)] get { return worldVerticesLength; }
        [Rva(0x166bad0)] set { throw new NoImpl(0x166bad0); }
    }
    public VertexAttachment DeformAttachment
    {
        [Rva(0x52cd20)] get { return deformAttachment; }
        [Rva(0x52ce40)] set { throw new NoImpl(0x52ce40); }
    }
    [Rva(0x644bc60)] public VertexAttachment(string name) { throw new NoImpl(0x644bc60); }
    [Rva(0x644ba30)] public void ComputeWorldVertices(Slot slot, float[] worldVertices) { throw new NoImpl(0x644ba30); }
    [Rva(0x644b3f0)] public void ComputeWorldVertices(Slot slot, int start, int count, float[] worldVertices, int offset, int stride) { throw new NoImpl(0x644b3f0); }
    [Rva(0x644ba60)] public void CopyTo(VertexAttachment attachment) { throw new NoImpl(0x644ba60); }
    static VertexAttachment() { } // .cctor 0x644bbc0: static data is imported from original memory
    protected VertexAttachment() { } // Placeholder: for subclasses and for loading snapshots
}
