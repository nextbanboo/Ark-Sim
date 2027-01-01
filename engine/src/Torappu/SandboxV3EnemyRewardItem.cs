using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3EnemyRewardItem
{
    public string itemId;
    public int count;
    public SandboxV3EnemyRewardType rewardType;
    public int weight;

    [Rva(0x52acc0)] public SandboxV3EnemyRewardItem() { }
}
