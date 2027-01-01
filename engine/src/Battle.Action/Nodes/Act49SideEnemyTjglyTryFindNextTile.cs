using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49SideEnemyTjglyTryFindNextTile : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10b7950)] get { return SourceType.ALL; }
        }
        [Rva(0x10b76a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b76a0); }
        [Rva(0x10b78e0)] public Act49SideEnemyTjglyTryFindNextTile() { throw new NoImpl(0x10b78e0); }
    }
}
