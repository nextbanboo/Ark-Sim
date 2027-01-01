using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class PathConstraintMixTimeline : CurveTimeline
{
    public const int ENTRIES = 3;
    public const int PREV_TIME = -3;
    public const int PREV_ROTATE = -2;
    public const int PREV_TRANSLATE = -1;
    public const int ROTATE = 1;
    public const int TRANSLATE = 2;
    public int pathConstraintIndex;
    public float[] frames;

    public override int PropertyId
    {
        [Rva(0x6435200)] get { throw new NoImpl(0x6435200); }
    }
    public int PathConstraintIndex
    {
        [Rva(0x52cd30)] get { return pathConstraintIndex; }
        [Rva(0x6435210)] set { throw new NoImpl(0x6435210); }
    }
    public float[] Frames
    {
        [Rva(0x523c40)] get { return frames; }
        [Rva(0x525050)] set { throw new NoImpl(0x525050); }
    }
    [Rva(0x6435190)] public PathConstraintMixTimeline(int frameCount) { throw new NoImpl(0x6435190); }
    [Rva(0x6435120)] public void SetFrame(int frameIndex, float time, float rotateMix, float translateMix) { throw new NoImpl(0x6435120); }
    [Rva(0x6434e40)] public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { throw new NoImpl(0x6434e40); }
    protected PathConstraintMixTimeline() { } // Placeholder: for subclasses and for loading snapshots
}
