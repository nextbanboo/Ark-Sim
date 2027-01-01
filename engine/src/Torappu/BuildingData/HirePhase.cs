using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class HirePhase : RoomBeanParam
    {
        public float economizeRate;
        public int resSpeed;
        public int refreshTimes;

        [Rva(0x52acc0)] public HirePhase() { }
    }
}
