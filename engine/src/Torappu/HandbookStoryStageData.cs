using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HandbookStoryStageData
{
    public string charId;
    public string stageId;
    public string levelId;
    public string zoneId;
    public string code;
    public string name;
    public string loadingPicId;
    public string description;
    public List<HandbookUnlockParam> unlockParam;
    public List<ItemBundle> rewardItem;
    public long stageGetTime;

    [Rva(0x52acc0)] public HandbookStoryStageData() { }
}
