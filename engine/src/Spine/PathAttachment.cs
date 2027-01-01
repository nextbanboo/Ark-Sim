using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class PathAttachment : VertexAttachment
{
    public float[] lengths;
    public bool closed;
    public bool constantSpeed;

    public float[] Lengths
    {
        [Rva(0x5307e0)] get { return lengths; }
        [Rva(0x841020)] set { throw new NoImpl(0x841020); }
    }
    public bool Closed
    {
        [Rva(0x1f78b30)] get { return closed; }
        [Rva(0x1f78b40)] set { throw new NoImpl(0x1f78b40); }
    }
    public bool ConstantSpeed
    {
        [Rva(0x2a768e0)] get { return constantSpeed; }
        [Rva(0x2a76970)] set { throw new NoImpl(0x2a76970); }
    }
    [Rva(0x643d560)] public PathAttachment(string name) { throw new NoImpl(0x643d560); }
    [Rva(0x643d330)] public override Attachment Copy() { throw new NoImpl(0x643d330); }
    protected PathAttachment() { } // Placeholder: for subclasses and for loading snapshots
}
