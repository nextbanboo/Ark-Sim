using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideBossApplySkillDamage : ActionNode
    {
        public ActionTargetType _targetType;
        public string _partName;
        public DamageType _damageType;
        public float _atkScale;
        public SourceApplyWay _applyWay;
        public Modifier.SourceAttackType _attackType;
        public string _partNameKey;

        public override SourceType allowedSource
        {
            [Rva(0x10b8820)] get { return SourceType.ALL; }
        }
        [Rva(0x10b8480)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b8480); }
        [Rva(0x10b8750)] public Act49sideBossApplySkillDamage() { throw new NoImpl(0x10b8750); }
    }
}
