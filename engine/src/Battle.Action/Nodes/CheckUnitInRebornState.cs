using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckUnitInRebornState : ActionNode
    {
        public ActionTargetType _ownerType;

        public override SourceType allowedSource
        {
            [Rva(0x1229ca0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1229ab0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_ownerType) as Unit;return u!=null&&u.isInRebornState; }
        [Rva(0x1229c30)] public CheckUnitInRebornState() { throw new NoImpl(0x1229c30); }
    }
}
