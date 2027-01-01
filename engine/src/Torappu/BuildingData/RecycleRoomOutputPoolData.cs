using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class RecycleRoomOutputPoolData
    {
        public string itemPoolId;
        public long itemPoolStartTime;
        public long itemPoolEndTime;
        public string extraPoolId;
        public int extraPoolRequirement;

        [Rva(0x52acc0)] public RecycleRoomOutputPoolData() { }
    }
}
