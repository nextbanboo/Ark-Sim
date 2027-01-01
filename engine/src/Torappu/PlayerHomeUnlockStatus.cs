using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerHomeUnlockStatus
{
    public long unlockTime;
    public Dictionary<string, PlayerHomeConditionProgress> conditions;

    [Rva(0x52acc0)] public PlayerHomeUnlockStatus() { }
}
