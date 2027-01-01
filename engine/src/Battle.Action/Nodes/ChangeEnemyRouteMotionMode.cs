using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ChangeEnemyRouteMotionMode : ActionNode
    {
        public ActionTargetType _target;
        public MotionMode _motionMode;

        public override SourceType allowedSource
        {
            [Rva(0x1281d90)] get { return SourceType.ALL; }
        }
        [Rva(0x1281b80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var e=GetActionTarget(ref snapshot,_target) as Enemy;if(e==null)return false;e.ChangePathMotionMode((MotionMode)blackboard.GetIntOrDefault("motion",(int)_motionMode,false));return true; }
        [Rva(0x1281d30)] public ChangeEnemyRouteMotionMode() { throw new NoImpl(0x1281d30); }
    }
}
