using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActivityCommonMilestoneData
{
    public string milestoneId;
    public int milestoneLvl;
    public int tokenNum;
    public ItemBundle rewardItem;
    public long availableTime;

    [Rva(0x52acc0)] public ActivityCommonMilestoneData() { }
}
