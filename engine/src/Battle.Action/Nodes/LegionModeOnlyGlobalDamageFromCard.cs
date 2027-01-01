using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyGlobalDamageFromCard : ActionNode, IDamageOrHealSourceNode, IBuffSource, IEffectSource
    {
        public DamageType _damageType;
        public string _damageKey;
        public TargetOptions _targetOptions;
        public Modifier.SourceAttackType _attackType;
        public BuffData[] _buffs;
        public string _effectKey;
        public TargetOptions m_targetOptions;

        public override SourceType allowedSource
        {
            [Rva(0x11a8c00)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x11a8c60)] get { throw new NoImpl(0x11a8c60); }
        }
        [Rva(0x11a8200)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a8200); }
        [Rva(0x11a88f0)] public void _DealDamage(FP damage, Entity target) { throw new NoImpl(0x11a88f0); }
        [Rva(0x11a8890)] public void PreprocessForProjectile(Entity source) { throw new NoImpl(0x11a8890); }
        [Rva(0x11a8720)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11a8720); }
        [Rva(0x11a87e0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x11a87e0); }
        [Rva(0x11a8b60)] public LegionModeOnlyGlobalDamageFromCard() { throw new NoImpl(0x11a8b60); }
    }
}
