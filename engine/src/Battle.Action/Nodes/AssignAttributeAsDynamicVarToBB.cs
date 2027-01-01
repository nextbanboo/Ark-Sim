using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignAttributeAsDynamicVarToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public AttributeType _attributeType;
        public string _scaleVar;

        public override SourceType allowedSource
        {
            [Rva(0x10dd0d0)] get { return SourceType.ALL; }
        }
        [Rva(0x10dce60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var e=GetActionTarget(ref snapshot,_targetType);if(e==null||blackboard==null)return false;var v=e.attributes.GetValue(_attributeType);blackboard.Assign("dynamic",v*(string.IsNullOrEmpty(_scaleVar)?(FP)1f:blackboard.GetFpOrDefault(_scaleVar,(FP)1f,true)));return true; }
        [Rva(0x10dd040)] public AssignAttributeAsDynamicVarToBB() { throw new NoImpl(0x10dd040); }
    }
}
