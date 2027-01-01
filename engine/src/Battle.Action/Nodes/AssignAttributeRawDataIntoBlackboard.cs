using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignAttributeRawDataIntoBlackboard : ActionNode
    {
        public string _blackBoardKey;
        public ActionTargetType _targetType;
        public AttributeType _attributeType;

        public override SourceType allowedSource
        {
            [Rva(0x10dd2d0)] get { return SourceType.ALL; }
        }
        [Rva(0x10dd130)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var e=GetActionTarget(ref snapshot,_targetType);if(e==null)return false;blackboard.ContainsKey(_blackBoardKey)/* the original looks it up but ignores the result */;blackboard.Assign(_blackBoardKey,e.attributes.GetRawValue(_attributeType));return true; }
        [Rva(0x10dd260)] public AssignAttributeRawDataIntoBlackboard() { throw new NoImpl(0x10dd260); }
    }
}
