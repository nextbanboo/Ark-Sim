using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49SideEnemyTjglyLockSelfWithTile : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10b7640)] get { return SourceType.ALL; }
        }
        [Rva(0x10b7380)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b7380); }
        [Rva(0x10b75d0)] public Act49SideEnemyTjglyLockSelfWithTile() { throw new NoImpl(0x10b75d0); }
    }
}
