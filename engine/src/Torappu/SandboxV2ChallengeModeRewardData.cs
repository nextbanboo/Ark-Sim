using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2ChallengeModeRewardData
{
    public string rewardId;
    public int sortId;
    public int rewardDay;
    public List<ItemBundle> rewardItemList;

    [Rva(0x52acc0)] public SandboxV2ChallengeModeRewardData() { }
}
