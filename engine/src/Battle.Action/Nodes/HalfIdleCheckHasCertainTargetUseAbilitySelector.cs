using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleCheckHasCertainTargetUseAbilitySelector : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public string _abilityName;
        public bool _excludeTarget;
        public ActionTargetType _excludeTargetType;
        public float _floorTargetCnt;
        public string _floorTargetCntKey;

        public override SourceType allowedSource
        {
            [Rva(0x1189a20)] get { return SourceType.ALL; }
        }
        [Rva(0x1189370)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1189370); }
        [Rva(0x1189960)] public HalfIdleCheckHasCertainTargetUseAbilitySelector() { throw new NoImpl(0x1189960); }
    }
}
