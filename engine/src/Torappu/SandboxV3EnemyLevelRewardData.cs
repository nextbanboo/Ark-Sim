using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3EnemyLevelRewardData
{
    public string enemyLevelType;
    public ListDict<int, List<SandboxV3EnemyRewardItem>> slotDict;

    [Rva(0x2579630)] public SandboxV3EnemyLevelRewardData() { throw new NoImpl(0x2579630); }
}
