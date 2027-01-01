using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckBlockMode : ActionNode
    {
        public ActionTargetType _targetType;
        public MotionMode _blockMode;

        public override SourceType allowedSource
        {
            [Rva(0x121f2b0)] get { return SourceType.ALL; }
        }
        [Rva(0x121f0e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_targetType) as Character; return c!=null && c.blockMode==_blockMode; }
        [Rva(0x121f240)] public CheckBlockMode() { throw new NoImpl(0x121f240); }
    }
}
