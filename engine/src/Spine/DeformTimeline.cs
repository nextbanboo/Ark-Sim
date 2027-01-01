using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class DeformTimeline : CurveTimeline, ISlotTimeline
{
    public int slotIndex;
    public VertexAttachment attachment;
    public float[] frames;
    public float[][] frameVertices;

    public override int PropertyId
    {
        [Rva(0x64311f0)] get { throw new NoImpl(0x64311f0); }
    }
    public int SlotIndex
    {
        [Rva(0x52cd30)] get { return slotIndex; }
        [Rva(0x6431220)] set { throw new NoImpl(0x6431220); }
    }
    public VertexAttachment Attachment
    {
        [Rva(0x523c40)] get { return attachment; }
        [Rva(0x525050)] set { throw new NoImpl(0x525050); }
    }
    public float[] Frames
    {
        [Rva(0x5222c0)] get { return frames; }
        [Rva(0x525040)] set { throw new NoImpl(0x525040); }
    }
    public float[][] Vertices
    {
        [Rva(0x522390)] get { return frameVertices; }
        [Rva(0x52d090)] set { throw new NoImpl(0x52d090); }
    }
    [Rva(0x6431160)] public DeformTimeline(int frameCount) { throw new NoImpl(0x6431160); }
    [Rva(0x6431100)] public void SetFrame(int frameIndex, float time, float[] vertices) { throw new NoImpl(0x6431100); }
    [Rva(0x6430470)] public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { throw new NoImpl(0x6430470); }
    protected DeformTimeline() { } // Placeholder: for subclasses and for loading snapshots
}
