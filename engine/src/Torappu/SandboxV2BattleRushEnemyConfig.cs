using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2BattleRushEnemyConfig
{
    public string enemyKey;
    public string branchId;
    public int count;
    public float interval;
    public float preDelay;

    [Rva(0x52acc0)] public SandboxV2BattleRushEnemyConfig() { }
}
