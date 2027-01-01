using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class MarkEnemyKilledAndUnharmful : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x12746e0)] get { return SourceType.ALL; }
        }
        [Rva(0x12744d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12744d0); }
        [Rva(0x1274670)] public MarkEnemyKilledAndUnharmful() { throw new NoImpl(0x1274670); }
    }
}
