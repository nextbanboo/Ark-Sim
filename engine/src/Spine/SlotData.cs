using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class SlotData
{
    public int index;
    public string name;
    public BoneData boneData;
    public float r;
    public float g;
    public float b;
    public float a;
    public float r2;
    public float g2;
    public float b2;
    public bool hasSecondColor;
    public string attachmentName;
    public BlendMode blendMode;

    public int Index
    {
        [Rva(0x5223a0)] get { return index; }
    }
    public string Name
    {
        [Rva(0x523c50)] get { return name; }
    }
    public BoneData BoneData
    {
        [Rva(0x523c40)] get { return boneData; }
    }
    public float R
    {
        [Rva(0x877d80)] get { return r; }
        [Rva(0x877d90)] set { throw new NoImpl(0x877d90); }
    }
    public float G
    {
        [Rva(0xb024d0)] get { return g; }
        [Rva(0xb02530)] set { throw new NoImpl(0xb02530); }
    }
    public float B
    {
        [Rva(0x5398d0)] get { return b; }
        [Rva(0xb024e0)] set { throw new NoImpl(0xb024e0); }
    }
    public float A
    {
        [Rva(0x18b7100)] get { return a; }
        [Rva(0x18b75d0)] set { throw new NoImpl(0x18b75d0); }
    }
    public float R2
    {
        [Rva(0x1624c20)] get { return r2; }
        [Rva(0x18b75a0)] set { throw new NoImpl(0x18b75a0); }
    }
    public float G2
    {
        [Rva(0xb7e9d0)] get { return g2; }
        [Rva(0x18b7590)] set { throw new NoImpl(0x18b7590); }
    }
    public float B2
    {
        [Rva(0xe3a240)] get { return b2; }
        [Rva(0x2ba8d50)] set { throw new NoImpl(0x2ba8d50); }
    }
    public bool HasSecondColor
    {
        [Rva(0x2575210)] get { return hasSecondColor; }
        [Rva(0x645d280)] set { throw new NoImpl(0x645d280); }
    }
    public string AttachmentName
    {
        [Rva(0x5307d0)] get { return attachmentName; }
        [Rva(0x5308c0)] set { throw new NoImpl(0x5308c0); }
    }
    public BlendMode BlendMode
    {
        [Rva(0x5488a0)] get { return blendMode; }
        [Rva(0x5488b0)] set { throw new NoImpl(0x5488b0); }
    }
    [Rva(0x645d0c0)] public SlotData(int index, string name, BoneData boneData) { throw new NoImpl(0x645d0c0); }
    [Rva(0x523c50)] public override string ToString() { return name; }
    protected SlotData() { } // Placeholder: for subclasses and for loading snapshots
}
