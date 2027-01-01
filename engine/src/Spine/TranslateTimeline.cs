using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class TranslateTimeline : CurveTimeline, IBoneTimeline
{
    public const int ENTRIES = 3;
    public const int PREV_TIME = -3;
    public const int PREV_X = -2;
    public const int PREV_Y = -1;
    public const int X = 1;
    public const int Y = 2;
    public int boneIndex;
    public float[] frames;

    public override int PropertyId
    {
        [Rva(0x6437b60)] get { throw new NoImpl(0x6437b60); }
    }
    public int BoneIndex
    {
        [Rva(0x52cd30)] get { return boneIndex; }
        [Rva(0x6437b70)] set { throw new NoImpl(0x6437b70); }
    }
    public float[] Frames
    {
        [Rva(0x523c40)] get { return frames; }
        [Rva(0x525050)] set { throw new NoImpl(0x525050); }
    }
    [Rva(0x64362a0)] public TranslateTimeline(int frameCount) { throw new NoImpl(0x64362a0); }
    [Rva(0x6435120)] public void SetFrame(int frameIndex, float time, float x, float y) { throw new NoImpl(0x6435120); }
    [Rva(0x6437830)] public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { throw new NoImpl(0x6437830); }
    protected TranslateTimeline() { } // Placeholder: for subclasses and for loading snapshots
}
