using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActivityEnemyDuelNpcSelectorGroupData
{
    public string npcId;
    public List<ActivityEnemyDuelNpcSelectorData> data;

    [Rva(0x52acc0)] public ActivityEnemyDuelNpcSelectorGroupData() { }
}
