using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingStatus
{
    public PlayerBuildingLabor labor;
    public PlayerBuildingWorkshopStatus workshop;

    [Rva(0x22520c0)] public PlayerBuildingStatus() { throw new NoImpl(0x22520c0); }
}
