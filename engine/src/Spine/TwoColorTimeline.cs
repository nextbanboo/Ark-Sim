using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class TwoColorTimeline : CurveTimeline, ISlotTimeline
{
    public const int ENTRIES = 8;
    public const int PREV_TIME = -8;
    public const int PREV_R = -7;
    public const int PREV_G = -6;
    public const int PREV_B = -5;
    public const int PREV_A = -4;
    public const int PREV_R2 = -3;
    public const int PREV_G2 = -2;
    public const int PREV_B2 = -1;
    public const int R = 1;
    public const int G = 2;
    public const int B = 3;
    public const int A = 4;
    public const int R2 = 5;
    public const int G2 = 6;
    public const int B2 = 7;
    public int slotIndex;
    public float[] frames;

    public override int PropertyId
    {
        [Rva(0x64383c0)] get { throw new NoImpl(0x64383c0); }
    }
    public int SlotIndex
    {
        [Rva(0x52cd30)] get { return slotIndex; }
        [Rva(0x64383d0)] set { throw new NoImpl(0x64383d0); }
    }
    public float[] Frames
    {
        [Rva(0x523c40)] get { return frames; }
    }
    [Rva(0x6438350)] public TwoColorTimeline(int frameCount) { throw new NoImpl(0x6438350); }
    [Rva(0x6438220)] public void SetFrame(int frameIndex, float time, float r, float g, float b, float a, float r2, float g2, float b2) { throw new NoImpl(0x6438220); }
    [Rva(0x6437be0)] public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { throw new NoImpl(0x6437be0); }
    protected TwoColorTimeline() { } // Placeholder: for subclasses and for loading snapshots
}
