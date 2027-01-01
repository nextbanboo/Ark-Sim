using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2BattleRushEnemyGroupConfig
{
    public string enemyGroupKey;
    public List<SandboxV2BattleRushEnemyConfig> enemy;
    public List<string> dynamicEnemy;

    [Rva(0x52acc0)] public SandboxV2BattleRushEnemyGroupConfig() { }
}
