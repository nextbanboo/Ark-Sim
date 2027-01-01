using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class RecycleBean : RoomBean<RecyclePhase>
    {
        public float basicSpeedBuff;

        [Rva(0x2474260)] public RecycleBean() { throw new NoImpl(0x2474260); }
    }
}
