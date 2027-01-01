using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class RoomData
    {
        public RoomType id;
        public string name;
        public string description;
        public string defaultPrefabId;
        public bool canLevelDown;
        public int maxCount;
        public RoomCategory category;
        public GridPosition size;
        public PhaseData[] phases;

        [Rva(0x24794f0)] public RoomData() { throw new NoImpl(0x24794f0); }

        public partial class BuildCost
        {
            public ItemBundle[] items;
            public long time;
            public int labor;

            [Rva(0x52acc0)] public BuildCost() { }
        }

        public partial class PhaseData
        {
            public string overrideName;
            public string overridePrefabId;
            public string unlockCondId;
            public BuildCost buildCost;
            public int electricity;
            public int maxStationedNum;
            public long manpowerCost;

            [Rva(0x52acc0)] public PhaseData() { }
        }
    }
}
