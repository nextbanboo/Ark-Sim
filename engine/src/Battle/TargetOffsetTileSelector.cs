using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class TargetOffsetTileSelector : Torappu.Battle.TargetRelatedTileSelector
{
    public bool _allowDuplicatedTile;
    public Torappu.SharedConsts.Direction _offsetDirection;
    public int _offsetDistance;
    public bool _useFourDirTiles;
    public bool _useTargetRootTile;
    public bool m_useDynamicOffset;
    public Torappu.SharedConsts.Direction m_dynamicOffsetDirection;
    public int m_dynamicOffsetDistance;

    [Rva(0xa9ff20)] public bool SetDynamicOffset(Torappu.SharedConsts.Direction direction, int distance) { m_useDynamicOffset = true; m_dynamicOffsetDirection = direction; m_dynamicOffsetDistance = distance; return true; }
    [Rva(0xaa0370)] public override List<Torappu.Battle.Tile> _GetRelatedTile(Torappu.ReusableList<Torappu.Battle.Entity> targets) { var r = new List<Tile>(); for (int i = 0; i < targets.Count; i++) { if (!targets[i].isValid) continue; var root = targets[i].rootTile; var t = GetOffsetTile(root, (int)offsetDirection); if (t != null) r.Add(t); if (_useFourDirTiles) for (int j = 1; j < 4; j++) { t = GetOffsetTile(root, (int)offsetDirection + j); if (t != null) r.Add(t); } if (_useTargetRootTile) r.Add(root); } if (!_allowDuplicatedTile) CollectionExtensions.RemoveDuplicationsInplace(r); return r; }
    [Rva(0xa9fd60)] public Torappu.Battle.Tile GetOffsetTile(Torappu.Battle.Tile rootTile, int direction) { var w = SharedConsts.FOUR_WAYS[direction % SharedConsts.FOUR_WAYS.Length]; float d = offsetDistance; var g = rootTile.gridPosition + GridPosition.FromVectorPosition(new Vector2(w.x * d, w.y * d)); return Map.instance.TryGetTile(g, out var t) ? t : null; }
    [Rva(0xaa0030)] public override List<Torappu.Battle.Tile> _GetRelatedTile(List<Torappu.Battle.Tile> tiles) { var r = new List<Tile>(); for (int i = 0; i < tiles.Count; i++) { if (!(tiles[i] != null)) continue; var root = tiles[i]; var w = SharedConsts.FOUR_WAYS[(int)offsetDirection]; float d = offsetDistance; var v = GridPosition.FromVectorPosition(new Vector2(w.x * d, w.y * d)); if (Map.instance.TryGetTile(root.gridPosition + v, out var t)) r.Add(t); if (_useTargetRootTile) r.Add(root); } if (!_allowDuplicatedTile) CollectionExtensions.RemoveDuplicationsInplace(r); return r; }
    [Rva(0xaa0610)] public TargetOffsetTileSelector() { throw new NoImpl(0xaa0610); }
    public Torappu.SharedConsts.Direction offsetDirection { [Rva(0xaa06d0)] get { return m_useDynamicOffset ? m_dynamicOffsetDirection : _offsetDirection; } }
    public int offsetDistance { [Rva(0xaa0740)] get { return m_useDynamicOffset ? m_dynamicOffsetDistance : _offsetDistance; } }
}
