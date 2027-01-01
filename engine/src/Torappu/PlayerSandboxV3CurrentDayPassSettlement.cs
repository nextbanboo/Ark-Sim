using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3CurrentDayPassSettlement
{
    public int gainPower;
    public int pros;
    public int aesth;
    public int aesthCoin;
    public string weather;

    [Rva(0x52acc0)] public PlayerSandboxV3CurrentDayPassSettlement() { }
}
