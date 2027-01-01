using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3CurrentMap
{
    public List<string> subStage;
    public List<int> unlockIndex;
    public List<int> initIndex;

    [Rva(0x52acc0)] public PlayerSandboxV3CurrentMap() { }
}
