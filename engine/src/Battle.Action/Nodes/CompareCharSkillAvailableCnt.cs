using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CompareCharSkillAvailableCnt : ActionNode
    {
        public CompareType _condType;
        public int _count;
        public ActionTargetType _targetType;
        public bool _dontShowWarnning;

        public override SourceType allowedSource
        {
            [Rva(0x122a380)] get { return SourceType.ALL; }
        }
        [Rva(0x122a070)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_targetType) as Character;if(c!=null&&c.skill!=null&&blackboard!=null){var cmp=MathUtil.GetCompareFuncFP(_condType);var a=(FP)c.skill.availableCnt;return cmp(a,blackboard.GetFpOrDefault("cnt",(FP)_count,!_dontShowWarnning));}DLog.LogError("Character or skill is missing");return false; }
        [Rva(0x122a310)] public CompareCharSkillAvailableCnt() { throw new NoImpl(0x122a310); }
    }
}
