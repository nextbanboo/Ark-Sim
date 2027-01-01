using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct BattleStageInfo
{
    public static BattleStageInfo EMPTY;
    public string stageId;
    public string code;
    public string name;
    public string levelId;
    public string zoneId;
    public bool canBattleReplay;
    public LevelData.Difficulty difficulty;
    public int apCost;
    public int etCost;
    public int etFailReturn;
    public string etItemId;
    public StageType stageType;
    public string loadingPicId;
    public string battleFinishLoadingPicId;
    public bool useLoadingDecor;
    public bool canPractice;
    public int loseGoldGain;
    public int loseExpGain;
    public PlayerStageState stateBeforeBattle;
    public bool isPredefineFlag;

    [Rva(0x60ec20)] public bool IsEmpty() { return string.IsNullOrEmpty(stageId); }
    [Rva(0x6110f0)] public bool IsCampaign() { return stageType == StageType.CAMPAIGN; }
    [Rva(0x6109e0)] public static BattleStageInfo CreateWithApCost(StageData stageData, int ap) { throw new NoImpl(0x6109e0); }
    [Rva(0x610e70)] public static BattleStageInfo Create(StageData stageData) { throw new NoImpl(0x610e70); }
    [Rva(0x610cb0)] public static BattleStageInfo CreateWithAprilFoolStage(AprilFoolStageData stageData) { throw new NoImpl(0x610cb0); }
    static BattleStageInfo() { } // .cctor 0x611100: static data is imported from original memory
}
