using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ImportantEnemySave
{
    public SandboxV3ActionId actionID;
    public string id;
    public FP hpRatio;
    public FP sp;
    public int respawnCnt;

    [Rva(0x52acc0)] public SandboxV3ImportantEnemySave() { }
}
