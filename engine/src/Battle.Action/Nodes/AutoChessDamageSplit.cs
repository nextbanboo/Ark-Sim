using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessDamageSplit : ActionNode, IDamageOrHealSourceNode, IEffectSource
    {
        public ActionTargetType _targetType;
        public string _hitEffectKey;
        public string _checkBondId;

        public override SourceType allowedSource
        {
            [Rva(0x10d0d90)] get { return SourceType.FROM_BUFF; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x10d0df0)] get { throw new NoImpl(0x10d0df0); }
        }
        [Rva(0x10cfce0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10cfce0); }
        [Rva(0x10d09a0)] public Modifier _CreateSplitModifier(FP damage, Entity target, DamageType damageType, Modifier.SourceAttackType attackType) { throw new NoImpl(0x10d09a0); }
        [Rva(0x10d0c30)] public bool _TargetValid(Entity entity) { throw new NoImpl(0x10d0c30); }
        [Rva(0x10d0940)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x10d08a0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x10d08a0); }
        [Rva(0x10d0d20)] public AutoChessDamageSplit() { throw new NoImpl(0x10d0d20); }
    }
}
