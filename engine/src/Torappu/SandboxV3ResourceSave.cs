using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ResourceSave
{
    public GridPosition gridPosition;
    public int deathTimes;
    public Dictionary<string, int> remainResource;

    [Rva(0x52acc0)] public SandboxV3ResourceSave() { }
}
