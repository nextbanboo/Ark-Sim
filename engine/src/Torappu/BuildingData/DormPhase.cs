using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class DormPhase : RoomBeanParam
    {
        public int manpowerRecover;
        public int decorationLimit;

        [Rva(0x52acc0)] public DormPhase() { }
    }
}
