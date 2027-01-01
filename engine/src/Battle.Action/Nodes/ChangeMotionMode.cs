using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ChangeMotionMode : ActionNode
    {
        public ActionTargetType _target;
        public bool _resetToDefault;
        public MotionMode _motionMode;

        public override SourceType allowedSource
        {
            [Rva(0x1282400)] get { return SourceType.ALL; }
        }
        [Rva(0x1282240)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var e=GetActionTarget(ref snapshot,_target);if(e==null)return false;if(_resetToDefault)e.ResetMotionMode();else e.ChangeMotionMode((MotionMode)blackboard.GetIntOrDefault("motion",(int)_motionMode,false));return true; }
        [Rva(0x12823a0)] public ChangeMotionMode() { throw new NoImpl(0x12823a0); }
    }
}
