using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideBossLevelEnemyReachExit : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x10b9a20)] get { return SourceType.ALL; }
        }
        [Rva(0x10b9770)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b9770); }
        [Rva(0x10b99b0)] public Act49sideBossLevelEnemyReachExit() { throw new NoImpl(0x10b99b0); }
    }
}
