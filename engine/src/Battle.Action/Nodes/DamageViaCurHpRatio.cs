using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DamageViaCurHpRatio : ActionNode, IDamageOrHealSourceNode
    {
        public ActionTargetType _targetType;
        public DamageType _damageType;
        public SourceApplyWay _applyWay;
        public bool _ignoreForSp;
        public bool _isUndeadable;
        public Modifier.SourceAttackType _attackType;
        public bool _skipModifierEvent;
        public bool _ceilingDamageToInt;
        public string _modifierKey;
        public bool _triggerOnCalculateDamage;
        public bool _damageNoLessThanValueBasedOnSourceAtk;
        public string _atkScaleKey;

        public override SourceType allowedSource
        {
            [Rva(0x115d650)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x115d6b0)] get { throw new NoImpl(0x115d6b0); }
        }
        [Rva(0x115d000)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x115d000); }
        [Rva(0x115d530)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x115d590)] public DamageViaCurHpRatio() { throw new NoImpl(0x115d590); }
    }
}
