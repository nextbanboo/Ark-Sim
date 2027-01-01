using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3QuestData
{
    public string questId;
    public string questLine;
    public int sortId;
    public string questTitle;
    public string questDesc;
    public string questTargetDesc;
    public bool isDisplay;
    public string questRouteParam;
    public int showProgressIndex;

    [Rva(0x52acc0)] public SandboxV3QuestData() { }
}
