using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class MeetingPhase : RoomBeanParam
    {
        public int friendSlotInc;
        public int maxVisitorNum;
        public int gatheringSpeed;

        [Rva(0x52acc0)] public MeetingPhase() { }
    }
}
