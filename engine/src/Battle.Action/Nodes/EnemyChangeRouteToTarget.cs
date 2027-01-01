using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnemyChangeRouteToTarget : ActionNode
    {
        public ActionTargetType _target;
        public ActionTargetType _enemy;

        public override SourceType allowedSource
        {
            [Rva(0x1184190)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1183ec0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1183ec0); }
        [Rva(0x1184120)] public EnemyChangeRouteToTarget() { throw new NoImpl(0x1184120); }
    }
}
