using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UpdateBuffAttributeModifier : ActionNode
    {
        public float _value;
        public bool _useBlackboard;
        public AttributeType _attributeType;
        public AttributeModifierData.AttributeModifier.FormulaItemType _formulaType;

        public override SourceType allowedSource
        {
            [Rva(0x1104ea0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1104cb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var b=snapshot.buff;if(b==null||blackboard==null)return false;var v=(FP)_value;if(_useBlackboard)v=blackboard.GetFpOrDefault(HGString.Enum2Str(_attributeType),v,true);b.TryUpdateAttributeModifier(_attributeType,_formulaType,v);return true; }
        [Rva(0x1104e40)] public UpdateBuffAttributeModifier() { throw new NoImpl(0x1104e40); }
    }
}
