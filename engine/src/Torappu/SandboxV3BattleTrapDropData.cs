using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3BattleTrapDropData
{
    public int rate;
    public List<string> extra;

    [Rva(0x52acc0)] public SandboxV3BattleTrapDropData() { }
}
