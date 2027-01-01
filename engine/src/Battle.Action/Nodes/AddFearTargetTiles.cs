using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddFearTargetTiles : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public float _rangeRadius;
        public float _maxDegree;

        public override SourceType allowedSource
        {
            [Rva(0x1269fd0)] get { return SourceType.ALL; }
        }
        [Rva(0x12699b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var enemy = GetActionTarget(ref snapshot, _targetType) as Enemy;
        var source = GetActionTarget(ref snapshot, _sourceType);
        if (enemy == null || snapshot.buff == null) return false;
        var tiles = new List<Tile>();
        if (source != null)
        {
            var forward = enemy.mapPosition - source.mapPosition;
            float angle = blackboard == null ? _maxDegree : blackboard.GetFloatOrDefault("max_degree", _maxDegree, false);
            float radius = blackboard == null ? _rangeRadius : blackboard.GetFloatOrDefault("range_radius", _rangeRadius, false);
            using (var found = LitePhysicsUtil.FindTilesInCircleByMapPos_DISPOSE(radius, enemy.mapPosition, null)) tiles.AddRange(found);
            for (int i = tiles.Count - 1; i >= 0; --i)
                if (!LitePhysicsUtil.CheckPositionInArcUnsigned(tiles[i].mapPosition, enemy.mapPosition, forward, (FP)angle)
                    || !enemy.moveCursor.route.CheckReachable(tiles[i].gridPosition) || tiles[i].isEndPosTile || tiles[i] is HoleTile)
                    tiles.RemoveAt(i);
        }
        enemy.fearController.AddFearTargetTiles(snapshot.buff, tiles);
        return true;
    }
        [Rva(0x1269f60)] public AddFearTargetTiles() { throw new NoImpl(0x1269f60); }
    }
}
