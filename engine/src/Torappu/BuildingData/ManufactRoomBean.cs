using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class ManufactRoomBean : RoomBean<ManufactPhase>
    {
        public float basicSpeedBuff;

        [Rva(0x246fed0)] public ManufactRoomBean() { throw new NoImpl(0x246fed0); }
    }
}
