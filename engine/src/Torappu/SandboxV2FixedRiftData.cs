using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2FixedRiftData
{
    public string riftId;
    public string riftName;
    public string rewardGroupId;

    [Rva(0x52acc0)] public SandboxV2FixedRiftData() { }
}
