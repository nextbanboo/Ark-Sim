using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public abstract partial class BaseHpRatioToAttribute : ActionNode
    {
        public float _minHpRatio;
        public float _maxHpRatio;
        public AttributeType _attributeType;
        public bool _overrideSource;
        public ActionTargetType _hpRatioSource;

        public AttributeType attributeType
        {
            [Rva(0x1155fb0)] get { return _attributeType; }
        }
        [Rva(0x1155be0)] public bool CalculateFinalValue(Blackboard blackboard, ref Context.Snapshot snapshot, out FP finalValue) { finalValue=(FP)0f;var source=blackboard.GetBoolOrDefault("override_source",_overrideSource,false)?GetActionTarget(ref snapshot,_hpRatioSource):snapshot.source;if(source==null)return false;var lo=blackboard.GetFpOrDefault("min_hp_ratio",(FP)_minHpRatio,false);var hi=blackboard.GetFpOrDefault("max_hp_ratio",(FP)_maxHpRatio,false);var attr=HGString.Enum2Str(_attributeType);var a=blackboard.GetFpOrDefault(HGString.Format("min_{0}",attr),(FP)0,true);var b=blackboard.GetFpOrDefault(HGString.Format("max_{0}",attr),(FP)0,true);finalValue=TSMath.Lerp(a,b,MathUtil.Clamp01(MathUtil.InverseLerp(lo,hi,source.hpRatio)));return true; }
        [Rva(0x1155f40)] public BaseHpRatioToAttribute() { throw new NoImpl(0x1155f40); }
    }
}
