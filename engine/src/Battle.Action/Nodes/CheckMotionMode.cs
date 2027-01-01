using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckMotionMode : ActionNode
    {
        public ActionTargetType _targetType;
        public MotionMode _mode;

        public override SourceType allowedSource
        {
            [Rva(0x1223ea0)] get { return SourceType.ALL; }
        }
        [Rva(0x1223d40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType); return x!=null && x.changeableMotionMode==_mode; }
        [Rva(0x1223e30)] public CheckMotionMode() { throw new NoImpl(0x1223e30); }
    }
}
