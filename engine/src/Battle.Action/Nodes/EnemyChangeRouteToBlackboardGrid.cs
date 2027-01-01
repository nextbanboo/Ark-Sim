using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnemyChangeRouteToBlackboardGrid : ActionNode
    {
        public ActionTargetType _target;
        public string _rowKey;
        public string _colKey;
        public bool _useIndependentRoute;

        public override SourceType allowedSource
        {
            [Rva(0x11756b0)] get { return SourceType.ALL; }
        }
        [Rva(0x1175460)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1175460); }
        [Rva(0x11755f0)] public EnemyChangeRouteToBlackboardGrid() { throw new NoImpl(0x11755f0); }
    }
}
