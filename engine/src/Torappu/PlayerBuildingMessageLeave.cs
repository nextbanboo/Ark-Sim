using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingMessageLeave
{
    public bool inUse;
    public long lastVisitTs;
    public long lastShowTs;
    public long lastUpdateSpTs;
    public PlayerBuildingMessageLeaveSP sp;

    [Rva(0x52acc0)] public PlayerBuildingMessageLeave() { }
}
