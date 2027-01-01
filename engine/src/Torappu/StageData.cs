using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class StageData
{
    public StageType stageType;
    public LevelData.Difficulty difficulty;
    public PerformanceStageFlag performanceStageFlag;
    public StageDiffGroup diffGroup;
    public List<ConditionDesc> unlockCondition;
    public string stageId;
    public string levelId;
    public string zoneId;
    public string code;
    public string name;
    public string description;
    public string hardStagedId;
    public string sixStarStageId;
    public string dangerLevel;
    public float dangerPoint;
    public string loadingPicId;
    public string battleFinishLoadingPicId;
    public bool canPractice;
    public bool canBattleReplay;
    public int apCost;
    public int apFailReturn;
    public int maxSlot;
    public string etItemId;
    public int etCost;
    public int etFailReturn;
    public string etButtonStyle;
    public int apProtectTimes;
    public int diamondOnceDrop;
    public int practiceTicketCost;
    public int dailyStageDifficulty;
    public int expGain;
    public int goldGain;
    public int loseExpGain;
    public int loseGoldGain;
    public int passFavor;
    public int completeFavor;
    public int slProgress;
    public string displayMainItem;
    public bool hilightMark;
    public bool bossMark;
    public bool isPredefined;
    public bool isHardPredefined;
    public bool isSkillSelectablePredefined;
    public bool isStoryOnly;
    public AppearanceStyle appearanceStyle;
    public StageDropInfo stageDropInfo;
    public string levelMapId;
    public bool canUseCharm;
    public bool canUseTech;
    public bool canUseTrapTool;
    public bool canUseBattlePerformance;
    public bool canUseFirework;
    public bool canMultipleBattle;
    public string startButtonOverrideId;
    public bool isStagePatch;
    public string mainStageId;
    public List<ExtraConditionDesc> S_extraCondition;
    public List<SpecialStoryInfo> S_extraInfo;
    public string sixStarBaseDesc;
    public List<ItemBundle> sixStarDisplayRewardList;
    public List<string> advancedRuneIdList1;
    public List<string> advancedRuneIdList2;
    public bool useSpecialSizeMapPreview;

    [Rva(0xd7cb20)] public bool isMain() { throw new NoImpl(0xd7cb20); }
    [Rva(0x26a15a0)] public bool IsCampaign() { throw new NoImpl(0x26a15a0); }
    [Rva(0xb15ce0)] public bool IsActivity() { throw new NoImpl(0xb15ce0); }
    [Rva(0x26a15b0)] public bool IsPredefinedButNotGuide() { throw new NoImpl(0x26a15b0); }
    [Rva(0x26a15d0)] public bool ShouldSerializeS_extraCondition() { throw new NoImpl(0x26a15d0); }
    [Rva(0x26a15e0)] public bool ShouldSerializeS_extraInfo() { throw new NoImpl(0x26a15e0); }
    [Rva(0x26a1640)] public bool ShouldSerializecanUseCharm() { return canUseCharm; }
    [Rva(0x26a1660)] public bool ShouldSerializecanUseTech() { return canUseTech; }
    [Rva(0x26a1670)] public bool ShouldSerializecanUseTrapTool() { return canUseTrapTool; }
    [Rva(0x26a1630)] public bool ShouldSerializecanUseBattlePerformance() { return canUseBattlePerformance; }
    [Rva(0x26a1620)] public bool ShouldSerializecanMultipleBattle() { return canMultipleBattle; }
    [Rva(0x26a1650)] public bool ShouldSerializecanUseFirework() { return canUseFirework; }
    [Rva(0x26a15f0)] public bool ShouldSerializesixStarBaseDesc() { throw new NoImpl(0x26a15f0); }
    [Rva(0x26a15f0)] public bool ShouldSerializeadvancedRuneIdList1() { throw new NoImpl(0x26a15f0); }
    [Rva(0x26a15f0)] public bool ShouldSerializeadvancedRuneIdList2() { throw new NoImpl(0x26a15f0); }
    [Rva(0x236cc30)] public bool ShouldSerializesixStarStageId() { throw new NoImpl(0x236cc30); }
    [Rva(0x26a1690)] public bool ShouldSerializesixStarDisplayRewardList() { throw new NoImpl(0x26a1690); }
    [Rva(0x26a1680)] public bool ShouldSerializemaxSlot() { throw new NoImpl(0x26a1680); }
    [Rva(0x26a16c0)] public bool ShouldSerializeuseSpecialSizeMapPreview() { return useSpecialSizeMapPreview; }
    [Rva(0x26a1600)] public bool ShouldSerializebattleFinishLoadingPicId() { throw new NoImpl(0x26a1600); }
    [Rva(0x26a16d0)] public StageData() { throw new NoImpl(0x26a16d0); }

    public enum PerformanceStageFlag
    {
        NORMAL_STAGE = 0,
        PERFORMANCE_STAGE = 1,
    }

    public partial class DisplayRewards
    {
        public ItemType type;
        public string id;
        public StageDropType dropType;

        [Rva(0x52acc0)] public DisplayRewards() { }
    }

    public partial class DisplayDetailRewards : DisplayRewards
    {
        public OccPer occPercent;
        public float GetPercent;
        public float CannotGetPercent;
        public float Expectation;
        public float SumOfCountWeight;

        [Rva(0x52acc0)] public DisplayDetailRewards() { }
    }

    public partial class StageDropInfo
    {
        public ItemBundle[] firstPassRewards;
        public ItemBundle[] firstCompleteRewards;
        public WeightItemBundle[][] passRewards;
        public WeightItemBundle[][] completeRewards;
        public List<DisplayRewards> displayRewards;
        public List<DisplayDetailRewards> displayDetailRewards;

        [Rva(0x26a17a0)] public StageDropInfo() { throw new NoImpl(0x26a17a0); }
    }

    public partial struct ConditionDesc
    {
        public string stageId;
        public PlayerBattleRank completeState;

    }

    public partial struct ExtraConditionDesc
    {
        public int index;
        public string template;
        public List<string> unlockParam;

    }

    public partial struct SpecialStoryInfo
    {
        public string stageId;
        public List<ItemBundle> rewards;
        public SpecialProgressInfo progressInfo;
        public string imageId;
        public string keyItemId;
        public string unlockDesc;

    }

    public partial struct SpecialProgressInfo
    {
        public SpecialStageUnlockProgressType progressType;
        public Dictionary<int, string> descList;

    }

    public enum SpecialStageUnlockProgressType
    {
        ONCE = 0,
        PROGRESS = 1,
    }
}
