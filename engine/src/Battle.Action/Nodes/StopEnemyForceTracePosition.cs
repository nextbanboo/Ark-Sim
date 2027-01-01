using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class StopEnemyForceTracePosition : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x12931a0)] get { return SourceType.ALL; }
        }
        [Rva(0x1292fe0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1292fe0); }
        [Rva(0x1293140)] public StopEnemyForceTracePosition() { throw new NoImpl(0x1293140); }
    }
}
