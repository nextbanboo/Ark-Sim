using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByCharacterSharedBlackboard : ActionNode
    {
        public ActionTargetType _target;
        public string _blackboardKey;
        public float _valueToCompare;
        public string _valueToCompareKey;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x12166e0)] get { return SourceType.ALL; }
        }
        [Rva(0x12163f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_target) as Character;if(x==null||string.IsNullOrEmpty(_blackboardKey))return false;var a=x.sharedData.blackboard.GetFpOrDefault(_blackboardKey,(FP)0f,false);var b=blackboard.GetFloatOrDefault(_valueToCompareKey,_valueToCompare,false);return MathUtil.GetCompareFuncFP(_condType)(a,(FP)b); }
        [Rva(0x1216650)] public FilterByCharacterSharedBlackboard() { throw new NoImpl(0x1216650); }
    }
}
