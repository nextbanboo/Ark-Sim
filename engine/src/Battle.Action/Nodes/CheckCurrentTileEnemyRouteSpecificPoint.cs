using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCurrentTileEnemyRouteSpecificPoint : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isCheckEndPoint;

        public override SourceType allowedSource
        {
            [Rva(0x1221f70)] get { return SourceType.ALL; }
        }
        [Rva(0x1221c90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1221c90); }
        [Rva(0x1221f00)] public CheckCurrentTileEnemyRouteSpecificPoint() { throw new NoImpl(0x1221f00); }
    }
}
