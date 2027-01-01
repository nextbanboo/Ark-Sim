using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class TrainingBean : RoomBean<TrainingPhase>
    {
        public float basicSpeedBuff;

        [Rva(0x247c350)] public TrainingBean() { throw new NoImpl(0x247c350); }
    }
}
