using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public partial struct DamageApplyConfig
{
    public Nodes.ActionTargetType sourceType;
    public Nodes.ActionTargetType targetType;
    public bool useAbilitySourceSide;
    public DamageType damageType;
    public SourceApplyWay sourceApplyWay;
    public Modifier.SourceAttackType attackType;
    public bool useDynamicAttackType;
    public bool isNoSourceDamage;
    public bool useDamageFromBB;
    public string damageKey;
    public string modifierKey;
    public bool ignoreForSp;
    public bool skipModifierEvent;
    public Modifier.CancelReasonMask ignoreCancelReasonMask;
    public TargetOptions targetOptions;
    public string rangeId;
    public bool useRadius;
    public float radius;
    public bool useAbilitySelector;
    public string abilityName;
    public bool excludeTarget;
    public string maxTargetCountKey;
    public FilterUtil.FilterType filterType;
    public bool checkTargetAlive;
    public bool createEffect;
    public string hitEffectKey;
    public bool hitEffectUseSourceFaceTo;
    public BuffData[] buffs;

    public static DamageApplyConfig Default
    {
        [Rva(0x12a01d0)] get { throw new NoImpl(0x12a01d0); }
    }
    [Rva(0x129fef0)] public Entity GetSource(ref Context.Snapshot snapshot) { throw new NoImpl(0x129fef0); }
    [Rva(0x129ff00)] public Entity GetTarget(ref Context.Snapshot snapshot) { throw new NoImpl(0x129ff00); }
    [Rva(0x12a00f0)] public Modifier.SourceAttackType _ResolveAttackType(Entity target, Entity mainTarget) { throw new NoImpl(0x12a00f0); }
    [Rva(0x129f5e0)] public Modifier CalculateModifier(Entity source, Entity target, FP atkScale, Blackboard blackboard, Entity mainTarget) { throw new NoImpl(0x129f5e0); }
    [Rva(0x129f510)] public void ApplyModifierFlags(ref Modifier modifier) { throw new NoImpl(0x129f510); }
    [Rva(0x129f360)] public bool ApplyDamage(Entity source, Entity target, FP atkScale, Blackboard blackboard, Entity mainTarget) { throw new NoImpl(0x129f360); }
    [Rva(0x129f910)] public ReusableList<Entity> FindTargetsInRange_DISPOSE(Entity source, Entity pivot, Blackboard blackboard, out bool failed) { throw new NoImpl(0x129f910); }
    [Rva(0x129f840)] public void FilterTargets(ReusableList<Entity> targets, Entity source, Entity pivot, Blackboard blackboard) { throw new NoImpl(0x129f840); }
    [Rva(0x129ef30)] public void ApplyDamageToTargets(ReusableList<Entity> targets, Entity source, Entity pivot, FP atkScale, Blackboard blackboard, Context.Snapshot snapshot, Entity mainTarget) { throw new NoImpl(0x129ef30); }
    [Rva(0x129ff20)] public void TryCreateEffect(Entity source, Entity target, Blackboard blackboard) { throw new NoImpl(0x129ff20); }
}
