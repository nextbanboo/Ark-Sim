using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class PowerRoomBean : RoomBean<PowerPhase>
    {
        public float basicSpeedBuff;

        [Rva(0x24733c0)] public PowerRoomBean() { throw new NoImpl(0x24733c0); }
    }
}
