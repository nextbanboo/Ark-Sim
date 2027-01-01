using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class RecyclePhase : RoomBeanParam
    {
        public int recycleCapacity;
        public float recycleSpeed;

        [Rva(0x52acc0)] public RecyclePhase() { }
    }
}
