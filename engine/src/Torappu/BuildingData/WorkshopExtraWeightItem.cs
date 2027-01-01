using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class WorkshopExtraWeightItem
    {
        public int weight;
        public string itemId;
        public int itemCount;

        [Rva(0x52acc0)] public WorkshopExtraWeightItem() { }
    }
}
