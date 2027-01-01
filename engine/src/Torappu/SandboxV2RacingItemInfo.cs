using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2RacingItemInfo
{
    public string racerItemId;
    public string name;
    public string iconId;
    public Blackboard blackboard;

    [Rva(0x52acc0)] public SandboxV2RacingItemInfo() { }
}
