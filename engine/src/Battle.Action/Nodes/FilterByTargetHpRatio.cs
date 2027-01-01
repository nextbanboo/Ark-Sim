using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByTargetHpRatio : ActionNode
    {
        public ActionTargetType _targetType;
        public CompareType _condType;
        public float _value;
        public bool _useSourceHpRatio;
        public ActionTargetType _sourceType;
        public string _blackboardPrefix;

        public bool useSourceHpRatio
        {
            [Rva(0x11fdad0)] get { return _useSourceHpRatio; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11fda70)] get { return SourceType.ALL; }
        }
        [Rva(0x11fd760)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType); if(x==null)return false;var cmp=MathUtil.GetCompareFuncFP(_condType);FP v;if(_useSourceHpRatio){var s=GetActionTarget(ref snapshot,_sourceType);if(s==null)return false;v=s.hpRatio;}else{var key=string.IsNullOrEmpty(_blackboardPrefix)?"hp_ratio":string.Format("{0}{1}",_blackboardPrefix.ToLower(),"hp_ratio");v=blackboard.GetFpOrDefault(key,(FP)_value,true);}return cmp(x.hpRatio,v); }
        [Rva(0x11fda00)] public FilterByTargetHpRatio() { throw new NoImpl(0x11fda00); }
    }
}
