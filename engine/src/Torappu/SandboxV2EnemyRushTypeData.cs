using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2EnemyRushTypeData
{
    public SandboxV2EnemyRushType type;
    public string description;
    public int sortId;

    [Rva(0x52acc0)] public SandboxV2EnemyRushTypeData() { }
}
