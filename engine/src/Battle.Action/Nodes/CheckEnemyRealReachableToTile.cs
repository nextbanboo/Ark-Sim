using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyRealReachableToTile : ActionNode
    {
        public ActionTargetType _targetEnemyType;
        public string _colKey;
        public string _rowKey;
        public bool _avoidObstacleLike;

        public override SourceType allowedSource
        {
            [Rva(0x1222e60)] get { return SourceType.ALL; }
        }
        [Rva(0x1222b90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1222b90); }
        [Rva(0x1222df0)] public CheckEnemyRealReachableToTile() { throw new NoImpl(0x1222df0); }
    }
}
