using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingLabor
{
    public float buffSpeed;
    public int value;
    public int maxValue;
    public DateTime lastUpdateTime;
    public double processPoint;

    [Rva(0x52acc0)] public PlayerBuildingLabor() { }
}
