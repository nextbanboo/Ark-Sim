using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DamageScaleBaseOnDistance : ActionNode
    {
        public bool _filterDamageType;
        public DamageTypeMask _damageMask;
        public bool _filterApplyWay;
        public SourceApplyWay _applyWayFilter;
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public float _maxScale;
        public float _minTriggerDistance;
        public bool _reverseDistance;

        public override SourceType allowedSource
        {
            [Rva(0x1173560)] get { return SourceType.ALL; }
        }
        [Rva(0x1172ed0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1172ed0); }
        [Rva(0x11734f0)] public DamageScaleBaseOnDistance() { throw new NoImpl(0x11734f0); }
    }
}
