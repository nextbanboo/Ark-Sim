using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2BattleRushEnemyData
{
    public Dictionary<SandboxV2EnemyRushType, List<SandboxV2BattleRushEnemyGroupConfig>> rushEnemyGroupConfigs;
    public RushEnemyDBRef[] rushEnemyDbRef;

    [Rva(0x52acc0)] public SandboxV2BattleRushEnemyData() { }

    public partial class RushEnemyDBRef
    {
        public string id;
        public int level;

        [Rva(0x52acc0)] public RushEnemyDBRef() { }
    }
}
