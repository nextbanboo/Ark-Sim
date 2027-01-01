using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class RecycleRoomOutputPoolItemData
    {
        public string itemId;
        public List<string> targetTags;
        public int weight;
        public int count;
        public int extraPoolValueChange;
        public bool isNew;

        [Rva(0x52acc0)] public RecycleRoomOutputPoolItemData() { }
    }
}
