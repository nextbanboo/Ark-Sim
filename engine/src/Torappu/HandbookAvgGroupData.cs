using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HandbookAvgGroupData
{
    public string storySetId;
    public string storySetName;
    public int sortId;
    public long storyGetTime;
    public List<ItemBundle> rewardItem;
    public List<HandbookUnlockParam> unlockParam;
    public List<HandbookAvgData> avgList;
    public string charId;

    [Rva(0x52acc0)] public HandbookAvgGroupData() { }
}
