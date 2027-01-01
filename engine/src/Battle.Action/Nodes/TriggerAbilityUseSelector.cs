using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerAbilityUseSelector : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public string _abilityName;
        public bool _excludeTarget;
        public ActionTargetType _excludeTargetType;
        public bool _checkCanUseAbilityFlag;
        public bool _returnFalseIfNoTarget;

        public override SourceType allowedSource
        {
            [Rva(0x1231e90)] get { return SourceType.ALL; }
        }
        [Rva(0x12317d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var unit = GetActionTarget(ref snapshot, _sourceType) as Unit;
        var target = GetActionTarget(ref snapshot, _targetType);
        if (unit == null || target == null || (_checkCanUseAbilityFlag && !unit.canUseAtkOrCbt)) return false;
        var name = blackboard.GetStringOrDefault("ability_name", _abilityName, false);
        if (string.IsNullOrEmpty(name)) return false;
        if (!unit.TryFindFirstAttachedAbility(name, out var ability, false)) return false;
        if (ability == null || ability.selector == null) return !_returnFalseIfNoTarget;
        IExcludeTarget filter = null;
        if (_excludeTarget)
        {
            filter = ability.selector as IExcludeTarget;
            if (filter == null) { DLog.LogError("selector won't exclude target"); return false; }
            var excluded = GetActionTarget(ref snapshot, _excludeTargetType);
            if (excluded != null) filter.AddExcludeTarget(excluded);
        }
        bool cast = false;
        using (var targets = ability.selector.FindTargets_DISPOSE(target))
        {
            int count = targets?.Count ?? 0;
            for (int i = 0; i < count; i++) { ability.CastToTarget(targets[i], null, true); cast = true; }
        }
        if (_excludeTarget) filter.ClearExcludeTarget();
        return !_returnFalseIfNoTarget || cast;
    }
        [Rva(0x1231df0)] public TriggerAbilityUseSelector() { throw new NoImpl(0x1231df0); }
    }
}
