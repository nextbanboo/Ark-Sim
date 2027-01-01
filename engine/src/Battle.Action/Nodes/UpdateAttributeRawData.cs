using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UpdateAttributeRawData : ActionNode
    {
        public ActionTargetType _targetType;
        public AttributeType _attributeType;
        public string _valueKey;

        public override SourceType allowedSource
        {
            [Rva(0x1166d70)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1166b80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var e=GetActionTarget(ref snapshot,_targetType);if(e==null)return false;e.attributes.OverwriteRawData(_attributeType,(FP)blackboard.GetFloatOrDefault(_valueKey,1f,false),true);return true; }
        [Rva(0x1166d00)] public UpdateAttributeRawData() { throw new NoImpl(0x1166d00); }
    }
}
