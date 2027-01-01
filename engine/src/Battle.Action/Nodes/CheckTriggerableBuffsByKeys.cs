using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTriggerableBuffsByKeys : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _excludeThisBuff;
        public string[] _buffKeys;

        public override SourceType allowedSource
        {
            [Rva(0x10f42b0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10f4110)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType); if(x==null||_buffKeys==null||_buffKeys.Length==0)return false;return x.CheckTriggerableBuffByKeys(_buffKeys,_excludeThisBuff?snapshot.buff:null); }
        [Rva(0x10f4240)] public CheckTriggerableBuffsByKeys() { throw new NoImpl(0x10f4240); }
    }
}
