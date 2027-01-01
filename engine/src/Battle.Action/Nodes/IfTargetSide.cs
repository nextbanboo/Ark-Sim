using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IfTargetSide : ActionNode
    {
        public SideType _sideMask;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x121aa80)] get { return SourceType.ALL; }
        }
        [Rva(0x121a920)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType); return x!=null && _sideMask==x.side; }
        [Rva(0x121aa10)] public IfTargetSide() { throw new NoImpl(0x121aa10); }
    }
}
