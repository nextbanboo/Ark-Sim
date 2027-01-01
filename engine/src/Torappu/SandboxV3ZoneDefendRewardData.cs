using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ZoneDefendRewardData
{
    public int grade;
    public Dictionary<string, int> rewards;

    [Rva(0x52acc0)] public SandboxV3ZoneDefendRewardData() { }
}
