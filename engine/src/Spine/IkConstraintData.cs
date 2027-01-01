using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class IkConstraintData : ConstraintData
{
    public ExposedList<BoneData> bones;
    public BoneData target;
    public int bendDirection;
    public bool compress;
    public bool stretch;
    public bool uniform;
    public float mix;
    public float softness;

    public ExposedList<BoneData> Bones
    {
        [Rva(0x523c40)] get { return bones; }
    }
    public BoneData Target
    {
        [Rva(0x5222c0)] get { return target; }
        [Rva(0x525040)] set { throw new NoImpl(0x525040); }
    }
    public float Mix
    {
        [Rva(0x1624c20)] get { return mix; }
        [Rva(0x18b75a0)] set { throw new NoImpl(0x18b75a0); }
    }
    public float Softness
    {
        [Rva(0xb7e9d0)] get { return softness; }
        [Rva(0x18b7590)] set { throw new NoImpl(0x18b7590); }
    }
    public int BendDirection
    {
        [Rva(0x12a93c0)] get { return bendDirection; }
        [Rva(0x166bad0)] set { throw new NoImpl(0x166bad0); }
    }
    public bool Compress
    {
        [Rva(0x71fdf0)] get { return compress; }
        [Rva(0x1624bd0)] set { throw new NoImpl(0x1624bd0); }
    }
    public bool Stretch
    {
        [Rva(0x643ab40)] get { return stretch; }
        [Rva(0x643ab60)] set { throw new NoImpl(0x643ab60); }
    }
    public bool Uniform
    {
        [Rva(0x643ab50)] get { return uniform; }
        [Rva(0x643ab70)] set { throw new NoImpl(0x643ab70); }
    }
    [Rva(0x643aa20)] public IkConstraintData(string name) { throw new NoImpl(0x643aa20); }
    protected IkConstraintData() { } // Placeholder: for subclasses and for loading snapshots
}
