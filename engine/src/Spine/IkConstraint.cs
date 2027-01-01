using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class IkConstraint : IUpdatable
{
    public IkConstraintData data;
    public ExposedList<Bone> bones;
    public Bone target;
    public int bendDirection;
    public bool compress;
    public bool stretch;
    public float mix;
    public float softness;
    public bool active;

    public ExposedList<Bone> Bones
    {
        [Rva(0x523c50)] get { return bones; }
    }
    public Bone Target
    {
        [Rva(0x523c40)] get { return target; }
        [Rva(0x525050)] set { throw new NoImpl(0x525050); }
    }
    public float Mix
    {
        [Rva(0x5398d0)] get { return mix; }
        [Rva(0xb024e0)] set { throw new NoImpl(0xb024e0); }
    }
    public float Softness
    {
        [Rva(0x18b7100)] get { return softness; }
        [Rva(0x18b75d0)] set { throw new NoImpl(0x18b75d0); }
    }
    public int BendDirection
    {
        [Rva(0x531460)] get { return bendDirection; }
        [Rva(0x531480)] set { throw new NoImpl(0x531480); }
    }
    public bool Compress
    {
        [Rva(0x531450)] get { return compress; }
        [Rva(0x531470)] set { throw new NoImpl(0x531470); }
    }
    public bool Stretch
    {
        [Rva(0x5d7700)] get { return stretch; }
        [Rva(0x175c300)] set { throw new NoImpl(0x175c300); }
    }
    public bool Active
    {
        [Rva(0x53ebb0)] get { return active; }
    }
    public IkConstraintData Data
    {
        [Rva(0x52e660)] get { return data; }
    }
    [Rva(0x643bf90)] public IkConstraint(IkConstraintData data, Skeleton skeleton) { throw new NoImpl(0x643bf90); }
    [Rva(0x643c2f0)] public IkConstraint(IkConstraint constraint, Skeleton skeleton) { throw new NoImpl(0x643c2f0); }
    [Rva(0x643be70)] public void Apply() { throw new NoImpl(0x643be70); }
    [Rva(0x643be80)] public void Update() { throw new NoImpl(0x643be80); }
    [Rva(0x3fcf850)] public override string ToString() { throw new NoImpl(0x3fcf850); }
    [Rva(0x643ab80)] public static void Apply(Bone bone, float targetX, float targetY, bool compress, bool stretch, bool uniform, float alpha) { throw new NoImpl(0x643ab80); }
    [Rva(0x643b0c0)] public static void Apply(Bone parent, Bone child, float targetX, float targetY, int bendDir, bool stretch, float softness, float alpha) { throw new NoImpl(0x643b0c0); }
    protected IkConstraint() { } // Placeholder: for subclasses and for loading snapshots
}
