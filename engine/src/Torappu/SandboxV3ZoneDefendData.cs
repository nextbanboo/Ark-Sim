using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ZoneDefendData
{
    public string zoneId;
    public string iconId;
    public string titleIconId;
    public List<SandboxV3ZoneDefendRewardData> rewardDataList;

    [Rva(0x52acc0)] public SandboxV3ZoneDefendData() { }
}
