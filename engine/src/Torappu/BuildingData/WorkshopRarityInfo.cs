using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class WorkshopRarityInfo
    {
        public string name;
        public int order;
        public List<ItemRarity> rarityList;
        public string color;

        [Rva(0x52acc0)] public WorkshopRarityInfo() { }
    }
}
