using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2RewardData
{
    public List<SandboxV2RewardItemConfigData> rewardList;

    [Rva(0x52acc0)] public SandboxV2RewardData() { }
}
