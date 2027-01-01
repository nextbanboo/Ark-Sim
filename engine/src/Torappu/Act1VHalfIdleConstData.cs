using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class Act1VHalfIdleConstData
{
    public List<string> incomeProductionItems;
    public string milestoneId;
    public int[] discount;
    public List<int> skillLevels;
    public string levelExpItemId;
    public string skillExpItemId;
    public List<string> normalStageIds;
    public List<string> hardStageIds;
    public string techCostItemId;
    public int assistBaseNum;
    public List<Act1VHalfIdleEnemyPreloadMeta> preloadEnemy;
    public List<string> preloadTrap;
    public int defaultMaxDiscountSkillLevel;
    public int npcMaxDiscountSkillLevel;
    public List<string> forbiddenAssistCharIds;
    public int maxEvolvePhase;
    public int maxSafeEnemyDuration;
    public int overloadLoseLifePoint;
    public int trapModifyBossTriggerTime;
    public int normalEnemyOverloadCnt;
    public int eliteEnemyOverloadCnt;
    public int bossEnemyOverloadCnt;
    public int maxEquipNumInBag;
    public string bossBranchName;
    public string bossPreviewBranchName;
    public List<string> enemyCapacityIdWhiteList;
    public string unlockStageId;
    public List<ProfessionDesc> professionDesc;
    public ListDict<string, int> productMaxEfficiencyDict;
    public int efficiencyDurationMax;
    public int produceCd;
    public int harvestHintThresholdTime;
    public List<RuneTable.PackedRuneData> constRuneDatas;
    public string milestoneTrackId;
    public int maxDeckCardNum;
    public string tutorialStageId;
    public List<string> predefinedPlotIds;
    public List<string> predefinedCharIds;
    public float enemyOverloadWarningRatio;
    public int battleFinishWarningTime;
    public int gachaNumMax;
    public string battleCustomTileHighlightColor;
    public string battleCustomTileEmissionColor;
    public List<string> battleEquipLevelColors;
    public List<string> battleFailHintStr;
    public int trapDropWeightStep;
    public List<string> unlockSpecialPlot;
    public string bossEnterBgmKey;

    [Rva(0x2364920)] public Act1VHalfIdleConstData() { throw new NoImpl(0x2364920); }

    public partial class ProfessionDesc
    {
        public ProfessionCategory profession;
        public string desc;

        [Rva(0x52acc0)] public ProfessionDesc() { }
    }
}
