using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3MilestoneCache
{
    public List<string> recipes;
    public string milestoneCfgId;
    public int refreshTimes;
    public Dictionary<string, float> customWeight;

    [Rva(0x52acc0)] public SandboxV3MilestoneCache() { }
}
