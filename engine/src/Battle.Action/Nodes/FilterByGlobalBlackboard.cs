using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByGlobalBlackboard : ActionNode
    {
        public string _blackboardKey;
        public string _bbKeyFormBb;
        public BattleGlobalBlackboard.BlackboardChannel _channel;
        public float _valueToCompare;
        public string _valueKey;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x12169c0)] get { return SourceType.ALL; }
        }
        [Rva(0x1216740)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if((int)_channel==7)return false;var k=blackboard.GetStringOrDefault(_bbKeyFormBb,_blackboardKey,false);if(string.IsNullOrEmpty(k))return false;var a=BattleController.instance.globalBlackboard.GetFpOrDefault(_channel,k,(FP)0f,false);var b=blackboard.GetFloatOrDefault(_valueKey,_valueToCompare,false);return MathUtil.GetCompareFuncFP(_condType)(a,(FP)b); }
        [Rva(0x1216930)] public FilterByGlobalBlackboard() { throw new NoImpl(0x1216930); }
    }
}
