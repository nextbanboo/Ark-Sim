using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3WeeklyPhotoRewardData
{
    public int order;
    public string titleDesc;
    public long unlockTime;
    public List<ItemBundle> rewards;

    [Rva(0x52acc0)] public ActMultiV3WeeklyPhotoRewardData() { }
}
