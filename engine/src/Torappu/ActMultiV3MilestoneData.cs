using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3MilestoneData
{
    public string id;
    public int level;
    public int needPointCnt;
    public ItemBundle rewardItem;
    public long availTime;

    [Rva(0x52acc0)] public ActMultiV3MilestoneData() { }
}
