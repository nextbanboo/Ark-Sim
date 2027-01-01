using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class TradingRoomSpecialOrderInfo
    {
        public string charId;
        public string iconId;
        public string title;

        [Rva(0x52acc0)] public TradingRoomSpecialOrderInfo() { }
    }
}
