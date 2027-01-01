using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class TradingRoomInfoData
    {
        public Dictionary<string, TradingRoomSpecialOrderInfo> tradingRoomSpecialOrderData;

        [Rva(0x247c2c0)] public TradingRoomInfoData() { throw new NoImpl(0x247c2c0); }
    }
}
