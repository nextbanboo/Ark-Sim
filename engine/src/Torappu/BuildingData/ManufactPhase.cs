using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class ManufactPhase : RoomBeanParam
    {
        public float speed;
        public int outputCapacity;

        [Rva(0x52acc0)] public ManufactPhase() { }
    }
}
