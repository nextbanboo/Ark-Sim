using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IfTargetEqual : ActionNode
    {
        public ActionTargetType _target1;
        public ActionTargetType _target2;
        public bool _equalIfBothNull;

        public override SourceType allowedSource
        {
            [Rva(0x121a540)] get { return SourceType.ALL; }
        }
        [Rva(0x121a3b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var a=GetActionTarget(ref snapshot,_target1);var b=GetActionTarget(ref snapshot,_target2);if(a==null && b==null)return _equalIfBothNull;return a==b; }
        [Rva(0x121a4e0)] public IfTargetEqual() { throw new NoImpl(0x121a4e0); }
    }
}
