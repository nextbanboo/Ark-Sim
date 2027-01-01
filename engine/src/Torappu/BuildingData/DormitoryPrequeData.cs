using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class DormitoryPrequeData
    {
        public RoomType roomType;
        public string name;

        [Rva(0x52acc0)] public DormitoryPrequeData() { }
    }
}
