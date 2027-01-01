using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerHomeConditionProgress
{
    public int curProgress;
    public int total;
    public static PlayerHomeConditionProgress DEFAULT;

    [Rva(0x52acc0)] public PlayerHomeConditionProgress() { }
    static PlayerHomeConditionProgress() { } // .cctor 0x225b1b0: static data is imported from original memory
}
