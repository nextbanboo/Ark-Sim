using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ArkdexNpcDuelStrategyData
{
    public string strategyGroupId;
    public string strategyId;
    public ArkDexNpcTileStrategy tileStrategy;
    public ArkDexNpcCardStrategy cardStrategy;
    public List<ArkdexNpcDuelCreatureData> creatureData;
    public int weight;

    [Rva(0x2373670)] public ArkdexNpcDuelStrategyData() { throw new NoImpl(0x2373670); }
}
