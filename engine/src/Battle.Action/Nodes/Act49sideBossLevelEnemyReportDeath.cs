using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideBossLevelEnemyReportDeath : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10ba080)] get { return SourceType.ALL; }
        }
        [Rva(0x10b9dd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b9dd0); }
        [Rva(0x10ba010)] public Act49sideBossLevelEnemyReportDeath() { throw new NoImpl(0x10ba010); }
    }
}
