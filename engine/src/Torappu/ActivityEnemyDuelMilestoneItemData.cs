using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActivityEnemyDuelMilestoneItemData
{
    public string milestoneId;
    public int orderId;
    public int tokenNum;
    public ItemBundle reward;
    public long availTime;

    [Rva(0x52acc0)] public ActivityEnemyDuelMilestoneItemData() { }
}
