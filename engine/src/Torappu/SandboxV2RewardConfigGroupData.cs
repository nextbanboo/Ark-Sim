using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2RewardConfigGroupData
{
    public Dictionary<string, SandboxV2RewardData> stageMapPreviewRewardDict;
    public Dictionary<string, SandboxV2RewardData> stageDetailPreviewRewardDict;
    public Dictionary<string, SandboxV2RewardCommonConfig> trapRewardDict;
    public Dictionary<string, SandboxV2RewardCommonConfig> enemyRewardDict;
    public Dictionary<string, SandboxV2RewardData> unitPreviewRewardDict;
    public Dictionary<string, SandboxV2RewardData> stageRewardDict;
    public Dictionary<string, SandboxV2RewardData> rushPreviewRewardDict;

    [Rva(0x2577340)] public SandboxV2RewardConfigGroupData() { throw new NoImpl(0x2577340); }
}
