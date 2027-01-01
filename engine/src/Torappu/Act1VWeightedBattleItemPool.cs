using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class Act1VWeightedBattleItemPool : IItemWithWeight
{
    public string poolKey;
    public Act1VHalfIdleBattleItemType type;
    public float weight;

    float IItemWithWeight.weightValue
    {
        [Rva(0x76b790)] get { return weight; }
    }
    [Rva(0x52acc0)] public Act1VWeightedBattleItemPool() { }
}
