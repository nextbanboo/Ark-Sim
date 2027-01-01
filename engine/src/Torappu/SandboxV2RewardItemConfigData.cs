using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2RewardItemConfigData
{
    public string rewardItem;
    public SandboxPermItemType rewardType;

    [Rva(0x52acc0)] public SandboxV2RewardItemConfigData() { }
}
