using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3TaskPoolWeightItem
{
    public string taskId;
    public int weight;

    [Rva(0x52acc0)] public SandboxV3TaskPoolWeightItem() { }
}
