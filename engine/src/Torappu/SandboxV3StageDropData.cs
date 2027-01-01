using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3StageDropData
{
    public string stageId;
    public Dictionary<string, int> rewardFirstItems;
    public Dictionary<string, float> rewardNormalItems;
    public Dictionary<string, float> rewardHardItems;

    [Rva(0x2579df0)] public SandboxV3StageDropData() { throw new NoImpl(0x2579df0); }
}
