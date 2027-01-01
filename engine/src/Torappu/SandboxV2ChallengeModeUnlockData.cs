using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2ChallengeModeUnlockData
{
    public string unlockId;
    public int sortId;
    public string conditionDesc;

    [Rva(0x52acc0)] public SandboxV2ChallengeModeUnlockData() { }
}
