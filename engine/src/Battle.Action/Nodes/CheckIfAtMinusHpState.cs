using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckIfAtMinusHpState : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x125a9f0)] get { return SourceType.ALL; }
        }
        [Rva(0x125a840)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType); return x!=null && MathUtil.GT(x.minusHp,(FP)0); }
        [Rva(0x125a990)] public CheckIfAtMinusHpState() { throw new NoImpl(0x125a990); }
    }
}
