using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2StageData
{
    public string stageId;
    public string levelId;
    public string code;
    public string name;
    public string description;
    public int actionCost;
    public int actionCostEnemyRush;

    [Rva(0x52acc0)] public SandboxV2StageData() { }
}
