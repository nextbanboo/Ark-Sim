using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AttributeModifierWithCertainBuffCount : ActionNode
    {
        public ActionTargetType _targetType;
        public AttributeType _attributeType;
        public AttributeModifierData.AttributeModifier.FormulaItemType _formulaType;
        public int _maxCnt;
        public string _buffKey;
        public bool _useOneAsMinCnt;
        public bool _writeModifyValueToBB;
        public string _writeToBBKey;

        public override SourceType allowedSource
        {
            [Rva(0x10f3e30)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10f39f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var b=snapshot.buff;var x=GetActionTarget(ref snapshot,_targetType);_maxCnt=b.blackboard.GetIntOrDefault("max_stack_cnt",_maxCnt,true);if(x==null||string.IsNullOrEmpty(_buffKey)||_maxCnt<1)return false;if(!b.blackboard.TryGetFP(HGString.Enum2Str(_attributeType),out var v))return false;int n=x.GetBuffStackCount(_buffKey);if(_useOneAsMinCnt&&n==0)n=1;v=MathUtil.Clamp01((FP)n/(FP)_maxCnt)*v;switch((int)_formulaType){case 0:b.TryUpdateAttributeModifier(_attributeType,v);break;case 1:b.TryUpdateAttributeModifier(_attributeType,(FP)0,v);break;case 2:b.TryUpdateAttributeModifier(_attributeType,(FP)0,(FP)0,v);break;case 3:b.TryUpdateAttributeModifier(_attributeType,(FP)0,(FP)0,(FP)0,v);break;}if(_writeModifyValueToBB&&blackboard!=null&&!string.IsNullOrEmpty(_writeToBBKey))blackboard.Assign(_writeToBBKey,v);return true; }
        [Rva(0x10f3dc0)] public AttributeModifierWithCertainBuffCount() { throw new NoImpl(0x10f3dc0); }
    }
}
