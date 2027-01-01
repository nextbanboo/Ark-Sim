using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class TargetRelatedTileSelector : Torappu.Battle.TileSelector
{
    public Torappu.Battle.TargetSelector _selector;
    public bool _selectorIsTile;
    public bool _useValidate;

    [Rva(0xaa0ae0)] public override void Reset(Torappu.Battle.Entity owner, Torappu.Battle.Ability ability, Func<Torappu.Battle.Entity,bool> validator) { base.Reset(owner, ability, validator); if (_selector == null) Debug.LogError("TargetRootTileSelector require a _selector, but get a null reference."); _selector.Reset(owner, ability, validator); }
    [Rva(0xaa0c50)] public override void SetData(Torappu.Blackboard blackboard) { base.SetData(blackboard); _selector.SetData(blackboard); if (blackboard != null) m_maxTileNum = blackboard.GetIntOrDefault("max_cnt", m_maxTileNum, false); }
    [Rva(0xaa07b0)] public override List<Torappu.Battle.Tile> FindTiles(Vector2 pos) { var r = new List<Tile>(); if (_selector != null) { if (!_selectorIsTile) { using (var t = _selector.FindTargets_DISPOSE(pos)) r = _GetRelatedTile(t); } else r = _GetRelatedTile(_selector.FindTiles(pos)); } if (_useValidate) for (int i = r.Count - 1; i >= 0; i--) if (!ValidateTile(r[i])) r.RemoveAt(i); OnPostFilter(r); return r; }
    [Rva(0xaa0df0)] public override void _DoFilter(List<Torappu.Battle.Tile> candidates, Torappu.Battle.TileSelector.FilterType tileFilterType) { base._DoFilter(candidates, tileFilterType); if (candidates.Count > m_maxTileNum) CollectionExtensions.Shrink(candidates, m_maxTileNum); }
    public abstract List<Torappu.Battle.Tile> _GetRelatedTile(Torappu.ReusableList<Torappu.Battle.Entity> targets);
    [Rva(0xaa0f60)] public virtual List<Torappu.Battle.Tile> _GetRelatedTile(List<Torappu.Battle.Tile> tiles) { return tiles; }
    [Rva(0xaa0fd0)] public TargetRelatedTileSelector() { throw new NoImpl(0xaa0fd0); }
}
