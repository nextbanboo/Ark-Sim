using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffInCircleRange : ActionNode, IBuffSource
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public bool _useSpecifyBuffSource;
        public ActionTargetType _specifyBuffSource;
        public TargetOptions _targetOptions;
        public bool _excludeTarget;
        public float _rangeRadius;
        public bool _checkInArcCircle;
        public Vector2[] _degreeRanges;
        public bool _limitCount;
        public int _count;
        public FilterUtil.FilterType _postFilter;
        public BuffData[] _buffs;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;

        public override SourceType allowedSource
        {
            [Rva(0x11086f0)] get { return SourceType.ALL; }
        }
        public bool checkInArcCircle
        {
            [Rva(0x1108750)] get { return _checkInArcCircle; }
        }
        [Rva(0x1107b40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var closure = new __c__DisplayClass19_0 { source = GetActionTarget(ref snapshot, _sourceType) };
        var target = GetActionTarget(ref snapshot, _targetType);
        if (target == null) return false;
        var source = closure.source;
        if (source == null) _targetOptions.Init(SideType.NONE, PlayerSideMask.ALL, null, MapLayer.DEFAULT);
        else _targetOptions.Init(source.side, source.playerSide, source);
        float radius = blackboard == null ? _rangeRadius : blackboard.GetFloatOrDefault("range_radius", _rangeRadius, false);
        using var candidates = LitePhysicsUtil.FindTargetsInCircle_DISPOSE(radius, target.mapPosition, _targetOptions, new Func<Entity,bool>(closure._Execute_b__0));
        using var excluded = BattleController.AllocateEntityList_DISPOSE();
        if (_excludeTarget) excluded.Add(target);
        for (int i = candidates.Count - 1; i >= 0; --i)
        {
            var item = candidates[i];
            if (item == null || !item.alive || excluded.Contains(item)) { candidates.RemoveAt(i); continue; }
            if (!_checkInArcCircle) continue;
            bool inside = false;
            for (int j = 0; j < CollectionExtensions.SafeCount(_degreeRanges); j++)
                if (LitePhysicsUtil.CheckPositionInArc(item.mapPosition, target.mapPosition, target.bodyTransform.right, _degreeRanges[j]))
                { inside = true; break; }
            if (!inside) candidates.RemoveAt(i);
        }
        if (_limitCount) FilterUtil.Filter(candidates, target, _count, _postFilter);
        if (_useSpecifyBuffSource) source = GetActionTarget(ref snapshot, _specifyBuffSource);
        if (source == null) return false;
        for (int i = 0; i < candidates.Count; i++)
        {
            int count = CollectionExtensions.SafeCount(_buffs);
            for (int j = 0; j < count; j++)
            {
                if (candidates[i] == null || !candidates[i].alive) continue;
                var bb = new Blackboard(blackboard);
                var added = candidates[i].AddBuff(_buffs[j], source, snapshot.buff?.ability, bb, null, null, null);
                if (_isDerivedBuff && snapshot.buff != null) Buff.AddDerivedBuffSafe(snapshot.buff, added, _finishDerivedBuffIfParentFinish);
            }
        }
        return true;
    }
        [Rva(0x11085d0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11085d0); }
        [Rva(0x1108670)] public CreateBuffInCircleRange() { throw new NoImpl(0x1108670); }

        public sealed partial class __c__DisplayClass19_0
        {
            public Entity source;

            [Rva(0x52acc0)] public __c__DisplayClass19_0() { }
            [Rva(0x111b080)] public bool _Execute_b__0(Entity entity) { return source==null || source.mapLayer==entity.mapLayer; }
        }
    }
}
