using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffUseAbilitySelector : ActionNode, ICreateBuffNode, IBuffSource
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public bool _useAbilityFromTarget;
        public ActionTargetType _abilityFromTargetType;
        public string _abilityName;
        public bool _excludeTarget;
        public ActionTargetType _excludeTargetType;
        public BuffData _buff;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;
        public bool _actionFailedIfNoTarget;
        public bool _overrideBuffSourceType;
        public ActionTargetType _buffSourceType;
        public bool _assignTargetCntToBB;

        public override SourceType allowedSource
        {
            [Rva(0x10fca50)] get { return SourceType.ALL; }
        }
        [Rva(0x10fbf00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var unit = GetActionTarget(ref snapshot, _sourceType) as Unit;
        var target = GetActionTarget(ref snapshot, _targetType);
        if (unit == null || target == null) return false;
        var other = GetActionTarget(ref snapshot, _buffSourceType) as Unit;
        var source = _overrideBuffSourceType && other != null ? other : unit;
        var name = blackboard.GetStringOrDefault("ability_name", _abilityName, false);
        if (string.IsNullOrEmpty(name)) return false;
        if (_useAbilityFromTarget)
        {
            unit = GetActionTarget(ref snapshot, _abilityFromTargetType) as Unit;
            if (unit == null) return false;
        }
        if (!unit.TryFindFirstAttachedAbility(name, out var ability, false)) return false;
        if (ability == null || ability.selector == null) return true;
        IExcludeTarget filter = null;
        if (_excludeTarget)
        {
            filter = ability.selector as IExcludeTarget;
            if (filter == null) { DLog.LogError("selector won't exclude target"); return false; }
            var excluded = GetActionTarget(ref snapshot, _excludeTargetType);
            if (excluded != null) filter.AddExcludeTarget(excluded);
        }
        using (var targets = ability.selector.FindTargets_DISPOSE(target))
        {
            var bb = new Blackboard(blackboard);
            if (_assignTargetCntToBB) bb.Assign("cnt", (float)CollectionExtensions.SafeCount(targets));
            int count = CollectionExtensions.SafeCount(targets);
            for (int i = 0; i < count; i++)
            {
                var added = targets[i].AddBuff(_buff, source, snapshot.buff.ability, bb, null, null, null);
                if (_isDerivedBuff) Buff.AddDerivedBuffSafe(snapshot.buff, added, _finishDerivedBuffIfParentFinish);
            }
            if (_actionFailedIfNoTarget && CollectionExtensions.IsNullOrEmpty(targets)) return false;
            if (_excludeTarget) filter.ClearExcludeTarget();
        }
        return true;
    }
        [Rva(0x10fc8d0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10fc8d0); }
        [Rva(0x10fc960)] public CreateBuffUseAbilitySelector() { throw new NoImpl(0x10fc960); }
    }
}
