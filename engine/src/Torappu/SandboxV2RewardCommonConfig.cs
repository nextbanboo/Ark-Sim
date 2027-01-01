using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2RewardCommonConfig
{
    public string rewardItemId;
    public SandboxPermItemType rewardItemType;
    public int count;

    [Rva(0x52acc0)] public SandboxV2RewardCommonConfig() { }
}
