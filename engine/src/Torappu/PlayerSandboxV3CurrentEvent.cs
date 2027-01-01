using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3CurrentEvent
{
    public string id;
    public string scene;
    public Dictionary<string, List<RewardItem>> choiceReward;

    [Rva(0x52acc0)] public PlayerSandboxV3CurrentEvent() { }

    public partial class RewardItem
    {
        public string id;
        public int count;

        [Rva(0x52acc0)] public RewardItem() { }
    }
}
