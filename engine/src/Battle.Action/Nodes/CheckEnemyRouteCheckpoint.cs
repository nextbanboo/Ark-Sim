using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyRouteCheckpoint : ActionNode
    {
        public ActionTargetType _target;
        public CheckpointTypeMask _routeCheckpointMask;

        public override SourceType allowedSource
        {
            [Rva(0x1210110)] get { return SourceType.ALL; }
        }
        [Rva(0x120ff10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120ff10); }
        [Rva(0x12100b0)] public CheckEnemyRouteCheckpoint() { throw new NoImpl(0x12100b0); }
    }
}
