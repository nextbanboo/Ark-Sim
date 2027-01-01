using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class ExtraBuildConditionNode
{
    public abstract bool CheckBuildable(Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData, PlayerSide operationSide);
    [Rva(0xb5e6e0)] public ExtraBuildConditionNode() { }
}
