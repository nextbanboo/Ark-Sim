using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class AttachmentTimeline : Timeline, ISlotTimeline
{
    public int slotIndex;
    public float[] frames;
    public string[] attachmentNames;

    public int PropertyId
    {
        [Rva(0x642f620)] get { throw new NoImpl(0x642f620); }
    }
    public int FrameCount
    {
        [Rva(0x4c004c0)] get { throw new NoImpl(0x4c004c0); }
    }
    public int SlotIndex
    {
        [Rva(0x5223a0)] get { return slotIndex; }
        [Rva(0x642f630)] set { throw new NoImpl(0x642f630); }
    }
    public float[] Frames
    {
        [Rva(0x523c50)] get { return frames; }
        [Rva(0x52e730)] set { throw new NoImpl(0x52e730); }
    }
    public string[] AttachmentNames
    {
        [Rva(0x523c40)] get { return attachmentNames; }
        [Rva(0x525050)] set { throw new NoImpl(0x525050); }
    }
    [Rva(0x642f590)] public AttachmentTimeline(int frameCount) { throw new NoImpl(0x642f590); }
    [Rva(0x642f530)] public void SetFrame(int frameIndex, float time, string attachmentName) { throw new NoImpl(0x642f530); }
    [Rva(0x642f350)] public void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { throw new NoImpl(0x642f350); }
    [Rva(0x642f4e0)] public void SetAttachment(Skeleton skeleton, Slot slot, string attachmentName) { throw new NoImpl(0x642f4e0); }
    protected AttachmentTimeline() { } // Placeholder: for subclasses and for loading snapshots
}
