using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingMessageLeaveSP
{
    public int lastWeek;
    public int lastWeekSum;
    public int thisWeek;
    public int thisWeekSum;

    [Rva(0x52acc0)] public PlayerBuildingMessageLeaveSP() { }
}
