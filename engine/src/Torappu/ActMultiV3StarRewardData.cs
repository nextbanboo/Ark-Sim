using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3StarRewardData
{
    public int starNum;
    public List<ItemBundle> rewards;
    public int dailyMissionPoint;

    [Rva(0x52acc0)] public ActMultiV3StarRewardData() { }
}
