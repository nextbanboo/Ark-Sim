using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2LivestockData
{
    public string livestockItemId;
    public string shinyLivestockItemId;
    public string livestockEnemyId;
    public string targetFenceId;

    [Rva(0x52acc0)] public SandboxV2LivestockData() { }
}
