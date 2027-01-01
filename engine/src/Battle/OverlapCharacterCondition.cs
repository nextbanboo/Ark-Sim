using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class OverlapCharacterCondition : ExtraBuildConditionNode
{
    public bool _checkOverlapHost;
    public bool _checkExcludeBuffKey;
    public List<string> _excludeBuffKeys;

    [Rva(0xb63ff0)] public override bool CheckBuildable(Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData, PlayerSide operationSide) { throw new NoImpl(0xb63ff0); }
    [Rva(0xb64290)] public OverlapCharacterCondition() { throw new NoImpl(0xb64290); }
}
