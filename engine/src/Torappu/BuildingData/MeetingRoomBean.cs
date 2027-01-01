using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class MeetingRoomBean : RoomBean<MeetingPhase>
    {
        public float basicSpeedBuff;

        [Rva(0x2470ad0)] public MeetingRoomBean() { throw new NoImpl(0x2470ad0); }
    }
}
