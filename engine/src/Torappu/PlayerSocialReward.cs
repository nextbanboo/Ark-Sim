using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSocialReward
{
    public bool canReceive;
    public int first;
    public int assistAmount;
    public int comfortAmount;

    [Rva(0x52acc0)] public PlayerSocialReward() { }
}
