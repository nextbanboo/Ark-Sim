using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddAttractToTargetNearestTileUseAbilitySelector : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public string _abilityName;

        public override SourceType allowedSource
        {
            [Rva(0x121d390)] get { return SourceType.ALL; }
        }
        [Rva(0x121cde0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var enemy = GetActionTarget(ref snapshot, _targetType) as Enemy;
            var source = GetActionTarget(ref snapshot, _sourceType);
            if (source == null || enemy == null || snapshot.buff == null || string.IsNullOrEmpty(_abilityName)) return false;
            if (!source.TryFindFirstAttachedAbility(_abilityName, out var ability, false) || ability == null || ability.selector == null) return false;
            var tiles = ((TileSelector)ability.selector).FindTiles(source.mapPosition);
            tiles.Sort((a, c) => (a.mapPosition - enemy.mapPosition).sqrMagnitude.CompareTo((c.mapPosition - enemy.mapPosition).sqrMagnitude));
            foreach (var tile in tiles)
                if (enemy.attractController.TryGetAttractRouteReachable(tile)) { enemy.attractController.AddTileAttract(snapshot.buff, tile); return true; }
            return false; }
        [Rva(0x121d320)] public AddAttractToTargetNearestTileUseAbilitySelector() { throw new NoImpl(0x121d320); }
    }
}
