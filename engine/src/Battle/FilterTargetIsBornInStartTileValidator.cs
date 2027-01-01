using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class FilterTargetIsBornInStartTileValidator : TargetValidator
{
    [Rva(0xad00c0)] public override bool Validate(Entity target) { if(!base.Validate(target)||target is not Enemy e||e.rootTile==null||!e.isInBornState)return false;var spawn=e.routeSpawnPosition;var grid=e.gridPosition;return grid.row==spawn.row&&grid.col==spawn.col; }
    [Rva(0xad0280)] public FilterTargetIsBornInStartTileValidator() { throw new NoImpl(0xad0280); }
}
