using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3BandLevelData
{
    public int level;
    public string effectDesc;
    public string unlockCondDesc;

    [Rva(0x52acc0)] public SandboxV3BandLevelData() { }
}
