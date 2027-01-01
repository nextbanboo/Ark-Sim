using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EmitProjectileUseAbilitySelector : ActionNode, IActionNodeSource, IProjectileSource, IBuffSource
    {
        public Entity.MountPointType _mountPoint;
        public Projectile.Event _ev;
        public ActionNode[] _actions;
        public bool _overwriteActions;
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public bool _hookStartPoint;
        public ActionTargetType _startPointTarget;
        public string _abilityName;
        public string _projectileKey;
        public bool _useAbilityFromOther;
        public ActionTargetType _abilityOwner;
        public List<BuffData> _buffDataList;
        public bool _overwriteBuffs;
        public bool _extraBlackboard;
        public bool _overwriteBlackboard;
        public bool _useMountPointGroup;
        public Entity.MountPointGroup _mountPointGroup;
        public bool _cacheAtkToActions;
        public int _emitCount;
        public bool _useProjectilePos;
        public bool _excludeTarget;
        public ActionTargetType _excludeTargetType;

        public override SourceType allowedSource
        {
            [Rva(0x11b87c0)] get { return (SourceType)0x7; }
        }
        [Rva(0x11b78a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
            var source = GetActionTarget(ref snapshot, _sourceType); var target = GetActionTarget(ref snapshot, _targetType); var from = snapshot.projectile;
            if (source == null || target == null || _useProjectilePos && from == null) return false;
            var key = blackboard.GetStringOrDefault("projectile", _projectileKey, true); if (string.IsNullOrEmpty(key)) return false;
            var abilityName = blackboard.GetStringOrDefault("ability_name", _abilityName, false); if (string.IsNullOrEmpty(abilityName)) return false;
            Ability by;
            if ((int)sourceType == 1) { if (snapshot.buff == null) return false; by = snapshot.buff.ability; }
            else if ((int)sourceType == 2) by = snapshot.ability;
            else if ((int)sourceType == 4) { if (snapshot.projectile == null) return false; by = snapshot.projectile.ability; }
            else return false;
            if (by == null) return false;
            var host = source;
            if (_useAbilityFromOther) { host = GetActionTarget(ref snapshot, _abilityOwner); if (host == null) return false; }
            bool any = false; if (!host.TryFindFirstAttachedAbility(abilityName, out var found, false)) return false;
            if (_excludeTarget)
            {
                if (found.selector is not IExcludeTarget ex) { DLog.LogError("selector won't exclude target"); return false; }
                var skip = GetActionTarget(ref snapshot, _excludeTargetType); if (skip != null) ex.AddExcludeTarget(skip);
            }
            if (found != null && found.selector != null)
            {
                var mount = source; if (_hookStartPoint) { mount = GetActionTarget(ref snapshot, _startPointTarget); if (mount == null) return false; }
                int count = blackboard.GetIntOrDefault("emit_count", _emitCount, false);
                ILocatable center = _useProjectilePos ? from : _useAbilityFromOther ? host : target;
                for (int k = 0; k < count; ++k)
                    using (var list = found.selector.FindTargets_DISPOSE(center))
                        for (int i = 0, n = list == null ? 0 : list.Count; i < n; ++i) any |= _CreateProjectileInternal(key, source, list[i], mount, sourceType, blackboard, ref snapshot);
            }
            if (_excludeTarget && found.selector is IExcludeTarget done) done.ClearExcludeTarget();
            return any;
        }
        [Rva(0x11b8120)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x11b8120); }
        [Rva(0x11b8250)] public void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x11b8250); }
        [Rva(0x11b81a0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11b81a0); }
        [Rva(0x11b82f0)] public bool _CreateProjectileInternal(string projectileKey, Entity source, Entity target, Entity startMountTarget, SourceType sourceType, Blackboard blackboard, ref Context.Snapshot snapshot) {
            Ability by;
            if ((int)sourceType == 1) by = snapshot.buff.ability; else if ((int)sourceType == 2) by = snapshot.ability; else if ((int)sourceType == 4) by = snapshot.projectile.ability; else return false;
            ILocatable start = _useProjectilePos ? snapshot.projectile : startMountTarget.GetMountPoint(_GetMountPointType());
            var p = BattleController.instance.CreateProjectile(projectileKey, source, start, target != null ? target.hitMountPoint : null, by, out _);
            p.RegisterActions(_ev, _actions, !_overwriteActions, _cacheAtkToActions);
            if (_buffDataList != null && _buffDataList.Count > 0) p.RegisterBuffs(_buffDataList, !_overwriteBuffs);
            if (_extraBlackboard) p.RegisterExtraBlackboard(blackboard, !_overwriteBlackboard);
            return true;
        }
        [Rva(0x11b8610)] public Entity.MountPointType _GetMountPointType() { return _useMountPointGroup ? _mountPointGroup.GetNextMountPoint() : _mountPoint; }
        [Rva(0x11b8690)] public EmitProjectileUseAbilitySelector() { throw new NoImpl(0x11b8690); }
    }
}
