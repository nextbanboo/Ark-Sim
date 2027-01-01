using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingMeetingInfoShareState
{
    public long ts;
    public int reward;

    [Rva(0x52acc0)] public PlayerBuildingMeetingInfoShareState() { }
}
