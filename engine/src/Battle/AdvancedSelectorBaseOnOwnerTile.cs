using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedSelectorBaseOnOwnerTile : AdvancedSelector
{
    public bool _filterEnemyMassLevel;
    public CompareType _massLevelCondType;
    public int _massLevelToCompare;

    public bool filterEnemyMassLevel
    {
        [Rva(0xa28dd0)] get { return _filterEnemyMassLevel; }
    }
    [Rva(0xa289c0)] public override void OnPostFilter(List<Entity> candidates)
    {
        if (owner != null && owner.alive)
            for (int i = (candidates?.Count ?? 0) - 1; i >= 0; i--)
            {
                var e = candidates[i];
                if (e != null && e.rootTile != null && e.rootTile != owner.rootTile)
                    candidates.Remove(e);
                else if (_filterEnemyMassLevel)
                {
                    var enemy = e as Enemy;
                    if (enemy != null && !MathUtil.CompareFP((FP)enemy.massLevel, (FP)_massLevelToCompare, _massLevelCondType))
                        candidates.Remove(e);
                }
            }
        base.OnPostFilter(candidates);
    }
    [Rva(0xa28d40)] public AdvancedSelectorBaseOnOwnerTile() { throw new NoImpl(0xa28d40); }
}
