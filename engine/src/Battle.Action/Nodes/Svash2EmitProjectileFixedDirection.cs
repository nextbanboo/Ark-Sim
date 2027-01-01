using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Svash2EmitProjectileFixedDirection : ActionNode, IActionNodeSource, IBuffSource
    {
        public bool _overwriteActions;
        public Projectile.Event _ev;
        public ActionNode[] _actions;
        public List<BuffData> _buffData;
        public ActionTargetType _sourceType;
        public ActionTargetType _startPositionType;
        public ActionTargetType _selectSource;
        public string _rangeIdProjectileSize;
        public TargetOptions _targetOptions;
        public FilterUtil.FilterType _filterType;
        public bool _canSelectCamouflageTarget;

        public override SourceType allowedSource
        {
            [Rva(0x127ef90)] get { return SourceType.ALL; }
        }
        [Rva(0x127def0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var source = GetActionTarget(ref snapshot, _sourceType);
        if (source == null || !blackboard.TryGetString("projectile", out string key)) return false;
        Ability ability;
        switch ((int)sourceType)
        {
            case 1: ability = snapshot.buff?.ability; break;
            case 2: ability = snapshot.ability; break;
            case 4: ability = snapshot.projectile == null ? null : snapshot.projectile.ability; break;
            default: return false;
        }
        if (ability == null) return false;
        var start = GetActionTarget(ref snapshot, _startPositionType);
        if (start == null) return false;
        var select = GetActionTarget(ref snapshot, _selectSource);
        if (select == null) return false;
        var direction = start.faceTo;
        var point = _GetTargetMountPoint(source, start, select, blackboard);
        if (point != MountPoint.INVALID) direction = (point.mapPosition - start.mapPosition).normalized;
        float size = (float)blackboard.GetFpOrDefault(_rangeIdProjectileSize, (FP)3f, false);
        var target = new FixedPosition(direction * size + start.mapPosition, direction);
        var projectile = BattleController.instance.CreateProjectile(key, source, start, target, ability, out _);
        projectile.RegisterActions(_ev, _actions, !_overwriteActions, false);
        if (_buffData != null) projectile.RegisterBuffs(_buffData, false);
        return true;
    }
        [Rva(0x127e5c0)] public MountPoint _GetTargetMountPoint(Entity source, Entity startPositionTarget, Entity selectSource, Blackboard blackboard) {
        var closure = new __c__DisplayClass14_0 { __4__this = this, selectSource = selectSource, targetOption = _targetOptions };
        closure.targetOption.Init(source.side, PlayerSideCategories.ToMask(source.playerSide), source, startPositionTarget.mapLayer);
        if (startPositionTarget.alive && startPositionTarget.AsValidIBlocker(out var blocker))
        {
            foreach (var target in blocker.blockedEnemies)
                if (_ValidateProjectileTarget(target, selectSource, closure.targetOption)) return target.footMountPoint;
        }
        var rangeId = blackboard.GetStringOrDefault("range_id", string.Empty, true);
        using var candidates = LitePhysicsUtil.FindTargetsInBox_DISPOSE(rangeId, startPositionTarget.gridPosition, startPositionTarget.direction,
            closure.targetOption, new Func<Entity, bool>(closure.__GetTargetMountPoint_b__0));
        FilterUtil.Filter(candidates, source, 1, _filterType);
        return candidates == null || candidates.Count < 1 ? MountPoint.INVALID : candidates[0].footMountPoint;
    }
        [Rva(0x127eda0)] public bool _ValidateProjectileTarget(Entity target, Entity selectSource, TargetOptions targetOptions) { if(!TargetSelector.ValidateTarget(target,selectSource,_canSelectCamouflageTarget,targetOptions.purposeMask,false,false))return false;return !targetOptions.enableAdvancedOptions||BlockedBaseSelector.ValidateTargetFree(target,targetOptions.ignoreTargetFree,targetOptions.onlyIgnoreSomeOfTargetFreeCase,targetOptions.abnormalFlag,targetOptions.abnormalCombo); }
        [Rva(0x127e490)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x127e490); }
        [Rva(0x127e510)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x127e510); }
        [Rva(0x127eef0)] public Svash2EmitProjectileFixedDirection() { throw new NoImpl(0x127eef0); }
    }
}
