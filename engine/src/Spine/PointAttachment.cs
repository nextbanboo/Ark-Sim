using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class PointAttachment : Attachment
{
    public float x;
    public float y;
    public float rotation;

    public float X
    {
        [Rva(0x76b780)] get { return x; }
        [Rva(0x76b7a0)] set { throw new NoImpl(0x76b7a0); }
    }
    public float Y
    {
        [Rva(0x76b790)] get { return y; }
        [Rva(0x76b7b0)] set { throw new NoImpl(0x76b7b0); }
    }
    public float Rotation
    {
        [Rva(0x9818b0)] get { return rotation; }
        [Rva(0xb024f0)] set { throw new NoImpl(0xb024f0); }
    }
    [Rva(0x6440a00)] public PointAttachment(string name) { throw new NoImpl(0x6440a00); }
    [Rva(0x64407b0)] public void ComputeWorldPosition(Bone bone, out float ox, out float oy) { throw new NoImpl(0x64407b0); }
    [Rva(0x6440810)] public float ComputeWorldRotation(Bone bone) { throw new NoImpl(0x6440810); }
    [Rva(0x6440980)] public override Attachment Copy() { throw new NoImpl(0x6440980); }
    protected PointAttachment() { } // Placeholder: for subclasses and for loading snapshots
}
