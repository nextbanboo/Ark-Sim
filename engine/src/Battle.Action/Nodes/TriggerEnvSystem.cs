using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerEnvSystem : ActionNode
    {
        public string _envKey;
        public ActionTargetType _target;
        public bool _triggerWithEvent;
        public string _eventName;
        public bool _triggerWithBlackboard;
        public bool _readResultFromBlackboard;
        public bool _tryRuntimeLoad;

        public bool triggerWithEvent
        {
            [Rva(0x12804c0)] get { return _triggerWithEvent; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x1280460)] get { return SourceType.ALL; }
        }
        [Rva(0x12801c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var env=BattleController.instance.GetEnvSystemByKey(_envKey,_tryRuntimeLoad,_tryRuntimeLoad?blackboard:null);if(env==null)return false;var t=GetActionTarget(ref snapshot,_target);if(t==null)return false;if(!_triggerWithEvent){env.Trigger(t);return true;}
            var bb=_triggerWithBlackboard?blackboard:null;env.Trigger(new GlobalEnvSystem.EnvManager.EnvEvent{entity=t,eventName=_eventName,eventBlackboard=bb});return !_readResultFromBlackboard || bb==null || bb.GetFloatOrDefault("value",1f,false)>0f; }
        [Rva(0x1280400)] public TriggerEnvSystem() { throw new NoImpl(0x1280400); }
    }
}
