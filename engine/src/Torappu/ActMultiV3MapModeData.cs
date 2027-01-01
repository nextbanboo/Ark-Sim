using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3MapModeData
{
    public ActMultiV3MapModeType modeType;
    public string name;
    public string iconId;
    public string color;
    public int quickMatchSortId;
    public int stageOverviewSortId;
    public long unlockTs;
    public string unlockPageTitle;
    public string unlockPageDesc;

    [Rva(0x52acc0)] public ActMultiV3MapModeData() { }
}
