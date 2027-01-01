using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class MissionCalcState
{
    public int target;
    public int value;
    public string compare;

    [Rva(0x52acc0)] public MissionCalcState() { }
}
