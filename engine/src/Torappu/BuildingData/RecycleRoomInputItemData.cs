using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class RecycleRoomInputItemData
    {
        public string itemId;
        public long addedTime;

        [Rva(0x52acc0)] public RecycleRoomInputItemData() { }
    }
}
