using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class TracePositionCursor : DirectionCursor
{
    public Vector2 m_reachedOffset;
    public bool m_isMarkReached;

    public bool isMarkReached
    {
        [Rva(0x8feee0)] get { return m_isMarkReached; }
    }
    public bool isCurrentValid
    {
        [Rva(0x8fecd0)] get { throw new NoImpl(0x8fecd0); }
    }
    public bool alwaysUsing { get; set; }
    [Rva(0x8fea30)] public TracePositionCursor(Route route, Scheduler.SchedulerSnapshot snapshot, Vector2 offset, BObject obj, bool ignoreAllButMoveCp, bool visitEveryTileCenter, bool visitEveryNodeCenter) { throw new NoImpl(0x8fea30); }
    [Rva(0x8fe410)] public override bool PredictReached(float stepDistance, out Vector2 direction, out Vector2 nextPos) { throw new NoImpl(0x8fe410); }
    [Rva(0x8fe100)] public override Vector2 GetNextDirection() { throw new NoImpl(0x8fe100); }
    [Rva(0x8fdf00)] public override bool CheckReached() { throw new NoImpl(0x8fdf00); }
    [Rva(0x8fe020)] public bool CheckReached(float dist) { throw new NoImpl(0x8fe020); }
    [Rva(0x8fe3b0)] public void MarkReached() { throw new NoImpl(0x8fe3b0); }
    [Rva(0x8fe730)] public void ResetReachedOffset(Vector2 offset, bool randomize) { throw new NoImpl(0x8fe730); }
    protected TracePositionCursor() { } // Placeholder: for subclasses and for loading snapshots
}
