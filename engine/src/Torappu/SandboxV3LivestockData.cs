using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3LivestockData
{
    public string enemyId;
    public string livestockItemId;
    public string livestockEnemyId;
    public string shinyLivestockItemId;
    public string shinyLivestockEnemyId;
    public float shinyRate;
    public bool isLegend;

    [Rva(0x52acc0)] public SandboxV3LivestockData() { }
}
