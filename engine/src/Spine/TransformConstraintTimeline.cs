using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class TransformConstraintTimeline : CurveTimeline
{
    public const int ENTRIES = 5;
    public const int PREV_TIME = -5;
    public const int PREV_ROTATE = -4;
    public const int PREV_TRANSLATE = -3;
    public const int PREV_SCALE = -2;
    public const int PREV_SHEAR = -1;
    public const int ROTATE = 1;
    public const int TRANSLATE = 2;
    public const int SCALE = 3;
    public const int SHEAR = 4;
    public int transformConstraintIndex;
    public float[] frames;

    public override int PropertyId
    {
        [Rva(0x64377b0)] get { throw new NoImpl(0x64377b0); }
    }
    public int TransformConstraintIndex
    {
        [Rva(0x52cd30)] get { return transformConstraintIndex; }
        [Rva(0x64377c0)] set { throw new NoImpl(0x64377c0); }
    }
    public float[] Frames
    {
        [Rva(0x523c40)] get { return frames; }
        [Rva(0x525050)] set { throw new NoImpl(0x525050); }
    }
    [Rva(0x6437740)] public TransformConstraintTimeline(int frameCount) { throw new NoImpl(0x6437740); }
    [Rva(0x642fd70)] public void SetFrame(int frameIndex, float time, float rotateMix, float translateMix, float scaleMix, float shearMix) { throw new NoImpl(0x642fd70); }
    [Rva(0x6437320)] public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { throw new NoImpl(0x6437320); }
    protected TransformConstraintTimeline() { } // Placeholder: for subclasses and for loading snapshots
}
