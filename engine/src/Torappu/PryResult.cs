using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PryResult
{
    public string pryStage;
    public float expScale;
    public float goldScale;
    public List<CommonFinishBattleResponse.RewardModel> rewards;
    public List<CommonFinishBattleResponse.RewardModel> overrideRewards;
    public List<CommonFinishBattleResponse.RewardModel> unusualRewards;
    public List<CommonFinishBattleResponse.RewardModel> additionalRewards;
    public List<CommonFinishBattleResponse.RewardModel> furnitureRewards;
    public List<CommonFinishBattleResponse.RewardModel> firstRewards;

    [Rva(0x52acc0)] public PryResult() { }
}
