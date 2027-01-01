using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerSpecifiedAbility : ActionNode
    {
        public ActionTargetType _ownerType;
        public ActionTargetType _targetType;
        public string _abilityName;
        public bool _checkCanUseAblityFlag;
        public bool _triggerStealAttrAbility;
        public bool _triggerEnergyBuffAbility;
        public bool _triggerProjectileToTileOnceAbilityBySubSelector;

        public override SourceType allowedSource
        {
            [Rva(0x1267df0)] get { return SourceType.ALL; }
        }
        [Rva(0x1267950)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var unit = GetActionTarget(ref snapshot, _ownerType) as Unit;
        if (unit == null) return false;
        if (_checkCanUseAblityFlag && !unit.canUseAtkOrCbt) return false;
        var target = GetActionTarget(ref snapshot, _targetType);
        var name = blackboard.GetStringOrDefault("ability_name", _abilityName, false);
        if (string.IsNullOrEmpty(name)) return false;
        if (!unit.TryFindFirstAttachedAbility(name, out var ability, false)) return false;
        if (_triggerStealAttrAbility && ability is Abilities.StealAttributeAbility steal) steal.TriggerByTarget(target, snapshot.buff);
        if (_triggerEnergyBuffAbility && ability is Abilities.EnergyBuffAbility energy) energy.UpdateEnergy();
        if (_triggerProjectileToTileOnceAbilityBySubSelector && ability is Abilities.ProjectileToTileOnceAbility projectile) projectile.CastOnTileBySubSelector();
        return true;
    }
        [Rva(0x1267d50)] public TriggerSpecifiedAbility() { throw new NoImpl(0x1267d50); }
    }
}
