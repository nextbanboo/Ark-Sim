using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterInSourceSkillRangeId : ActionNode
    {
        public ActionTargetType _source;
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x122c290)] get { return SourceType.ALL; }
        }
        [Rva(0x122c000)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_source) as Character;if(c==null||c.skillData==null||string.IsNullOrEmpty(c.skillData.rangeId))return false;var t=GetActionTarget(ref snapshot,_target);return t!=null && LitePhysicsUtil.CheckOverlapInBox(c.skillData.rangeId,t,c,c.direction); }
        [Rva(0x122c220)] public FilterInSourceSkillRangeId() { throw new NoImpl(0x122c220); }
    }
}
