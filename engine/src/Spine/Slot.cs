using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class Slot
{
    public SlotData data;
    public Bone bone;
    public float r;
    public float g;
    public float b;
    public float a;
    public float r2;
    public float g2;
    public float b2;
    public bool hasSecondColor;
    public Attachment attachment;
    public float attachmentTime;
    public ExposedList<float> deform;
    public int attachmentState;

    public SlotData Data
    {
        [Rva(0x52e660)] get { return data; }
    }
    public Bone Bone
    {
        [Rva(0x523c50)] get { return bone; }
    }
    public Skeleton Skeleton
    {
        [Rva(0xb1c350)] get { throw new NoImpl(0xb1c350); }
    }
    public float R
    {
        [Rva(0x9818b0)] get { return r; }
        [Rva(0xb024f0)] set { throw new NoImpl(0xb024f0); }
    }
    public float G
    {
        [Rva(0xb02490)] get { return g; }
        [Rva(0xb02500)] set { throw new NoImpl(0xb02500); }
    }
    public float B
    {
        [Rva(0x877d80)] get { return b; }
        [Rva(0x877d90)] set { throw new NoImpl(0x877d90); }
    }
    public float A
    {
        [Rva(0xb024d0)] get { return a; }
        [Rva(0xb02530)] set { throw new NoImpl(0xb02530); }
    }
    public float R2
    {
        [Rva(0x5398d0)] get { return r2; }
        [Rva(0xb024e0)] set { throw new NoImpl(0xb024e0); }
    }
    public float G2
    {
        [Rva(0x18b7100)] get { return g2; }
        [Rva(0x18b75d0)] set { throw new NoImpl(0x18b75d0); }
    }
    public float B2
    {
        [Rva(0x1624c20)] get { return b2; }
        [Rva(0x18b75a0)] set { throw new NoImpl(0x18b75a0); }
    }
    public bool HasSecondColor
    {
        [Rva(0x645d9e0)] get { throw new NoImpl(0x645d9e0); }
        [Rva(0x645db60)] set { throw new NoImpl(0x645db60); }
    }
    public Attachment Attachment
    {
        [Rva(0x5307e0)] get { return attachment; }
        [Rva(0x645da30)] set { throw new NoImpl(0x645da30); }
    }
    public float AttachmentTime
    {
        [Rva(0x645d9b0)] get { throw new NoImpl(0x645d9b0); }
        [Rva(0x645da00)] set { throw new NoImpl(0x645da00); }
    }
    public ExposedList<float> Deform
    {
        [Rva(0x693a20)] get { return deform; }
        [Rva(0x645dac0)] set { throw new NoImpl(0x645dac0); }
    }
    [Rva(0x645d720)] public Slot(SlotData data, Bone bone) { throw new NoImpl(0x645d720); }
    [Rva(0x645d500)] public Slot(Slot slot, Bone bone) { throw new NoImpl(0x645d500); }
    [Rva(0x645d290)] public void ClampColor() { throw new NoImpl(0x645d290); }
    [Rva(0x645d350)] public void ClampSecondColor() { throw new NoImpl(0x645d350); }
    [Rva(0x645d400)] public void SetToSetupPose() { throw new NoImpl(0x645d400); }
    [Rva(0x8e5e30)] public override string ToString() { throw new NoImpl(0x8e5e30); }
    protected Slot() { } // Placeholder: for subclasses and for loading snapshots
}
