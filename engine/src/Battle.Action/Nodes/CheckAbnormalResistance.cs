using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckAbnormalResistance : ActionNode
    {
        public AbnormalFlag _abnormalFlag;
        public ActionTargetType _targetType;
        public float _threshold;

        public override SourceType allowedSource
        {
            [Rva(0x11f4a20)] get { return SourceType.ALL; }
        }
        [Rva(0x11f4860)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType); return x!=null && x.attributes.GetAbnormalResistance(_abnormalFlag)>(FP)_threshold; }
        [Rva(0x11f49b0)] public CheckAbnormalResistance() { throw new NoImpl(0x11f49b0); }
    }
}
