using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class ControlRoomBean : RoomBean<ControlRoomPhase>
    {
        public int basicCostBuff;

        [Rva(0x2468420)] public ControlRoomBean() { throw new NoImpl(0x2468420); }
    }
}
