using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterIsDummy : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x1218180)] get { return SourceType.ALL; }
        }
        [Rva(0x1217fb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_target) as Character;return u!=null&&u.isDummy; }
        [Rva(0x1218110)] public FilterIsDummy() { throw new NoImpl(0x1218110); }
    }
}
