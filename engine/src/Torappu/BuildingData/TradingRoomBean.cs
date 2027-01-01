using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class TradingRoomBean : RoomBean<TradingPhase>
    {
        public float basicSpeedBuff;

        [Rva(0x247c280)] public TradingRoomBean() { throw new NoImpl(0x247c280); }
    }
}
