using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckAbnormalImmune : ActionNode
    {
        public AbnormalFlag _abnormalFlag;
        public ActionTargetType _targetType;
        public bool _isUnset;

        public override SourceType allowedSource
        {
            [Rva(0x11f4800)] get { return SourceType.ALL; }
        }
        [Rva(0x11f4690)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType); return x!=null && x.attributes.GetAbnormalImmune(_abnormalFlag)!=_isUnset; }
        [Rva(0x11f4790)] public CheckAbnormalImmune() { throw new NoImpl(0x11f4790); }
    }
}
