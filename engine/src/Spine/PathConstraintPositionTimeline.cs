using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class PathConstraintPositionTimeline : CurveTimeline
{
    public const int ENTRIES = 2;
    public const int PREV_TIME = -2;
    public const int PREV_VALUE = -1;
    public const int VALUE = 1;
    public int pathConstraintIndex;
    public float[] frames;

    public override int PropertyId
    {
        [Rva(0x6435550)] get { throw new NoImpl(0x6435550); }
    }
    public int PathConstraintIndex
    {
        [Rva(0x52cd30)] get { return pathConstraintIndex; }
        [Rva(0x6435560)] set { throw new NoImpl(0x6435560); }
    }
    public float[] Frames
    {
        [Rva(0x523c40)] get { return frames; }
        [Rva(0x525050)] set { throw new NoImpl(0x525050); }
    }
    [Rva(0x64354e0)] public PathConstraintPositionTimeline(int frameCount) { throw new NoImpl(0x64354e0); }
    [Rva(0x6435490)] public void SetFrame(int frameIndex, float time, float position) { throw new NoImpl(0x6435490); }
    [Rva(0x6435280)] public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { throw new NoImpl(0x6435280); }
    protected PathConstraintPositionTimeline() { } // Placeholder: for subclasses and for loading snapshots
}
