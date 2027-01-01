using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3MapTypeData
{
    public string modeId;
    public ActMultiV3MapModeType mode;
    public ActMultiV3MapDiffType difficulty;
    public bool isDefaultSelectInQuickMatch;
    public int squadMax;
    public string matchUnlockModeId;
    public int matchUnlockParam;
    public List<string> stageIdInModeList;
    public string unlockHint;

    [Rva(0x52acc0)] public ActMultiV3MapTypeData() { }
}
