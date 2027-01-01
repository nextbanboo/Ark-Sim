using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignHostAttributeToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public AttributeType _attributeType;
        public bool _setCurrentHp;
        public string _scaleVar;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e4eb0)] get { return SourceType.ALL; }
        }
        [Rva(0x10e4b80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(string.IsNullOrEmpty(_blackboardKey))return false;var u=GetActionTarget(ref snapshot,_targetType) as Unit;if(u==null || blackboard==null)return false;var host=u.FetchHost();if(host==null)return false;var v=host.attributes.GetValue(_attributeType);if(_setCurrentHp)v=host.hp;var s=string.IsNullOrEmpty(_scaleVar)?(FP)1f:blackboard.GetFpOrDefault(_scaleVar,(FP)1f,true);blackboard.Assign(_blackboardKey,v*s);return true; }
        [Rva(0x10e4e20)] public AssignHostAttributeToBB() { throw new NoImpl(0x10e4e20); }
    }
}
