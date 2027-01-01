using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class PlayUnitAnimation : ActionNode
    {
        public ActionTargetType _target;
        public string _animation;

        public override SourceType allowedSource
        {
            [Rva(0x1277b40)] get { return SourceType.ALL; }
        }
        [Rva(0x12778b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_target) as Unit;if(u==null || u.animator==null)return false;u.animator.PlayAnimation(_animation,true,1f);return true; }
        [Rva(0x1277ad0)] public PlayUnitAnimation() { throw new NoImpl(0x1277ad0); }
    }
}
