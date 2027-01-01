using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3TaskSlotData
{
    public string slotId;
    public string stageId;
    public int unlockDay;
    public bool isFixed;
    public string[] fixedTasks;
    public int taskLevel;

    [Rva(0x52acc0)] public SandboxV3TaskSlotData() { }
}
