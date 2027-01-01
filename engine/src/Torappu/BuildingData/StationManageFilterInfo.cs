using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class StationManageFilterInfo
    {
        public CharStationFilterType charStationFilterType;
        public string name;

        [Rva(0x52acc0)] public StationManageFilterInfo() { }
    }
}
