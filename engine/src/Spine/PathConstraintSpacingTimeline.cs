using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class PathConstraintSpacingTimeline : PathConstraintPositionTimeline
{
    public override int PropertyId
    {
        [Rva(0x64357e0)] get { throw new NoImpl(0x64357e0); }
    }
    [Rva(0x64354e0)] public PathConstraintSpacingTimeline(int frameCount) { throw new NoImpl(0x64354e0); }
    [Rva(0x64355d0)] public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixBlend blend, MixDirection direction) { throw new NoImpl(0x64355d0); }
    protected PathConstraintSpacingTimeline() { } // Placeholder: for subclasses and for loading snapshots
}
