using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingWorkshopStatus
{
    public Dictionary<string, List<int>> bonus;

    [Rva(0x52acc0)] public PlayerBuildingWorkshopStatus() { }
}
