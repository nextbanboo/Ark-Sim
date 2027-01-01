using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerBuffsByKeys : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _excludeThisBuff;
        public bool _excludeInTriggerAll;
        public string[] _buffKeys;
        public bool _forceTrigger;
        public bool _triggerAllBuffs;

        public override SourceType allowedSource
        {
            [Rva(0x1104110)] get { return SourceType.ALL; }
        }
        [Rva(0x1103ef0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType); if(x==null||_buffKeys==null||_buffKeys.Length==0)return false;if(_excludeThisBuff)return x.TriggerBuffByKeys(_buffKeys,snapshot.buff,_forceTrigger);if(!_triggerAllBuffs)return x.TriggerBuffByKeys(_buffKeys,null,_forceTrigger);return x.TriggerAllBuffsByKeys(_buffKeys,_excludeInTriggerAll?snapshot.buff:null,_forceTrigger); }
        [Rva(0x11040a0)] public TriggerBuffsByKeys() { throw new NoImpl(0x11040a0); }
    }
}
