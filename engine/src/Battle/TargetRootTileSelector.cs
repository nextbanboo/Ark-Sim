using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class TargetRootTileSelector : Torappu.Battle.TargetRelatedTileSelector
{
    public static Func<Torappu.Battle.Tile,bool> s_alwaysTrueFunc;
    public bool _allowDuplicatedRootTile;
    public bool _allowOutRangeTile;
    public HashSet<Torappu.Battle.Tile> m_candidates;

    [Rva(0xaa1030)] public override List<Torappu.Battle.Tile> _GetRelatedTile(Torappu.ReusableList<Torappu.Battle.Entity> targets) { var r = new List<Tile>(); m_candidates.Clear(); if (!Map.hasInstance) return r; var p = Map.instance.WorldToMapPosition(transform.position); CollectionExtensions.AddRange(m_candidates, m_range.FindTiles(p, s_alwaysTrueFunc)); for (int i = 0; i < targets.Count; i++) { if (!targets[i].isValid) continue; var t = targets[i].rootTile; if (_allowOutRangeTile || (t != null && m_candidates.Contains(t))) r.Add(t); } if (!_allowDuplicatedRootTile) CollectionExtensions.RemoveDuplicationsInplace(r); return r; }
    [Rva(0xaa1470)] public TargetRootTileSelector() { throw new NoImpl(0xaa1470); }
}
