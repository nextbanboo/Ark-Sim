using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class TransformConstraint : IUpdatable
{
    public TransformConstraintData data;
    public ExposedList<Bone> bones;
    public Bone target;
    public float rotateMix;
    public float translateMix;
    public float scaleMix;
    public float shearMix;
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
    public float RotateMix
    {
        [Rva(0x877d80)] get { return rotateMix; }
        [Rva(0x877d90)] set { throw new NoImpl(0x877d90); }
    }
    public float TranslateMix
    {
        [Rva(0xb024d0)] get { return translateMix; }
        [Rva(0xb02530)] set { throw new NoImpl(0xb02530); }
    }
    public float ScaleMix
    {
        [Rva(0x5398d0)] get { return scaleMix; }
        [Rva(0xb024e0)] set { throw new NoImpl(0xb024e0); }
    }
    public float ShearMix
    {
        [Rva(0x18b7100)] get { return shearMix; }
        [Rva(0x18b75d0)] set { throw new NoImpl(0x18b75d0); }
    }
    public bool Active
    {
        [Rva(0x53ebb0)] get { return active; }
    }
    public TransformConstraintData Data
    {
        [Rva(0x52e660)] get { return data; }
    }
    [Rva(0x645f0b0)] public TransformConstraint(TransformConstraintData data, Skeleton skeleton) { throw new NoImpl(0x645f0b0); }
    [Rva(0x645f3c0)] public TransformConstraint(TransformConstraint constraint, Skeleton skeleton) { throw new NoImpl(0x645f3c0); }
    [Rva(0x645f050)] public void Apply() { throw new NoImpl(0x645f050); }
    [Rva(0x645f050)] public void Update() { throw new NoImpl(0x645f050); }
    [Rva(0x645df60)] public void ApplyAbsoluteWorld() { throw new NoImpl(0x645df60); }
    [Rva(0x645e990)] public void ApplyRelativeWorld() { throw new NoImpl(0x645e990); }
    [Rva(0x645dc20)] public void ApplyAbsoluteLocal() { throw new NoImpl(0x645dc20); }
    [Rva(0x645e710)] public void ApplyRelativeLocal() { throw new NoImpl(0x645e710); }
    [Rva(0x3fcf850)] public override string ToString() { throw new NoImpl(0x3fcf850); }
    protected TransformConstraint() { } // Placeholder: for subclasses and for loading snapshots
}
