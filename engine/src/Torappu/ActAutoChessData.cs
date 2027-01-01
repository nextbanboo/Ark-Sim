using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActAutoChessData
{
    public Dictionary<string, ActAutoChessModeData> modeDataDict;
    public Dictionary<string, ActAutoChessModeGroupData> modeGroupDataDict;
    public Dictionary<string, string> chessNormalIdLookupDict;
    public Dictionary<string, RarityRank> diyChessDict;
    public Dictionary<string, List<string>> diyChessInfoDict;
    public Dictionary<int, ActAutoChessShopLevelDisplayData> shopLevelDisplayDataDict;
    public Dictionary<string, ActAutoChessStageData> stageDatasDict;
    public Dictionary<string, List<string>> enemyInfoDict;
    public Dictionary<string, ActAutochessSpecialEnemyTypeEntry> specialEnemyRandomTypeDict;
    public Dictionary<string, string> enemyRewardTypeDict;
    public Dictionary<string, string> enemyRewardTextFormatDict;
    public List<ActivityCommonMilestoneData> milestoneList;
    public Dictionary<string, ActivityPeriodicalRewardConf> periodicalRewards;
    public Dictionary<string, float> modeFactorInfo;
    public Dictionary<string, float> difficultyFactorInfo;
    public Dictionary<string, ActAutoChessPlayerTitleData> playerTitleDataDict;
    public Dictionary<int, List<ActAutoChessShopCharChessInfoData>> shopCharChessInfoData;
    public ActAutoChessConstData constData;
    public Torappu.UI.TemplateShop.TemplateShopData seasonShop;
    public ListDict<string, ActAutoChessBandData> bandDataListDict;
    public ListDict<string, ActAutoChessBondInfo> bondInfoDict;
    public Dictionary<string, ActAutoChessGarrisonData> garrisonDataDict;
    public Dictionary<string, ActAutoChessEffectDescParamData> effectDescParamDataDict;
    public Dictionary<string, ActAutoChessEffectInfoData> effectInfoDataDict;
    public Dictionary<string, ActAutoChessSkillInfoData> skillInfoDataDict;
    public Dictionary<string, List<ActAutoChessBuffInfoData>> effectBuffInfoDataDict;
    public Dictionary<string, Dictionary<int, ActAutoChessShopLevelData>> shopLevelDataDict;
    public ListDict<string, ActAutoChessCharChessData> charChessDataDict;
    public ListDict<string, ActAutoChessCharShopChessData> charShopChessDatas;
    public ListDict<string, ActAutoChessTrapChessData> trapChessDataDict;
    public ListDict<string, ActAutoChessTrapShopChessData> trapShopChessDatas;
    public Dictionary<string, ActAutoChessEffectChoiceInfoData> effectChoiceInfoDict;
    public Dictionary<string, Dictionary<int, List<ActAutoChessBattleData>>> battleDataDict;
    public Dictionary<string, ActAutochessBossEntry> bossInfoDict;
    public ListDict<string, ActAutochessSpecialEnemyEntry> specialEnemyInfoDict;
    public List<ActAutoChessTrainingNpcData> trainingNpcList;
    public ActAutoChessTrainingData trainingData;

    [Rva(0x236be90)] public ActAutoChessData() { throw new NoImpl(0x236be90); }

    public partial class ActAutoChessModeData
    {
        public string modeId;
        public string name;
        public string code;
        public int sortId;
        public string backgroundId;
        public string desc;
        public int difficulty;
        public float factor;
        public string difficultyDesc;
        public string trophyDesc;
        public string[] eventIds;
        public string unlockText;
        public string loadingPicId;
        public ActAutoChessModeType modeType;
        public ActAutoChessModeDifficultyType modeDifficulty;
        public string modeIconId;
        public string modeColor;
        public int specialPhaseTime;
        public List<string> activeBondIdList;
        public List<string> inactiveBondIdList;
        public List<string> inactiveEnemyKey;
        public long startTime;
        public string unlockDiffierentModeId;
        public List<ActAutoChessModeGroupType> groupList;

        [Rva(0x52acc0)] public ActAutoChessModeData() { }
    }

    public partial class ActAutoChessModeGroupData
    {
        public ActAutoChessModeGroupType groupType;
        public ActAutoChessMultiModeSubType modeType;
        public bool willExpand;
        public List<string> modeIds;

        [Rva(0x236cb40)] public ActAutoChessModeGroupData() { throw new NoImpl(0x236cb40); }
    }

    public partial class ActAutoChessBondInfo
    {
        public string bondId;
        public string name;
        public string desc;
        public string iconId;
        public int activeCount;
        public ActAutoChessBondActiveConditionType activeCondition;
        public string activeConditionTemplate;
        public List<string> activeParamList;
        public string effectId;
        public ActAutoChessBondActiveType activeType;
        public int identifier;
        public int weight;
        public bool isActiveInDeck;
        public int maxInactiveBondCount;
        public bool noStack;
        public bool noSelect;
        public List<string> chessIdList;

        [Rva(0x236bd60)] public ActAutoChessBondInfo() { throw new NoImpl(0x236bd60); }
    }

    public partial class ActAutoChessGarrisonData
    {
        public string garrisonDesc;
        public string eventType;
        public string eventTypeDesc;
        public string eventTypeIcon;
        public string eventTypeSmallIcon;
        public string eventEffect;
        public string effectType;
        public int charLevel;
        public string battleRuneKey;
        public Blackboard blackboard;
        public string description;

        [Rva(0x52acc0)] public ActAutoChessGarrisonData() { }
    }

    public partial class ActAutoChessBandData
    {
        public string bandId;
        public int sortId;
        public AutoChessBandType bandType;
        public List<string> inactiveModeIdList;
        public string bandDesc;
        public int totalHp;
        public string effectId;
        public int victorCount;
        public int masterVictorCount;
        public float bandRewardModulus;
        public int offseasonPriority;
        public List<string> relateBondList;

        [Rva(0x52acc0)] public ActAutoChessBandData() { }
    }

    public partial class ActAutoChessCharChessStatusData
    {
        public EvolvePhase evolvePhase;
        public int charLevel;
        public int skillLevel;
        public int favorPoint;
        public int equipLevel;

        [Rva(0x52acc0)] public ActAutoChessCharChessStatusData() { }
    }

    public partial class ActAutoChessCharChessData
    {
        public string chessId;
        public int identifier;
        public bool isGolden;
        public ActAutoChessCharChessStatusData status;
        public string upgradeChessId;
        public int upgradeNum;
        public int equipSlotNum;
        public string showTag;
        public List<string> bondIds;
        public List<string> garrisonIds;
        public string desc;

        [Rva(0x52acc0)] public ActAutoChessCharChessData() { }
    }

    public partial class ActAutoChessShopLevelData
    {
        public int shopLevel;
        public int initialUpgradePrice;
        public int charChessCount;
        public int itemCount;
        public string levelTagBgColor;

        [Rva(0x52acc0)] public ActAutoChessShopLevelData() { }
    }

    public partial class ActAutoChessShopCharChessInfoData
    {
        public int chessLevel;
        public bool isGolden;
        public EvolvePhase evolvePhase;
        public int charLevel;
        public int skillLevel;
        public int favorPoint;
        public int equipLevel;
        public int purchasePrice;
        public int chessSoldPrice;
        public string eliteIconId;

        [Rva(0x52acc0)] public ActAutoChessShopCharChessInfoData() { }
    }

    public partial class ActAutoChessShopLevelDisplayData
    {
        public int shopLevel;
        public string levelTagBgColor;
        public bool isLevelCharChessEmpty;
        public bool isLevelTrapChessEmpty;
        public List<string> charChessDiySlotIdList;

        [Rva(0x52acc0)] public ActAutoChessShopLevelDisplayData() { }
    }

    public partial class ActAutoChessCharShopChessData
    {
        public string chessId;
        public string goldenChessId;
        public int chessLevel;
        public int shopLevelSortId;
        public AutoChessChessType chessType;
        public string charId;
        public string tmplId;
        public int defaultSkillIndex;
        public string defaultUniEquipId;
        public string backupCharId;
        public string backupTmplId;
        public int backupCharSkillIndex;
        public string backupCharUniEquipId;
        public int backupCharPotRank;
        public bool isHidden;

        [Rva(0x236bdf0)] public bool ShouldSerializeisHidden() { return isHidden; }
        [Rva(0x52acc0)] public ActAutoChessCharShopChessData() { }
    }

    public partial class AutoChessTrapChessStatusData
    {
        public EvolvePhase evolvePhase;
        public int trapLevel;
        public int skillIndex;
        public int skillLevel;

        [Rva(0x52acc0)] public AutoChessTrapChessStatusData() { }
    }

    public partial class ActAutoChessTrapChessData
    {
        public string chessId;
        public int identifier;
        public string charId;
        public bool isGolden;
        public int purchasePrice;
        public AutoChessTrapChessStatusData status;
        public string upgradeChessId;
        public int upgradeNum;
        public int trapDuration;
        public string effectId;
        public string giveBondId;
        public bool canGiveBond;
        public bool canFuse;
        public string fuseWith;
        public string fuseResult;
        public AutoChessItemType itemType;

        [Rva(0xd83210)] public bool ShouldSerializegiveBondId() { throw new NoImpl(0xd83210); }
        [Rva(0x5a5190)] public bool ShouldSerializecanGiveBond() { return canGiveBond; }
        [Rva(0x236d650)] public bool ShouldSerializecanFuse() { return canFuse; }
        [Rva(0x236cc30)] public bool ShouldSerializefuseWith() { throw new NoImpl(0x236cc30); }
        [Rva(0x236d660)] public bool ShouldSerializefuseResult() { throw new NoImpl(0x236d660); }
        [Rva(0x52acc0)] public ActAutoChessTrapChessData() { }
    }

    public partial class ActAutoChessTrapShopChessData
    {
        public string itemId;
        public string goldenItemId;
        public bool hideInShop;
        public int itemLevel;
        public int iconLevel;
        public int shopLevelSortId;
        public AutoChessItemType itemType;
        public string trapId;

        [Rva(0x52acc0)] public ActAutoChessTrapShopChessData() { }
    }

    public partial class ActAutoChessStageData
    {
        public string stageId;
        public string[] mode;
        public int weight;

        [Rva(0x52acc0)] public ActAutoChessStageData() { }
    }

    public partial class ActAutoChessBattleData
    {
        public string bossId;
        public string levelId;
        public bool isSpPrepare;

        [Rva(0x52acc0)] public ActAutoChessBattleData() { }
    }

    public partial class ActAutoChessSkillInfoData
    {
        public string effectId;
        public string skillDesc;
        public AutoChessSkillType skillType;
        public int skillCost;
        public AutoChessSkillAvailType skillAvailType;
        public int skillAvailCount;
        public string unlockType;
        public List<string> unlockParam;
        public bool minorUnlock;
        public string unlockEffectId;
        public string targetType;
        public string targetFilterType;
        public string targetTip;
        public bool isUnusableAtSpecialRecruit;
        public string bandId;

        [Rva(0xd83210)] public bool ShouldSerializetargetType() { throw new NoImpl(0xd83210); }
        [Rva(0x236cbf0)] public bool ShouldSerializetargetFilterType() { throw new NoImpl(0x236cbf0); }
        [Rva(0x236cc30)] public bool ShouldSerializetargetTip() { throw new NoImpl(0x236cc30); }
        [Rva(0xa98340)] public bool ShouldSerializeisUnusableAtSpecialRecruit() { return isUnusableAtSpecialRecruit; }
        [Rva(0x236cbd0)] public bool ShouldSerializebandId() { throw new NoImpl(0x236cbd0); }
        [Rva(0x52acc0)] public ActAutoChessSkillInfoData() { }
    }

    public partial class ActAutoChessEffectDescParamData
    {
        public List<ActAutoChessEffectDescParamInfo> descParamInfos;
        public ActAutoChessBondPhaseType phaseType;
        public List<int> bondPhaseCountList;

        [Rva(0x236ca30)] public ActAutoChessEffectDescParamData() { throw new NoImpl(0x236ca30); }
    }

    public partial class ActAutoChessEffectDescParamInfo
    {
        public string descParamBase;
        public string descParamPerStack;
        public float descParamMax;

        [Rva(0x52acc0)] public ActAutoChessEffectDescParamInfo() { }
    }

    public partial class ActAutoChessEffectInfoData
    {
        public string effectId;
        public AutoChessEffectType effectType;
        public AutoChessEffectCounterType effectCounterType;
        public int continuedRound;
        public string effectName;
        public string effectDesc;
        public string effectDecoIconId;
        public int enemyPrice;
        public string showTag;
        public bool displayInHUD;

        [Rva(0x236cb00)] public bool ShouldSerializeeffectCounterType() { throw new NoImpl(0x236cb00); }
        [Rva(0x236cb10)] public bool ShouldSerializeeffectDecoIconId() { throw new NoImpl(0x236cb10); }
        [Rva(0x236cb30)] public bool ShouldSerializeenemyPrice() { throw new NoImpl(0x236cb30); }
        [Rva(0x52acc0)] public ActAutoChessEffectInfoData() { }
    }

    public partial class ActAutoChessBuffInfoData
    {
        public string key;
        public Blackboard blackboard;

        [Rva(0x52acc0)] public ActAutoChessBuffInfoData() { }
    }

    public partial class ActAutoChessEffectChoiceInfoData
    {
        public string choiceEventId;
        public AutoChessEffectChoiceType choiceType;
        public AutoChessEffectType effectType;
        public AutoChessSelectionType selectionType;
        public string name;
        public string desc;

        [Rva(0x52acc0)] public ActAutoChessEffectChoiceInfoData() { }
    }

    public partial class ActAutoChessPlayerTitleData
    {
        public string id;
        public string type;
        public int point;
        public int rank;
        public string picId;
        public string txt;

        [Rva(0x52acc0)] public ActAutoChessPlayerTitleData() { }
    }

    public partial class ActAutochessBossEntry : IItemWithWeight
    {
        public string bossId;
        public int sortId;
        public int weight;
        public Dictionary<string, int> bloodDataDict;
        public bool isHidingBoss;

        public float weightValue
        {
            [Rva(0xb758b0)] get { throw new NoImpl(0xb758b0); }
        }
        [Rva(0x236d680)] public ActAutochessBossEntry() { throw new NoImpl(0x236d680); }
    }

    public partial class ActAutochessSpecialEnemyEntry : IItemWithWeight
    {
        public string type;
        public string specialEnemyKey;
        public int randomWeight;
        public bool isInFirstHalf;
        public List<string> attachedNormalEnemyKeys;
        public List<string> attachedEliteEnemyKeys;

        public float weightValue
        {
            [Rva(0x236d7d0)] get { throw new NoImpl(0x236d7d0); }
        }
        [Rva(0x236d710)] public ActAutochessSpecialEnemyEntry() { throw new NoImpl(0x236d710); }
    }

    public partial class ActAutochessSpecialEnemyTypeEntry : IItemWithWeight
    {
        public int count;
        public int countSingle;
        public int weight;
        public string showEnemyId;

        public float weightValue
        {
            [Rva(0x236d7e0)] get { throw new NoImpl(0x236d7e0); }
        }
        [Rva(0x52acc0)] public ActAutochessSpecialEnemyTypeEntry() { }
    }

    public partial class ActAutoChessTrainingNpcData
    {
        public string npcId;
        public string charId;
        public string nameCardSkinId;
        public int medalCount;
        public string bandId;

        [Rva(0x52acc0)] public ActAutoChessTrainingNpcData() { }
    }

    public partial class ActAutoChessConstData
    {
        public int shopRefreshPrice;
        public int maxDeckChessCnt;
        public int maxDeckEquipmentChessCnt;
        public int maxBattleChessCnt;
        public string fallbackBondId;
        public int storeCntMax;
        public int costPlayerHpLimit;
        public int borrowCount;
        public string milestoneId;
        public int dailyMissionParam;
        public string dailyMissionName;
        public string dailyMissionRule;
        public string milestoneTrackId;
        public string escapedBattleTemplateMapSinglePlayer;
        public string escapedBattleTemplateMapMultiPlayer;
        public string webBusType;
        public string webUpdateLogBusType;
        public int itemMaxCount;
        public Dictionary<int, int> diyCharLimitForLevels;
        public string permShopLogoId;
        public long contentUpdateTime;
        public List<string> systemCustomChar;
        public string bossIconId;
        public int modeWarningDiff;
        public int perfectBattleVoiceRound;
        public int loseHpVoiceRound;
        public List<int> bondVoiceLayers;
        public string shopTagWarmUpId;

        [Rva(0x236be00)] public ActAutoChessConstData() { throw new NoImpl(0x236be00); }
    }
}
