using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Act6FunEmptyCursor : DirectionCursor
{
    public Torappu.Battle.UI.Act6Fun.Act6FunUIPlugin m_uiPlugin;

    public Torappu.Battle.UI.Act6Fun.Act6FunUIPlugin uiPlugin
    {
        [Rva(0x8e5a30)] get { throw new NoImpl(0x8e5a30); }
    }
    public override float distToExit
    {
        [Rva(0x8e59d0)] get { return 0.0f; }
    }
    public override float distToExitPrecise
    {
        [Rva(0x8e5970)] get { return 0.0f; }
    }
    [Rva(0x8e52a0)] public override Vector2 GetContDirectionAfterEnd() { throw new NoImpl(0x8e52a0); }
    [Rva(0x8e5190)] public override bool CheckReached() { throw new NoImpl(0x8e5190); }
    [Rva(0x8e5550)] public override Vector2 GetNextDirection() { throw new NoImpl(0x8e5550); }
    [Rva(0x8e5830)] public Act6FunEmptyCursor(Route route, Scheduler.SchedulerSnapshot snapshot, Vector2 offset, BObject obj, bool ignoreAllButMoveCp, bool visitEveryTileCenter, bool visitEveryNodeCenter) { throw new NoImpl(0x8e5830); }
    protected Act6FunEmptyCursor() { } // Placeholder: for subclasses and for loading snapshots
}
