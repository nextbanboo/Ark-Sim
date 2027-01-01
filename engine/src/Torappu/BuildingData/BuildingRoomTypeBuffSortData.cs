using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class BuildingRoomTypeBuffSortData
    {
        public bool hasEfficiencySort;
        public int defaultGroupSortId;
        public Dictionary<string, buffGroupInfo> efficiencyTargetDict;

        [Rva(0x24659a0)] public BuildingRoomTypeBuffSortData() { throw new NoImpl(0x24659a0); }

        public partial struct buffGroupInfo
        {
            public HashSet<string> targets;
            public int sortId;

        }
    }
}
