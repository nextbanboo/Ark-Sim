using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class HireRoomBean : RoomBean<HirePhase>
    {
        public float basicSpeedBuff;

        [Rva(0x246e3b0)] public HireRoomBean() { throw new NoImpl(0x246e3b0); }
    }
}
