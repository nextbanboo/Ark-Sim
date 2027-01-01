using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignHostBlackboardToBuffBlackboard : ActionNode
    {
        public ActionTargetType _hostTargetType;
        public string _hostBuffKey;
        public string _fromBlackboardKey;
        public string _toBlackboardKey;
        public float _defaultValue;

        public override SourceType allowedSource
        {
            [Rva(0x10e5160)] get { return SourceType.ALL; }
        }
        public string calculationStr
        {
            [Rva(0x10e51c0)] get { throw new NoImpl(0x10e51c0); }
        }
        [Rva(0x10e4f10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(string.IsNullOrEmpty(_fromBlackboardKey) || string.IsNullOrEmpty(_toBlackboardKey) || string.IsNullOrEmpty(_hostBuffKey))return false;var u=GetActionTarget(ref snapshot,_hostTargetType) as Unit;if(u==null || blackboard==null)return false;var host=u.FetchHost();if(host==null)return false;
            var b=host.buffContainer.GetFirstBuffByKey(_hostBuffKey);if(b==null)return false;blackboard.Assign(_toBlackboardKey,b.blackboard.GetFloatOrDefault(_fromBlackboardKey,_defaultValue,false));return true; }
        [Rva(0x10e5100)] public AssignHostBlackboardToBuffBlackboard() { throw new NoImpl(0x10e5100); }
    }
}
