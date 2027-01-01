using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class WeightItemBundle
{
    public string id;
    public ItemType type;
    public StageDropType dropType;
    public int count;
    public int weight;

    [Rva(0x52acc0)] public WeightItemBundle() { }
    [Rva(0x247d1e0)] public WeightItemBundle(string itemId_, ItemType itemType_, int count_, int weight_, StageDropType dropType_) { throw new NoImpl(0x247d1e0); }
}
