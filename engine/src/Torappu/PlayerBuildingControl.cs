using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingControl
{
    public PlayerBuildingControlBuff buff;
    public int apCost;
    public List<List<int>> presetQueue;

    [Rva(0x22515f0)] public PlayerBuildingControl() { throw new NoImpl(0x22515f0); }
}
