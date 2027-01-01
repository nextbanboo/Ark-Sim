using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignAttributeToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public AttributeType _attributeType;
        public string _scaleVar;
        public string _blackboardKey;
        public bool _useRawValue;

        public override SourceType allowedSource
        {
            [Rva(0x10dd5c0)] get { return SourceType.ALL; }
        }
        [Rva(0x10dd330)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(string.IsNullOrEmpty(_blackboardKey))return false;var t=GetActionTarget(ref snapshot,_targetType);if(t==null||blackboard==null)return false;var v=_useRawValue?t.attributes.GetRawValue(_attributeType):t.attributes.GetValue(_attributeType);var s=string.IsNullOrEmpty(_scaleVar)?(FP)1:blackboard.GetFpOrDefault(_scaleVar,(FP)1,true);blackboard.Assign(_blackboardKey,v*s);return true; }
        [Rva(0x10dd530)] public AssignAttributeToBB() { throw new NoImpl(0x10dd530); }
    }
}
