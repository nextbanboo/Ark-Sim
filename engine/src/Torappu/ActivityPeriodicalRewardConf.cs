using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActivityPeriodicalRewardConf
{
    public string id;
    public int periodicalPointCost;
    public int sortIndex;
    public List<MissionDisplayRewards> rewards;

    [Rva(0x52acc0)] public ActivityPeriodicalRewardConf() { }
}
