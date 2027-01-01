using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedSelectorWithTileHeightType : Torappu.Battle.AdvancedSelector
{
    public Torappu.TileData.HeightType _heightType;

    [Rva(0xa32110)] public override void OnPostFilter(List<Torappu.Battle.Entity> candidates) { for (int i = CollectionExtensions.SafeCount(candidates) - 1; i >= 0; i--) { var e = candidates[i]; if (e == null || e.rootTile == null || e.rootTile.heightType != _heightType) candidates.Remove(e); } base.OnPostFilter(candidates); }
    [Rva(0xa322c0)] public AdvancedSelectorWithTileHeightType() { throw new NoImpl(0xa322c0); }
}
