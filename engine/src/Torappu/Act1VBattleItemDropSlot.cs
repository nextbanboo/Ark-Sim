using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class Act1VBattleItemDropSlot
{
    public float prob;
    public List<Act1VWeightedBattleItemPool> itemPools;

    [Rva(0x52acc0)] public Act1VBattleItemDropSlot() { }
}
