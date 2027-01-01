using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnemyChangeRouteToEndTile : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x1183810)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1183540)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1183540); }
        [Rva(0x11837a0)] public EnemyChangeRouteToEndTile() { throw new NoImpl(0x11837a0); }
    }
}
