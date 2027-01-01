using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ProhibitBuildInRangeAbility : PassiveBuffAbility
{
    public List<GridPosition> _rangeGridPositions;
    public BuildBlockChecker m_checker;
    public List<ObjectPtr<Tile>> m_managedTiles;
    public HashSet<ObjectPtr<Tile>> m_curInRangeTiles;
    public ObjectPtr<Tile> m_rootTile;

    [Rva(0xff6fe0)] public override void OnTick(FP deltaTime) { throw new NoImpl(0xff6fe0); }
    [Rva(0xff71f0)] public override void Reset() { throw new NoImpl(0xff71f0); }
    [Rva(0xff6db0)] public override void OnDetached() { throw new NoImpl(0xff6db0); }
    [Rva(0xff6d40)] public void OnDestroy() { throw new NoImpl(0xff6d40); }
    [Rva(0xff72b0)] public void _UpdateManagedTilesInRange() { throw new NoImpl(0xff72b0); }
    [Rva(0xff78b0)] public ProhibitBuildInRangeAbility() { throw new NoImpl(0xff78b0); }

    public partial class BuildBlockChecker : ITileBuildableChecker
    {
        [Rva(0xfee570)] public bool IsTileBuildable(Tile tile) { throw new NoImpl(0xfee570); }
        [Rva(0xfee620)] public BuildBlockChecker() { }
    }
}
