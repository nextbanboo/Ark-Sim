using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3MatchPosUnlockCond
{
    public ActMultiV3MapDiffType diff;
    public int completeMapCount;
    public int requireMapStar;
    public string unlockHint;

    [Rva(0x52acc0)] public ActMultiV3MatchPosUnlockCond() { }
}
