using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AprilFoolStageData
{
    public string stageId;
    public string levelId;
    public string code;
    public string name;
    public AppearanceStyle appearanceStyle;
    public string loadingPicId;
    public LevelData.Difficulty difficulty;
    public List<StageData.ConditionDesc> unlockCondition;
    public List<ItemBundle> stageDropInfo;

    [Rva(0x2372570)] public AprilFoolStageData() { throw new NoImpl(0x2372570); }
}
