using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsTargetInEPBreakRecovery : ActionNode
    {
        public ActionTargetType _target;
        public bool _checkRecoveryType;
        public ElementType _elementType;

        public override SourceType allowedSource
        {
            [Rva(0x122d400)] get { return SourceType.ALL; }
        }
        [Rva(0x122d290)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_target);if(x==null)return false;var b=x.isInEpBreakRecovery;if(_checkRecoveryType && x.epController.recoveryType!=_elementType)return false;return b; }
        [Rva(0x122d3a0)] public IsTargetInEPBreakRecovery() { throw new NoImpl(0x122d3a0); }
    }
}
