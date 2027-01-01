using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class TransformConstraintData : ConstraintData
{
    public ExposedList<BoneData> bones;
    public BoneData target;
    public float rotateMix;
    public float translateMix;
    public float scaleMix;
    public float shearMix;
    public float offsetRotation;
    public float offsetX;
    public float offsetY;
    public float offsetScaleX;
    public float offsetScaleY;
    public float offsetShearY;
    public bool relative;
    public bool local;

    public ExposedList<BoneData> Bones
    {
        [Rva(0x523c40)] get { return bones; }
    }
    public BoneData Target
    {
        [Rva(0x5222c0)] get { return target; }
        [Rva(0x525040)] set { throw new NoImpl(0x525040); }
    }
    public float RotateMix
    {
        [Rva(0x5398d0)] get { return rotateMix; }
        [Rva(0xb024e0)] set { throw new NoImpl(0xb024e0); }
    }
    public float TranslateMix
    {
        [Rva(0x18b7100)] get { return translateMix; }
        [Rva(0x18b75d0)] set { throw new NoImpl(0x18b75d0); }
    }
    public float ScaleMix
    {
        [Rva(0x1624c20)] get { return scaleMix; }
        [Rva(0x18b75a0)] set { throw new NoImpl(0x18b75a0); }
    }
    public float ShearMix
    {
        [Rva(0xb7e9d0)] get { return shearMix; }
        [Rva(0x18b7590)] set { throw new NoImpl(0x18b7590); }
    }
    public float OffsetRotation
    {
        [Rva(0xe3a240)] get { return offsetRotation; }
        [Rva(0x2ba8d50)] set { throw new NoImpl(0x2ba8d50); }
    }
    public float OffsetX
    {
        [Rva(0xe3a170)] get { return offsetX; }
        [Rva(0x278cfc0)] set { throw new NoImpl(0x278cfc0); }
    }
    public float OffsetY
    {
        [Rva(0x623080)] get { return offsetY; }
        [Rva(0x20d7550)] set { throw new NoImpl(0x20d7550); }
    }
    public float OffsetScaleX
    {
        [Rva(0x20d7560)] get { return offsetScaleX; }
        [Rva(0x20d7570)] set { throw new NoImpl(0x20d7570); }
    }
    public float OffsetScaleY
    {
        [Rva(0x18b70b0)] get { return offsetScaleY; }
        [Rva(0x18b7580)] set { throw new NoImpl(0x18b7580); }
    }
    public float OffsetShearY
    {
        [Rva(0x2636690)] get { return offsetShearY; }
        [Rva(0x6434df0)] set { throw new NoImpl(0x6434df0); }
    }
    public bool Relative
    {
        [Rva(0x5a5190)] get { return relative; }
        [Rva(0x12af0e0)] set { throw new NoImpl(0x12af0e0); }
    }
    public bool Local
    {
        [Rva(0x236d650)] get { return local; }
        [Rva(0x3031860)] set { throw new NoImpl(0x3031860); }
    }
    [Rva(0x645db80)] public TransformConstraintData(string name) { throw new NoImpl(0x645db80); }
    protected TransformConstraintData() { } // Placeholder: for subclasses and for loading snapshots
}
