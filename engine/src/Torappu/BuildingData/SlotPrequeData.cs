using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class SlotPrequeData
    {
        public RoomType roomType;
        public string name;
        public int typeSortId;
        public bool isPreque;
        public int prequeNum;

        [Rva(0x52acc0)] public SlotPrequeData() { }
    }
}
