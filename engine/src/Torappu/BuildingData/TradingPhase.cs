using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class TradingPhase : RoomBeanParam
    {
        public float orderSpeed;
        public int orderLimit;
        public int orderRarity;

        [Rva(0x52acc0)] public TradingPhase() { }
    }
}
