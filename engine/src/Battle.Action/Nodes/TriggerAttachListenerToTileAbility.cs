using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerAttachListenerToTileAbility : ActionNode
    {
        public ActionTargetType _ownerType;
        public ActionTargetType _targetType;
        public string _abilityName;
        public string _rangeIdKey;
        public string _rangeId;
        public bool _useHostAsOwner;
        public bool _useTargetRootTile;
        public bool _useTileFromBb;
        public string _tileRowKey;
        public string _tileColKey;
        public bool _exceptTargetRootTile;
        public bool _returnWhetherCreateNewTileListener;
        public List<Tile> m_tiles;

        public override SourceType allowedSource
        {
            [Rva(0x1232c60)] get { return SourceType.ALL; }
        }
        [Rva(0x1232320)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var unit = GetActionTarget(ref snapshot, _ownerType) as Unit;
        var target = GetActionTarget(ref snapshot, _targetType);
        if (_useHostAsOwner)
        {
            var token = unit as Token;
            if (token == null) return false;
            unit = token.FetchHost() as Unit;
        }
        if (unit == null || !unit.alive || target == null) return false;
        var name = blackboard.GetStringOrDefault("ability_name", _abilityName, false);
        if (string.IsNullOrEmpty(name)) return false;
        var ability = unit.TryFindFirstAttachedAbility<Abilities.AttachListenerToTileAbility>(name);
        if (ability == null) return false;
        m_tiles.Clear();
        if (_useTargetRootTile) m_tiles.Add(target.rootTile);
        else if (_useTileFromBb)
        {
            if (!blackboard.TryGetInt(_tileRowKey, out int row) || !blackboard.TryGetInt(_tileColKey, out int col)) return false;
            if (!Map.instance.CheckTileValid(row, col, MapLayer.DEFAULT) || !Map.instance.TryGetTile(new GridPosition(row, col), out var tile)) return false;
            m_tiles.Add(tile);
        }
        else
        {
            var id = blackboard.GetStringOrDefault(_rangeIdKey, _rangeId, true);
            if (string.IsNullOrEmpty(id)) return false;
            using (var tiles = LitePhysicsUtil.FindTilesInBox_DISPOSE(id, target.gridPosition, target.direction, null)) m_tiles.AddRange(tiles);
        }
        bool any = false;
        foreach (var tile in m_tiles)
        {
            if (_exceptTargetRootTile && tile.Equals(target.rootTile)) continue;
            ability.AttachToTile(tile, out bool created);
            any |= created;
        }
        m_tiles.Clear();
        return !_returnWhetherCreateNewTileListener || any;
    }
        [Rva(0x1232ae0)] public TriggerAttachListenerToTileAbility() { throw new NoImpl(0x1232ae0); }
    }
}
