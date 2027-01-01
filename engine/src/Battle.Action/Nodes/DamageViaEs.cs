using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DamageViaEs : ActionNode, IDamageOrHealSourceNode
    {
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;
        public DamageType _damageType;
        public SourceApplyWay _applyWay;
        public bool _ignoreForSp;
        public bool _isUndeadable;
        public Modifier.SourceAttackType _attackType;
        public bool _skipModifierEvent;
        public bool _noSourceDamage;

        public override SourceType allowedSource
        {
            [Rva(0x115db20)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x115db80)] get { throw new NoImpl(0x115db80); }
        }
        [Rva(0x115d710)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x115d710); }
        [Rva(0x115da40)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x115daa0)] public DamageViaEs() { throw new NoImpl(0x115daa0); }
    }
}
