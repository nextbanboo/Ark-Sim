using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffInRange : ActionNode, IBuffSource
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public TargetOptions _targetOptions;
        public bool _useCentainSide;
        public SideType _side;
        public bool _useHostAsSource;
        public bool _excludeTarget;
        public bool _excludeCurAtkTarget;
        public bool _alwaysIncudeCurAtkTarget;
        public bool _alwaysIncludeSourceBlocker;
        public bool _randomTarget;
        public bool _limitMaxTarget;
        public bool _useAttackRange;
        public bool _useCurrentModeRange;
        public bool _useRangeToShow;
        public SideType _rangeTargetSideType;
        public int _rangeModeIndex;
        public bool _useTargetRangeInsteadOfSource;
        public string _rangeId;
        public bool _useRadius;
        public bool _useGlobalRange;
        public float _radius;
        public bool _filterByBuildableType;
        public BuildableType _allowedBuildableType;
        public bool _filterByTags;
        public string[] _allowFilterTags;
        public bool _checkGiantTrapAllLocateTiles;
        public BuffData[] _buffs;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;
        public bool _removeExcludeTargetBeforeShrink;
        public bool _filterTargets;
        public FilterUtil.FilterType _filterType;
        public string _maxTargetKey;

        public override SourceType allowedSource
        {
            [Rva(0x10f7950)] get { return SourceType.ALL; }
        }
        public bool isNotUseAttackRange
        {
            [Rva(0x10f7a10)] get { return _useAttackRange == false; }
        }
        public bool isLimitTarget
        {
            [Rva(0x10f79b0)] get { return _limitMaxTarget; }
        }
        [Rva(0x10f4df0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var c = new __c__DisplayClass40_0 { __4__this = this, source = GetActionTarget(ref snapshot, _sourceType) };
        if (_useHostAsSource && c.source != null)
        {
            if (c.source is not Unit unit) return false;
            c.source = unit.FetchHost();
            if (c.source == null) return false;
        }
        var source = c.source;
        var target = GetActionTarget(ref snapshot, _targetType);
        if (target == null) return false;
        if (source == null) _targetOptions.Init(_useCentainSide ? _side : SideType.NONE, PlayerSideMask.ALL, null, MapLayer.DEFAULT);
        else _targetOptions.Init(_useCentainSide ? _side : source.side, source.playerSide, source);
        ReusableList<Entity> targets;
        var rangeUnit = (_useTargetRangeInsteadOfSource ? target : source) as Unit;
        if (_useRadius)
        {
            var pos = target.mapPosition;
            var radius = blackboard.GetFloatOrDefault("range_radius", _radius, true);
            targets = LitePhysicsUtil.FindTargetsInCircle_DISPOSE(radius, pos, _targetOptions, new Func<Entity,bool>(c._Execute_b__0));
        }
        else if (_useRangeToShow)
        {
            targets = BattleController.AllocateEntityList_DISPOSE();
            if (rangeUnit != null)
            {
                var range = rangeUnit.GetRangeOfMode(_rangeModeIndex < 0 ? rangeUnit.currentModeIndex : _rangeModeIndex);
                var units = BattleController.instance.unitManager.GetUnitsBySingleSide(_rangeTargetSideType);
                if (range != null)
                    for (int i = 0, n = units.count; i < n; i++)
                        if (range.CheckTargetIn(units[i]) && _targetOptions.VerifyTarget(units[i], false)) targets.Add(units[i]);
                if (rangeUnit.hasExtraRangeToShow)
                    foreach (var extra in rangeUnit.extraRangesToShow)
                        for (int i = 0, n = units.count; i < n; i++)
                            if (extra.CheckTargetIn(units[i]) && !targets.Contains(units[i]) && _targetOptions.VerifyTarget(units[i], false)) targets.Add(units[i]);
            }
        }
        else if (_useGlobalRange) targets = LitePhysicsUtil.FindTargetsFromAllUnits_DISPOSE(_targetOptions, null);
        else
        {
            string id = string.Empty;
            if (_useAttackRange)
            {
                if (rangeUnit != null && rangeUnit.attack != null) id = rangeUnit.attack.rangeId;
            }
            else if (_useCurrentModeRange)
            {
                if (rangeUnit != null) id = rangeUnit.GetRangeIdByModeIndex(rangeUnit.currentModeIndex);
            }
            else id = blackboard.GetStringOrDefault("range_id", _rangeId, false);
            if (string.IsNullOrEmpty(id)) return false;
            targets = _checkGiantTrapAllLocateTiles && target is GiantTrap trap
                ? _FindGiantTrapTargets(source, trap, id)
                : LitePhysicsUtil.FindTargetsInBox_DISPOSE(id, target.gridPosition, target.direction, _targetOptions, new Func<Entity,bool>(c._Execute_b__1));
        }
        using (targets)
        {
            if (!_randomTarget)
            {
                _DoAddBuffToTargets(source, target, blackboard, ref snapshot, targets);
                return true;
            }
            if (_excludeCurAtkTarget && source is Unit attacker)
            {
                var attack = attacker.GetCurrentAttackOrCombatAbility();
                if (attack != null) foreach (var ptr in attack.castTargets) targets.Remove(ptr.Lock());
            }
            if (_excludeTarget) targets.Remove(target);
            if (_filterByBuildableType) targets.RemoveAll(new Predicate<Entity>(c._Execute_b__2));
            if (_filterByTags)
                for (int i = targets.Count - 1; i >= 0; i--)
                {
                    bool keep = false;
                    for (int j = 0; j < CollectionExtensions.SafeCount(_allowFilterTags); j++)
                        if (targets[i].CheckHasFilterTag(_allowFilterTags[j])) { keep = true; break; }
                    if (!keep) targets.RemoveAt(i);
                }
            if (targets.Count == 0) return false;
            var selected = BattleController.randomImp.Uniform<Entity>(targets);
            if (selected != null)
            {
                int count = CollectionExtensions.SafeCount(_buffs);
                for (int i = 0; i < count; i++)
                {
                    var bb = new Blackboard(blackboard);
                    var added = selected.AddBuff(_buffs[i], source, snapshot.buff.ability, bb, null, null, null);
                    if (_isDerivedBuff) Buff.AddDerivedBuffSafe(snapshot.buff, added, _finishDerivedBuffIfParentFinish);
                }
            }
            return true;
        }
    }
        [Rva(0x10f7210)] public void _FilterTargetIfNot(Blackboard blackboard, ReusableList<Entity> targets, Entity source) { throw new NoImpl(0x10f7210); }
        [Rva(0x10f7310)] public ReusableList<Entity> _FindGiantTrapTargets(Entity source, GiantTrap target, string rangeId) { throw new NoImpl(0x10f7310); }
        [Rva(0x10f62d0)] public void _DoAddBuffToTargets(Entity source, Entity target, Blackboard blackboard, ref Context.Snapshot snapshot, ReusableList<Entity> targets) {
        using var excluded = BattleController.AllocateEntityList_DISPOSE();
        if (_excludeCurAtkTarget && source is Unit owner)
        {
            var attack = owner.GetCurrentAttackOrCombatAbility();
            if (attack != null) foreach (var ptr in attack.castTargets) excluded.Add(ptr.Lock());
        }
        if (_excludeTarget)
        {
            excluded.Add(target);
            if (_removeExcludeTargetBeforeShrink) targets.Remove(target);
        }
        if (_filterByBuildableType) excluded.AddRange(targets.FindAll(new Predicate<Entity>(__DoAddBuffToTargets_b__43_0)));
        if (_alwaysIncudeCurAtkTarget && source is Unit unit)
        {
            var attack = unit.GetCurrentAttackOrCombatAbility();
            if (attack != null)
                foreach (var ptr in attack.castTargets)
                {
                    var item = ptr.Lock();
                    if (item != null && !targets.Contains(item)) targets.Add(item);
                    if (excluded.Contains(item)) excluded.Remove(item);
                }
        }
        if (_alwaysIncludeSourceBlocker && source is IBlocker blocker && blocker.canBlockEnemies)
        {
            var list = blocker.blockedEnemies;
            int n = CollectionExtensions.SafeCount(list);
            for (int i = 0; i < n; i++)
            {
                if (!targets.Contains(list[i])) targets.Add(list[i]);
                if (excluded.Contains(list[i])) excluded.Remove(list[i]);
            }
        }
        if (_filterTargets) FilterUtil.Filter(targets, source, blackboard.GetIntOrDefault(_maxTargetKey, 0, false), _filterType);
        else if (_limitMaxTarget) CollectionExtensions.Shrink(targets, blackboard.GetIntOrDefault("max_target", 0, true));
        for (int i = 0; i < targets.Count; i++)
        {
            if (excluded.Contains(targets[i])) continue;
            int n = CollectionExtensions.SafeCount(_buffs);
            for (int j = 0; j < n; ++j)
            {
                var bb = new Blackboard(blackboard);
                if (targets[i] == null) continue;
                var added = targets[i].AddBuff(_buffs[j], source, snapshot.buff?.ability, bb, null, null, null);
                if (_isDerivedBuff) Buff.AddDerivedBuffSafe(snapshot.buff, added, _finishDerivedBuffIfParentFinish);
            }
        }
        excluded.Clear();
    }
        [Rva(0x10f6120)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10f6120); }
        [Rva(0x10f7890)] public CreateBuffInRange() { throw new NoImpl(0x10f7890); }
        [Rva(0x10f61c0)] public bool __DoAddBuffToTargets_b__43_0(Entity entity) { var character = entity as Character; return character != null && (character.buildCondition.buildableType & _allowedBuildableType) != _allowedBuildableType; }

        public sealed partial class __c__DisplayClass40_0
        {
            public Entity source;
            public CreateBuffInRange __4__this;

            [Rva(0x52acc0)] public __c__DisplayClass40_0() { }
            [Rva(0x1104600)] public bool _Execute_b__0(Entity entity) { return source==null||source.mapLayer==entity.mapLayer; }
            [Rva(0x11046b0)] public bool _Execute_b__1(Entity entity) { return source==null || source.mapLayer==entity.mapLayer; }
            [Rva(0x1104760)] public bool _Execute_b__2(Entity entity) { return __4__this.__DoAddBuffToTargets_b__43_0(entity); }
        }
    }
}
