using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class RecycleRoomOutputPoolContentData
    {
        public List<RecycleRoomOutputPoolItemData> items;

        [Rva(0x24742a0)] public RecycleRoomOutputPoolContentData() { throw new NoImpl(0x24742a0); }
    }
}
