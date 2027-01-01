using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingTradingOrder
{
    public long instId;
    public BuildingData.OrderType type;
    public ItemBundle[] delivery;
    public ItemBundle gain;
    public TradingOrderBuff[] buff;
    public bool extraCost;
    public TradingGoldTag specGoldTag;

    [Rva(0x52acc0)] public PlayerBuildingTradingOrder() { }

    public partial class TradingOrderBuff
    {
        public string from;
        public int param;

        [Rva(0x52acc0)] public TradingOrderBuff() { }
    }

    public partial struct TradingGoldTag
    {
        public bool activated;
        public string from;

    }
}
