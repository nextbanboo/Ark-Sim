using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HalfIdleWeightedBattleTrap : IItemWithWeight
{
    public string key;
    public float weight;

    float IItemWithWeight.weightValue
    {
        [Rva(0x76b780)] get { return weight; }
    }
    [Rva(0x52acc0)] public HalfIdleWeightedBattleTrap() { }
}
