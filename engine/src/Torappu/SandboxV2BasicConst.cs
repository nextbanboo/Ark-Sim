using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2BasicConst
{
    public string staminaItemId;
    public string goldItemId;
    public string dimensioncoinItemId;
    public string[] alwaysShowItemIdsConstruct;
    public string[] alwaysShowItemIds;
    public string[] bagBottomBarResType;
    public string failedCookFood;
    public int maxFoodDuration;
    public int drinkCostOnce;
    public int drinkMakeLimit;
    public string specialMatWater;
    public int workbenchMakeLimit;
    public int logisticsPosLimit;
    public int logisticsUnlockLevel;
    public int logisticsDrinkCost;
    public string logisticsEvacuateTips;
    public string logisticsEvacuateWarning;
    public int baseRepairCost;
    public int portRepairCost;
    public int unitFenceLimit;
    public int unitRareFenceLimit;
    public string cageId;
    public string fenceId;
    public string rareFenceId;
    public string monthlyRushEntryText1;
    public string monthlyEntryUnlockText;
    public string monthlyEntryRiftText;
    public string monthlyRushIntro;
    public ItemBundle monthlyCoin;
    public List<string> charRarityColorList;
    public int squadCharCapacity;
    public int totalSquadCnt;
    public int toolboxCapacity;
    public int toolCntLimitInSquad;
    public int miniSquadCharCapacity;
    public int miniSquadDrinkCost;
    public int normalSquadDrinkCost;
    public int emptySquadDrinkCost;
    public string achieveTypeAll;
    public string constructModeBgmHome;
    public string battleBgmCollect;
    public string battleBgmHunt;
    public string battleBgmEnemyRush;
    public string battleBgmBossRush;
    public string imgLoadingNormalName;
    public string imgLoadingBaseName;
    public string imgUnloadingBaseName;
    public bool isChallengeOpen;
    public bool isRacingOpen;
    public bool hasExploreMode;
    public string[] exploreModeBuffDescs;
    public string modeSelectTips;
    public Dictionary<string, string> stringRes;
    public List<SandboxV2DiffModeData> diffList;
    public List<string> battlePreloadEnemies;
    public List<string> battleExcludedTrapsInRush;

    [Rva(0x2574fd0)] public bool ShouldSerializeunitRareFenceLimit() { throw new NoImpl(0x2574fd0); }
    [Rva(0x2574fb0)] public bool ShouldSerializerareFenceId() { throw new NoImpl(0x2574fb0); }
    [Rva(0x2574fe0)] public SandboxV2BasicConst() { throw new NoImpl(0x2574fe0); }
}
