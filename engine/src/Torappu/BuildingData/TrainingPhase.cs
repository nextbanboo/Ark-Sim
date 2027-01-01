using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class TrainingPhase : RoomBeanParam
    {
        public int specSkillLvlLimit;

        [Rva(0x52acc0)] public TrainingPhase() { }
    }
}
