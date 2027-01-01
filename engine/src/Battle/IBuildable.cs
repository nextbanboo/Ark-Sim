using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IBuildable : ILocatable
{
    Tile rootTile { get; }
    SharedConsts.Direction direction { get; }
    BuildCondition buildCondition { get; }
    bool CheckBuildable(Tile tile, SharedConsts.Direction direction, bool spawnManually, bool ignoreAdvancedBuildableMask);
}
