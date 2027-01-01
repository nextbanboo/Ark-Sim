using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckFaceDirection : ActionNode
    {
        public ActionTargetType _target;
        public SharedConsts.Direction _direction;

        public override SourceType allowedSource
        {
            [Rva(0x1210f80)] get { return SourceType.ALL; }
        }
        [Rva(0x1210e30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var t=GetActionTarget(ref snapshot,_target);return t!=null && t.faceDirection==_direction; }
        [Rva(0x1210f20)] public CheckFaceDirection() { throw new NoImpl(0x1210f20); }
    }
}
