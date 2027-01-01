using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByTargetHp : ActionNode
    {
        public ActionTargetType _targetType;
        public CompareType _condType;
        public FP _hpValue;

        public override SourceType allowedSource
        {
            [Rva(0x122b750)] get { return SourceType.ALL; }
        }
        [Rva(0x122b550)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var e=GetActionTarget(ref snapshot,_targetType);if(e==null)return false;return MathUtil.GetCompareFuncFP(_condType)(e.hp,blackboard.GetFpOrDefault("hp",_hpValue,true)); }
        [Rva(0x122b6c0)] public FilterByTargetHp() { throw new NoImpl(0x122b6c0); }
    }
}
