using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetMaxMinusHpRatio : ActionNode
    {
        public ActionTargetType _targetType;
        public float _value;

        public override SourceType allowedSource
        {
            [Rva(0x1266ad0)] get { return SourceType.ALL; }
        }
        [Rva(0x1266910)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType); if(x==null)return false;x.maxMinusHpRatio=blackboard.GetFpOrDefault("max_minus_hp_ratio",(FP)_value,true);return true; }
        [Rva(0x1266a70)] public SetMaxMinusHpRatio() { throw new NoImpl(0x1266a70); }
    }
}
