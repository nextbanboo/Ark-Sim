using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByBlackboardValue : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _anotherBuff;
        public string _buffKey;
        public string _blackboardKey;
        public string _blackboardKeyFromBb;
        public int _valueToCompare;
        public string _anotherKeyToCompare;
        public CompareType _condType;

        public bool blackboardKeyEmpty
        {
            [Rva(0x11fca70)] get { throw new NoImpl(0x11fca70); }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11fca10)] get { return SourceType.ALL; }
        }
        public string calculationStr
        {
            [Rva(0x11fcad0)] get { throw new NoImpl(0x11fcad0); }
        }
        [Rva(0x11fc630)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var key=_blackboardKey;if(blackboard!=null && !string.IsNullOrEmpty(_blackboardKeyFromBb))key=blackboard.GetStringOrDefault(_blackboardKeyFromBb,key,true);var x=GetActionTarget(ref snapshot,_targetType); if(x==null||string.IsNullOrEmpty(key))return false;if(_anotherBuff){var b=x.buffContainer.GetFirstBuffByKey(_buffKey);if(b==null)return false;blackboard=b.blackboard;}var a=blackboard.GetFpOrDefault(key,(FP)0f,false);var v=(FP)_valueToCompare;if(!string.IsNullOrEmpty(_anotherKeyToCompare))v=blackboard.GetFpOrDefault(_anotherKeyToCompare,(FP)_valueToCompare,false);return MathUtil.GetCompareFuncFP(_condType)(a,v); }
        [Rva(0x11fc8e0)] public string _GetBlackboardKeys(Blackboard blackboard, string blackboardKeyFromBb, string blackboardKey) { throw new NoImpl(0x11fc8e0); }
        [Rva(0x11fc9a0)] public FilterByBlackboardValue() { throw new NoImpl(0x11fc9a0); }
    }
}
