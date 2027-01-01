using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class PrefabInfo
    {
        public string id;
        public string blueprintRoomOverrideId;
        public GridPosition size;
        public GridPosition floorGridSize;
        public GridPosition backWallGridSize;
        public string obstacleId;

        [Rva(0x2473450)] public PrefabInfo() { throw new NoImpl(0x2473450); }
    }
}
