using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckAbnormalFlag : ActionNode
    {
        public AbnormalFlag _abnormalFlag;
        public ActionTargetType _targetType;
        public bool _isUnset;
        public string _abnormalFlagKey;

        public override SourceType allowedSource
        {
            [Rva(0x11f4340)] get { return SourceType.ALL; }
        }
        [Rva(0x11f4160)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType); if(x==null)return false;var flag=string.IsNullOrEmpty(_abnormalFlagKey)?_abnormalFlag:(AbnormalFlag)blackboard.GetIntOrDefault(_abnormalFlagKey,(int)_abnormalFlag,true);return x.attributes.GetAbnormalFlag(flag)!=_isUnset; }
        [Rva(0x11f42a0)] public CheckAbnormalFlag() { throw new NoImpl(0x11f42a0); }
    }
}
