using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideBossLevelEnemyReportBorn : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10b9d70)] get { return SourceType.ALL; }
        }
        [Rva(0x10b9a80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b9a80); }
        [Rva(0x10b9d00)] public Act49sideBossLevelEnemyReportBorn() { throw new NoImpl(0x10b9d00); }
    }
}
