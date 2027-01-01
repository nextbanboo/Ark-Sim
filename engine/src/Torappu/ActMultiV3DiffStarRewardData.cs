using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3DiffStarRewardData
{
    public ActMultiV3MapDiffType diffType;
    public List<ActMultiV3StarRewardData> starRewardDatas;

    [Rva(0x52acc0)] public ActMultiV3DiffStarRewardData() { }
}
