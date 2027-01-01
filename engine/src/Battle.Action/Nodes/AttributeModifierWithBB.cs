using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AttributeModifierWithBB : ActionNode
    {
        public ActionTargetType _targetType;
        public AttributeType _attributeType;
        public string _valueKey;
        public AttributeModifierData.AttributeModifier.FormulaItemType _formulaType;

        public override SourceType allowedSource
        {
            [Rva(0x1155b80)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1155850)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var b=snapshot.buff;var x=GetActionTarget(ref snapshot,_targetType); if(b==null||x==null||string.IsNullOrEmpty(_valueKey))return false;var v=(FP)blackboard.GetFloatOrDefault(_valueKey,0f,false);switch((int)_formulaType){case 0:b.TryUpdateAttributeModifier(_attributeType,v);break;case 1:b.TryUpdateAttributeModifier(_attributeType,(FP)0,v);break;case 2:b.TryUpdateAttributeModifier(_attributeType,(FP)0,(FP)0,v);break;case 3:b.TryUpdateAttributeModifier(_attributeType,(FP)0,(FP)0,(FP)0,v);break;}return true; }
        [Rva(0x1155b10)] public AttributeModifierWithBB() { throw new NoImpl(0x1155b10); }
    }
}
