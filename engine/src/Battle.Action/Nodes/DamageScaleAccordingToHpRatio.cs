using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DamageScaleAccordingToHpRatio : ActionNode
    {
        public bool _filterDamageType;
        public DamageTypeMask _damageMask;
        public bool _filterApplyWay;
        public SourceApplyWay _applyWayFilter;
        public float _minHpRatio;
        public float _maxHpRatio;
        public string _minAddOnScaleKey;
        public string _maxAddOnScaleKey;
        public ActionTargetType _hpRatioSource;

        public override SourceType allowedSource
        {
            [Rva(0x1172e70)] get { return SourceType.ALL; }
        }
        [Rva(0x1172af0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1172af0); }
        [Rva(0x1172820)] public bool CalculateFinalValue(Blackboard blackboard, ref Context.Snapshot snapshot, out FP finalValue) { throw new NoImpl(0x1172820); }
        [Rva(0x1172db0)] public DamageScaleAccordingToHpRatio() { throw new NoImpl(0x1172db0); }
    }
}
