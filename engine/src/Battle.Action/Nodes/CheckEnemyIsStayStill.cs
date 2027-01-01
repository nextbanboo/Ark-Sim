using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyIsStayStill : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x1222b30)] get { return SourceType.ALL; }
        }
        [Rva(0x12229d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_target);return x!=null && x.IsStayStill(); }
        [Rva(0x1222ad0)] public CheckEnemyIsStayStill() { throw new NoImpl(0x1222ad0); }
    }
}
