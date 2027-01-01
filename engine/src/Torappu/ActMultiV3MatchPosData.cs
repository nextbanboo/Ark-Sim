using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3MatchPosData
{
    public ActMultiV3MatchPosType matchPos;
    public int sortId;
    public string name;
    public string desc;
    public string posToast;
    public string matchDesc;
    public ActMultiV3MatchPosUnlockCond unlockCond;

    [Rva(0x52acc0)] public ActMultiV3MatchPosData() { }
}
