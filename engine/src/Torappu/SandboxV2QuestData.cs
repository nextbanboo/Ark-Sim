using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2QuestData
{
    public string questId;
    public string questLine;
    public string questTitle;
    public string questDesc;
    public string questTargetDesc;
    public bool isDisplay;
    public SandboxV2QuestRouteType questRouteType;
    public SandboxV2QuestLineType questLineType;
    public string questRouteParam;
    public int showProgressIndex;

    [Rva(0x52acc0)] public SandboxV2QuestData() { }
}
