using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3Harvest
{
    public bool unlock;
    public Dictionary<string, int> rate;
    public long refreshTs;
    public long harvestTs;

    [Rva(0x52acc0)] public PlayerSandboxV3Harvest() { }
}
