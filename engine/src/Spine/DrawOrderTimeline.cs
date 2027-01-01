using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class DrawOrderTimeline : Timeline
{
    public float[] frames;
    public int[][] drawOrders;

    public int PropertyId
    {
        [Rva(0x64315c0)] get { return 134217728; }
    }
    public int FrameCount
    {
        [Rva(0x1a961c0)] get { throw new NoImpl(0x1a961c0); }
    }
    public float[] Frames
    {
        [Rva(0x52e660)] get { return frames; }
        [Rva(0x5308d0)] set { throw new NoImpl(0x5308d0); }
    }
    public int[][] DrawOrders
    {
        [Rva(0x523c50)] get { return drawOrders; }
        [Rva(0x52e730)] set { throw new NoImpl(0x52e730); }
    }
    [Rva(0x6431530)] public DrawOrderTimeline(int frameCount) { throw new NoImpl(0x6431530); }
    [Rva(0x64314d0)] public void SetFrame(int frameIndex, float time, int[] drawOrder) { throw new NoImpl(0x64314d0); }
    [Rva(0x6431290)] public void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { throw new NoImpl(0x6431290); }
    protected DrawOrderTimeline() { } // Placeholder: for subclasses and for loading snapshots
}
