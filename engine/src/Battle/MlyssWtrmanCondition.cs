using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class MlyssWtrmanCondition : ExtraBuildConditionNode
{
    public string MLYSS_SKILL_BUFF_KEY;

    [Rva(0xb62f50)] public override bool CheckBuildable(Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData, PlayerSide operationSide) { throw new NoImpl(0xb62f50); }
    [Rva(0xb630b0)] public MlyssWtrmanCondition() { throw new NoImpl(0xb630b0); }
}
