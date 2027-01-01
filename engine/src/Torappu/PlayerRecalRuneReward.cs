using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRecalRuneReward
{
    public State junior;
    public State senior;

    [Rva(0x52acc0)] public PlayerRecalRuneReward() { }

    public enum State
    {
        UNCLAIMED = 0,
        CLAIMED = 1,
    }
}
