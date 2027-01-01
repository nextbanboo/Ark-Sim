using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class NoSourceDamageNew : ActionNode, IDamageOrHealSourceNode
    {
        public ActionTargetType _targetType;
        public DamageType _damageType;
        public string _damageKey;
        public bool _ignoreForSp;
        public bool _damageWithoutModify;
        public Modifier.SourceAttackType _attackType;
        public bool _isEnvDamage;
        public bool _isUndeadable;
        public Modifier.CancelReasonMask _ignoreCancelReasonMask;
        public bool _instantKillLikeDamage;
        public bool _multiplierByKey;
        public string _multiplierKey;
        public bool _applyAtkScale;

        public override SourceType allowedSource
        {
            [Rva(0x1163ed0)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x1163f30)] get { throw new NoImpl(0x1163f30); }
        }
        [Rva(0x11639c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11639c0); }
        [Rva(0x1163db0)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x1163e10)] public NoSourceDamageNew() { throw new NoImpl(0x1163e10); }
    }
}
