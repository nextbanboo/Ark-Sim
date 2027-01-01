using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class RoomUnlockCond
    {
        public string id;
        public ListDict<int, CondItem> number;

        [Rva(0x2479550)] public RoomUnlockCond() { throw new NoImpl(0x2479550); }

        public partial class CondItem
        {
            public RoomType type;
            public int level;
            public int count;

            [Rva(0x52acc0)] public CondItem() { }
        }
    }
}
