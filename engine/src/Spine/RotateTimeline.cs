using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class RotateTimeline : CurveTimeline, IBoneTimeline
{
    public const int ENTRIES = 2;
    public const int PREV_TIME = -2;
    public const int PREV_ROTATION = -1;
    public const int ROTATION = 1;
    public int boneIndex;
    public float[] frames;

    public override int PropertyId
    {
        [Rva(0x52cd30)] get { return boneIndex; }
    }
    public int BoneIndex
    {
        [Rva(0x52cd30)] get { return boneIndex; }
        [Rva(0x6435ba0)] set { throw new NoImpl(0x6435ba0); }
    }
    public float[] Frames
    {
        [Rva(0x523c40)] get { return frames; }
        [Rva(0x525050)] set { throw new NoImpl(0x525050); }
    }
    [Rva(0x6435b30)] public RotateTimeline(int frameCount) { throw new NoImpl(0x6435b30); }
    [Rva(0x6435490)] public void SetFrame(int frameIndex, float time, float degrees) { throw new NoImpl(0x6435490); }
    [Rva(0x64357f0)] public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { throw new NoImpl(0x64357f0); }
    protected RotateTimeline() { } // Placeholder: for subclasses and for loading snapshots
}
