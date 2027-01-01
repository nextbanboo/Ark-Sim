using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.GameMode;

public partial struct NpcDeploySlot
{
    public Torappu.Battle.ArkDex.ArkDexCreatureSlot creature;
    public int teamIndex;
    public BuildCondition buildCondition;
    public int applyWay;

}
