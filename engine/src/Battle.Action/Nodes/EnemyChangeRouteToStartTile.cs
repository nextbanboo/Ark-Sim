using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnemyChangeRouteToStartTile : ActionNode
    {
        public ActionTargetType _target;
        public bool _useIndependentRoute;

        public override SourceType allowedSource
        {
            [Rva(0x1183b20)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1183870)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1183870); }
        [Rva(0x1183ab0)] public EnemyChangeRouteToStartTile() { throw new NoImpl(0x1183ab0); }
    }
}
