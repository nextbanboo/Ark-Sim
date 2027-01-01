using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingPower
{
    public PlayerBuildingPowerBuff buff;
    public List<List<int>> presetQueue;

    [Rva(0x2251ab0)] public PlayerBuildingPower() { throw new NoImpl(0x2251ab0); }
}
