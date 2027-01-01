using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class ScaleTimeline : TranslateTimeline, IBoneTimeline
{
    public override int PropertyId
    {
        [Rva(0x6436310)] get { throw new NoImpl(0x6436310); }
    }
    [Rva(0x64362a0)] public ScaleTimeline(int frameCount) { throw new NoImpl(0x64362a0); }
    [Rva(0x6435c10)] public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { throw new NoImpl(0x6435c10); }
    protected ScaleTimeline() { } // Placeholder: for subclasses and for loading snapshots
}
