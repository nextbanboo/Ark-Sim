using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ResetAbilityAtkScale : ActionNode
    {
        public ActionTargetType _targetType;
        public string _abilityName;
        public string _atkScale;
        public float _defaultAtkScale;
        public bool _overwriteAtkScale;
        public bool _useBuffAbility;

        public bool useBlackboardAbility
        {
            [Rva(0x117a640)] get { return _useBuffAbility == false; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x117a5e0)] get { return SourceType.ALL; }
        }
        [Rva(0x117a250)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x117a250); }
        [Rva(0x117a520)] public ResetAbilityAtkScale() { throw new NoImpl(0x117a520); }
    }
}
