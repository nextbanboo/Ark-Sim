using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class ShopPhase : RoomBeanParam
    {
        public int counterNum;
        public float speed;
        public int moneyCapacity;

        [Rva(0x52acc0)] public ShopPhase() { }
    }
}
