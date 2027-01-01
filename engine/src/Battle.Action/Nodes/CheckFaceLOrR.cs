using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckFaceLOrR : ActionNode
    {
        public ActionTargetType _target;
        public SharedConsts.Direction _direction;

        public override SourceType allowedSource
        {
            [Rva(0x1211150)] get { return SourceType.ALL; }
        }
        [Rva(0x1210fe0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var e=GetActionTarget(ref snapshot,_target);return e!=null&&e.faceLOrR==_direction; }
        [Rva(0x12110f0)] public CheckFaceLOrR() { throw new NoImpl(0x12110f0); }
    }
}
