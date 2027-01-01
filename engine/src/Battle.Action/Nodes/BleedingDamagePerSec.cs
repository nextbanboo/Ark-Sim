using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class BleedingDamagePerSec : ActionNode, IDamageOrHealSourceNode
    {
        public DamageType _damageType;
        public string _damageKey;
        public string _baseDamageKey;
        public string _durationToIncreaseKey;
        public bool _ignoreForSp;
        public Modifier.SourceAttackType _attackType;
        public bool _isEnvDamage;
        public bool _isRatioToMaxHp;
        public bool _isIncreasingToCap;
        public bool _skipModifierEvent;
        public ElementType _elementDamageType;

        public override SourceType allowedSource
        {
            [Rva(0x116dae0)] get { return SourceType.FROM_BUFF; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x116db40)] get { throw new NoImpl(0x116db40); }
        }
        [Rva(0x116d400)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x116d400); }
        [Rva(0x116d9c0)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x116da20)] public BleedingDamagePerSec() { throw new NoImpl(0x116da20); }
    }
}
