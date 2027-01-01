using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class ColorTimeline : CurveTimeline, ISlotTimeline
{
    public const int ENTRIES = 5;
    public const int PREV_TIME = -5;
    public const int PREV_R = -4;
    public const int PREV_G = -3;
    public const int PREV_B = -2;
    public const int PREV_A = -1;
    public const int R = 1;
    public const int G = 2;
    public const int B = 3;
    public const int A = 4;
    public int slotIndex;
    public float[] frames;

    public override int PropertyId
    {
        [Rva(0x642fe90)] get { throw new NoImpl(0x642fe90); }
    }
    public int SlotIndex
    {
        [Rva(0x52cd30)] get { return slotIndex; }
        [Rva(0x642fea0)] set { throw new NoImpl(0x642fea0); }
    }
    public float[] Frames
    {
        [Rva(0x523c40)] get { return frames; }
        [Rva(0x525050)] set { throw new NoImpl(0x525050); }
    }
    [Rva(0x642fe20)] public ColorTimeline(int frameCount) { throw new NoImpl(0x642fe20); }
    [Rva(0x642fd70)] public void SetFrame(int frameIndex, float time, float r, float g, float b, float a) { throw new NoImpl(0x642fd70); }
    [Rva(0x642f970)] public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { throw new NoImpl(0x642f970); }
    protected ColorTimeline() { } // Placeholder: for subclasses and for loading snapshots
}
