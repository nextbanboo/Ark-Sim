using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2QuestLineData
{
    public string questLineId;
    public string questLineTitle;
    public SandboxV2QuestLineType questLineType;
    public SandboxV2QuestLineBadgeType questLineBadgeType;
    public SandboxV2QuestLineScopeType questLineScopeType;
    public string questLineDesc;
    public int sortId;

    [Rva(0x52acc0)] public SandboxV2QuestLineData() { }
}
