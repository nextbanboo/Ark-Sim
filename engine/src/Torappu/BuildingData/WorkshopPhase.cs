using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class WorkshopPhase : RoomBeanParam
    {
        public float manpowerFactor;

        [Rva(0x52acc0)] public WorkshopPhase() { }
    }
}
