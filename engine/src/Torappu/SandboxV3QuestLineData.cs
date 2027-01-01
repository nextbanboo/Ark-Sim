using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3QuestLineData
{
    public string questLineId;
    public string questLineTitle;
    public SandboxV3QuestLineBadgeType questLineBadgeType;
    public string questLineDesc;
    public int sortId;

    [Rva(0x52acc0)] public SandboxV3QuestLineData() { }
}
