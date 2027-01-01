using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEntityDisappeared : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1223470)] get { return SourceType.ALL; }
        }
        [Rva(0x1223320)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType); return x!=null && x.isDisappeared; }
        [Rva(0x1223400)] public CheckEntityDisappeared() { throw new NoImpl(0x1223400); }
    }
}
