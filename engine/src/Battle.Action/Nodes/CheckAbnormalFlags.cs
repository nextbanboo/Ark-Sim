using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckAbnormalFlags : ActionNode
    {
        public List<AbnormalFlag> _abnormalFlags;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11f4630)] get { return SourceType.ALL; }
        }
        [Rva(0x11f43a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType); if(x==null||_abnormalFlags==null||_abnormalFlags.Count==0)return false;foreach(var flag in _abnormalFlags){if(x.attributes.GetAbnormalFlag(flag))return true;}return false; }
        [Rva(0x11f45c0)] public CheckAbnormalFlags() { throw new NoImpl(0x11f45c0); }
    }
}
