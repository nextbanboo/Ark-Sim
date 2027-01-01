using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class IkConstraintTimeline : CurveTimeline
{
    public const int ENTRIES = 6;
    public const int PREV_TIME = -6;
    public const int PREV_MIX = -5;
    public const int PREV_SOFTNESS = -4;
    public const int PREV_BEND_DIRECTION = -3;
    public const int PREV_COMPRESS = -2;
    public const int PREV_STRETCH = -1;
    public const int MIX = 1;
    public const int SOFTNESS = 2;
    public const int BEND_DIRECTION = 3;
    public const int COMPRESS = 4;
    public const int STRETCH = 5;
    public int ikConstraintIndex;
    public float[] frames;

    public override int PropertyId
    {
        [Rva(0x6432aa0)] get { throw new NoImpl(0x6432aa0); }
    }
    public int IkConstraintIndex
    {
        [Rva(0x52cd30)] get { return ikConstraintIndex; }
        [Rva(0x6432ab0)] set { throw new NoImpl(0x6432ab0); }
    }
    public float[] Frames
    {
        [Rva(0x523c40)] get { return frames; }
        [Rva(0x525050)] set { throw new NoImpl(0x525050); }
    }
    [Rva(0x6432a30)] public IkConstraintTimeline(int frameCount) { throw new NoImpl(0x6432a30); }
    [Rva(0x6432940)] public void SetFrame(int frameIndex, float time, float mix, float softness, int bendDirection, bool compress, bool stretch) { throw new NoImpl(0x6432940); }
    [Rva(0x6432420)] public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { throw new NoImpl(0x6432420); }
    protected IkConstraintTimeline() { } // Placeholder: for subclasses and for loading snapshots
}
